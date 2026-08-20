namespace Med3Core.IAMNC.Business.EF.Domain
{
    /// <summary>
    /// 申請明細實體 - 統一用於查詢和審核流程
    /// </summary>
    public class ApplyApplicationDetailEntity

    {
        // 基礎申請資訊 (兩種用途都需要)
        public string APPLY_NO { get; set; }
        public string FORM_TYPE { get; set; }
        public string APPLY_DATE { get; set; }
        public string APPLY_TYPE { get; set; }
        public string APPLY_DESC { get; set; }
        public string SUBMIT_BRANCH_CODE { get; set; }
        public string SUBMIT_USER_ID { get; set; }
        public string SUBMIT_OU_ID { get; set; }
        public string APPLY_BRANCH_CODE { get; set; }
        public string APPLY_USER_ID { get; set; }
        public string APPLY_OU_ID { get; set; }
        public string NEXT_REVIEW_ORDER { get; set; }
        public string MULTI_USER_MARK { get; set; }

        // 審核流程專用欄位 (查詢時可能為 null)
        public string? JOINT_REVIEW_MARK { get; set; }
        public string? REVIEW_BRANCH_CODE { get; set; }
        public string? REVIEW_MGR_ID { get; set; }
        public string? DECIDE_MARK { get; set; }
        public string? DECIDE_DATE { get; set; }
        public string? VALID_SDATE { get; set; }
        public string? VALID_EDATE { get; set; }
        public string? PASSWORD { get; set; }
        public string? COPY_USER_ID { get; set; }
        public string? COPY_OU_ID { get; set; }
      
        public string? ID_ENABLE { get; set; }
        public string? RESET_PWD_MARK { get; set; }
        public string? USER_ID { get; set; }
        public string? USER_NAME { get; set; }
        public string? USER_KIND { get; set; }
        public string? USER_APPRO_LEVEL { get; set; }
        public string? MGR_USER_ID { get; set; }
        public string? USER_DESC { get; set; }
        public string? WLIST_MARK { get; set; }
        public string? WLIST_S_DATE { get; set; }
        public string? WLIST_E_DATE { get; set; }
        public string? USER_EMAIL { get; set; }
        public string? PRINTER_GROUP { get; set; }
        public DateTime? SDATE_GregorianYear { get; set; }
        public DateTime? EDATE_GregorianYear { get; set; }
        public DateTime? WLIST_S_DATE_GregorianYear { get; set; }
        public DateTime? WLIST_E_DATE_GregorianYear { get; set; }

        public string? USER_ROLE_BRANCH_CODE { get; set; }

        /// <summary>
        /// 權限複製方式:1:完全取代、2:額外附加
        /// </summary>
        public string CopyType { get; set; }
    }



    public class ApplyApplicationDetailByJointEntity
    {
        // ===== CTR =====
        /// <summary>
        /// 表單編號
        /// </summary>
        public string APPLY_NO { get; set; }
        /// <summary>
        /// 表單類別代號
        /// </summary>
        public string FORM_TYPE { get; set; }
        /// <summary>
        /// 申請日期
        /// </summary>
        public string APPLY_DATE { get; set; }
        /// <summary>
        /// 會審註記
        /// </summary>
        public string? JOINT_REVIEW_MARK { get; set; }
        /// <summary>
        /// 填表人分區別
        /// </summary>
        public string SUBMIT_BRANCH_CODE { get; set; }
        /// <summary>
        /// 填表人人員代號
        /// </summary>
        public string SUBMIT_USER_ID { get; set; }
        /// <summary>
        /// 填表人單位代號
        /// </summary>
        public string SUBMIT_OU_ID { get; set; }
        /// <summary>
        /// 申請人分區別
        /// </summary>
        public string APPLY_BRANCH_CODE { get; set; }
        /// <summary>
        /// 申請人人員代號
        /// </summary>
        public string APPLY_USER_ID { get; set; }
        /// <summary>
        /// 申請人單位代號
        /// </summary>
        public string APPLY_OU_ID { get; set; }
        /// <summary>
        /// 申請類型
        /// </summary>
        public string APPLY_TYPE { get; set; }
        /// <summary>
        /// 申請說明
        /// </summary>
        public string? APPLY_DESC { get; set; } 
        /// <summary>
        /// 審查人員分區別
        /// </summary>
        public string? REVIEW_BRANCH_CODE { get; set; }
        /// <summary>
        /// 審查主管代號
        /// </summary>
        public string? REVIEW_MGR_ID { get; set; }
        /// <summary>
        /// 目前審查流程
        /// </summary>
        public string? NEXT_REVIEW_ORDER { get; set; }
        /// <summary>
        /// 白名單註記
        /// </summary>
        public string? WLIST_MARK { get; set; }
        /// <summary>
        /// 白名單有效起日
        /// </summary>
        public string? WLIST_S_DATE { get; set; }
        /// <summary>
        /// 白名單有效迄日
        /// </summary>
        public string? WLIST_E_DATE { get; set; }

        // ===== MST =====
        /// <summary>
        /// 多人申請註記
        /// </summary>
        public string? MULTI_USER_MARK { get; set; }
        /// <summary>
        /// 核定註記
        /// </summary>
        public string? DECIDE_MARK { get; set; }
        /// <summary>
        /// 核定日期
        /// </summary>
        public string? DECIDE_DATE { get; set; }
        /// <summary>
        /// 申請者(填表人)
        /// </summary>
        public string? USER_ID { get; set; }
        /// <summary>
        /// 確認單位主管
        /// </summary>
        public string? MGR_USER_ID { get; set; }
        /// <summary>
        /// 用途說明
        /// </summary>
        public string? MST_DESC { get; set; }

        // ===== ROLE =====
        /// <summary>
        /// 權限類型
        /// </summary>
        public string? RIGHT_TYPE { get; set; }
        /// <summary>
        /// 權屬組織單位代號
        /// </summary>
        public string? MGR_OU_ID { get; set; }
        /// <summary>
        /// 角色或功能權利代號
        /// </summary>
        public string? RIGHT_ID { get; set; }
        /// <summary>
        /// 角色或功能權利名稱
        /// </summary>
        public string? RIGHT_NAME { get; set; }
        /// <summary>
        /// 角色種類
        /// </summary>
        public string? RIGHT_KIND { get; set; }
        /// <summary>
        /// 權限說明
        /// </summary>
        public string? RIGHT_DESC { get; set; }
    }

}