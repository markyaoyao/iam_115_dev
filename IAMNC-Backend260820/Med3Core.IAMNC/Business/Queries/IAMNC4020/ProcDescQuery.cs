namespace Med3Core.IAMNC.Business.Queries.IAMNC4020
{
    public class ProcDescQuery
    {
        /// <summary>
        /// 系統代號
        /// </summary>
        public string systemCode { get; set; }
        /// <summary>
        /// 作業畫面代碼
        /// </summary>
        public string procCode { get; set; }
        /// <summary>
        /// 作業說明
        /// </summary>
        public string? procDesc { get; set; }

        public string loginUserId { get; set; }

        public string? objectKey { get; set; }
        public string? fileName { get; set; }
        /// <summary>
        ///  附件檔案
        /// </summary>
        public List<IFormFile>? files { get; set; }
    }
}
