namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class GetPermissionReviewCasesForOneDto
    {
        public List<OptionDto> BranchCodeList { get; set; }
        public QueryPeriodicPermissionReviewBaseDataDto Items { get; set; }
        public List<ApplyRoleDetailDto> RoleDetailList { get; set; }
        public List<ApplyRoleDetailDto> ApplyDetailList { get; set; }
    }
}
