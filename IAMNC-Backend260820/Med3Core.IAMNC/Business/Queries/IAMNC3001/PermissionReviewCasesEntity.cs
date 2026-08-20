namespace Med3Core.IAMNC.Business.Queries.IAMNC3001
{
    public class PermissionReviewCasesEntity
    {
        public string exmLevel { get; set; }
        public string branchCode { get; set; }
        public string loginBranchCode { get; set; }
        public string loginUserId { get; set; }
        public string loginOuId { get; set; }
        public string? mgrOuId { get; set; }
        public string applyNo { get; set; }
        public string? caseProcStatus { get; set; }
        public string? OwnExmA1 { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public string? ApplySDate { get; set; }  //新增
        public string? ApplyEDate { get; set; }  //新增





    }
}