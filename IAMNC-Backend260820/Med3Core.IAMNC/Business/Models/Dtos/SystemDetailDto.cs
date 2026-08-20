namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class SystemDetailDto
    {
        public string SystemId { get; set; }
        public string SystemVersion { get; set; }
        public string SystemName { get; set; }
        //public string SystemType { get; set; }
        //public string SystemKind { get; set; }
        public string SystemLogo { get; set; }
        public string SystemDesc { get; set; }
        public string SystemPrgPath { get; set; }

        /// <summary>
        /// 啟用開始日期
        /// </summary>
        /// <value>日期時間</value>
        /// <remarks>
        /// 依IAM 待完成事項(0224) 問題提出增加的啟用日期欄位
        /// 修改人:林岳奇 2026-5-5
        /// </remarks>
        public string? ActivateStartDate { get; set; } //啟用日期開始

        /// <summary>
        /// 啟用結束日期
        /// </summary>
        /// <value>日期時間</value>
        /// <remarks>
        /// 依IAM 待完成事項(0224) 問題提出增加的啟用日期結束欄位
        /// 修改人:林岳奇 2026-5-5
        /// </remarks>
        public string? ActivateEndDate { get; set; } //啟用日期結束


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