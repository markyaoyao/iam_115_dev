using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.IAMNC3010;

namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class UserAccountReviewDetailDto
    {
        /// <summary>
        /// 目前審查流程階段代號
        /// </summary>
        public string ThisReviewOrder { get; set; }
        /// <summary>
        /// 目前審查流程階段名稱
        /// </summary>
        public string ThisReviewOrderName { get; set; }
        /// <summary>
        /// 申請日期
        /// </summary>
        public string ApplyDate { get; set; }
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// <summary>
        /// 登入者分區別
        /// </summary>
        public string LoginBranchCode { get; set; }
        /// <summary>
        /// 填表人分區別
        /// </summary>
        public string SubmitBranchCode { get; set; }
        /// <summary>
        /// 填表人分代碼
        /// </summary>
        public string SubmitterId { get; set; }
        /// <summary>
        /// 填表人名稱
        /// </summary>
        public string SubmitterName { get; set; }
        /// <summary>
        /// 填表人隸屬單位代碼
        /// </summary>
        public string SubmitOuId { get; set; }
        /// <summary>
        /// 填表人隸屬單位名稱
        /// </summary>
        public string SubmitOuName { get; set; }

        /// <summary>
        /// 審查流程步驟記錄
        /// </summary>
        public List<ReviewStepDto> ReviewRecords { get; set; }

        /// <summary>
        /// 登入者是否有權限決行
        /// </summary>
        public bool IsDecisionAuthorized { get; set; }

        ///-----------------------

        /// <summary>
        /// 申請類別
        /// </summary>
        public string ApplyType { get; set; }
        /// <summary>
        /// 申請原因說明
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 使用者代號
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 使用者類別
        /// </summary>
        public string UserKind { get; set; }
        /// <summary>
        /// 使用者隸屬單位代碼
        /// </summary>
        public string UserOuId { get; set; }
        /// <summary>
        /// 使用者隸屬單位名稱
        /// </summary>
        public string UserOuName { get; set; }
        /// <summary>
        /// 使用者主管代號
        /// </summary>
        public string UserMgrId { get; set; }
        /// <summary>
        /// 使用者主管名稱
        /// </summary>
        public string UserMgrName { get; set; }
        /// <summary>
        /// 帳號有效期限起日
        /// </summary>
        public string AccountStartDate{ get; set; }
        /// <summary>
        /// 帳號有效期限迄日
        /// </summary>
        public string AccountEndDate { get; set; }
        /// <summary>
        /// 說明
        /// </summary>
        public string UserDesc { get; set; }

        /// <summary>
        /// 隸屬組織單位
        /// </summary>
        public List<OptionDto> OuIdList { get; set; }

        /// <summary>
        /// 使用者身分別
        /// </summary>
        public List<OptionDto> UserKindList { get; set; }
        public List<OptionDto> BranchCodeList { get; set; }
        public List<OptionDto> SystemCodeList { get; set; }
        public List<OptionDto> printerGroupList { get; set; }

        ///-----------------------

        /// <summary>
        /// 密碼是否重重設
        /// </summary>
        public bool IsPassWordChanged { get; set; } = false;
        /// <summary>
        /// 是否註記白名單
        /// </summary>
        public bool IsWhiteListMark { get; set; } = false;
        /// <summary>
        /// 白名單有效期限起日
        /// </summary>
        public string? WhiteListStartDate { get; set; } = null;
        /// <summary>
        /// 白名單有效期限迄日
        /// </summary>
        public string? WhiteListEndDate { get; set; } = null;

        //For 2030 使用者代號
        public string? ApplicantUserId { get; set; } = null;
        //For 2030 使用者名稱
        public string? ApplicantUserName { get; set; } = null;
        //印表機群組
        public string? PrinterGroup { get; set; } = null;
    }

    public class UserAccountReviewDetailByJointDto
    {
        /// <summary>
        /// 目前審查流程階段代號
        /// </summary>
        public string ThisReviewOrder { get; set; }
        /// <summary>
        /// 目前審查流程階段名稱
        /// </summary>
        public string ThisReviewOrderName { get; set; }
        /// <summary>
        /// 申請日期
        /// </summary>
        public string ApplyDate { get; set; }
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// <summary>
        /// 登入者分區別
        /// </summary>
        public string LoginBranchCode { get; set; }
        /// <summary>
        /// 填表人分區別
        /// </summary>
        public string SubmitBranchCode { get; set; }
        /// <summary>
        /// 填表人分代碼
        /// </summary>
        public string SubmitterId { get; set; }
        /// <summary>
        /// 填表人名稱
        /// </summary>
        public string SubmitterName { get; set; }
        /// <summary>
        /// 填表人隸屬單位代碼
        /// </summary>
        public string SubmitOuId { get; set; }
        /// <summary>
        /// 填表人隸屬單位名稱
        /// </summary>
        public string SubmitOuName { get; set; }

        /// <summary>
        /// 審查流程步驟記錄
        /// </summary>
        public List<ReviewStepDto> ReviewRecords { get; set; }

        /// <summary>
        /// 會審主管
        /// </summary>
        public List<JonintReviewListDto> JonintReviewList { get; set; }

        /// <summary>
        /// 登入者是否有權限決行
        /// </summary>
        public bool IsDecisionAuthorized { get; set; }

        ///-----------------------

        /// <summary>
        /// 申請類別
        /// </summary>
        public string ApplyType { get; set; }
        /// <summary>
        /// 申請原因說明
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 使用者代號
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 使用者隸屬單位代碼
        /// </summary>
        public string UserOuId { get; set; }
        /// <summary>
        /// 使用者隸屬單位名稱
        /// </summary>
        public string UserOuName { get; set; }
        /// <summary>
        /// 使用者主管代號
        /// </summary>
        public string UserMgrId { get; set; }
        /// <summary>
        /// 使用者主管名稱
        /// </summary>
        public string UserMgrName { get; set; }

        /// <summary>
        /// 多人申請註記
        /// </summary>
        public string? MultiUserMark { get; set; }
        /// <summary>
        /// 核定註記
        /// </summary>
        public string? DecideMark { get; set; }
        /// <summary>
        /// 核定日期
        /// </summary>
        public string? DecideDate { get; set; }
        /// <summary>
        /// 用途說明
        /// </summary>
        public string? MstDesc { get; set; }
        /// <summary>
        /// 權限類型
        /// </summary>
        public string? RoleType { get; set; }
        /// <summary>
        /// 權屬組織單位代號
        /// </summary>
        public string? MgrOuId { get; set; }
        /// <summary>
        /// 權屬組織單位名稱
        /// </summary>
        public string? MgrOuName { get; set; }
        /// <summary>
        /// 角色或功能權利代號
        /// </summary>
        public string? RoleId { get; set; }
        /// <summary>
        /// 角色或功能權利名稱
        /// </summary>
        public string? RoleName { get; set; }
        /// <summary>
        /// 角色種類
        /// </summary>
        public string? RoleKind { get; set; }
        /// <summary>
        /// 權限說明
        /// </summary>
        public string? RoleDesc { get; set; }

        /// <summary>
        /// 隸屬組織單位清單
        /// </summary>
        public List<OptionDto> OuIdList { get; set; }

        /// <summary>
        /// 使用者身分別清單
        /// </summary>
        public List<OptionDto> UserKindList { get; set; }
        /// <summary>
        /// 分區別清單
        /// </summary>
        public List<OptionDto> BranchCodeList { get; set; }
        public List<OptionDto> SystemCodeList { get; set; }
        public List<OptionDto> SystemList { get; set; }
        public List<OptionDto> RoleKindList { get; set; }
        //public CustomRoleApplicationDetailDto CustomRoleApplicationDetail { get; set; }
        ///// <summary>
        ///// 功能權利清單
        ///// </summary>
        public List<CustomFunctionDto> FunctionList { get; set; } = new();
        ///// <summary>
        ///// 會審單位清單
        ///// </summary>
        //public List<ReviewOrgDto> ReviewOrgList { get; set; } = new();
        ///-----------------------
        /// <summary>
        /// 是否註記白名單
        /// </summary>
        public bool IsWhiteListMark { get; set; } = false;
        /// <summary>
        /// 白名單有效期限起日
        /// </summary>
        public string? WhiteListStartDate { get; set; } = null;
        /// <summary>
        /// 白名單有效期限迄日
        /// </summary>
        public string? WhiteListEndDate { get; set; } = null;

        //For 2030 使用者代號
        public string? ApplicantUserId { get; set; } = null;
        //For 2030 使用者名稱
        public string? ApplicantUserName { get; set; } = null;
    }
}
