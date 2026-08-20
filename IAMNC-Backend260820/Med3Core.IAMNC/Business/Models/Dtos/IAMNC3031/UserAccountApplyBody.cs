using Med3Core.IAMNC.Business.EF.Domain;


namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3031
{
    public class UserAccountApplyBody
    {
        public List<ApplyAppliedUsersEntity> ApplyUsers { get; set; } = new List<ApplyAppliedUsersEntity>();
        public List<OptionDto> BranchCodeList { get; set; } = new List<OptionDto>();
        public List<OptionDto> UserKindList { get; set; } = new List<OptionDto>();
        public List<OptionDto> OrganizationList { get; set; } = new List<OptionDto>();
        public List<OptionDto> ReviewOrderList { get; set; } = new List<OptionDto>();
        public List<OptionDto> PrinterGroupList { get; set; } = new List<OptionDto>();
 
    }
}
