namespace Med3Core.IAMNC.Business.Queries.IAMNC2050
{
    public class CopyPermissionsEntity
    {
        public string ApplyNo { get; set; }
        public string FormType { get; set; }
        public string ApplyType { get; set; }
        public string ApplyUserId { get; set; }
        public string ApplyUserName { get; set; }
        public string ApplyBranchCode { get; set; }
        public string ApplyOuId { get; set; }
        public string ApplyDesc { get; set; }
        public string SubmitUserId { get; set; }
        public string SubmitUserName { get; set; }
        public string SubmitBranchCode { get; set; }
        public string SubmitOuId { get; set; }
        public string SubmitOrgLevelId { get; set; }
        public string ReviewStatus { get; set; }
        public string ReviewStatusName { get; set; }
        public string? ApplyDate { get; set; }
        public string? DecideDate { get; set; }
        public string DecideMark { get; set; }
        public string DecideMarkName { get; set; }
        public string CopyOuId { get; set; }
        public string CopyUserId { get; set; }

        /// <summary>
        /// 權限複製方式:0-完全取代,1-額外附加
        /// </summary>
        public string CopyType { get; set; }
    }
}
