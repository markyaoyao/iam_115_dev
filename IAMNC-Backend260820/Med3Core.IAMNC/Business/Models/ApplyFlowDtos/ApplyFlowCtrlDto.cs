namespace Med3Core.IAMNC.Business.Models.ApplyFlowDtos
{
    public class ApplyFlowCtrlDto
    {
        // 申請表單編號
        public string ApplyNo { get; set; }
        // 申請表單(會審)序號
        public int SeqNo { get; set; }

        // 會審表單序號依主表單0     
        public int StepNo { get; set; }
        //申請表單類別
        public string FormType { get; set; }
        // 審核流程說明
        public string? FlowStatus { get; set; }
        // 申請類型
        public string ApplyType { get; set; }
        // 申請原因說明
        public string? ApplyDesc { get; set; }
        // 申請原因說明
        public string? ApplyDate { get; set; }
        // 送件者分區別
        public string AgentBranchCode { get; set; }
        // 送件者代號
        public string AgentUserId { get; set; }
        // 送件者組織代號   
        public string AgentOuId { get; set; }

        // 會審
        public bool JointReveiwMark { get; set; }
        // 多人申請註記
        public bool MultiUserMark { get; set; }
        //本次審核者分區別
        public string? ReviewBranchCode { get; set; }
        //審核者代碼
        public string? ReviewUserId { get; set; }
        //審核者單位
        public string? ReviewOuId { get; set; }
        //審核時間
        public string? ReviewDate { get; set; }
        //審核者意見
        public string? ReviewDesc { get; set; }
        // 審核註記
        public string? ReviewMark { get; set; }
        
        // Backward compatibility alias for DecideMark
        public string? DecideMark
        {
            get => ReviewMark;
            set => ReviewMark = value;
        }
        
        // 決行註記
        public string? ExecureMark { get; set; }
        //審核者級職
        public string? ApproLevel { get; set; }
        // 下一個審核者分區別
        public string? NextBranchCode { get; set; }
        // 下一個審核者代碼
        public string? NextReviewId { get; set; }

        // 下一個審核者單位
        public string? NextReviewOuId { get; set; }

        // 下一個審核者職等
        public string? NextApproLevel { get; set; }

        // 來自哪個code的資料
        public string TxtSourseID { get; set; }

        //代理人帳號
        public string? ProxyId { get; set; }

        // 本次審核階段
        public string? ThisReviewOrder { get; set; }
        // 本次審核步驟
        //public int ThisStepNo { get; set; }
        // 本次審核者分區別
        //public string? ThisReviewBranchCode { get; set; }
        // 本次審核者代號
        //public string? ThisReviewerId { get; set; }
        // 本次審核者單位
        //public string? ThisReviewOuId { get; set; }
        // 本次審核者職等
        //public string? ThisReviewOrgLevel { get; set; }

        // 下一個審核階段
        public string? NextReviewOrder { get; set; }
        // 下一個審核步驟
        public int NextStepNo { get; set; }

        //基本資料
        public string? LoginUserId {  get; set; }
        public string? CreateUser { get; set; }
        public string? CreateDate { get; set; }
        public string? TxtUser { get; set; }
        public string? TxtDate { get; set; }
        //log 註記
        public string? TxtMark { get; set; }
         
    }
}
