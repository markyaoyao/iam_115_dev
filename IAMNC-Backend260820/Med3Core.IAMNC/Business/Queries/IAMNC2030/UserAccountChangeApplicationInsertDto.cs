using Med3Core.IAMNC.Business.Interfaces;

namespace Med3Core.IAMNC.Business.Queries.IAMNC2030
{
    public class UserAccountChangeApplicationInsertDto : IFlowSource
    {
        public bool IsNewFlowCase { get; set; } = true;
        /// <summary>
        /// 申請表單類別
        /// </summary>
        public string FormType { get; set; }                       
        /// <summary>
        /// 申請類型
        /// </summary>
        public string ApplyType { get; set; }

        /// <summary>分區別</summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// 使用者組織單位代碼
        /// </summary>
        public string ApplyerOuId { get; set; }
        /// <summary>
        /// 申請者代碼
        /// </summary>
        public string ApplyerId { get; set; }
        /// <summary>
        /// 申請者姓名
        /// </summary>
        public string ApplyerName { get; set; }
        /// <summary>
        /// 使用者隸屬組織別
        /// </summary>
        public string OuId { get; set; }
        /// <summary>
        /// 使用者身分別
        /// </summary>
        public string UserKind { get; set; }

        /// <summary>
        /// 階級
        /// </summary>
        public string ApproLevel { get; set; }

        /// <summary>
        /// 主管代號
        /// </summary>
        public string? MgrUserId { get; set; }

        /// <summary>
        /// E-Mail
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// 帳號有效起日
        /// </summary>
        public string? SDate { get; set; }
        /// <summary>
        /// 帳號有效迄日
        /// </summary>
        public string? EDate { get; set; }
        /// <summary>
        /// 使用者說明
        /// </summary>
        public string? ApplyDesc { get; set; }
        public string? UserDesc { get; set; }
        /// <summary>
        /// 申請系統代碼
        /// </summary>
        public string SystemId { get; set; }
        /// <summary>
        /// 多人申請註記
        /// </summary>
        public bool MultiUserMark { get; set; }
        /// <summary>重設密碼註記</summary>
        public bool? ResetPwdMark { get; set; }
        /// <summary>
        /// 會審註記
        /// </summary>
        public bool JointReviewMark { get; set; }
        /// <summary>白名單註記</summary>
        public string WListMark { get; set; }
        /// <summary>白名單起日 (yyyy/MM/dd)</summary>
        public string? WListSDate { get; set; }
        /// <summary>白名單迄日 (yyyy/MM/dd)</summary>
        public string? WListEDate { get; set; }

        /// <summary>
        /// 申請人代碼
        /// </summary>
        public string SubmitterId { get; set; }
        /// <summary>
        /// 申請人原屬分區別
        /// </summary>
        public string SubmitBranchCode { get; set; }
        /// <summary>
        /// 申請人隸屬組織單位代碼
        /// </summary>
        public string? SubmitOuId { get; set; }
        /// <summary>
        /// 申請人職等
        /// </summary>
        public string? SubmitOrgLevelId { get; set; }
        /// <summary>
        /// 印表機群組
        /// </summary>
        public string? PrinterGroup { get; set; }

        // 若 IFlowSource 有下列屬性，需補上
        public List<string>? SelectedUsersId { get; set; } = null;
        public List<string>? SelectedRolesId { get; set; } = null;
        public List<FunctionDto>? SelectedFunsId { get; set; } = null;
    }
}
