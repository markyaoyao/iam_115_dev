namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 功能選單實體 (對應查詢結果)
    /// </summary>
    public class MenuFunctionEntity
    {
        /// <summary>
        /// 功能代碼
        /// </summary>
        public string FUN_ID { get; set; } = string.Empty;

        /// <summary>
        /// 父功能代碼
        /// </summary>
        public string? PARENT_FUN_ID { get; set; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        public string FUN_NAME { get; set; } = string.Empty;

        /// <summary>
        /// 功能類型 (M=選單, F=功能)
        /// </summary>
        public string? FUN_TYPE { get; set; }

        /// <summary>
        /// 功能說明
        /// </summary>
        public string? FUN_DESC { get; set; }

        /// <summary>
        /// 程式路徑
        /// </summary>
        public string? PRG_PATH { get; set; }

        /// <summary>
        /// 遠端呼叫旗標 (WS, CH, IU, QF)
        /// </summary>
        public string? REMOTE_CALL_FLAG { get; set; }

        /// <summary>
        /// 排序順序
        /// </summary>
        public int? SORT_ORDER { get; set; }

        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SYSTEM_CODE { get; set; } = string.Empty;

        /// <summary>
        /// 業務代碼
        /// </summary>
        public string? BUS_CODE { get; set; }

        /// <summary>
        /// 單一授權旗標 (Y=單一授權, N=正常授權)
        /// </summary>
        public string? SINGLE_AUTH_FG { get; set; }
    }
}