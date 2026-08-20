using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Domain.Entity;
using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1060N01Repository
    {
        /// <summary>
        /// 取得功能別下拉選單
        /// </summary>
        Task<List<OptionDto>> GetFuncationIdList();

        /// <summary>
        /// 組織單位別下拉清單
        /// </summary>
        Task<List<OptionDto>> GetOuIDList(string branchCode);

        /// <summary>
        /// 查詢代理人設定基本資料
        /// </summary>
        Task<PagedEntityResult<QyeryResult1060Dto>> GetDelegateEntityList(IAMNC1060QueryDto QueryDto, LoginContext loginContext);

        /// <summary>
        /// 取得單筆代理人設定基本資料
        /// </summary>
        Task<QyeryResult1060Dto> GetDelegateDetail(string RowId);

        /// <summary>
        /// 確認代理人主表，這個代理人的代理期間是否有重疊
        /// </summary>
        Task<bool> CheckAgentDateOverLapping(string UserId, string AgentUser, string TypeId, string ValidSDate, string ValidEDate);

        /// <summary>
        /// 確認代理人主表有無資料
        /// </summary>
        Task<bool> CheckAgentExist(string RowId);

        /// <summary>
        /// 確認該代理人在 2000 未被使用
        /// </summary>
        Task<bool> CheckApplyFlowExist(string UserId, string ValidSDate, string ValidEDate);

        /// <summary>
        /// 取得資料庫中，現有的代理人資料，讓更新作業做比對
        /// </summary>
        Task<List<QyeryResult1060Dto>> GetInDbDelegateData(string RowId);

        /// <summary>
        /// 更新完成後，取得資料庫中，現有的代理人資料，回傳給前端
        /// </summary>
        Task<List<QyeryResult1060Dto>> GetInDbDelegateData2(string UserId, string AgentUser, string ValidSDate, string ValidEDate);

        /// <summary>
        /// 新增代理人
        /// </summary>
        Task<int> CreateDelegate(IAMNC1060AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更新代理人
        /// </summary>
        Task<int> UpdateDelegate(IAMNC1060UpdateDto UpDto, LoginContext loginContext);

        /// <summary>
        /// 更新代理人設定基本資料
        /// </summary>
        Task<int> UpdateDelegateTable(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext);

        /// <summary>
        /// 刪除代理人設定
        /// </summary>
        Task<int> DeleteDelegateTable(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext);

        /// <summary>
        /// 刪除代理人資料設定資本資料
        /// </summary>
        Task<int> DeleteDelegate(string RowId, LoginContext loginContext);

        /// <summary>
        /// 取得同單位+腳色權限為"IAM_EXM_A1"的使用者清單
        /// </summary>
        Task<PagedEntityResult<UserSameOuid1060Dto>> GetUsersAsync(IAMNC1060QueryUnitDto query);
    }
}
