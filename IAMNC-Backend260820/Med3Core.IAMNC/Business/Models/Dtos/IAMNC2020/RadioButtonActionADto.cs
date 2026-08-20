using Med3Core.IAMNC.Business.Models.Dtos.IAMI1030;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC2020
{
    public class RadioButtonActionDto
    {
        public OptionDto Phase { get; set; }
    }

    public class RadioBtnApplyTypeA : RadioButtonActionDto
    {
        public List<string> RoleKindList { get; set; }
        public List<UserRoleMappingDto> UserRoleMappingList { get; set; }
    }

    public class RadioBtnApplyTypeD : RadioButtonActionDto
    {
        public List<AuthorizedRolesDto>? AuthorizedRoles { get; set; }
    }

    public class RadioBtnApplyTypeU : RadioButtonActionDto
    {
        public List<RoleOptionDto> AuthorityRoleList { get; set; }
        public List<OptionDto> RoleKindList { get; set; }
    }
}