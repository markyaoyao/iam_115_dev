namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC0003
{
    public class BullientDataDto
    {
        public int MsgSeq { get; set; }
        public string SystemCode { get; set; }
        public string Subject { get; set; }
        public string EncodeContent { get; set; }
        public string ValidStrartDate { get; set; }
        public string ValidEndDate { get; set; }
        public string DisplayType { get; set; }
        public string IsTop { get; set; }
        public int TopOrder { get; set; }
        public string TxtDate { get; set; }
        public string TxtUserId { get; set; }
        public string ProcessUrl { get; set; }
        public string UrlButtonName { get; set; }
        public string LimitReadMark { get; set; }
        public int CloseCountdown { get; set; }

        public string EffectiveStartDate { get; set; }
        public string EffectiveEndDate { get; set; }


        public List<AttachmentFile>? AttachmentFiles { get; set; }
    }

    public class AttachmentFile
    {
        public string MsgSeq { get; set; }
        public string AttSeq { get; set; }
        public string FileNo { get; set; }
        public string FileName { get; set; }
    }
}
