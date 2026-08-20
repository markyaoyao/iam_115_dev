namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class QueryPeriodicPermissionReviewBaseDataDto
    {

        /// <summary>流程編號</summary>
        public string FlowProcNo { get; set; }

        /// <summary>表單類型</summary>
        public string FormType { get; set; }

        /// <summary>申請類型</summary>
        public string ApplyType { get; set; }

        /// <summary>申請日期</summary>
        public string ApplyDate { get; set; }

        /// <summary>會辦註記</summary>
        public string JointReviewMark { get; set; }

        /// <summary>案件業務代碼</summary>
        public string BusCode { get; set; }

        /// <summary>下一關審核分區</summary>
        public string NextReviewBranchCode { get; set; }

        /// <summary>審核日期</summary>
        public string ReviewDate { get; set; }

        /// <summary>下一關步驟號</summary>
        public string NextStepNo { get; set; }

        /// <summary>下一關審核順序</summary>
        public string NextReviewOrder { get; set; }
        public string NextReviewOrderName { get; set; }

        /// <summary>審核狀態</summary>
        public string ReviewStatus { get; set; }

        /// <summary>備註</summary>
        public string Memo { get; set; }

        /// <summary>申請人分區</summary>
        public string ApplyBranchCode { get; set; }

        /// <summary>申請人帳號</summary>
        public string ApplyUserId { get; set; }
        /// <summary>申請人帳</summary>
        public string ApplyUserName { get; set; }

        /// <summary>申請人組織單位</summary>
        public string ApplyOuId { get; set; }

        /// <summary>申請人組織單位名稱</summary>
        public string ApplyOuName { get; set; }

        /// <summary>送件分區</summary>
        public string SubmitBranchCode { get; set; }

        /// <summary>送件人帳號</summary>
        public string SubmitUserId { get; set; }

        /// <summary>送件人組織</summary>
        public string SubmitOuId { get; set; }

        /// <summary>多筆使用者註記</summary>
        public string MultiUserMark { get; set; }

        /// <summary>申請人單位名稱 </summary>
        public string OuName { get; set; }

        /// <summary>案件處理狀態</summary>
        public string CaseProcStatus { get; set; }

        /// <summary>白名單註記</summary>
        public string WlistMark { get; set; }

        /// <summary>白名單起日</summary>
        public string WlistStartDate { get; set; }

        /// <summary>白名單迄日</summary>
        public string WlistEndDate { get; set; }

        /// <summary>刪除註記</summary>
        public string RemoveMark { get; set; }

        /// <summary>審核人帳號</summary>
        public string ReviewUserId { get; set; }

        /// <summary>審核日期</summary>
        public string ReviewUserDate { get; set; }

        /// <summary>決行人帳號</summary>
        public string DecideUserId { get; set; }

        /// <summary>決行日期</summary>
        public string DecideDate { get; set; }

        /// <summary>主管帳號</summary>
        public string MgrUserId { get; set; }

        /// <summary>主管姓名</summary>
        public string MgrUserName { get; set; }

        /// <summary>主管審核日期</summary>
        public string MgrReviewDate { get; set; }

        /// <summary>專案經理帳號</summary>
        public string PmUserId { get; set; }

        /// <summary>專案經理審核日期</summary>
        public string PmReviewDate { get; set; }

        /// <summary>角色筆數</summary>
        public string RoleCnt { get; set; }

        /// <summary>功能筆數</summary>
        public string FunCnt { get; set; }

        /// <summary>送件單位名稱</summary>
        public string MgrOuName { get; set; }

        /// <summary>申請移除註記</summary>
        public string ApplyRemoveMark { get; set; }

        /// <summary>審核移除注意</summary>
        public string ReviewRemoveMark { get; set; }
    }
}
