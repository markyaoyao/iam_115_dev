namespace Med3Core.IAMNC.Business.Models.Common
{
    /// <summary>
    /// API 錯誤代碼和訊息定義
    /// 統一管理所有錯誤代碼和對應的錯誤訊息
    /// </summary>
    public static class ErrorCodes
    {
        #region 錯誤代碼常數

        /// <summary>數據驗證失敗</summary>
        public const string VALIDATION_ERROR = "VALIDATION_ERROR";

        /// <summary>數據重複</summary>
        public const string DUPLICATE_ERROR = "DUPLICATE_ERROR";

        /// <summary>數據不存在</summary>
        public const string NOT_FOUND = "NO_DATA";

        /// <summary>權限不足</summary>
        public const string PERMISSION_DENIED = "PERMISSION_DENIED";

        /// <summary>業務邏輯錯誤</summary>
        public const string BUSINESS_ERROR = "BUSINESS_ERROR";

        /// <summary>系統錯誤</summary>
        public const string SYSTEM_ERROR = "SYSTEM_ERROR";

        #endregion

        #region 錯誤訊息定義

        /// <summary>
        /// 角色相關錯誤訊息
        /// </summary>
        public static class Role
        {
            public const string NOT_FOUND = "查無此角色代碼";
            public const string NO_DATA = "查無符合條件的角色";
            public const string KIND_NOT_FOUND = "查無角色種類列表";

            public const string USER_NOT_FOUND = "查無此角色已授權之使用者";

            public const string DUPLICATE = "角色代碼已存在，無法新增";

            public const string INSERT_FAILED = "角色新增失敗";
            public const string UPDATE_FAILED = "角色更新失敗";
            public const string DELETE_FAILED = "角色刪除失敗";
        }

        /// <summary>
        /// 系統相關錯誤訊息
        /// </summary>
        public static class System
        {
            //public const string ERROR = "系統錯誤，請稍後再試";
            public const string NOT_FOUND = "查無此系統代碼";
            public const string NO_DATA = "查無符合條件的系統";

            public const string DUPLICATE = "系統代碼已存在，無法新增";

            public const string INSERT_FAILED = "系統新增失敗";
            public const string UPDATE_FAILED = "系統更新失敗";
            public const string DELETE_FAILED = "系統刪除失敗";
        }

        /// <summary>
        /// 使用者相關錯誤訊息
        /// </summary>
        public static class User
        {
            public const string MGR_ID_NOT_FOUND = "查無此主管名稱";
            public const string NOT_FOUND = "查無此使用者代碼";
            public const string NO_DATA = "查無符合條件的使用者";
            public const string DUPLICATE = "使用者代碼已存在，無法新增";

            public const string INSERT_FAILED = "使用者新增失敗";
            public const string UPDATE_FAILED = "使用者更新失敗";
            public const string DELETE_FAILED = "使用者刪除失敗";
            public const string RESET_PASSWORD_FAILED = "重設密碼失敗";

            public const string INSERT_LOG_FAILED = "使用者LOG新增失敗";
            public const string ROLE_NOT_FOUND = "查無使用者已授權之角色";

        }

        /// <summary>
        /// 組室別相關錯誤訊息
        /// </summary>
        public static class Organization
        {
            public const string NOT_FOUND = "查無此組室別代碼";
            public const string NO_DATA = "查無符合條件的組室別";

            public const string DUPLICATE = "組室別代碼已存在，無法新增";

            public const string INSERT_FAILED = "組室別新增失敗";
            public const string UPDATE_FAILED = "組室別更新失敗";
            public const string DELETE_FAILED = "組室別刪除失敗";
        }

        /// <summary>
        ///(自訂)角色與功能權利申請相關錯誤
        /// </summary>
        public static class RoleFunction
        {
            public const string NOT_FOUND = "查無此申請單號";
            public const string NO_DATA = "查無符合條件資料";
            public const string KIND_NOT_FOUND = "查無角色種類列表";

            public const string USER_NOT_FOUND = "查無此角色已授權之使用者";

            public const string DUPLICATE = "角色代碼已存在，無法新增";

            public const string INSERT_FAILED = "角色新增失敗";
            public const string UPDATE_FAILED = "角色更新失敗";
            public const string DELETE_FAILED = "角色刪除失敗";
        }


        /// <summary>
        /// 功能相關錯誤訊息
        /// </summary>
        public static class Function
        {
            public const string NOT_FOUND = "查無此功能代碼";
            public const string PARENT_FUN_NOT_FOUND = "查無父程式功能代號";
            public const string NO_DATA = "查無符合條件的功能";
            public const string DELETE_NO_DATA = "查無可刪除的功能";

            public const string DUPLICATE = "功能代碼已存在，無法新增";

            public const string INSERT_FAILED = "功能新增失敗";
            public const string UPDATE_FAILED = "功能更新失敗";
            public const string DELETE_FAILED = "功能刪除失敗";
        }

        /// <summary>
        /// 權限相關錯誤訊息
        /// </summary>
        public static class Permission
        {
            public const string DENIED = "您沒有執行此操作的權限";
            public const string MAINTAIN_DENIED = "您沒有維護此系統角色的權限";
            public const string NO_ORG_PERMISSION = "您無[{0}]隸屬組織單位管理權限，禁止異動資料。";
        }

        /// <summary>
        /// 通用錯誤訊息
        /// </summary>
        public static class Common
        {
            public const string REQUIRED_FIELD = "必填欄位不可為空";
            public const string INVALID_DATA = "資料格式不正確";
            public const string PHASE_NOT_FOUND = "查無片語";
            public const string TYPE_NOT_SUPPORT = "不支援的申請類別: {0}";
        }

        /// <summary>
        /// 驗證錯誤訊息
        /// </summary>
        public static class Validation
        {
            public const string INVALID_SDATE_FORMAT = "起日格式錯誤";
            public const string INVALID_EDATE_FORMAT = "迄日格式錯誤";

            public const string REQUIRED_VALID_SDATE = "有效時間起不可為空";
            public const string REQUIRED_VALID_EDATE = "有效時間迄不可為空";

            public const string REQUIRED_APPLY_NO = "申請單號不得為空";

            public const string REQUIRED_USER_KIND = "使用者身分別不可為空";
            public const string REQUIRED_USER_NAME = "使用者名稱不可為空";
            public const string REQUIRED_USER_ID = "使用者代碼不可為空";
            public const string REQUIRED_SYSTEM = "系統代碼不可為空";
            public const string REQUIRED_ROLE = "角色代碼不可為空";
            public const string REQUIRED_FUNCTION = "功能代碼不可為空";
            public const string REQUIRED_IMPORT_DATA = "匯入資料不可為空";
            public const string REQUIRED_BRANCH_CODE = "分區別不可為空";
            public const string REQUIRED_ORGANIZATION_ID = "組室別代碼不可為空";
            public const string REQUIRED_ORGANIZATION_NAME = "組室別名稱不可為空";
            public const string REQUIRED_PARENT_FUNCTION = "父功能代號不得為空";
            public const string INVALID_SYSTEM_ID_MISMATCH = "路由參數與內容的系統代碼不一致";
            public const string INVALID_FUN_ID = "程式功能不可為空";
            public const string REQUIRED_REVIEW_USER_ID = "申請人代碼不可為空";
            public const string REQUIRED_AGENT_USER_ID = "代理人代碼不可為空";

            public const string INVALID_WHITE_LIST_START_AFTER_END = "白名單有效起日不可大於白名單有效迄日 {0}";
            public const string INVALID_WHITE_LIST_END_AFTER_DEFAULT = "白名單有效迄日不可大於預設有效迄日 {0}";
            public const string INVALID_USER_ID_LENGTH = "使用者代碼長度不可少於 {0} 字元";

        }

        public static class Application
        {
            public const string NOT_FOUND = "查無本申請表單編號資料，請查明後再處理!\r\n表單編號: {applyNo}";
        }

        /// <summary>
        /// CSV檔驗證錯誤訊息
        /// </summary>
        public static class CsvValidation
        {
            public const string CSV_NOT_FOUND = "請選擇CSV檔";
            public const string INVALID_FILE_EXTENSION = "匯入檔案副檔名不是CSV，更正後再重新執行匯入處理";
            public const string NO_DATA = "CSV檔案無資料";
            public const string TITLE_EMPTY = "CSV檔案標題行為空";
            public const string FORMAT_ERROR = "CSV檔格式錯誤,格式應為系統,程式功能代號,程式功能名稱,程式功能類別,顯示與否,程式功能路徑,父程式功能代號,排序編號,使用對象註記,遠端呼叫註記,單一授權,程式功能說明";
        }
        #endregion
    }

    public static class SuccessCodes
    {
        public const string NO_DATA = "查無符合條件資料";
        public const string ROLE_NOT_FOUND = "查無使用者已授權之角色";
    }
}
