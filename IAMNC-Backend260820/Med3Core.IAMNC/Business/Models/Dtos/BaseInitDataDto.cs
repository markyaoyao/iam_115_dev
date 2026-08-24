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
        /// 這支功能是否需要資料控管（IAMCO_FUN.MGR_DATA = 'Y'）。
        /// 與 DataSourceResolved 是兩件事：需要控管、但來源解析不出來時，
        /// 這裡是 true 而 DataSourceResolved 是 false。畫面要用這個旗標決定
        /// 功能該不該出現在資料權限設定的選單裡，不要去比對 DataSourceMessage 的字串。
        /// </summary>
        public bool IsDataManaged { get; set; }

        /// <summary>
        /// 資料來源是否可解析。IAMCO_FUN.DATA_SOURCE 存的是一段 SQL 字串，
        /// 但那個欄位由 IAMNC1020 畫面自由輸入，直接拿去執行等同 SQL injection，
        /// 因此後端改以白名單比對來源資料表，無法對應時此旗標為 false、Options 為空。
        /// </summary>
        public bool DataSourceResolved { get; set; }

        /// <summary>無法解析時的說明，供畫面提示用</summary>
        public string? DataSourceMessage { get; set; }

        /// <summary>
        /// 這個角色在這支功能下已授予的系統別。實務上一個角色只會對應一種系統別，
        /// 畫面用它來決定上方「子系統代號」預設選哪一個。理論上可能多筆，故用清單。
        /// </summary>
        public List<string> GrantedSubSys { get; set; } = new();

        public List<DataPermissionOptionDto> Options { get; set; } = new();
    }

    /// <summary>
    /// 一個角色所有「需要資料控管」功能的資料權限設定。
    /// 一次回傳整個角色，畫面不必逐支功能各問一次。
    /// </summary>
    public class RoleDataPermissionDto
    {
        /// <summary>
        /// 實際用來過濾資料類別的系統別。
        /// 查詢時未指定的話由後端決定（沿用該角色已授予的），
        /// 畫面拿它當「子系統代號」下拉的預設值，因此首次載入只需要一次請求。
        /// </summary>
        public string EffectiveSubSys { get; set; } = string.Empty;

        /// <summary>該角色已授予的系統別。實務上只會有一個，理論上可能多筆故用清單。</summary>
        public List<string> GrantedSubSys { get; set; } = new();

        /// <summary>需要資料控管的功能，已依 EffectiveSubSys 過濾好可選的資料類別</summary>
        public List<FunctionDataPermissionDto> Functions { get; set; } = new();
    }

    /// <summary>
    /// 系統別選項。來源是 ICMCO_CODE 中 SUB_SYS='PXX'、DATA_TYPE='986' 的那組代碼，
    /// 依規格書 IAMCO_FUN.DATA_SOURCE 的資料描述「系統別=ICMCO_CODE(PXX,986)」。
    /// </summary>
    public class DataSubSystemDto
    {
        /// <summary>系統別代號，會存進 IAMCO_ROLE_FUN_DATA.SUB_SYS</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>系統別名稱</summary>
        public string? CodeName { get; set; }
    }
}
