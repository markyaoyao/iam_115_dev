namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class IAMNC2010InitDataDto
    {
        public List<OptionDto> SystemList { get; set; } = [];
        public List<OptionDto> BranchCodeList { get; set; } = [];
        public UserWithOrgIdDto? UserInfo { get; set; } = null;
        public List<OptionDto> RoleKindList { get; set; } = [];
    }
}