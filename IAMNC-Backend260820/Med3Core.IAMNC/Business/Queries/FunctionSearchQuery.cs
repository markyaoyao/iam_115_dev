namespace Med3Core.IAMNC.Business.Queries
{
    public class FunctionSearchQuery
    {
        public required string SystemId { get; set; }  // 必填
        public string? FunctionId { get; set; }  // 可選，模糊查詢
        public string? FunctionName { get; set; } // 可選，模糊查詢  
        public string? ParentFunctionId { get; set; } // 可選，模糊查詢
        public string? IsSingleAuth { get; set; } // 可選，Y/N
        public string? TargetUserMark { get; set; } // 可選，A/H/B/空白
        public string? RemoteCallFlag { get; set; } // 可選
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}