namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class SystemDto
    {
        public string SystemId { get; set; }
        public string SystemName { get; set; }
        public string SystemPrgPath { get; set; }

       public string? ActivateStartDate { get; set; } //for 1010啟用日期開始 
       public string? ActivateEndDate { get; set; } //for 1010 啟用日期結束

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