namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020
{
    /// <summary>
    /// 父功能查詢回應DTO
    /// （應用系統 + TreeView）
    /// </summary>
    public class ParentFunctionDto
    {
        /// <summary>系統代號</summary>
        public string ApId { get; set; } = string.Empty;

        /// <summary>系統名稱</summary>
        public string ApName { get; set; } = string.Empty;

        /// <summary>應用系統下拉選單選項</summary>
        public List<OptionDto> ApList { get; set; } = new List<OptionDto>();

        /// <summary>相容舊欄位，內容同 ApList</summary>
        public List<OptionDto> ParentOptions { get; set; } = new List<OptionDto>();

        /// <summary>TreeView 根節點（可遞迴展開）</summary>
        public FunctionTreeNodeDto RootNode { get; set; } = new FunctionTreeNodeDto();

        /// <summary>樹狀結構節點總數</summary>
        public int TotalNodes { get; set; }
    }

    /// <summary>
    /// TreeView資料回應DTO
    /// </summary>
    public class FunctionTreeViewDto
    {
        public string ApId { get; set; } = string.Empty;
        public string ApName { get; set; } = string.Empty;
        public FunctionTreeNodeDto RootNode { get; set; } = new FunctionTreeNodeDto();
        public int TotalNodes { get; set; }
    }

    /// <summary>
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
}
