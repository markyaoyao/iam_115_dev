using Med3Core.IAMNC.Business.Queries.IAMNC1050;

namespace Med3Core.IAMNC.Business.Models
{
    public class UserBaseDto
    {
        /// <summary>
        /// 新增應用系統 2026/6/24
        /// </summary>        
        public string OuId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class UserImportDto : UserBaseDto
    {
        public string BranchCode { get; set; }
        public string MgrId { get; set; }
        public string UserKind { get; set; }
        public string ApproLevel{ get; set; }
        public string Pswd { get; set; }

        public string LastChanPswd { get; set; }
       
        public string PswdSalt { get; set; }

        public string PrinterGroup { get; set; }

        public string UserEmail { get; set; }
        public string PrsnId { get; set; }
        public string PinCode { get; set; }
        public string CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string TxtDate { get; set; }
        public string TxtUser { get; set; }
        public string ApplyUser { get; set; }
    }
    public class UserAppImportDto
    {

        /// <summary>使用者代號</summary>
        public string UserId { get; set; } = string.Empty;
        // <summary>
        /// 新增應用系統 2026/6/24 add
        /// </summary>
        public string? ApId { get; set; } = string.Empty;

        /// <summary>生效日期時間</summary>
        public string? ValidSDate { get; set; } = string.Empty;

        /// <summary>無效日期時間</summary>
        public string? ValidEDate { get; set; } = string.Empty;

        /// <summary>白名單註記</summary>
        public string WListMark { get; set; } = string.Empty;

        /// <summary>白名單有效起日</summary>
        public string? WListSDate { get; set; }

        /// <summary>白名單有效迄日</summary>
        public string? WListEDate { get; set; }

        /// <summary>使用者帳號之有效狀態</summary>
        public string IdEnable { get; set; } = string.Empty;

        /// <summary>使用者帳號鎖定狀態</summary>
        public string? IdLockState { get; set; }

        /// <summary>
        /// 上次變更密碼時間
        /// </summary>
        //public string? LastChanPswd { get; set; } = string.Empty;
        /// <summary>
        /// 上次登入成功時間
        /// </summary>
        //public string? LastSuccLogin { get; set; } = string.Empty;
        /// <summary>
        /// 最近一次失敗登入日期時間
        /// </summary>
        //public string? LastFailLogin { get; set; } = string.Empty;

        /// <summary>
        /// 最近一次鎖定日期時間
        /// </summary>
        //public string? LastLockDt { get; set; } = string.Empty;
        /// <summary>
        /// 失敗登入次數
        /// </summary>
        //public string? CntFailLogin { get; set; } = string.Empty;
        /// <summary>
        /// 連續錯誤次數
        /// </summary>
        //public string? ConFault { get; set; } = string.Empty;
        /// <summary>
        /// 非連續錯誤次數
        /// </summary>
        //public string? NonconFault { get; set; } = string.Empty;
        /// <summary>
        /// 計數
        /// </summary>
        //public string? Count { get; set; } = string.Empty;
        /// <summary>
        /// 驗證郵件次數
        /// </summary>
        //public string? AuthEmailTimes { get; set; } = string.Empty;

        /// <summary>
        /// 建立日期
        /// </summary>
        public string CreateDate { get; set; } = string.Empty;
        /// <summary>
        /// 建立人員
        /// </summary>
        public string CreateUser { get; set; } = string.Empty;

        /// <summary>異動日期</summary>
        public string TxtDate { get; set; } = string.Empty;

        /// <summary>異動人員</summary>
        public string TxtUser { get; set; } = string.Empty;


    }

    public class UserWithOrgIdDto  
    {

        /// </summary>
        public string? SystemId { get; set; }        
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string BranchCode { get; set; }
        public string OuId { get; set; }
        public string OuName { get; set; }
        public string OrgLevelId { get; set; }
    }

    public class UserWithMgrDto : UserBaseDto
    {
        public string BranchCode { get; set; }
        public string UserKind { get; set; }
        public string OuId { get; set; }
        public string MgrId { get; set; }
        public string MgrName { get; set; }
        public string LastChanPswd { get; set; }
        public List<UserAppDto>? UserAppList { get; set; }
    }

    public class UserDetailDto //: UserWithMgrDto
    {
        /// <summary>使用者代號</summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>使用者名稱</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>身分證字號</summary>
        public string? PrsnId { get; set; } = string.Empty;

        /// <summary>原隸屬業務組別</summary>
        public string BranchCode { get; set; } = string.Empty;

        /// <summary>組織單位</summary>
        public string OuId { get; set; } = string.Empty;

        /// <summary>批核層級</summary>
        public string? ApproLevel { get; set; } = string.Empty;

        /// <summary>主管代碼</summary>
        public string? MgrId { get; set; } = string.Empty;

        /// <summary>使用者電子郵件</summary>
        public string? UserEmail { get; set; }
        /// <summary>使用者類別</summary>
        public string UserKind { get; set; } = string.Empty;

        /// <summary>離職日期</summary>          
        public string? LeaveDate { get; set; } = string.Empty;

        /// <summary>印表機group</summary>
        public string? PrinterGroup { get; set; } = string.Empty;
        /// <summary>使用者密碼(Base64)</summary>
        public string Password { get; set; } = string.Empty;

        public string LastChanPswd { get; set; } = string.Empty; //add
        /// <summary>須變更密碼</summary>
        public string ChgPswd { get; set; } = string.Empty;
        /// <summary>密碼對應的salt(Base64)</summary>
        public string PswdSalt { get; set; }
        /// <summary>公文卡憑證序號</summary>
        public string? PinCode { get; set; }

        /// <summary>
        /// 建立日期
        /// </summary>
        public string CreateDate { get; set; } = string.Empty;
        /// <summary>
        /// 建立人員
        /// </summary>
        public string CreateUser { get; set; } = string.Empty;

        /// <summary>異動日期</summary>
        public string TxtDate { get; set; } = string.Empty;

        /// <summary>異動人員</summary>
        public string TxtUser { get; set; } = string.Empty;

        /// <summary>填表人員</summary>
        public string ApplyUser { get; set; } = string.Empty;

        public List<UserAppDto>? UserAppList { get; set; }
    }

    /// <summary>
    /// 使用者支援分區別
    /// </summary>
    public class SupportBranchCode
    {
        /// <summary>
        /// 分區別代碼
        /// </summary>
        public string BranchCode { get; set; } = string.Empty;
        /// <summary>
        /// 支援起日
        /// </summary>
        public string SDate { get; set; } = string.Empty;
        /// <summary>
        /// 支援迄日
        /// </summary>
        public string EDate { get; set; } = string.Empty;
        /// <summary>
        /// 備註
        /// </summary>
        public string? UserDesc { get; set; }
    }
}