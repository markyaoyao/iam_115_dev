namespace Med3Core.IAMNC.Business.Interfaces
{
    public class IReviewStep
    {
        string ReviewOrder { get; set; }
        string ReviewOrderName { get; set; }
        string? Reviewer { get; set; }
        string? ReviewComment { get; set; }
        bool? AgentMark { get; set; }
        string? AddTime { get; set; }
        string Status { get; set; }
    }
}
