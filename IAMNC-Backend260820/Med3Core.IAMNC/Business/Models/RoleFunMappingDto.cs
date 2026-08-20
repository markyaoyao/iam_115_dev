namespace Med3Core.IAMNC.Business.Models
{
    public class RoleFunMappingDto
    {
        public string RoleId { get; set; }
        public List<FunctionPermission>? Functions { get; set; }
    }

    public class FunctionPermission
    {
        public string? FunctionName { get; set; }
        public bool? IsSensitive { get; set; }
    }
}