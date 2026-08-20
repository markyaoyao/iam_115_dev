namespace Med3Core.IAMNC.Business.Queries.Common
{
    public class LoginUserInfoQuery
    {
        /// <summary>
        /// 子系統代號
        /// </summary>
        public string busCode { get; set; }
        /// <summary>
        /// 使用者代號
        /// </summary>
        public string userId { get; set; }
        /// <summary>
        /// 分區別
        /// </summary>
        public string branchCode { get; set; }
    }

    public class MgListQuery
    {
        /// <summary>
        /// 分區別
        /// </summary>
        public string branchCode { get; set; }

        /// <summary>
        /// 組別單位代號
        /// </summary>
        public string OuId { get; set; }
    }

}
