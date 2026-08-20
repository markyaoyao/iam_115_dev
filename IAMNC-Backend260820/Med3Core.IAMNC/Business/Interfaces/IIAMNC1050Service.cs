using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1050;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1050Service
    {
        Task<ApiResponseVM<IAMNC1050InitDataDto>> InitData(LoginContext loginContext);

        #region 基本CRUD操作
        Task<ApiResponseVM<bool>> InsertUser(SubmitUserQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> UpdateUser(SubmitUserQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> DeleteUser(string branchCode, string userId, LoginContext loginContext);
        Task<ApiResponseVM<object>> GetUsers(SearchUserQuery query, LoginContext loginContext);

        Task<ApiResponseVM<bool>> DeleteUserApp(List<SubmitDeleteUserApp> query, LoginContext loginContext);

        Task<ApiResponseVM<object>> GetUsersByAppId(SearchUserQuery query, LoginContext loginContext);
        Task<ApiResponseVM<UserDetailDto>> GetUserDetail(string branchCode, string userId);
        #endregion

        #region 密碼相關操作
        Task<ApiResponseVM<bool>> ResetPassword(PasswordResetQuery query, LoginContext loginContext);
        #endregion

        #region 驗證功能

        Task<ApiResponseVM<string>> ValidateMgrId(string branchCode, string mgrId);
        #endregion

        #region 匯入功能
        /// <summary>
        /// 使用者匯入
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        Task<ApiResponseVM<bool>> ImportUsers(IFormFile query, LoginContext loginContext);
        /// <summary>
        /// 使用者應用系統匯入
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        Task<ApiResponseVM<bool>> ImportUserApps(IFormFile query, LoginContext loginContext);
        #endregion

        #region 印表機

        /// <summary>
        /// 取得印表機API
        /// </summary>
        /// <returns></returns>
        Task<ApiResponseVM<List<PrinterDto>>> GetPrinterGroups(string branch_code);

        #endregion

        /// <summary>
        /// 組室別 API
        /// </summary>
        Task<ApiResponseVM<List<OptionDto>>> GetOrganization(string branchCode, string? ouId, string? ouName);
    }
}