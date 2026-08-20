namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{
    public class UpdateRuleLWODQueries
    {
        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public int PassMinLen { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassNoSameIdName { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassNoSpecChar { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassMixCharNum { get; set; }

        /// <summary>
        /// 變更之密碼不可與歷次記錄重複次數    
        /// </summary>
        public int PassNoSameTimes { get; set; }

        /// <summary>
        /// 密碼不可與預設密碼相同    
        /// </summary>
        public string? PassNoDefault { get; set; }

        /// <summary>
        /// 預設密碼    
        /// </summary>
        public string? Lwod { get; set; }
    }
}
