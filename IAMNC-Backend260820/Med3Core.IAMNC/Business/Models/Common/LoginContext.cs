namespace Med3Core.IAMNC.Business.Models.Common
{
    /// <summary>
    /// 登入使用者上下文資訊
    /// </summary>
    public class LoginContext
    {
        /// <summary>
        /// 登入使用者代碼
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// 登入分區代碼
        /// </summary>
        public string BranchCode { get; set; } = string.Empty;

        //Todo: 新增業務執行單位
        /// <summary>
        /// 業務執行單位
        /// </summary>
        //public string OuId { get; set; } = string.Empty;

        /// <summary>
        /// 建構函式
        /// </summary>
        public LoginContext(string userId, string branchCode) //stirng ouId
        {
            UserId = userId;
            BranchCode = branchCode;
            //Todo: 新增業務執行單位
            //OuId = ouId;
        }

        // /// <summary>
        // /// 檢查是否為總局權限
        // /// </summary>
        // public bool IsHeadquarters => BranchCode == "0";

        // /// <summary>
        // /// 檢查是否為分局權限
        // /// </summary>
        // public bool IsBranch => !string.IsNullOrWhiteSpace(BranchCode) && BranchCode != "0";

        // /// <summary>
        // /// 取得用於 SQL 查詢的分區代碼
        // /// 總局回傳 null (查詢所有分區)，分局回傳實際代碼
        // /// </summary>
        // public string? GetQueryBranchCode()
        // {
        //     return IsHeadquarters ? null : BranchCode;
        // }
    }
}
