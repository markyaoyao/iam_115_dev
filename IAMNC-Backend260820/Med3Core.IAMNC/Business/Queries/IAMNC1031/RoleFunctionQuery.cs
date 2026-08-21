namespace Med3Core.IAMNC.Business.Queries.IAMNC1031
{
    /// <summary>
    /// 角色功能對照查詢物件
    /// </summary>
    public class RoleFunctionQuery
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SystemId { get; set; } = string.Empty;
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string RoleId { get; set; } = string.Empty;
        /// <summary>
        /// 已選程式功能清單 (格式: FUN_ID_TARGET_USER_MARK)
        /// </summary>
        public List<string> SelectedFunctions { get; set; } = new List<string>();
        /// <summary>
        /// 客戶端 IP 位址
        /// </summary>
        public string? ClientIpAddr { get; set; }
    }

    public class RoleFunctionByPermissionsQuery
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SystemId { get; set; } = string.Empty;
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string RoleId { get; set; } = string.Empty;

        /// <summary>
        /// 角色類型 (1-系統預設角色、2-自訂單位角色)
        /// </summary>
        public string RoleType { get; set; } = string.Empty;

        /// <summary>
        /// 組織單位。角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID
        /// </summary>
        public string OuId { get; set; } = string.Empty;
        /// <summary>
        /// 已選程式功能清單 (格式: FUN_ID_TARGET_USER_MARK)
        /// </summary>
        public List<FunctionByPermissions> SelectedFunctionByPermissions { get; set; } = new List<FunctionByPermissions>();
        /// <summary>
        /// 客戶端 IP 位址
        /// </summary>
        public string? ClientIpAddr { get; set; }
    }

    public class FunctionByPermissions
    {
        public string FunId { get; set; } = string.Empty;

        public List<string> SelectedPermissions { get; set; } = new List<string>();
    }

    /// <summary>
    /// 資料功能權限的查詢／更新條件（IAMCO_ROLE_FUN_DATA）
    /// </summary>
    public class DataPermissionQuery
    {
        /// <summary>應用系統代號</summary>
        public string SystemId { get; set; } = string.Empty;

        /// <summary>角色類型 (1-系統預設角色、2-自訂單位角色)</summary>
        public string RoleType { get; set; } = string.Empty;

        /// <summary>組織單位。角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID</summary>
        public string OuId { get; set; } = string.Empty;

        /// <summary>角色代號</summary>
        public string RoleId { get; set; } = string.Empty;

        /// <summary>程式功能代號</summary>
        public string FunId { get; set; } = string.Empty;

        /// <summary>
        /// 系統別（對應 IAMCO_ROLE_FUN_DATA.SUB_SYS）。
        /// 規格書 IAMCO_FUN.DATA_SOURCE 的資料描述寫明「系統別=ICMCO_CODE(PXX,986)」，
        /// 也就是系統別是一份與功能無關的共用代碼；資料類別才是逐功能不同。
        /// 查詢時帶入可把可選的資料類別限縮在該系統別之下，不帶則不限縮。
        /// </summary>
        public string? SubSys { get; set; }

        /// <summary>要授予的 (SUB_SYS, DATA_TYPE) 組合，更新時使用</summary>
        public List<Med3Core.IAMNC.Business.Models.Dtos.DataPermissionKeyDto> SelectedDataPermissions { get; set; } = new();
    }
}
