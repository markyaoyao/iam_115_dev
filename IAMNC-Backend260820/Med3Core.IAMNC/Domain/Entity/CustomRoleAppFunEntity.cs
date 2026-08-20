namespace Med3Core.IAMNC.Domain.Entity
{
    public class CustomRoleAppFunEntity
    {

        public string APPLY_NO { get; set; }
        public string DECIDE_DATE { get; set; }
        public string DECIDE_MARK { get; set; }

        public string FORM_TYPE { get; set; }
        public string APPLY_DATE { get; set; }
        public string JOINT_REVIEW_MARK { get; set; }
        public string SUBMIT_BRANCH_CODE { get; set; }
        public string SUBMIT_USER_ID { get; set; }
        public string SUBMIT_OU_ID { get; set; }
        public string APPLY_TYPE { get; set; }
        public string APPLY_DESC { get; set; }
        public string NEXT_REVIEW_ORDER { get; set; }
        public string SYSTEM_CODE { get; set; }
        public string RIGHT_TYPE { get; set; }
        public string MGR_OU_ID { get; set; }
        public string RIGHT_KIND { get; set; }
        public string RIGHT_ID { get; set; }
        public string RIGHT_NAME { get; set; }
        public string RIGHT_DESC { get; set; }
    }

    public class CustomFunctionEntity
    {

        public string RIGHT_TYPE { get; set; }
        public string? MGR_OU_ID { get; set; }
        public string RIGHT_KIND { get; set; }
        public string RIGHT_ID { get; set; }
        public string RIGHT_NAME { get; set; }
        public string RIGHT_DESC { get; set; }
        public string? SENSITIVE_FUN_FLAG { get; set; }
        public string? DATA_TXT_MARK { get; set; }
        // ROLE_ID from IAMNO_REVIEW_ROLE_FUN to allow querying button review info
        public string? ROLE_ID { get; set; }
        /// <summary>
        /// 新增button id
        /// </summary>
        public List<string>? BUTTON_ID{ get; set; }=null;
    }
}