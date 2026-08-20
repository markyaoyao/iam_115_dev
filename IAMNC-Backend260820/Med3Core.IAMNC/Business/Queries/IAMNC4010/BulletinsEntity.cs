namespace Med3Core.IAMNC.Business.Queries.IAMNC4010
{
    public class BulletinsEntity
    {
        /// <summary>
        /// 公告流水號 (主鍵)
        /// </summary>
        public string MsgSeq { get; set; }

        /// <summary>
        /// 公告主旨
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// 呈現方式代碼（對應代碼表 IAM/001）
        /// </summary>
        public string DisplayType { get; set; }

        /// <summary>
        /// 系統別 (AP_ID)
        /// </summary>
        public string ApId { get; set; }

        /// <summary>
        /// 系統名稱 (由 join 帶出)
        /// </summary>
        public string? ApName { get; set; }

        /// <summary>
        /// 公告起日 (yyyy/MM/dd)
        /// </summary>
        public string? ValidSDate { get; set; }

        /// <summary>
        /// 公告迄日 (yyyy/MM/dd)
        /// </summary>
        public string? ValidEDate { get; set; }

        /// <summary>
        /// 是否置頂 (Y/N)
        /// </summary>
        public string? IsTop { get; set; }

        /// <summary>
        /// 置頂排序（999 表示未指定）
        /// </summary>
        public string? TopOrder { get; set; }

        /// <summary>
        /// 公告內容 (HTML)
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 作業連結網址
        /// </summary>
        public string? ProcUrl { get; set; }

        /// <summary>
        /// 連結按鈕名稱
        /// </summary>
        public string? UrlButtonName { get; set; }

        /// <summary>
        /// 公告閱讀對象限制註記
        /// </summary>
        public string? LimitReadMark { get; set; }

        /// <summary>
        /// 關閉視窗倒數秒數
        /// </summary>
        public string? CloseCountdown { get; set; }

        /// <summary>
        /// 建立者 ID (TXT_USR_ID)
        /// </summary>
        public string? TxtUsrId { get; set; }

        /// <summary>
        /// 建立日期 (TXT_DATE)
        /// </summary>
        public string? TxtDate { get; set; }

        /// <summary>
        /// 檔案
        /// </summary>
        public List<BulletinAttachmentEntity>? FileList { get; set; }
    }
}
