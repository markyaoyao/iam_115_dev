namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class OptionDto
    {
        public string Value { get; set; }
        public string Label { get; set; }
    }

    public class RoleOptionDto : OptionDto
    {
        public string? RoleKind { get; set; }
    }

    public class RoleDetailOptionDto : OptionDto
    {
        public string? RoleKind { get; set; }
        public string? RoleDesc { get; set; }
        public string? MgrOuId { get; set; }
        public string? MgrOuName { get; set; }
        public string? CreateOuId { get; set; }
        public string? CreateOuName { get; set; }
        public List<FunctionPermissionDetail>? Functions { get; set; }
    }
}