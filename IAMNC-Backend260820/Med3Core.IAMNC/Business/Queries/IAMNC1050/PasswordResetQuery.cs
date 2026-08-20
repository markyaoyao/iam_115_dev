namespace Med3Core.IAMNC.Business.Queries.IAMNC1050
{
    public class PasswordResetQuery
    {
        public required string BranchCode { get; set; }
        public required string UserId { get; set; }
        public required string UserKind { get; set; }
        public required bool IsIdEnabled { get; set; }
    }
}