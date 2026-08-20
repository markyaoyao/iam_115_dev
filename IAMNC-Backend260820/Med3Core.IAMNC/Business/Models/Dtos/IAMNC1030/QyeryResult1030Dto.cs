namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030
{
    public class QyeryResult1030Dto
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string ApId { get; set; }
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string RoleId { get; set; }
        /// <summary>
        /// 角色名稱
        /// </summary>
        public string RoleName { get; set; }
        /// <summary>
        /// 角色類型 (ROLE_TYPE)
        /// </summary>
        public string RoleType { get; set; }

        /// <summary>
        /// 角色說明
        /// </summary>
        public string? RoleDesc { get; set; }

        /// <summary>
        /// 角色所屬單位代碼
        /// </summary>
        public string? OuId { get; set; }

        /// <summary>
        /// 角色所屬分區別
        /// </summary>
        public string? BranchCode { get; set; }

        /// <summary>建立日期(轉成民國年月日)</summary>
        public string CreateDate { get; set; }

        /// <summary>建立人員</summary>
        public string CreateUserId { get; set; }

        /// <summary>建立人員名稱</summary>
        public string CreateUserName { get; set; }

        /// <summary>異動日期(轉成民國年月日)</summary>
        public string TxtDate { get; set; }

        /// <summary>異動人員</summary>
        public string TxtUserId { get; set; }

        /// <summary>異動人員名稱</summary>
        public string TxtUserName { get; set; }
    }
}
