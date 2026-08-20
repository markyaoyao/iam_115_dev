using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1020N01Repository
    {
        Task<PagedEntityResult<FunEntity>> GetFunctions(FunctionSearchQuery query);
        Task<FunEntity> GetFunctionDetail(string systemId, string functionId);
        Task<IEnumerable<FunBtnEntity>> GetFunctionButtons(string systemId, string functionId);

        Task<bool> CheckFunBtnExists(string systemId, string functionId, string btnId);

        Task<string> GetParentFunctionName(string systemId, string parentFunctionId);
        Task<bool> CreateFunction(FunEntity entity, string loginUserId);
        Task<bool> UpdateFunction(FunEntity updateEntity, List<FunBtnEntity>? buttons, string loginUserId);
        Task<bool> DeleteAllRelativeFunctions(string systemId, List<string> functionIds, string loginUserId);
        Task<IEnumerable<FunEntity>> CheckBeforeDelete(string systemId, string functionId);
        Task<FunEntity?> CheckParentFunctionExists(string systemId, string parentFunctionId);
        Task<bool> CheckFunExists(string systemId, string functionId);
        Task<IEnumerable<FunEntity>> GetFunctionHierarchyData(string systemId);
        Task<IEnumerable<FunEntity>> GetFirstFolderOptions(string systemId);
        Task<IEnumerable<FunEntity>> GetProgramPaths(string systemId);
        Task<IEnumerable<RoleByFunctionEntity>> GetRolesByFunction(string systemId, string functionId);

        // ===== 以下維持讀寫舊表 IAMNO_FUNCTION，僅供 S04 CSV 匯入使用 =====
        // TODO(待確認#7)：S04 匯入是否納入本次遷移範圍，定案後一併改寫
        Task<IEnumerable<FunctionEntity>> GetFunctionsBySystem(string systemId);
        Task<bool> BatchInsertFunctions(List<FunctionEntity> functions);

        #region CSV 批次匯入操作
        Task<bool> ImportFunFromCSV(List<FunEntity> importList, LoginContext loginContext);

        Task<bool> InsertFunList(OracleConnection connection, OracleTransaction transaction, List<FunEntity> AddFunDto, LoginContext loginContext);

        Task<bool> InsertFunLogList(OracleConnection connection, OracleTransaction transaction, List<FunEntity> AddFunDto, LoginContext loginContext, string Acton);

        Task<bool> ImportFunBtnFromCSV(List<FunBtnEntity> importList, LoginContext loginContext);

        Task<bool> InsertFunBtnList(OracleConnection connection, OracleTransaction transaction, List<FunBtnEntity> AddDto, LoginContext loginContext);

        Task<bool> InsertFunBtnLogList(OracleConnection connection, OracleTransaction transaction, List<FunBtnEntity> AddDto, LoginContext loginContext, string Acton);
        #endregion


    }
}
