namespace Med3Core.IAMNC.Business.Queries
{
    public class RoleFunMappingQuery
    {
        public required string SystemId { get; set; }
        public required List<string> RoleIds { get; set; }
    }
}