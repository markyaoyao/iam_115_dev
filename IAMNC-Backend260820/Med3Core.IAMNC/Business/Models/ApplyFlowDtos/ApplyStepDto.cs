namespace Med3Core.IAMNC.Business.Models.ApplyFlowDtos
{
    public class ApplyStepDto
    {
 
        public string SeqNo { get; set; }
        public int StepNo { get; set; }

        public string ApplyDate { get; set; }
        /// 審查階段代碼
        /// </summary>
        public string ReviewOrder { get; set; }
        /// <summary>
        /// 審查階段名稱
        /// </summary>
        public string ReviewOrderName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ReviewBranchCode { get; set; }
        /// <summary>
        /// <summary>
        /// 審查者代碼
        /// </summary>
        public string ReviewerId { get; set; }
        /// <summary>
        /// 審查者名稱
        /// </summary>
        public string? ReviewerName { get; set; } = string.Empty; // 執行者 (可能是代理人)
        /// <summary>
        /// 
        /// </summary>
        public string ReviewOuId { get; set; }
        /// <summary>
        /// 審查者單位名稱
        /// </summary>
        //public string? ReviewOuName { get; set; } = string.Empty; // 執行者 (可能是代理人)
        /// <summary>
        /// 
        /// </summary>
        public string OrgLevelId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string OrgLevelName { get; set; }
        /// <summary>
        /// 審查意見
        /// </summary>
        public string? ReviewComment { get; set; } = string.Empty;
        /// <summary>
        /// 是否為代理人
        /// </summary>
        public bool? AgentMark { get; set; }
        /// <summary>
        /// 審核時間
        /// </summary>
        //public string? AddTime { get; set; }
        /// <summary>
        /// 狀態
        /// </summary>
        public string Status { get; set; } = string.Empty;
        public string DecideMark { get; set; } = string.Empty;
         
    }
}
