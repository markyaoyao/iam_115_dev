using Med3Core.IAMNC.Business.Models.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.ViewModel
{
    /// <summary>
    /// 這個 Model 之後不需要了
    /// 功能樹狀節點DTO - 對應VB: TreeNode結構
    /// </summary>
    public class FunctionTreeNodeDto
    {
        public string FunctionId { get; set; } = string.Empty;

        public string ParentFunctionId { get; set; } = string.Empty;

        public string FunctionName { get; set; } = string.Empty;

        public string FunctionType { get; set; } = string.Empty;

        public string? FunctionDesc { get; set; }

        public string? PrgPath { get; set; }

        public string? RemoteCallFlag { get; set; }

        public string? SortOrder { get; set; }

        public string Text { get; set; } = string.Empty; // funName-funId格式

        public bool IsLeaf { get; set; }

        public List<FunctionTreeNodeDto> Children { get; set; } = new List<FunctionTreeNodeDto>();
    }

    /// <summary>
    /// TreeView資料回應DTO
    /// </summary>
    public class FunctionTreeViewDto
    {
        public string SystemId { get; set; } = string.Empty;
        public string SystemName { get; set; } = string.Empty;
        public FunctionTreeNodeDto RootNode { get; set; } = new FunctionTreeNodeDto();
        public int TotalNodes { get; set; }
    }

    /// <summary>
    /// 父功能查詢回應DTO
    /// 對應VB: S04 彈窗的資料結構（首層目錄選項 + TreeView）
    /// </summary>
    public class ParentFunctionDto
    {
        /// <summary>系統代號</summary>
        public string SystemId { get; set; } = string.Empty;

        /// <summary>系統名稱</summary>
        public string SystemName { get; set; } = string.Empty;

        /// <summary>首層目錄下拉選單選項</summary>
        public List<OptionDto> ParentOptions { get; set; } = new List<OptionDto>();

        /// <summary>TreeView 根節點（可遞迴展開）</summary>
        public FunctionTreeNodeDto RootNode { get; set; } = new FunctionTreeNodeDto();

        /// <summary>樹狀結構節點總數</summary>
        public int TotalNodes { get; set; }
    }

    /// <summary>
    /// 程式路徑項目DTO
    /// </summary>
    public class ProgramPathItemDto
    {
        public string FunctionId { get; set; } = string.Empty;

        public string FunName { get; set; } = string.Empty;

        public string? PrgPath { get; set; }

        public string? ParentPath { get; set; }

        public string FullPath { get; set; } = string.Empty;
    }

    /// <summary>
    /// 樹狀查詢參數DTO
    /// </summary>
    public class FunctionTreeQueryDto
    {
        [JsonPropertyName("SystemId")]
        [Required(ErrorMessage = "系統代號不能為空")]
        public string SystemId { get; set; } = string.Empty;

        [JsonPropertyName("firstFolderId")]
        public string? FirstFolderId { get; set; }

        [JsonPropertyName("includeRoot")]
        public bool IncludeRoot { get; set; } = true;

        [JsonPropertyName("includeProgramPath")]
        public bool IncludeProgramPath { get; set; } = false;
    }
}
