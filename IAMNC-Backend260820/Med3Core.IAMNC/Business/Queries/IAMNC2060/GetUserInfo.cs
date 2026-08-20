namespace Med3Core.IAMNC.Business.Queries.IAMNC2060
{
    public class GetUserInfo
    {
        /// <summary>
        /// 資料所在分區別
        /// </summary>
        public string branchCode { get; set; }

        /// <summary>
        /// 使用者隸屬單位
        /// </summary>
        public string orgOuID { get; set; }
    }
}
