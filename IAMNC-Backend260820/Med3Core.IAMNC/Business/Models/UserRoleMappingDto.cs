namespace Med3Core.IAMNC.Business.Models
{
    public class UserRoleMappingDto
    {
        // 角色代號
        public string Value { get; set; }
        //// 角色類別
        public string RoleKind { get; set; }
        // forUI顯示
        public string Label { get; set; }
        // 是否已授權
        public string ApplyMark { get; set; }
        // 是否有權利申請
        public string AuthMark { get; set; }
        //是否授權屬別限制
        public bool IsAccessRestricted { get; set; }
    }
}