using Med3Core.IAMNC.Business.Interfaces;

namespace Med3Core.IAMNC.Business.Queries.IAMNC2050
{
    public class InsertUserAccountRecoveryApplicationDto: IFlowSource
    {
        public bool IsNewFlowCase { get; set; } = true;
        /// <summary>
        /// 申請表單類別: R
        /// </summary>
        public string FormType { get; set; } = "R";
        /// <summary>
        /// 申請類型,A-新增
        /// </summary>
        public string ApplyType { get; set; } = "A";
        /// <summary>
        /// 登入分區別
        /// </summary>
        public string BranchCode { get; set; }
        /// <summary>
        /// 申請原因
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 申請系統代碼
        /// </summary>
        public string SystemId { get; set; } = "IAM";
        /// <summary>
        /// 多人申請註記
        /// </summary>
        public bool MultiUserMark { get; set; }
        /// <summary>
        /// 會審註記
        /// </summary>
        public bool JointReviewMark { get; set; }
        /// <summary>
        /// 使用者組織單位代碼
        /// </summary>
        public string ApplyerOuId { get; set; }
        /// <summary>
        /// 申請者代碼
        /// </summary>
        public string ApplyerId { get; set; }
        /// <summary>
        /// 申請者(們)
        /// </summary>
        public List<string> SelectedUsersId { get; set; } = [];
        /// <summary>
        /// 申請角色代碼
        /// </summary>
        public List<string> SelectedRolesId { get; set; } = [];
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
        public string SubmitOuId { get; set; }
        /// <summary>
        /// 申請人職等
        /// </summary>
        public string SubmitOrgLevelId { get; set; }

        public bool IdEnable { get; set; }

        public List<FunctionDto>? SelectedFunsId { get; set; } = null;

    }
}
