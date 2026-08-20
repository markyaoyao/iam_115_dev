namespace Med3Core.IAMNC.Business.Models.ApplyFlowDtos
{
    public class WorkflowValidateResult
    {
 
            public bool IsValid { get; set; }        // 預檢是否通過 (true: 可送單, false: 阻擋)
            public string ErrorMessage { get; set; } // 錯誤或卡點訊息
            public int TotalSteps { get; set; }      // 模擬預估的簽核關卡數
            public string FinalApproverId { get; set; } // 預估最終可決行主管 ID
       
    }
}
