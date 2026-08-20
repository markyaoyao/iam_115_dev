namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class OrganizationDto
    {
        public string BranchCode { get; set; }
        public string OuId { get; set; }
        public string OuName { get; set; }
        public string? OuKind { get; set; }
        /// <summary>
        /// 啟用 1,0
        /// </summary>
        public string? FStart { get; set; }
        /// <summary>異動日期</summary>    
        public string? TxtDate { get; set; } = string.Empty;
        /// <summary>異動人員</summary>
        public string? TxtUserId { get; set; } = string.Empty;
        /// <summary>建立日期 </summary>       
        public string? CreateDate { get; set; } = string.Empty;
        /// <summary>建立人員</summary>       
        public string? CreateUserId { get; set; } = string.Empty;
    }
}