namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class IAMNC3001InitDataDto
    {
        public string OwnExmA1 { get; set; }
        public string LoginOuId { get; set; }
        public List<OptionDto> BranchCodeList { get; set; }
        public List<OptionDto> OrganizationList { get; set; }
        public List<OptionDto> SelApplyNoList { get; set; }
        public List<OptionDto> SelReviewLevelList { get; set; }
    }
}
