namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class SelApplyNoDto
    {        
        public string BATCHNO { get; set; }
        public string CREATEDATE { get; set; }
    }

    public class ApplyNoDateDto
    {
        public string SDate { get; set; }
        public string EDate { get; set; }
        public string MsgSeq { get; set; }
        public string PgmProcDate { get; set; }
    }
}
