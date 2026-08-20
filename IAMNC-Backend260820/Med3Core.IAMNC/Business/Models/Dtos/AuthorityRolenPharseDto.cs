namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class AuthorityRolenPharseDto
    {
        public OptionDto Pharse { get; set; }
        public List<string> RoleKind { get; set; }
        public List<AuthorityRoleDto> Roles { get; set; }
    }

    public class AuthorityRoleDto
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleKind { get; set; }
    }
}