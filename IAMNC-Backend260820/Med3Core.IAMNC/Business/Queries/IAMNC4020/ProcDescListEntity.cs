namespace Med3Core.IAMNC.Business.Queries.IAMNC4020
{
    public class ProcDescListEntity
    {
        /// <summary>
        /// 系統代號
        /// </summary>
        public string systemCode { get; set; }
        /// <summary>
        /// 系統名稱
        /// </summary>
        public string systemName { get; set; }
        /// <summary>
        /// 作業代碼
        /// </summary>
        public string procCode { get; set; }
        /// <summary>
        /// 作業名稱
        /// </summary>
        public string procName { get; set; }
        /// <summary>
        /// 說明
        /// </summary>
        public string procDesc { get; set; }
        /// <summary>
        /// 檔案名稱
        /// </summary>
        public string fileName { get; set; }
        /// <summary>
        /// 檔案代號
        /// </summary>
        public string objectKey { get; set; }
    }
}
