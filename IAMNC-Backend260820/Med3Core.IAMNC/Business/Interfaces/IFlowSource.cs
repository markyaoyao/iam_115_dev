using Med3Core.IAMNC.Business.Queries;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IFlowSource
    {
        bool IsNewFlowCase { get; }
        string FormType { get; }
        string ApplyType { get; }
        string ApplyDesc { get; }
        string BranchCode { get; }
        string SystemId { get; }
        bool MultiUserMark { get; }
        bool JointReviewMark { get; }

        // 送件者
        string SubmitterId { get; }
        string SubmitBranchCode { get; }
        string SubmitOuId { get; }
        string SubmitOrgLevelId { get; }

        List<string>? SelectedUsersId { get; }      // 可為 null
        List<string>? SelectedRolesId { get; }    // 可為 null
        List<FunctionDto>? SelectedFunsId { get; }    // 可為 null
        string? ApplyerOuId { get; }                // 可為 null
        string? ApplyerId { get; }                // 可為 null


        string? SDate => null;               // 可為 null
        string? EDate => null;               // 可為 null
        string? WListMark => null;               // 可為 null
        string? WListSDate => null;               // 可為 null
        string? WListEDate => null;               // 可為 null
    }
}
