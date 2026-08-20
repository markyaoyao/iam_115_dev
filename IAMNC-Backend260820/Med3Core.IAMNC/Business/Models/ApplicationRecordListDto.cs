namespace Med3Core.IAMNC.Business.Models
{
    public class ApplicationRecordListDto
    {
        public string ApplyNo { get; set; }           // 申請表單編號
        public string ApplyDate { get; set; }         // 申請日期
        public string SubmitterId { get; set; }         // 填表人
        public string SubmitterName { get; set; }         // 填表人
        public string CurrentFlowOrder { get; set; }      // 目前流程階段
        public string? CurrentFlowOrderName { get; set; }      // 目前流程階段名稱
        public string DecideMark { get; set; }        // 核定註記
        public string? DecideMarkName { get; set; }        // 核定註記名稱
        public string? DecideDate { get; set; }       // 核定日期
    }
}