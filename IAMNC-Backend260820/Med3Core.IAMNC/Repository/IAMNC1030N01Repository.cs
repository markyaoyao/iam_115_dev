using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMI1030;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1030;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC1030N01 角色管理資料庫存取層
    /// </summary>
    /// <remarks>
    /// 此Repository負責處理角色資料管理相關的資料庫操作，包含：
    /// 1. 角色資料的查詢、新增、修改、刪除
    /// 2. 角色功能權限關聯查詢與管理
    /// 3. 角色使用者關聯查詢與管理
    /// 4. 權屬單位資料查詢
    /// 5. 資料驗證與重複性檢查
    /// </remarks>
    public class IAMNC1030N01Repository : IIAMNC1030N01Repository
    {

        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1030N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OracleDbService");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="logger">日誌記錄器</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助工具</param>
        /// <param name="entityHelper">字典轉實體輔助工具</param>
        public IAMNC1030N01Repository(
            ILogger<IAMNC1030N01Repository> logger,
            IOracleTracingHelper oracleTraceHelper,
            IDateExtentions dateExtentions,
            IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
            _entityHelper = entityHelper;
        }

        #region 角色 CRUD
        /// <summary>
        /// SQL-015: 查詢角色清單 (含分頁)
        /// </summary>
        public async Task<PagedEntityResult<QyeryResult1030Dto>> QueryRoles(RoleSearchQuery query, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-QueryRoles");
            using (ScopeContext.PushProperty("QueryRoles", "查詢角色清單"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT a.AP_ID as ApId ");
                    sql.AppendLine("     , a.ROLE_TYPE as RoleType ");
                    sql.AppendLine("     , a.ROLE_ID as RoleId ");
                    sql.AppendLine("     , a.ROLE_NAME as RoleName ");
                    sql.AppendLine("     , a.ROLE_DESC as RoleDesc ");
                    sql.AppendLine("     , a.BRANCH_CODE as BranchCode ");
                    sql.AppendLine("     , a.OU_ID as OuId ");
                    sql.AppendLine("     , a.CREATE_USER as CreateUserId ");
                    sql.AppendLine("     , b.user_name as CreateUserName ");
                    sql.AppendLine("     , a.CREATE_DATE as CreateDate ");
                    sql.AppendLine("     , a.TXT_USER as TxtUserId ");
                    sql.AppendLine("     , c.user_name as TxtUserName ");
                    sql.AppendLine("     , a.TXT_DATE as TxtDate ");
                    sql.AppendLine("     , COUNT(*) OVER() AS TOTAL_COUNT ");
                    sql.AppendLine("  FROM IAMCO_ROLE a ");
                    sql.AppendLine(" left join IAMCO_USER b on a.create_user = b.user_id ");
                    sql.AppendLine(" left join IAMCO_USER c on a.TXT_USER = c.user_id ");
                    sql.AppendLine(" WHERE a.AP_ID = :apId");
                    sql.AppendLine("   AND a.BRANCH_CODE = :branchCode");
                    sql.AppendLine("   AND (:roleType IS NULL OR a.ROLE_TYPE = :roleType) ");
                    sql.AppendLine("   AND (:roleId IS NULL OR UPPER(a.ROLE_ID) LIKE '%' || UPPER(:roleId) || '%') ");
                    sql.AppendLine("   AND (:roleName IS NULL OR a.ROLE_NAME LIKE '%' || :roleName || '%') ");
                    sql.AppendLine(" ORDER BY a.AP_ID, a.ROLE_TYPE, a.ROLE_ID ");
                    sql.AppendLine("OFFSET (:pageIndex - 1) * :pageSize ROWS ");
                    sql.AppendLine(" FETCH NEXT :pageSize ROWS ONLY ");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("apId", query.ApId),
                        new OracleParameter("branchCode", loginContext.BranchCode),
                        new OracleParameter("roleType", query.RoleType),
                        new OracleParameter("roleId", query.RoleId),
                        new OracleParameter("roleName", query.RoleName),
                        new OracleParameter("pageIndex", query.PageIndex),
                        new OracleParameter("pageSize", query.PageSize)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "QueryRoles");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var roles = dictList
                        .Select(dict => _entityHelper.Convert<QyeryResult1030Dto>(dict))
                        .ToList();

                    var resultList = roles
                                        .Select(g => new QyeryResult1030Dto
                                        {
                                            ApId = g.ApId,
                                            RoleId = g.RoleId,
                                            RoleName = g.RoleName,
                                            RoleType = g.RoleType,
                                            RoleDesc = g.RoleDesc,
                                            BranchCode = g.BranchCode,
                                            OuId = g.OuId,
                                            CreateDate = _dateExtentions.ConvertToROCDateString(g.CreateDate) ?? string.Empty,
                                            CreateUserId = g.CreateUserId,
                                            CreateUserName = g.CreateUserName,
                                            TxtDate = _dateExtentions.ConvertToROCDateString(g.TxtDate) ?? string.Empty,
                                            TxtUserId = g.TxtUserId,
                                            TxtUserName = g.TxtUserName,
                                        })
                                        .ToList();

                    return new PagedEntityResult<QyeryResult1030Dto>
                    {
                        TotalCount = totalCount,
                        Entity = resultList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"QueryRoles 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        ///  取得單筆角色明細資料
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="ouId">組室別</param>
        /// <param name="roleType">角色類型</param>
        public async Task<QyeryResult1030Dto> GetRoleById(string apId, string roleId, string ouId, string roleType)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleById");
            using (ScopeContext.PushProperty("GetRoleById", "單筆查詢角色"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT a.AP_ID as ApId ");
                    sql.AppendLine("     , a.ROLE_TYPE as RoleType ");
                    sql.AppendLine("     , a.ROLE_ID as RoleId ");
                    sql.AppendLine("     , a.ROLE_NAME as RoleName ");
                    sql.AppendLine("     , a.ROLE_DESC as RoleDesc ");
                    sql.AppendLine("     , a.BRANCH_CODE as BranchCode ");
                    sql.AppendLine("     , a.OU_ID as OuId ");
                    sql.AppendLine("     , a.CREATE_USER as CreateUserId ");
                    sql.AppendLine("     , b.user_name as CreateUserName ");
                    sql.AppendLine("     , a.CREATE_DATE as CreateDate ");
                    sql.AppendLine("     , a.TXT_USER as TxtUserId ");
                    sql.AppendLine("     , c.user_name as TxtUserName ");
                    sql.AppendLine("     , a.TXT_DATE as TxtDate ");
                    sql.AppendLine("  FROM IAMCO_ROLE a ");
                    sql.AppendLine(" left join IAMCO_USER b on a.create_user = b.user_id ");
                    sql.AppendLine(" left join IAMCO_USER c on a.TXT_USER = c.user_id ");
                    sql.AppendLine(" WHERE a.AP_ID = :apId");
                    sql.AppendLine("   AND a.ROLE_ID = :roleId");
                    sql.AppendLine("   AND a.OU_ID = :ouId");
                    sql.AppendLine("   AND a.ROLE_TYPE = :roleType");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("apId", apId),
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("ouId", ouId),
                        new OracleParameter("roleType", roleType),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(), parameters, _nLogger, "GetRoleById");

                    var entity = dictList
                                .Select(dict => _entityHelper.Convert<QyeryResult1030Dto>(dict))
                                .FirstOrDefault();

                    if (entity == null)
                    {
                        return new QyeryResult1030Dto();
                    }

                    return new QyeryResult1030Dto
                    {
                        ApId = entity.ApId,
                        RoleId = entity.RoleId,
                        RoleName = entity.RoleName,
                        RoleType = entity.RoleType,
                        RoleDesc = entity.RoleDesc,
                        BranchCode = entity.BranchCode,
                        OuId = entity.OuId,
                        CreateDate = _dateExtentions.ConvertToROCDateString(entity.CreateDate),
                        CreateUserId = entity.CreateUserId,
                        CreateUserName = entity.CreateUserName,
                        TxtDate = _dateExtentions.ConvertToROCDateString(entity.TxtDate) ?? string.Empty,
                        TxtUserId = entity.TxtUserId,
                        TxtUserName = entity.TxtUserName,
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRoleById 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        ///  檢查角色是否存在
        /// </summary>
        public async Task<bool> CheckRoleExists(string apId, string roleId, string ouId, string roleType)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckRoleExists");
            using (ScopeContext.PushProperty("CheckRoleExists", "確認角色是否存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                           @" SELECT COUNT(1) 
                                FROM IAMCO_ROLE
                               WHERE AP_ID = :apId
                                 AND ROLE_ID = :RoleId
                                 AND OU_ID = :OuId
                                 AND ROLE_TYPE = :ROLE_TYPE",
                            new[] { new OracleParameter("apId", apId),
                                    new OracleParameter("RoleId", roleId),
                                    new OracleParameter("OuId", ouId),
                                    new OracleParameter("ROLE_TYPE", roleType)});

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckRoleExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增角色
        /// </summary>
        public async Task<int> CreateRole(IAMNC1030AddDto AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateRole");
            using (ScopeContext.PushProperty("CreateRole", "新增角色"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertRole(conn, tran, AddDto, loginContext);

                        // 寫入LOG表
                        await InsertRoleLog(conn, tran, AddDto, loginContext, "I");
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"新增角色失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新角色
        /// </summary>
        public async Task<int> UpdateRole(IAMNC1030AddDto EditDto, IAMNC1030AddDto OldDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateRole");
            using (ScopeContext.PushProperty("UpdateRole", "更新角色"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入LOG表
                        await InsertRoleLog(conn, tran, OldDto, loginContext, "U");

                        // 更新主表
                        await UpdateRole(conn, tran, EditDto, loginContext);

                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"更新角色失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL-003: 新增角色
        /// </summary>
        public async Task<bool> InsertRole(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRole");
            using (ScopeContext.PushProperty("InsertRole", "新增角色"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("INSERT INTO IAMCO_ROLE (");
                    sql.AppendLine("            AP_ID");
                    sql.AppendLine("          , ROLE_ID");
                    sql.AppendLine("          , ROLE_NAME");
                    sql.AppendLine("          , ROLE_TYPE");
                    sql.AppendLine("          , BRANCH_CODE");
                    sql.AppendLine("          , OU_ID");
                    sql.AppendLine("          , ROLE_DESC");
                    sql.AppendLine("          , CREATE_USER");
                    sql.AppendLine("          , CREATE_DATE");
                    sql.AppendLine("          , TXT_USER");
                    sql.AppendLine("          , TXT_DATE");
                    sql.AppendLine(") VALUES (");
                    sql.AppendLine("            :AP_ID");
                    sql.AppendLine("          , :ROLE_ID");
                    sql.AppendLine("          , :ROLE_NAME");
                    sql.AppendLine("          , :ROLE_TYPE");
                    sql.AppendLine("          , :BRANCH_CODE");
                    sql.AppendLine("          , :OU_ID");
                    sql.AppendLine("          , :ROLE_DESC");
                    sql.AppendLine("          , :CREATE_USER");
                    sql.AppendLine("          , SYSDATE");
                    sql.AppendLine("          , :CREATE_USER");
                    sql.AppendLine("          , SYSDATE");
                    sql.AppendLine(")");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("AP_ID", role.ApId),
                        new OracleParameter("ROLE_ID", role.RoleId),
                        new OracleParameter("ROLE_NAME", role.RoleName ?? (object)DBNull.Value),
                        new OracleParameter("ROLE_TYPE", role.RoleType),
                        new OracleParameter("BRANCH_CODE", role.BranchCode ?? (object)DBNull.Value),
                        new OracleParameter("OU_ID", role.OuId ?? (object)DBNull.Value),
                        new OracleParameter("ROLE_DESC", role.RoleDesc ?? (object)DBNull.Value),
                        new OracleParameter("CREATE_USER", loginContext.UserId),
                    };

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(
                        sql.ToString(), parameters, _nLogger, "InsertRole");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertRole 新增角色失敗 - AP_ID: {role.ApId}, RoleId: {role.RoleId}, Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
      
        /// <summary>
        /// SQL-006: 更新角色
        /// </summary>
        public async Task<bool> UpdateRole(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto EditDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateRole");
            using (ScopeContext.PushProperty("UpdateRole", "更新角色"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("UPDATE IAMCO_ROLE");
                    sql.AppendLine("   SET ROLE_NAME = :roleName");
                    sql.AppendLine("     , ROLE_DESC = :roleDesc");
                    sql.AppendLine("     , BRANCH_CODE = :branchCode");
                    sql.AppendLine("     , TXT_USER = :txtUser");
                    sql.AppendLine("     , TXT_DATE = SYSDATE");
                    sql.AppendLine(" WHERE AP_ID = :apId");
                    sql.AppendLine("   AND ROLE_ID = :roleId");
                    sql.AppendLine("   AND ROLE_TYPE = :roleType");
                    sql.AppendLine("   AND OU_ID = :ouId");

                    var parameters = new List<OracleParameter>
                    {   
                        new OracleParameter("roleName", EditDto.RoleName),
                        new OracleParameter("roleDesc", EditDto.RoleDesc ?? (object)DBNull.Value),
                        new OracleParameter("branchCode", EditDto.BranchCode ?? (object)DBNull.Value),
                        new OracleParameter("txtUser", loginContext.UserId ?? (object)DBNull.Value),
                        new OracleParameter("apId", EditDto.ApId),
                        new OracleParameter("roleId", EditDto.RoleId),
                        new OracleParameter("roleType", EditDto.RoleType),
                        new OracleParameter("ouId", EditDto.OuId ?? (object)DBNull.Value),
                    };

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(sql.ToString(), parameters, _nLogger, "UpdateRole");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateRole 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #endregion

        #region 角色刪除相關
        /// <summary>
        /// 查詢使用者角色對照數量
        /// </summary>
        public async Task<int> GetUserRoleCount(string apId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserRoleCount");
            using (ScopeContext.PushProperty("GetUserRoleCount", "查詢使用者角色對照數量"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT Count(*) AS CNT");
                    sql.AppendLine("  FROM IAMCO_USER_ROLE");
                    sql.AppendLine(" WHERE ROLE_ID = :roleId");
                    sql.AppendLine("   AND AP_ID = :apId");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("apId", apId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(), parameters, _nLogger, "GetUserRoleCount");

                    return Convert.ToInt32(dictList.FirstOrDefault()?["CNT"] ?? 0);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetUserRoleCount 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色及相關資料
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="ouId">組織代碼</param>
        /// <param name="roleType">角色類型</param>
        /// <returns></returns>
        public async Task<bool> DeleteRelatedRoleData(string apId, string roleId, string ouId, string roleType, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRelatedRoleData");
            using (ScopeContext.PushProperty("DeleteRelatedRoleData", "刪除角色及相關資料"))
            {
                try
                {
                    var logData = new IAMNC1030AddDto() 
                    { 
                         ApId = apId,
                         OuId = ouId,
                         RoleId = roleId,
                         RoleType = roleType,
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 先記錄 LOG 表
                        await InsertRoleLog(conn, tran, logData, loginContext, "D");
                        await InsertUserRoleLog(conn, tran, logData, loginContext, "D");
                        await InsertRoleFunctionsLog(conn, tran, logData, loginContext, "D");
                        await InsertRoleFunctionsBtnLog(conn, tran, logData, loginContext, "D");
                        await InsertRoleFunctionsDataLog(conn, tran, logData, loginContext, "D");

                        await DeleteRole(conn, tran, logData, loginContext);
                        await DeleteUserRoles(conn, tran, logData);
                        await DeleteRoleFunctions(conn, tran, logData);
                        await DeleteRoleFunctionsBtn(conn, tran, logData);
                        await DeleteRoleFunctionsData(conn, tran, logData);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"DeleteRelatedRoleData 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="role"></param>
        /// <param name="loginContext"></param>
        private async Task DeleteRole(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRole");
            using (ScopeContext.PushProperty("DeleteRole", "刪除角色"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("DELETE FROM IAMCO_ROLE");
                    sql.AppendLine(" WHERE AP_ID = :ApId");
                    sql.AppendLine("   AND ROLE_ID = :RoleId AND ROLE_TYPE = :RoleType AND OU_ID = :OuId");

                    var result = await connection.ExecuteAsync(
                        sql.ToString(),
                        new
                        {
                            ApId = role.ApId,
                            RoleId = role.RoleId,
                            RoleType = role.RoleType,
                            OuId = role.OuId
                        },
                        transaction: transaction
                    );

                    _logger.LogInformation($"刪除角色成功，影響筆數：{result}");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除角色失敗 Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL-011: 刪除角色功能對照
        /// </summary>
        private async Task DeleteRoleFunctions(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctions");
            using (ScopeContext.PushProperty("DeleteRoleFunctions", "刪除角色與功能對照"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("DELETE FROM IAMCO_ROLE_FUN");
                    sql.AppendLine(" WHERE AP_ID = :ApId");
                    sql.AppendLine("   AND ROLE_ID = :RoleId");
                    sql.AppendLine("   AND ROLE_TYPE = :RoleType");
                    sql.AppendLine("   AND OU_ID = :OuId");

                    var result = await connection.ExecuteAsync(
                        sql.ToString(),
                        new
                        {
                            ApId = role.ApId,
                            RoleId = role.RoleId,
                            RoleType = role.RoleType,
                            OuId = role.OuId,
                        },
                        transaction: transaction
                    );

                    _logger.LogInformation($"刪除角色功能對照成功，影響筆數：{result}");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除角色功能對照失敗 Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL-012: 刪除使用者角色對照
        /// </summary>
        private async Task DeleteUserRoles(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUserRoles");
            using (ScopeContext.PushProperty("DeleteUserRoles", "刪除使用者角色對照"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("DELETE FROM IAMCO_USER_ROLE");
                    sql.AppendLine(" WHERE AP_ID = :ApId");
                    sql.AppendLine("   AND ROLE_ID = :RoleId");
                    sql.AppendLine("   AND OU_ID = :OuId");
                    sql.AppendLine("   AND BRANCH_CODE = :BrachCode");

                    var result = await connection.ExecuteAsync(
                        sql.ToString(),
                        new
                        {
                            ApId = role.ApId,
                            RoleId = role.RoleId,
                            OuId = role.OuId,
                            BrachCode = role.BranchCode,
                        },
                        transaction: transaction
                    );

                    _logger.LogInformation($"刪除使用者角色對照成功，影響筆數：{result}");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除使用者角色對照失敗 Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色功能按鍵
        /// </summary>
        private async Task DeleteRoleFunctionsBtn(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctionsBtn");
            using (ScopeContext.PushProperty("DeleteRoleFunctionsBtn", "刪除角色功能按鍵"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("DELETE FROM IAMCO_ROLE_FUN_BTN");
                    sql.AppendLine(" WHERE AP_ID = :ApId");
                    sql.AppendLine("   AND ROLE_ID = :RoleId");
                    sql.AppendLine("   AND ROLE_TYPE = :RoleType");
                    sql.AppendLine("   AND OU_ID = :OuId");

                    var result = await connection.ExecuteAsync(
                        sql.ToString(),
                        new
                        {
                            ApId = role.ApId,
                            RoleId = role.RoleId,
                            RoleType = role.RoleType,
                            OuId = role.OuId,
                        },
                        transaction: transaction
                    );

                    _logger.LogInformation($"刪除角色功能成功，影響筆數：{result}");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除角色功能失敗 Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色功能資料權限
        /// </summary>
        private async Task DeleteRoleFunctionsData(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctionsData");
            using (ScopeContext.PushProperty("DeleteRoleFunctionsData", "刪除角色功能資料權限"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("DELETE FROM IAMCO_ROLE_FUN_DATA");
                    sql.AppendLine(" WHERE AP_ID = :ApId");
                    sql.AppendLine("   AND ROLE_ID = :RoleId");
                    sql.AppendLine("   AND ROLE_TYPE = :RoleType");
                    sql.AppendLine("   AND OU_ID = :OuId");

                    var result = await connection.ExecuteAsync(
                        sql.ToString(),
                        new
                        {
                            ApId = role.ApId,
                            RoleId = role.RoleId,
                            RoleType = role.RoleType,
                            OuId = role.OuId,
                        },
                        transaction: transaction
                    );

                    _logger.LogInformation($"刪除角色功能資料權限成功，影響筆數：{result}");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除角色功能資料權限失敗 Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        #endregion

        #region 批次匯入角色

        /// <summary>
        /// 批次匯入角色
        /// 對應 VB: IAMI1030IMPORT
        /// 參考 IAMNC1031: ImportRoleFunctions
        /// </summary>
        /// <param name="importList">匯入資料清單</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="loginUserId">登入使用者代碼</param>
        /// <param name="branchCode">分區代碼</param>
        /// <returns>實際處理筆數，-1 表示失敗</returns>
        public async Task<bool> ImportRoles(List<ImportRoleRowDto> importList, ImportRoleQuery query, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ImportRoles");
            using (ScopeContext.PushProperty("ImportRoles", "批次匯入角色"))
            {
                try
                {
                    _nLogger.Info("開始批次匯入角色，資料筆數={Count}", importList.Count);

                    var addDtos = importList
                                .Select(x => new IAMNC1030AddDto
                                {
                                    ApId = x.ApId,
                                    RoleId = x.RoleId,
                                    RoleName = x.RoleName,
                                    RoleDesc = x.RoleDesc,
                                    RoleType = query.RoleType,
                                    OuId = query.OuId,
                                    BranchCode = loginContext.BranchCode
                                })
                                .ToList();


                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertRoleList(conn, tran, addDtos, loginContext);

                        // 寫入LOG表
                        await InsertRoleLogList(conn, tran, addDtos, loginContext, "I");
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, "批次匯入角色失敗 Message:{Message}, Inner:{InnerException}", ex.ToString(), ex.InnerException);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增角色
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="role"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<bool> InsertRoleList(OracleConnection connection, OracleTransaction transaction, List<IAMNC1030AddDto> role, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleList");
            using (ScopeContext.PushProperty("InsertRoleList", "批次新增角色"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("INSERT INTO IAMCO_ROLE (");
                    sql.AppendLine("            AP_ID");
                    sql.AppendLine("          , ROLE_ID");
                    sql.AppendLine("          , ROLE_NAME");
                    sql.AppendLine("          , ROLE_TYPE");
                    sql.AppendLine("          , BRANCH_CODE");
                    sql.AppendLine("          , OU_ID");
                    sql.AppendLine("          , ROLE_DESC");
                    sql.AppendLine("          , CREATE_USER");
                    sql.AppendLine("          , CREATE_DATE");
                    sql.AppendLine("          , TXT_USER");
                    sql.AppendLine("          , TXT_DATE");
                    sql.AppendLine(") VALUES (");
                    sql.AppendLine("            :AP_ID");
                    sql.AppendLine("          , :ROLE_ID");
                    sql.AppendLine("          , :ROLE_NAME");
                    sql.AppendLine("          , :ROLE_TYPE");
                    sql.AppendLine("          , :BRANCH_CODE");
                    sql.AppendLine("          , :OU_ID");
                    sql.AppendLine("          , :ROLE_DESC");
                    sql.AppendLine("          , :CREATE_USER");
                    sql.AppendLine("          , SYSDATE");
                    sql.AppendLine("          , :CREATE_USER");
                    sql.AppendLine("          , SYSDATE");
                    sql.AppendLine(")");

                    using (var cmd = new OracleCommand(sql.ToString(), connection))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;
                        cmd.ArrayBindCount = role.Count;

                        cmd.Parameters.Add("AP_ID", OracleDbType.Varchar2, role.Select(x => x.ApId).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, role.Select(x => x.RoleId).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("ROLE_NAME", OracleDbType.Varchar2, role.Select(x => x.RoleName ?? (object)DBNull.Value).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("ROLE_TYPE", OracleDbType.Varchar2, role.Select(x => x.RoleType).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("BRANCH_CODE", OracleDbType.Varchar2, role.Select(x => x.BranchCode ?? (object)DBNull.Value).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("OU_ID", OracleDbType.Varchar2, role.Select(x => x.OuId ?? (object)DBNull.Value).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("ROLE_DESC", OracleDbType.Varchar2, role.Select(x => x.RoleDesc ?? (object)DBNull.Value).ToArray(), ParameterDirection.Input);
                        cmd.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId ?? (object)DBNull.Value, role.Count).ToArray(), ParameterDirection.Input);

                        await cmd.ExecuteNonQueryAsync();
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertRoleList 批次新增角色失敗, Message:{ex.Message}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增角色主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        public async Task<bool> InsertRoleLogList(OracleConnection connection, OracleTransaction transaction, List<IAMNC1030AddDto> AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_ROLE_LOG
                            (
                                  AP_ID
                                , ROLE_ID
                                , ROLE_NAME
                                , ROLE_TYPE
                                , BRANCH_CODE
                                , OU_ID
                                , ROLE_DESC
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  AP_ID
                                , ROLE_ID
                                , ROLE_NAME
                                , ROLE_TYPE
                                , BRANCH_CODE
                                , OU_ID
                                , ROLE_DESC
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_ROLE
                            WHERE AP_ID = :AP_ID AND ROLE_ID = :ROLE_ID AND ROLE_TYPE = :ROLE_TYPE AND OU_ID = :OU_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;
                    command.ArrayBindCount = AddDto.Count;

                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.Select(d => d.ApId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.Select(d => d.RoleId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("ROLE_TYPE", OracleDbType.Varchar2, AddDto.Select(d => d.RoleType).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, AddDto.Select(d => d.OuId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Enumerable.Repeat(Acton, AddDto.Count).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input));

                    await command.ExecuteNonQueryAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserRoleLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        #endregion

        #region 驗證方法

        /// <summary>
        /// SQL-026: 檢查角色代號是否存在 (用於匯入驗證)
        /// </summary>
        public async Task<bool> ValidateRoleExists(string systemId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ValidateRoleExists");
            using (ScopeContext.PushProperty("ValidateRoleExists", "檢查角色代號是否存在"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT 1");
                    sql.AppendLine("  FROM IAMNO_ROLE");
                    sql.AppendLine(" WHERE SYSTEM_CODE = :systemId");
                    sql.AppendLine("   AND ROLE_ID = :roleId");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("systemId", systemId),
                        new OracleParameter("roleId", roleId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(), parameters, _nLogger, "ValidateRoleExists");

                    return dictList.Any();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"GetUnits 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL-027: 檢查權屬單位是否存在 (用於匯入驗證)
        /// </summary>
        public async Task<bool> ValidateUnitExists(string branchCode, string mgrOuId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ValidateUnitExists");
            using (ScopeContext.PushProperty("ValidateUnitExists", "檢查權屬單位是否存在"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT 1");
                    sql.AppendLine("  FROM IAMNO_UNIT");
                    sql.AppendLine(" WHERE BRANCH_CODE = :loginBranchCode");
                    sql.AppendLine("   AND OU_ID = :mgrOuId");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("loginBranchCode", branchCode),
                        new OracleParameter("mgrOuId", mgrOuId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(), parameters, _nLogger, "ValidateUnitExists");

                    return dictList.Any();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"ValidateUnitExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #endregion

        #region 對應人員查詢
        /// <summary>
        /// 查詢角色對應人員清單
        /// </summary>
        /// <param name="apId">系統代號 (SYSTEM_CODE)</param>
        /// <param name="ouId">科別 (OU_ID)</param>
        /// <param name="roleId">角色代號 (ROLE_ID)</param>
        /// <param name="roleType">角色類型 (ROLE_TYPE)</param>
        /// <param name="loginContext">登入者上下文資訊 (包含使用者代碼與分區代碼)</param>
        /// <returns>角色對應的使用者清單，包含組織代號(OU_ID)、使用者代號(USER_ID)、使用者名稱(USER_NAME)</returns>        
        public async Task<IEnumerable<BaseRoleDto>> GetRoleUsersMapping(RoleSearchQuery query, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleUsersMapping");
            using (ScopeContext.PushProperty("GetRoleUsersMapping", "查詢角色對應人員清單"))
            {
                #region SQL
                /*
                select 
                     c.user_id
                    ,c.user_name
                    ,a.role_id
                    ,b.role_name
                    ,c.ou_id
                from IAMCO_USER_ROLE a
                join IAMCO_ROLE b on a.role_id = b.role_id
                join IAMCO_USER c on a.user_id = c.user_id
                WHERE B.AP_ID = 'IAM'
                  AND  B.OU_ID = 'BSL0D'
                  AND  B.ROLE_ID = 'IAM_BASE'
                  AND  B.ROLE_TYPE = '1'
                order by c.user_id
                 */
                #endregion

                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT c.user_id as UserId ");
                    sql.AppendLine("     , c.user_name as UserName ");
                    sql.AppendLine("     , a.role_id as RoleId ");
                    sql.AppendLine("     , b.role_name as RoleName ");
                    sql.AppendLine("     , c.ou_id as OuId ");
                    sql.AppendLine(" from IAMCO_USER_ROLE a ");
                    sql.AppendLine(" join IAMCO_ROLE b on a.role_id = b.role_id ");
                    sql.AppendLine(" join IAMCO_USER c on a.user_id = c.user_id ");
                    sql.AppendLine(" WHERE B.AP_ID = :apId ");
                    sql.AppendLine("  AND  B.OU_ID = :ouId ");
                    sql.AppendLine("  AND  B.ROLE_ID = :roleId ");
                    sql.AppendLine("  AND  B.ROLE_TYPE = :roleType ");
                    sql.AppendLine("  order by c.user_id ");
                    sql.AppendLine(" OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY");

                    int offset = (query.PageIndex - 1) * query.PageSize;
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("apId", query.ApId),
                        new OracleParameter("ouId", query.OuId),
                        new OracleParameter("roleId", query.RoleId),
                        new OracleParameter("roleType", query.RoleType),
                        new OracleParameter("offset", offset),
                        new OracleParameter("pageSize", query.PageSize),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(), parameters, _nLogger, "GetRoleUsersMapping");

                    var entityList = dictList
                                 .Select(dict => _entityHelper.Convert<BaseRoleDto>(dict))
                                 .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRoleUsersMapping 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        #endregion


        #region 寫 LOG
        /// <summary>
        /// 角色主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertRoleLog(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_ROLE_LOG
                            (
                                  AP_ID
                                , ROLE_ID
                                , ROLE_NAME
                                , ROLE_TYPE
                                , BRANCH_CODE
                                , OU_ID
                                , ROLE_DESC
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  AP_ID
                                , ROLE_ID
                                , ROLE_NAME
                                , ROLE_TYPE
                                , BRANCH_CODE
                                , OU_ID
                                , ROLE_DESC
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_ROLE
                            WHERE AP_ID = :AP_ID AND ROLE_ID = :ROLE_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;

                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.ApId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.RoleId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserRoleLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 使用者角色主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertUserRoleLog(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_USER_ROLE_LOG
                            (
                                  USER_ID
                                , ROLE_ID
                                , AP_ID
                                , BRANCH_CODE
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  USER_ID
                                , ROLE_ID
                                , AP_ID
                                , BRANCH_CODE
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_USER_ROLE
                            WHERE AP_ID = :AP_ID AND ROLE_ID = :ROLE_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;

                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.ApId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.RoleId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserRoleLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 角色對應程式功能主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertRoleFunctionsLog(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_ROLE_FUN_LOG
                            (
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_ROLE_FUN
                            WHERE AP_ID = :AP_ID AND ROLE_ID = :ROLE_ID ";
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;
                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.ApId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.RoleId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertRoleFunctionsLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 程式功能對應按鈕主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertRoleFunctionsBtnLog(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_ROLE_FUN_BTN_LOG
                            (
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , BTN_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , BTN_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_ROLE_FUN_BTN
                            WHERE AP_ID = :AP_ID AND ROLE_ID = :ROLE_ID AND OU_ID = :OU_ID ";
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;
                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.ApId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.RoleId, ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, AddDto.OuId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertRoleFunctionsLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 角色功能資料權限主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertRoleFunctionsDataLog(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_ROLE_FUN_DATA_LOG
                            (
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , SUB_SYS
                                , DATA_TYPE
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  AP_ID
                                , ROLE_ID
                                , FUN_ID
                                , ROLE_TYPE
                                , OU_ID
                                , SUB_SYS
                                , DATA_TYPE
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_ROLE_FUN_DATA
                            WHERE AP_ID = :AP_ID AND ROLE_TYPE = :ROLE_TYPE AND ROLE_ID = :ROLE_ID AND OU_ID = :OU_ID ";
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;
                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddDto.ApId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_ID", OracleDbType.Varchar2, AddDto.RoleId, ParameterDirection.Input);
                    command.Parameters.Add("ROLE_TYPE", OracleDbType.Varchar2, AddDto.RoleType, ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, AddDto.OuId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertRoleFunctionsDataLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }
        #endregion
    }
}
