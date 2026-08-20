namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class IsWaitingFlowDto
    { 
        /// <summary>流程編號</summary>
        public string RtnLastFlowStatus { get; set; }

        /// <summary>待確認狀態</summary>
        public string CaseProcStatus { get; set; }
    }
}
