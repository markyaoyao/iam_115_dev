namespace Med3Core.IAMNC.Business.Models.Dtos
{
    /// <summary>
    /// 選單樹節點 DTO
    /// </summary>
    public class MenuTreeNodeDto
    {
        /// <summary>
        /// 節點唯一識別碼
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 父節點ID
        /// </summary>
        public string? ParentId { get; set; }

        /// <summary>
        /// 顯示名稱
        /// </summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// 圖示 (可選)
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// 節點類型 (menu=選單, function=功能)
        /// </summary>
        public string NodeType { get; set; } = string.Empty;

        /// <summary>
        /// 路由路徑
        /// </summary>
        public string? Path { get; set; }

        /// <summary>
        /// 遠端呼叫類型
        /// </summary>
        public string? RemoteType { get; set; }

        /// <summary>
        /// 功能說明
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 是否為單一授權
        /// </summary>
        public bool IsSingleAuth { get; set; }

        /// <summary>
        /// 排序順序
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 子節點列表
        /// </summary>
        public List<MenuTreeNodeDto> Children { get; set; } = new();

        /// <summary>
        /// 擴充資料
        /// </summary>
        public Dictionary<string, object>? MetaData { get; set; }
    }

    /// <summary>
    /// 選單樹回應 DTO
    /// </summary>
    public class MenuTreeResponseDto
    {
        /// <summary>
        /// 正常授權選單樹
        /// </summary>
        public List<MenuTreeNodeDto> NormalMenus { get; set; } = new();

        /// <summary>
        /// 單一授權選單樹
        /// </summary>
        public List<MenuTreeNodeDto> SingleAuthMenus { get; set; } = new();

        /// <summary>
        /// 總功能數量
        /// </summary>
        public int TotalCount { get; set; }
    }
}
