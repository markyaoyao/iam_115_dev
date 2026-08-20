namespace Med3Core.IAMNC.Business.Queries.IAMNC3001
{
    public class SubmitDecideEntity
    {
        public string ApplyNo { get; set; }
        public string ThisReviewOrder { get; set; }
        public List<ApplyRoleDetailList>? RoleDetailLists { get; set; }
        public List<ApplyRoleDetailList>? ApplyDetailLists { get; set; }

    }

    public class ApplyRoleDetailList
    {
        public bool CheckApplyRemove { get; set; }
        public bool CheckDecideRemove { get; set; }
        public string SystemCode { get; set; }
        public string Code { get; set; }
        //public string ApId { get; set; }
        public string? DataType { get; set; }
    }
}
