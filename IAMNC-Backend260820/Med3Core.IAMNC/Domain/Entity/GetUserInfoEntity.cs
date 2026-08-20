namespace Med3Core.IAMNC.Domain.Entity
{
    public class GetUserInfoEntity
    {
        public string UserName { get; set; }
        /// <summary>
        /// 組織單位
        /// </summary>
        public string OuId { get; set; }
        /// <summary>
        /// User ID
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 分區別
        /// </summary>
        public string BranchCode { get; set; }
        /// <summary>
        /// 級職值
        /// </summary>
        public string ApproLevel { get; set; }
        /// <summary>
        /// 身分別
        /// </summary>
        public string UserKind { get; set; }
        /// <summary>
        /// 主管代號
        /// </summary>
        public string MgrId { get; set; }
        /// <summary>
        /// 主管名稱
        /// </summary>
        public string MgrUserName { get; set; }        
        /// <summary>
        /// 帳號有效期間起日
        /// </summary>
        public string ValidSDate { get; set; }
        /// <summary>
        /// 帳號有效期間迄日
        /// </summary>
        public string ValidEDate { get; set; }
        /// <summary>
        /// 說明
        /// </summary>
        public string UserDesc { get; set; }
        /// <summary>
        /// 白名單註記
        /// </summary>
        public string WlistMark { get; set; }
        /// <summary>
        /// 白名單有效期間起日
        /// </summary>
        public string WlistSDate { get; set; }
        /// <summary>
        /// 白名單有效期間迄日
        /// </summary>
        public string WlistEDate { get; set; }
        /// <summary>
        /// 印表機群組
        /// </summary>
        public string PrinterGroup { get; set; }
        
    }
}
