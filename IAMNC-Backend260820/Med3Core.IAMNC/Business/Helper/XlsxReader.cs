using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Med3Core.IAMNC.Business.Helper
{
    /// <summary>
    /// 唯讀的 xlsx 讀取器，只用 BCL（System.IO.Compression + System.Xml.Linq），不引入任何 NuGet 套件。
    /// </summary>
    /// <remarks>
    /// 為什麼不用 ClosedXML／NPOI 之類的現成套件：
    /// 這個專案（含 Med3Core.* 私有套件）目前完全沒有處理 Excel 的相依，
    /// 匯入匯出一律是 CSV。加一個新的 NuGet 相依，等於要求署內的 Nexus 也有那個套件，
    /// 拿不到就會直接讓署內建置失敗——與「回推署內零調整」的前提衝突。
    ///
    /// xlsx 本身就是一個 zip，裡面是 OOXML 的 XML 檔，唯讀解析的範圍很小：
    ///   xl/workbook.xml            工作表名稱與 r:id
    ///   xl/_rels/workbook.xml.rels r:id 對應到實際的 sheetN.xml
    ///   xl/sharedStrings.xml       共用字串表（大部分文字儲存格是索引）
    ///   xl/worksheets/sheetN.xml   儲存格內容
    ///
    /// 只支援讀取文字，不處理公式重算、樣式與日期格式——匯入範本用不到。
    /// 數值型儲存格直接取原始字串（代號類欄位在 Excel 裡通常會是文字，
    /// 但使用者若把「527」打成數字，這裡拿到的仍是 "527"）。
    /// </remarks>
    public static class XlsxReader
    {
        private static readonly XNamespace Main =
            "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace Rel =
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private static readonly XNamespace PkgRel =
            "http://schemas.openxmlformats.org/package/2006/relationships";

        /// <summary>一張工作表：名稱 + 逐列的儲存格內容（已依欄位順序補齊空格）</summary>
        public class Sheet
        {
            public string Name { get; set; } = string.Empty;

            /// <summary>資料列。索引 0 是檔案的第 1 列。</summary>
            public List<string[]> Rows { get; set; } = new();
        }

        /// <summary>
        /// 讀出所有工作表，順序與活頁簿中的順序一致。
        /// </summary>
        /// <exception cref="InvalidDataException">不是有效的 xlsx</exception>
        public static List<Sheet> Read(Stream stream)
        {
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);

            var workbookEntry = zip.GetEntry("xl/workbook.xml")
                ?? throw new InvalidDataException("檔案不是有效的 Excel 活頁簿（缺少 xl/workbook.xml）");

            var sharedStrings = ReadSharedStrings(zip);
            var relTargets = ReadRelationships(zip);

            var result = new List<Sheet>();
            var workbook = LoadXml(zip, workbookEntry);

            foreach (var sheetNode in workbook.Descendants(Main + "sheet"))
            {
                var name = sheetNode.Attribute("name")?.Value ?? string.Empty;
                var rid = sheetNode.Attribute(Rel + "id")?.Value;

                if (rid == null || !relTargets.TryGetValue(rid, out var target))
                {
                    continue;
                }

                var entry = ResolveSheetEntry(zip, target);
                if (entry == null)
                {
                    continue;
                }

                result.Add(new Sheet
                {
                    Name = name,
                    Rows = ReadRows(LoadXml(zip, entry), sharedStrings)
                });
            }

            return result;
        }

        private static XDocument LoadXml(ZipArchive zip, ZipArchiveEntry entry)
        {
            using var s = entry.Open();
            return XDocument.Load(s);
        }

        private static List<string> ReadSharedStrings(ZipArchive zip)
        {
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null)
            {
                return new List<string>();
            }

            // 一個 <si> 可能被分成多個 <t>（例如中間換了字型），要全部串起來
            return LoadXml(zip, entry)
                .Descendants(Main + "si")
                .Select(si => string.Concat(si.Descendants(Main + "t").Select(t => t.Value)))
                .ToList();
        }

        private static Dictionary<string, string> ReadRelationships(ZipArchive zip)
        {
            var entry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (entry == null)
            {
                return new Dictionary<string, string>();
            }

            return LoadXml(zip, entry)
                .Descendants(PkgRel + "Relationship")
                .Where(r => r.Attribute("Id") != null && r.Attribute("Target") != null)
                .GroupBy(r => r.Attribute("Id")!.Value)
                .ToDictionary(g => g.Key, g => g.First().Attribute("Target")!.Value);
        }

        /// <summary>
        /// rels 的 Target 可能是 "worksheets/sheet1.xml"、"/xl/worksheets/sheet1.xml"
        /// 等不同寫法，逐一嘗試，避免因為產生檔案的工具不同而讀不到。
        /// </summary>
        private static ZipArchiveEntry? ResolveSheetEntry(ZipArchive zip, string target)
        {
            var normalized = target.Replace('\\', '/').TrimStart('/');

            foreach (var candidate in new[]
                     {
                         "xl/" + normalized,
                         normalized,
                         "xl/" + normalized.Replace("xl/", string.Empty)
                     })
            {
                var entry = zip.GetEntry(candidate);
                if (entry != null)
                {
                    return entry;
                }
            }

            return null;
        }

        private static List<string[]> ReadRows(XDocument sheet, List<string> sharedStrings)
        {
            var rows = new List<string[]>();
            var expectedRow = 1;

            foreach (var rowNode in sheet.Descendants(Main + "row"))
            {
                // r 屬性是實際列號。中間若有完全空白的列，Excel 不會產生 <row>，
                // 這裡補上空列，讓呼叫端的「第幾列」與使用者在 Excel 看到的一致。
                var rowNumber = ParseInt(rowNode.Attribute("r")?.Value, expectedRow);
                while (expectedRow < rowNumber)
                {
                    rows.Add(Array.Empty<string>());
                    expectedRow++;
                }

                var cells = new List<string>();

                foreach (var cellNode in rowNode.Elements(Main + "c"))
                {
                    var columnIndex = ColumnIndex(cellNode.Attribute("r")?.Value);

                    // 同理補上中間被略過的空儲存格，欄位位置才不會位移
                    while (cells.Count < columnIndex)
                    {
                        cells.Add(string.Empty);
                    }

                    cells.Add(CellValue(cellNode, sharedStrings));
                }

                rows.Add(cells.ToArray());
                expectedRow++;
            }

            return rows;
        }

        private static string CellValue(XElement cell, List<string> sharedStrings)
        {
            var type = cell.Attribute("t")?.Value;

            if (type == "inlineStr")
            {
                var inline = cell.Element(Main + "is");
                return inline == null
                    ? string.Empty
                    : string.Concat(inline.Descendants(Main + "t").Select(t => t.Value));
            }

            var value = cell.Element(Main + "v")?.Value;
            if (value == null)
            {
                return string.Empty;
            }

            if (type == "s")
            {
                return int.TryParse(value, out var index) &&
                       index >= 0 && index < sharedStrings.Count
                    ? sharedStrings[index]
                    : string.Empty;
            }

            // t="str"（公式結果）與數值型都直接用原始字串
            return value;
        }

        /// <summary>把儲存格參照的欄位字母換成 0 起算的索引：A→0、B→1、AA→26</summary>
        private static int ColumnIndex(string? cellRef)
        {
            if (string.IsNullOrEmpty(cellRef))
            {
                return 0;
            }

            var letters = Regex.Match(cellRef, "^[A-Za-z]+").Value.ToUpperInvariant();
            var index = 0;

            foreach (var c in letters)
            {
                index = index * 26 + (c - 'A' + 1);
            }

            return index - 1;
        }

        private static int ParseInt(string? text, int fallback) =>
            int.TryParse(text, out var value) ? value : fallback;
    }
}
