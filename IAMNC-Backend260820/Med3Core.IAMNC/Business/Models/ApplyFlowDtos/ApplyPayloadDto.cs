namespace Med3Core.IAMNC.Business.Models.ApplyFlowDtos
{
    public class ApplyPayloadDto
    {
        public class ApplyPayload<T>
        {
            //主表單
            public ApplyFlowCtrlDto Header { get; set; }
            
            //記錄
            public List<ApplyFlowCtrlDto>? Records { get; set; } = new List<ApplyFlowCtrlDto>();
            
            public T Contents { get; set; }
        }

       
    }
}
