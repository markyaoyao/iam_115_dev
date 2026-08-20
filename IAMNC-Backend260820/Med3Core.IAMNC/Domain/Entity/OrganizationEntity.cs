namespace Med3Core.IAMNC.Domain.Entity
{
    public class OrganizationEntity
    {
        public string BRANCH_CODE { get; set; }
        public string OU_ID { get; set; }
        public string OU_NAME { get; set; }
        public string OU_KIND { get; set; }
        //public string? MGR_USER_ID { get; set; }  2026/7/2 刪除
        //public string? SORT_ORDER { get; set; }  2026/7/2 刪除
        public string FSTART { get; set; }
        /// <summary>異動日期</summary>
        public string? TXT_DATE { get; set; } = string.Empty;
        /// <summary>異動人員</summary>
        public string? TXT_USER { get; set; } = string.Empty;
        /// <summary>建立日期</summary>        
        public string? CREATE_DATE { get; set; } = string.Empty;
        /// <summary>建立人員 </summary>        
        public string? CREATE_USER { get; set; } = string.Empty;



    }
}