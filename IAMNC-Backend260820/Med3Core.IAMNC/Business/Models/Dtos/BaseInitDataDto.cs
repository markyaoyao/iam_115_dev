namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class BaseInitDataDto
    {
        public List<OptionDto> SystemList { get; set; } = [];
        public List<OptionDto> BranchCodeList { get; set; } = [];
    }

    public class UserPermissionApply : BaseInitDataDto
    {
        public UserWithOrgIdDto? UserInfo { get; set; }
        public List<OptionDto> OrganizationList { get; set; } = new();  //2026-5-11 先remove //2026.5.8 新增科別
    }

    public class ReviewApplicationQueryDto
    {
        public List<OptionDto> BranchCodeList { get; set; } = [];
        public List<OptionDto> FormTypeList { get; set; } = [];
        public List<OptionDto> ExmLevelList { get; set; } = [];
    }

    /// <summary>
    /// 可設定權限的角色（IAMCO_ROLE）。
    /// 角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID 四欄，
    /// 前端選角色後必須把四欄一併帶回，權限表才對得上。
    /// </summary>
    public class RolePermissionOptionDto
    {
        public string ApId { get; set; } = string.Empty;
        public string RoleType { get; set; } = string.Empty;
        public string OuId { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDesc { get; set; }
        public string? BranchCode { get; set; }
    }
}
