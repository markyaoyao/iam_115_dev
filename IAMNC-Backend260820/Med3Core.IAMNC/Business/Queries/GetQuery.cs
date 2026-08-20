namespace Med3Core.IAMNC.Business.Queries
{
    public class GetQuery
    {
        public string BranchCode { get; set; }
        public string ApplyType { get; set; }
        public string SystemId { get; set; }
        public string ApplySDate { get; set; }
        public string ApplyEDate { get; set; }
        public string ApplyNo { get; set; }
        public string LoginUserId { get; set; }
        public bool ChkIncludeDecided { get; set; }
    }
}