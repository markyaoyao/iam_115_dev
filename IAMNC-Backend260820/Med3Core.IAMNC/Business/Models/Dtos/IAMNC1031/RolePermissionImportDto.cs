using System.Collections.Generic;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    /// <summary>
    /// IAMNC1031 匯入的種類。兩種格式的欄位與寫入的資料表都不同，
    /// 不共用一份解析邏輯，避免用欄位數去猜使用者想匯入什麼。
    /// </summary>
    public static class RolePermissionImportType
    {
        /// <summary>按鈕功能設定 → IAMCO_ROLE_FUN + IAMCO_ROLE_FUN_BTN</summary>
        public const string Button = "BUTTON";

        /// <summary>資料權限設定 → IAMCO_ROLE_FUN_DATA</summary>
        public const string Data = "DATA";
    }

    /// <summary>
    /// CSV 解析後的一列。兩種格式共用這個型別，各自只填用得到的欄位。
    /// </summary>
    public class RolePermissionImportRowDto
    {
        /// <summary>CSV 的實際列號，錯誤訊息要指得出是第幾列</summary>
        public int RowNumber { get; set; }

        public string ApId { get; set; } = string.Empty;

        /// <summary>角色代號。CSV 只帶這一欄，ROLE_TYPE 固定為系統預設角色，
        /// OU_ID 由 IAMCO_ROLE 查表帶出</summary>
        public string RoleId { get; set; } = string.Empty;

        public string FunId { get; set; } = string.Empty;

        /// <summary>按鈕格式：以 | 或 , 分隔的按鈕代號；可為空，表示只授權功能不給按鈕</summary>
        public List<string> BtnIds { get; set; } = new();

        /// <summary>資料格式：系統別</summary>
        public string SubSys { get; set; } = string.Empty;

        /// <summary>資料格式：以 | 或 , 分隔的資料類別</summary>
        public List<string> DataTypes { get; set; } = new();

        /// <summary>由 IAMCO_ROLE 查表補上，不是 CSV 欄位</summary>
        public string OuId { get; set; } = string.Empty;
    }

    /// <summary>
    /// 匯入結果。驗證未全數通過時 IsImported=false 且資料庫完全沒有異動。
    /// </summary>
    public class RolePermissionImportResultDto
    {
        /// <summary>是否真的寫入了資料庫</summary>
        public bool IsImported { get; set; }

        /// <summary>CSV 的資料列數（不含前三列的說明、標題、範例）</summary>
        public int TotalRows { get; set; }

        /// <summary>涉及的角色數</summary>
        public int TotalRoles { get; set; }

        /// <summary>實際寫入的權限筆數</summary>
        public int AffectedRows { get; set; }

        /// <summary>
        /// 驗證錯誤，逐列列出。只要有一筆，整份檔案都不會寫入——
        /// 不做部分匯入，避免使用者拿到一半成功一半失敗、又難以回復的狀態。
        /// </summary>
        public List<string> Errors { get; set; } = new();
    }
}
