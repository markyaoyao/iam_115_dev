namespace Med3Core.IAMNC.Business.Queries
{
    public class MyPrtQueDataListQueryDto
    {
        /// <summary>
        /// 寄件者名稱 
        /// </summary>
        public string? sSender { get; set; }

        /// <summary>
        /// 主旨 
        /// </summary>
        public string sSubject { get; set; }

        /// <summary>
        /// 內容 
        /// </summary>
        public string sNoteText { get; set; }

        /// <summary>
        /// 收件者名稱
        /// </summary>
        public string sAddressee { get; set; }

        /// <summary>
        /// 收件者電子郵件地址 
        /// </summary>
        public string sMailAddr { get; set; }

        /// <summary>
        /// 中文碼
        /// </summary>
        public string? sChCode { get; set; }

        /// <summary>
        /// 內含發送之mail總數
        /// </summary>
        public string? sSendMailNum { get; set; }

        /// <summary>
        /// 查詢鍵值
        /// </summary>
        public string sQueryKey { get; set; }

        /// <summary>
        /// 執行順序
        /// </summary>
        public string? sExePriority { get; set; }

        /// <summary>
        /// 附檔檔名
        /// </summary>
        public string? sAttFileName { get; set; }

        /// <summary>
        /// 附件檔資料1 (長度上限3MB)
        /// </summary>
        public string? sAttachFiles1 { get; set; }
        /// <summary>
        /// 附件檔資料2 (長度上限3MB)
        /// </summary>
        public string? sAttachFiles2 { get; set; }
        /// <summary>
        /// 附件檔資料3 (長度上限3MB)
        /// </summary>
        public string? sAttachFiles3 { get; set; }
        /// <summary>
        /// 附件檔資料4 (長度上限3MB)
        /// </summary>
        public string? sAttachFiles4 { get; set; }
        /// <summary>
        /// 附件檔資料5 (長度上限3MB)
        /// </summary>
        public string? sAttachFiles5 { get; set; }

    }
}
