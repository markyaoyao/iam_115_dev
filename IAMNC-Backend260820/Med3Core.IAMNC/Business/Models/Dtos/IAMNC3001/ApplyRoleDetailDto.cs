namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001
{
    public class ApplyRoleDetailDto
    {
        /// <summary>
        /// 系統別
        /// </summary>
        public string SystemCode { get; set; }

        /// <summary>
        /// 資料類型（R=角色，F=功能…）
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// 角色代碼
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 角色名稱
        /// </summary>

        public string CName { get; set; }

        /// <summary>
        /// 申請端移除註記 
        /// </summary>
        public string ApplyRemoveMark { get; set; }

        /// <summary>
        /// 覆核端移除註記
        /// </summary>

        public string ReviewRemoveMark { get; set; }

        /// <summary>
        /// 管理單位
        /// </summary>

        public string MgrOuId { get; set; }
    }
}
