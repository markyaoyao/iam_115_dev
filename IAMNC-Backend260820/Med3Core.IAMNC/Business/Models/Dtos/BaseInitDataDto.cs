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
}
