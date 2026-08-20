namespace Med3Core.IAMNC.Domain.Entity
{
    public class UserRoleMappingEntity
    {
        public string ROLE_ID { get; set; }
        public string ROLE_KIND { get; set; }
        public string ROLE_NAME { get; set; }
        public string AUTH_MARK { get; set; }
        public string SENSITIVE_ROLE_MARK { get; set; }
        public string MGR_OU_ID { get; set; }
        public string APPLY_MARK { get; set; }
    }
}