namespace Med3Core.IAMNC.Business.EF.Domain
{
    /// <summary>
    /// 申請流程審查紀錄實體
    /// 對應資料表: IAMCO_APPLY_FLOW_LOG
    /// 說明：此 Entity 包含兼容性字段（EXEC_*）和直接映射字段（REVIEW_*），
    ///       兼容性字段通过 SQL CASE WHEN 逻辑生成，用于业务层判断
    /// </summary>
    public class ApplyExmProLogEntity
    {
        // ===== 原有欄位 (保持向後相容) =====
        
        /// <summary>會審註記 (兼容字段，映射自 JOINT_TRAIL_MARK)</summary>
        public string JOINT_REVIEW_MARK { get; set; }

        public int APPLY_NO { get; set; }
        /// <summary>步驟序號 (兼容字段，映射自 SEQ_NO)</summary>
        public int STEP_NO { get; set; }
        
         
        /// <summary>執行使用者代碼 (兼容字段，通过 CASE WHEN 从 REVIEW_USER_ID 生成)</summary>
        public string EXEC_USER_ID { get; set; }
        
        /// <summary>執行使用者姓名 (通过 JOIN IAMCO_USER 获取)</summary>
        public string EXEC_USER_NAME { get; set; }
        
        /// <summary>執行組織代碼 (兼容字段，通过 CASE WHEN 从 REVIEW_OU_ID 生成)</summary>
        public string EXEC_OU_ID { get; set; }
        
        /// <summary>執行組織名稱 (通过 JOIN IAMCO_UNIT 获取)</summary>
        public string EXEC_OU_NAME { get; set; }
        
        /// <summary>審查階層 (兼容字段，映射自 APPRO_LEVEL)</summary>
        public string REVIEW_ORDER { get; set; }
        
        /// <summary>審查分區代碼 (重复字段，见下方 REVIEW_BRANCH_CODE)</summary>
        public string REVIEW_BRANCH_CODE { get; set; }
        
        /// <summary>審查主管代碼 (兼容字段，通过 CASE WHEN 从 REVIEW_USER_ID 生成)</summary>
        public string REVIEW_MGR_ID { get; set; }
        
        /// <summary>審查主管姓名 (通过 JOIN IAMCO_USER 获取)</summary>
        //public string REVIEW_MGR_NAME { get; set; }
        
        /// <summary>審查組織代碼 (重复字段，见下方 REVIEW_OU_ID)</summary>
        public string REVIEW_OU_ID { get; set; }
        
        /// <summary>審查組織名稱 (注意：拼写错误保持与原始代码一致)</summary>
        //public string REVIRW_OU_NAME { get; set; }
        
        /// <summary>決定註記 (兼容字段，映射自 REVIEW_MARK)</summary>
        public string DECIDE_MARK { get; set; }
        
        /// <summary>新增時間 (格式化字段，从 REVIEW_DATE 通过 GIAM_TO_CDATE 生成)</summary>
        public string ADD_TIME { get; set; }
        
        /// <summary>審查意見 (兼容字段，映射自 REVIEW_DESC)</summary>
        public string? REVIEW_COMMENT { get; set; }

        // ===== 新增欄位 (直接對應資料表 IAMCO_APPLY_FLOW_LOG) =====
        
         
 
        /// <summary>序號 (对应表字段 SEQ_NO)</summary>
        public int SEQ_NO { get; set; }
        
        /// <summary>表單類型</summary>
        public string? FORM_TYPE { get; set; }
        
        /// <summary>申請類型</summary>
        public string? APPLY_TYPE { get; set; }
        
        /// <summary>申請日期 (建议改为 DateTime? 类型)</summary>
        public string? APPLY_DATE { get; set; }
        
        /// <summary>代理分區代碼</summary>
        public string? AGENT_BRANCH_CODE { get; set; }
        
        /// <summary>代理使用者代碼</summary>
        public string? AGENT_USER_ID { get; set; }
        
        /// <summary>代理組織代碼</summary>
        public string? AGENT_OU_ID { get; set; }
        
        /// <summary>申請說明</summary>
       public string? APPLY_DESC { get; set; }
        
        /// <summary>多使用者註記</summary>
        public string? MULTI_USER_MARK { get; set; }
        
        /// <summary>會審軌跡註記 (对应表字段 JOINT_TRAIL_MARK)</summary>
        public string? JOINT_TRAIL_MARK { get; set; }
        
        /// <summary>流程狀態</summary>
        public string? FLOW_STATUS { get; set; }
        
        /// <summary>審查使用者代碼 (对应表字段 REVIEW_USER_ID)</summary>
        public string? REVIEW_USER_ID { get; set; }
        
        /// <summary>核准層級 (对应表字段 APPRO_LEVEL)</summary>
        public string? APPRO_LEVEL { get; set; }
        
        /// <summary>審查日期 (对应表字段 REVIEW_DATE，建议改为 DateTime? 类型)</summary>
        public string? REVIEW_DATE { get; set; }
        
        /// <summary>審查註記 (对应表字段 REVIEW_MARK)</summary>
        public string? REVIEW_MARK { get; set; }
        
        /// <summary>審查說明 (对应表字段 REVIEW_DESC)</summary>
        public string? REVIEW_DESC { get; set; }
        
        /// <summary>執行註記</summary>
        public string? EXECURE_MARK { get; set; }
        
        /// <summary>下一審查者代碼</summary>
        public string? NEXT_REVIEW_ID { get; set; }
        
        /// <summary>下一核准層級</summary>
        public string? NEXT_APPRO_LEVEL { get; set; }
        
        /// <summary>下一組織代碼</summary>
        public string? NEXT_OU_ID { get; set; }
        
        /// <summary>下一分區代碼</summary>
        public string? NEXT_BRANCH_CODE { get; set; }
        
        /// <summary>代理人代碼</summary>
        public string? PROXY_ID { get; set; }

        public string? CREATE_USER { get; set; }
        
        public string? CREATE_DATE { get; set; }

    }
}

