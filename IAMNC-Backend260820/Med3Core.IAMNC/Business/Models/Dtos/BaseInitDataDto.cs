namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class BaseInitDataDto
    {
        public List<OptionDto> SystemList { get; set; } = [];
        public List<OptionDto> BranchCodeList { get; set; } = [];
    }

    public class UserPermissionApply : BaseInitDataDto
    {
        public UserWithOrgIdDto? UserInfo { get; set; }
        public List<OptionDto> OrganizationList { get; set; } = new();  //2026-5-11 先remove //2026.5.8 新增科別
    }

    public class ReviewApplicationQueryDto
    {
        public List<OptionDto> BranchCodeList { get; set; } = [];
        public List<OptionDto> FormTypeList { get; set; } = [];
        public List<OptionDto> ExmLevelList { get; set; } = [];
    }

    /// <summary>
    /// 可設定權限的角色（IAMCO_ROLE）。
    /// 角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID 四欄，
    /// 前端選角色後必須把四欄一併帶回，權限表才對得上。
    /// </summary>
    public class RolePermissionOptionDto
    {
        public string ApId { get; set; } = string.Empty;
        public string RoleType { get; set; } = string.Empty;
        public string OuId { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDesc { get; set; }
        public string? BranchCode { get; set; }
    }

    /// <summary>
    /// 資料功能權限的鍵值 (SUB_SYS, DATA_TYPE)，儲存時使用
    /// </summary>
    public class DataPermissionKeyDto
    {
        public string SubSys { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
    }

    /// <summary>
    /// 資料功能權限的一個可選項目 (SUB_SYS, DATA_TYPE)
    /// </summary>
    public class DataPermissionOptionDto
    {
        public string SubSys { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        /// <summary>資料類別名稱，來自資料來源表</summary>
        public string? DataTypeName { get; set; }
        /// <summary>該角色是否已被授予這個組合</summary>
        public bool IsChecked { get; set; }
    }

    /// <summary>
    /// 某一支功能的資料功能權限設定內容（IAMCO_ROLE_FUN_DATA）
    /// </summary>
    public class FunctionDataPermissionDto
    {
        public string FunId { get; set; } = string.Empty;
        public string FunName { get; set; } = string.Empty;

        /// <summary>
        /// SUB_SYS 欄位在畫面上的顯示名稱，取自 IAMCO_FUN.RENAME_SYS（預設「系統別」）
        /// </summary>
        public string RenameSys { get; set; } = "系統別";

        /// <summary>
        /// DATA_TYPE 欄位在畫面上的顯示名稱，取自 IAMCO_FUN.RENAME_DATA（預設「資料類別」）
        /// </summary>
        public string RenameData { get; set; } = "資料類別";

        /// <summary>
        /// 資料來源是否可解析。IAMCO_FUN.DATA_SOURCE 存的是一段 SQL 字串，
        /// 但那個欄位由 IAMNC1020 畫面自由輸入，直接拿去執行等同 SQL injection，
        /// 因此後端改以白名單比對來源資料表，無法對應時此旗標為 false、Options 為空。
        /// </summary>
        public bool DataSourceResolved { get; set; }

        /// <summary>無法解析時的說明，供畫面提示用</summary>
        public string? DataSourceMessage { get; set; }

        public List<DataPermissionOptionDto> Options { get; set; } = new();
    }
}
