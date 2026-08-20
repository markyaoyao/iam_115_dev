using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Business.Queries.IAMNC3001
{
    public class SubmitOKEntity
    {
        public string ApplyNo { get; set; }
        public string ThisReviewOrder { get; set; }
    }

    public class Submit30001FlowEntity
    {
        public SubmitOKEntity SubmitOK { get; set; }
        public ReviewFlowCtrl Ctrl { get; set; }
    }
}
