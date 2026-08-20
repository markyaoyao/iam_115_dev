namespace Med3Core.IAMNC.Business.Models
{
    public class ApprovalSuccessResponse
    {
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// 目前流程狀態
        /// </summary>
        public string ThisFlowOrder { get; set; }
        /// <summary>
        /// 目前流程狀態名稱
        /// </summary>
        public string ThisFlowOrderName { get; set; }
    }
}
