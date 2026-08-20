namespace Med3Core.IAMNC.Domain.Entity
{
    public class UserInfoEntity
    {
        public string BRANCH_CODE { get; set; }
        public string USER_ID { get; set; }
        public string VALID_S_DATE { get; set; }
        public string VALID_E_DATE { get; set; }
        public string USER_NAME { get; set; }
        public string OU_ID { get; set; }
        public string OU_NAME { get; set; }
        public string USER_EMAIL { get; set; }
        public string ID_LOCK_STATE { get; set; }

    }
    /// <summary>
    /// 取得單位主管列表
    /// </summary>
    public class MgrInfoEntity
    {
        public string BRANCH_CODE { get; set; }
        public string USER_ID { get; set; }
             
        public string USER_NAME { get; set; }
        public string OU_ID { get; set; }

        public string APPRO_LEVEL { get; set; }
      //  public string OU_NAME { get; set; }
      //  public string USER_EMAIL { get; set; }
      //  public string ID_LOCK_STATE { get; set; }

    }
}