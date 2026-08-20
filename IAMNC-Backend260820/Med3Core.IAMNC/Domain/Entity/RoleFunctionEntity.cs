namespace Med3Core.IAMNC.Domain.Entity
{
    public class RoleFunctionEntity
    {
        //public string SYSTEM_CODE { get; set; }
        //public string ROLE_ID { get; set; }
        //public string ROLE_NAME { get; set; }
        //public string FUN_ID { get; set; }
        //public string FUN_NAME { get; set; }
        //public string SENSITIVE_FUN_FLAG { get; set; }
        public string SYSTEM_CODE { get; set; }
        public string ROLE_KIND { get; set; }
        public string ROLE_ID { get; set; }
        public string ROLE_NAME { get; set; }
        public string ROLE_TYPE { get; set; }
        public string ROLE_DESC { get; set; }
        public string MGR_BRANCH_CODE { get; set; }
        public string TXT_MARK { get; set; }
        public string FUN_ID { get; set; }
        public string FUN_NAME { get; set; }
        public string FUN_DESC { get; set; }
        public string FUN_MGR_OU_ID { get; set; }
        public string SENSITIVE_FUN_FLAG { get; set; }
    }
}
