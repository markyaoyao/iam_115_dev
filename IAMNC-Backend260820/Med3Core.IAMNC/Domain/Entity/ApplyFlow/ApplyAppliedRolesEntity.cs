namespace Med3Core.IAMNC.Business.EF.Domain
{
    public class ApplyAppliedRolesEntity
    {
        public string RIGHT_ID { get; set; }
        public string ROLE_NAME { get; set; }
        public string ROLE_FUN_TYPE { get; set; }
        public string MGR_OU_ID { get; set; }
        public string SYSTEM_CODE { get; set; }
        public string? SENSITIVE_ROLE_MARK { get; set; }
    }
}