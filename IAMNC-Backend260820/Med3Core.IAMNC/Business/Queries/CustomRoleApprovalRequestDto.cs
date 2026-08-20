using Med3Core.IAMNC.Business.Interfaces;

namespace Med3Core.IAMNC.Business.Queries
{
    public class CustomRoleApprovalRequestDto : IFlowSource
    {
        public bool IsNewFlowCase { get; set; } = true;
        /// <summary>
        /// 申請表單類別: U-權限申請表單
        /// </summary>
        public string FormType { get; set; } = "U";
        /// <summary>
        /// 申請類型,A-新增、D-移除
        /// </summary>
        public string ApplyType { get; set; }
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
        public string SystemId { get; set; }
        /// <summary>
        /// 多人申請註記
        /// </summary>
        public bool MultiUserMark { get; set; }
        /// <summary>
        /// 會審註記
        /// </summary>
        public bool JointReviewMark { get; set; }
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
        /// <summary>
        ///  (自訂)角色代號
        /// </summary>
        public string RoleId { get; set; }
        /// <summary>
        ///  (自訂)角色名稱
        /// </summary>
        public string RoleName { get; set; }
        /// <summary>
        ///  角色建立單位 AUTH_OU_ID
        /// </summary>
        public string AuthOuId { get; set; }
        /// <summary>
        ///  角色類型 (1:預設,2:自訂)
        /// </summary>
        public string RoleType { get; set; }
        /// <summary>
        ///  角色類別
        /// </summary>
        public string RoleKind { get; set; }
        /// <summary>
        ///  角色說明
        /// </summary>
        public string RoleDesc { get; set; }

        public List<string> JointReviewOuList { get; set; } = new();
        public List<FunctionDto>? SelectedFunsId { get; set; } = null;

        // 若 IFlowSource 有下列屬性，需補上
        public List<string>? SelectedUsersId { get; set; } = null;
        public List<string>? SelectedRolesId { get; set; } = null;
        
        /// <summary>
        /// 2026-5-15 新增，按鈕權限代碼列表
        /// </summary>
        public List<string>? SelectedButtonId { get; set; } = null; 

        public string? ApplyerOuId { get; set; } = null;
        public string? ApplyerId { get; set; } = null;
    }
}