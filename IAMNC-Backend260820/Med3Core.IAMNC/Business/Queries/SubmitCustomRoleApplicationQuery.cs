using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Queries
{
    public class SubmitCustomRoleApplicationQuery 
    {
        /// <summary>
        /// 申請類型,A-新增、D-移除
        /// </summary>
        public string ApplyType { get; set; }
        /// <summary>
        /// 申請原因
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 申請系統代碼
        /// </summary>
        public string SystemId { get; set; }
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
        public string  AuthOuId { get; set; }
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

        public List<FunctionDto> Functions { get; set; } = new();
        public List<string>? JointReviewList { get; set; } = []; 
    }

    public class FunctionDto
    {
        /// <summary>
        /// 功能權利代號 Right_Id
        /// </summary>
        public string FunctionId { get; set; }
        /// <summary>
        /// 功能權利代號 Right_Name
        /// </summary>
        public string FunctionName { get; set; }
        /// <summary>
        /// 權屬單位 RIGHT_DESC
        /// </summary>
        public string? FunctionDesc { get; set; }
        /// <summary>
        /// 權屬單位 mgr_ou_id
        /// </summary>
        public string? MgrOuId { get; set; }
        /// <summary>
        /// 異動別
        /// </summary>
        public string DataTxtMark { get; set; }
        /// <summary>
        /// 是否為機敏資料
        /// </summary>
        public string? IsSensitiveMark { get; set; }
        /// <summary>
        /// 各組別清單
        /// </summary>
        public List<OptionDto>? MgrOuList { get; set; } = [];

        /// <summary>
        /// 申請功能按鈕權限清單
        /// 2026-5-15 新增功能按鈕欄位，存放按鈕代號
        /// </summary>
        public List<string>? ButtonId { get; set; } = []; 
        /// <summary>
        /// 功能按鈕權限清單
        /// </summary>
        public List<ButtonPermissionsDto>? PermissionsList { get; set; }

    }
}