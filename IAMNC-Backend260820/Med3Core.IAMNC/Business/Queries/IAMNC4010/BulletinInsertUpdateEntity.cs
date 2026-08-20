namespace Med3Core.IAMNC.Business.Queries.IAMNC4010
{
    public class BulletinInsertEntity
    {
        /// <summary>
        /// 公告主旨
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// 公告內容 (HTML)
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 呈現方式代碼（對應代碼表 IAM/001）
        /// </summary>
        public string DisplayType { get; set; }

        /// <summary>
        /// 公告起日 (格式 yyyy/MM/dd)
        /// </summary>
        public string ValidSDate { get; set; }

        /// <summary>
        /// 公告迄日 (格式 yyyy/MM/dd)
        /// </summary>
        public string ValidEDate { get; set; }

        /// <summary>
        /// 是否置頂 (Y/N)
        /// </summary>
        public string? IsTop { get; set; }

        /// <summary>
        /// 置頂排序
        /// </summary>
        public int TopOrder { get; set; }

        /// <summary>
        /// 系統別 (AP_ID)
        /// </summary>
        public string ApId { get; set; }

        /// <summary>
        /// 更新者帳號 (TXT_USR_ID)
        /// </summary>
        public string TxtUsrId { get; set; }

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
        public int? CloseCountdown { get; set; }

        //public List<BulletinAttachmentEntity>? FileList { get; set; }

        //==================附件==================


        //=========附件1=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq1 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo1 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName1 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files1 { get; set; } = null;

        //=========附件2=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq2 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo2 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName2 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files2 { get; set; } = null;

        //=========附件3=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq3 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo3 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName3 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files3 { get; set; } = null;

        //=========附件4=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq4 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo4 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName4 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files4 { get; set; } = null;
    }

    public class BulletinUpdateEntity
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
        /// 公告內容 (HTML)
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 呈現方式代碼（對應代碼表 IAM/001）
        /// </summary>
        public string DisplayType { get; set; }

        /// <summary>
        /// 公告起日 (格式 yyyy/MM/dd)
        /// </summary>
        public string ValidSDate { get; set; }

        /// <summary>
        /// 公告迄日 (格式 yyyy/MM/dd)
        /// </summary>
        public string ValidEDate { get; set; }

        /// <summary>
        /// 是否置頂 (Y/N)
        /// </summary>
        public string IsTop { get; set; }

        /// <summary>
        /// 置頂排序
        /// </summary>
        public int TopOrder { get; set; }

        /// <summary>
        /// 系統別 (AP_ID)
        /// </summary>
        public string ApId { get; set; }

        /// <summary>
        /// 更新者帳號 (TXT_USR_ID)
        /// </summary>
        public string TxtUsrId { get; set; }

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
        public int? CloseCountdown { get; set; }

        //public List<BulletinAttachmentEntity>? FileList { get; set; }

        //==================附件==================


        //=========附件1=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq1 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo1 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName1 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files1 { get; set; } = null;

        //=========附件2=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq2 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo2 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName2 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files2 { get; set; } = null;

        //=========附件3=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq3 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo3 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName3 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files3 { get; set; } = null;

        //=========附件4=========
        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq4 { get; set; } = null;

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo4 { get; set; } = null;

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName4 { get; set; } = null;

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files4 { get; set; } = null;
    }
}
