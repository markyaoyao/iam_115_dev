namespace Med3Core.IAMNC.Business.Queries
{
    public class UsersOfSameUnitByQuery
    {
        /// <summary>
        /// 資料所在分區別
        /// </summary>
        public string branchCode { get; set; }

        /// <summary>
        /// 使用者隸屬單位
        /// </summary>
        public List<string> orgOuID { get; set; }

        /// <summary>
        /// 填表人原屬分區別
        /// </summary>
        public string? submitBranchCode{ get; set; }
        /// <summary>
        /// 查詢使用者代號
        /// </summary>
        public string? userId { get; set; }
        /// <summary>
        /// 查詢使用者方式( 1:'=' 2:'%')
        /// </summary>
        public string? searchMethod { get; set; }

        /// <summary>
        /// 是要找使用者還是主管等級
        /// mode = "review" => 使用者
        /// mode = "agent" => 主管等級
        /// </summary>
        public string? mode { get; set; }

    }
}
