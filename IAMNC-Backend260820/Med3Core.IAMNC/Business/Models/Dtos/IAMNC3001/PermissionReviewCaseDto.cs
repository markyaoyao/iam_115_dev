namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class PermissionReviewCaseDto
    {
        /// <summary>流水號</summary>
        public string Seq { get; set; }

        /// <summary>移除權限註記</summary>
        public string RemoveMark { get; set; }

        /// <summary>審查階層</summary>
        public string ReviewOrder { get; set; }

        /// <summary>審查階層名稱</summary>
        public string ReviewOrderName { get; set; }

        /// <summary>申請分區</summary>
        public string ApplyBranchCode { get; set; }

        /// <summary>申請分區名稱</summary>
        public string ApplyBranchName { get; set; }

        /// <summary>流程批號</summary>
        public string FlowProcNo { get; set; }

        /// <summary>使用者帳號</summary>
        public string ApplyUserId { get; set; }

        /// <summary>使用者名稱</summary>
        public string ApplyUserName { get; set; }

        /// <summary>組織單位</summary>
        public string ApplyOuId { get; set; }

        /// <summary>組織單位名稱</summary>
        public string ApplyOuName { get; set; }

        /// <summary>使用者確認日期</summary>
        public string? MstReviewDate { get; set; }

        /// <summary>核定主管帳號</summary>
        public string MgrUserId { get; set; }

        /// <summary>核定主管名稱</summary>
        public string MgrUserName { get; set; }

        /// <summary>主管核定日期</summary>
        public string? MgrReviewDate { get; set; }

        /// <summary>作管單位確認日期</summary>
        public string? PmReviewDate { get; set; }

        /// <summary>角色數</summary>
        public string? RoleCnt { get; set; }

        /// <summary>功能數</summary>
        public string? FunCnt { get; set; }

        /// <summary>白名單起日</summary>
        public string? WlistSDate { get; set; }

        /// <summary>白名單迄日</summary>
        public string? WlistEDate { get; set; }



        ///// <summary>表單類型 FORM_TYPE</summary>
        //public string FormType { get; set; }

        ///// <summary>申請類型 APPLY_TYPE</summary>
        //public string ApplyType { get; set; }

        ///// <summary>申請日期 APPLY_DATE</summary>
        //public string? ApplyDate { get; set; }

        ///// <summary>會辦註記 JOINT_REVIEW_MARK</summary>
        //public string JointReviewMark { get; set; }

        ///// <summary>業務代碼 BUS_CODE</summary>
        //public string BusCode { get; set; }

        ///// <summary>審查分區 REVIEW_BRANCH_CODE</summary>
        //public string ReviewBranchCode { get; set; }

        ///// <summary>審查日期 REVIEW_DATE</summary>
        //public string? CtrReviewDate { get; set; }


        ///// <summary>審查狀態 REVIEW_STATUS</summary>
        //public string ReviewStatus { get; set; }

        ///// <summary>流程步驟 STEP_NO</summary>
        //public int? StepNo { get; set; }

        ///// <summary>備註 MEMO</summary>
        //public string Memo { get; set; }







        ///// <summary>送件人帳號 SUBMIT_USER_ID</summary>
        //public string SubmitUserId { get; set; }

        ///// <summary>送件分區 SUBMIT_BRANCH_CODE</summary>
        //public string SubmitBranchCode { get; set; }

        ///// <summary>送件人單位 SUBMIT_OU_ID</summary>
        //public string SubmitOuId { get; set; }

        ///// <summary>多筆使用者註記 MULTI_USER_MARK</summary>
        //public string MultiUserMark { get; set; }

        ///// <summary>
        ///// 案件處理狀態 CASE_PROC_STATUS  
        ///// 'Z','R','0','W' 等
        ///// </summary>
        //public string CaseProcStatus { get; set; }

        //// ===== IAMNO_REVIEW_RGT_MST (MST) =====

       

        ///// <summary>審查人帳號 REVIEW_USER_ID</summary>
        //public string ReviewUserId { get; set; }

        ///// <summary>審查人處理日期 REVIEW_DATE</summary>
        //public string? MstReviewDate { get; set; }

        ///// <summary>決行人帳號 DECIDE_USER_ID</summary>
        //public string DecideUserId { get; set; }









        ///// <summary>PM 帳號 PM_USER_ID</summary>
        //public string PmUserId { get; set; }



        //// ===== IAMNO_UNIT (OU / OU1) =====

        ///// <summary>主管單位名稱 MGR_OU_NAME</summary>
        //public string MgrOuName { get; set; }

        //// ===== White List =====

        ///// <summary>白名單註記 WLIST_MARK</summary>
        //public string WlistMark { get; set; }



        //// ===== 外層計算欄位 =====

        ///// <summary>
        ///// 是否為本次登入者可處理案件 Y / N  
        ///// 來源：外層 CASE ... END sel_mark
        ///// </summary>
        //public string SelMark { get; set; }

        ///// <summary>
        ///// 審查階層(別名) EXM_PRSN_ORDER  
        ///// 來源：REVIEW_ORDER AS exm_prsn_order
        ///// </summary>
        //public string ExmPrsnOrder { get; set; }
    }
}
