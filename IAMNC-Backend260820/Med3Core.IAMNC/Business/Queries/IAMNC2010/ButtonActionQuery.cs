namespace Med3Core.IAMNC.Business.Queries.IAMNC2010
{
    public class ButtonActionQuery
    {
        public string SystemId { get; set; }
        public string ApplyType { get; set; }

    }

    public class ButtonReviewQuery
    {
        public string SystemId { get; set; }
        public string ApplyNo { get; set; }
        public string FunctionId { get; set; }

        public string RoleId { get; set; }

        public string ButtonId { get; set; }

    }
}
