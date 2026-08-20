namespace Med3Core.IAMNC.Business.Queries.IAMNC4010
{
    public class BulletinAttachmentEntity
    {
        /// <summary>
        /// 附件序號
        /// </summary>
        //public int? MsgSeq { get; set; }

        /// <summary>
        /// 檔案編號
        /// </summary>
        public string? AttSeq { get; set; }

        /// <summary>
        /// 順序
        /// </summary>
        public string? FileNo { get; set; }

        /// <summary>
        /// 附件檔案名稱（含副檔名）
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        ///  附件檔案
        /// </summary>
        public IFormFile? Files { get; set; }
    }
}
