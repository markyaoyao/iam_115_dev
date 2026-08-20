using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC1040N01Repository : IIAMNC1040N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1040N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1040N01Repository(ILogger<IAMNC1040N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 確認組室別代碼是否已存在
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <returns></returns>
        public async Task<bool> CheckOuIdExists(string branchCode, string ouId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckOuIdExists");
            using (ScopeContext.PushProperty("CheckOuIdExists", "確認組室別代碼是否已存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMCO_UNIT WHERE BRANCH_CODE = :branchCode AND OU_ID = :ouId",
                            new[] {
                               new OracleParameter("branchCode", branchCode),
                               new OracleParameter("ouId", ouId)
                            });

                    _nLogger.Info("CheckOuIdExists 執行完成, ouId: {0}, 存在: {1}",
                     ouId, result != null && Convert.ToInt32(result) > 0);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckOuIdExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 讀取組室別基本資訊
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="ouName">組室別名稱</param>
        /// <param name="pageIndex">目前所在頁面，初次呼叫預設為1</param>
        /// <param name="pageSize">分頁筆數</param>
        /// <returns></returns>
        public async Task<PagedEntityResult<OrganizationEntity>> GetOrganizationInfo(string branchCode, string? ouId, string? ouName, int pageIndex, int pageSize)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetOrganizationInfo");
            using (ScopeContext.PushProperty("GetOrganizationInfo", "讀取組室別基本資訊"))
            {
                try
                {
                    //底下因志敏修改欄位先遮蔽
                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT A.BRANCH_CODE");
                    sb.AppendLine("     , A.OU_ID");
                    sb.AppendLine("     , A.OU_NAME");
                    sb.AppendLine("     , A.OU_KIND");
                    sb.AppendLine("     , A.FSTART");
                    sb.AppendLine("     , A.CREATE_DATE");
                    sb.AppendLine("     , CASE WHEN B.USER_NAME IS NOT NULL THEN A.CREATE_USER || '-' || B.USER_NAME  ");
                    sb.AppendLine("       ELSE A.CREATE_USER  END AS CREATE_USER ");
                    sb.AppendLine("     , A.TXT_DATE");
                    sb.AppendLine("     , A.TXT_USER");
                    sb.AppendLine("     , CASE WHEN C.USER_NAME IS NOT NULL THEN A.TXT_USER || '-' || C.USER_NAME  ");
                    sb.AppendLine("       ELSE A.TXT_USER  END AS TXT_USER ");
                    sb.AppendLine("     , COUNT(*) OVER() AS TOTAL_COUNT ");
                    sb.AppendLine("  FROM IAMCO_UNIT A");
                    sb.AppendLine("  left join IAMCO_USER b on A.CREATE_USER = B.USER_ID ");
                    sb.AppendLine("  left join IAMCO_USER c on A.TXT_USER = c.USER_ID ");
                    sb.AppendLine(" WHERE A.BRANCH_CODE = :branchCode");
                    sb.AppendLine("   AND (:ouId IS NULL OR A.OU_ID LIKE '%' || :ouId || '%')");
                    sb.AppendLine("   AND (:ouName IS NULL OR A.OU_NAME LIKE '%' || :ouName || '%')");
                    sb.AppendLine(" ORDER BY A.OU_ID");
                    sb.AppendLine(" OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY");
                    
                    int offset = (pageIndex - 1) * pageSize;
                    var param = new OracleParameter[]
                    {
                        new("branchCode", branchCode),
                        new("ouId", ouId),
                        new("ouName", ouName),
                        new("offset", offset),
                        new("pageSize", pageSize),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sb.ToString(), param, _nLogger, "GetOrganizationInfo");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<OrganizationEntity>(dict))
                                    .ToList();

                    return new PagedEntityResult<OrganizationEntity>
                    {
                        TotalCount = totalCount,
                        Entity = entityList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetOrganizationInfo 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增組室別基本資訊
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> CreateOrganization(OrganizationQuery query, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetOrganizationInfo");
            using (ScopeContext.PushProperty("GetOrganizationInfo", "新增組室別基本資訊"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMCO_UNIT (
                                            OU_NAME
                                          , OU_KIND
                                          , SORT_ORDER
                                       -- , MGR_USER_ID
                                          , FSTART
                                          , TXT_USER
                                          , TXT_DATE
                                          , CREATE_USER
                                          , CREATE_DATE
                                          , BRANCH_CODE
                                          , OU_ID
                                 ) VALUES (
                                            :ouName
                                          , :ouKind
                                          , :sortOrder
                                          , :fStart
                                      --  , :mgrUserId
                                          , :txtUserId
                                          , SYSDATE
                                          , :createUserId
                                          , SYSDATE
                                          , :branchCode
                                          , :ouId )";

                    var param = new OracleParameter[]
                    {
                        new("ouName", query.OuName),
                        new("ouKind", query.OuKind),
                        new("sortOrder", query.SortOrder ?? (object)DBNull.Value),
                        new("fStart", query.Fstart ?? (object)DBNull.Value),
                      //  new("mgrUserId", query.MgrUserID ?? (object)DBNull.Value),
                        new("txtUserId", loginUserId),
                        new("createUserId", loginUserId),
                        new("branchCode", query.BranchCode),
                        new("ouId", query.OuId),
                    };

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(sql, param, _nLogger, "CreateOrganization");
                     
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CreateOrganization 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 新增組室別基本資訊
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> InsertOrganizationLog(OrganizationQuery query, string loginUserId,string txtMark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertOrganizationInfoLog");
            using (ScopeContext.PushProperty("InsertOrganizationInfoLog", "新增組室別基本資訊Log"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMCO_UNIT_LOG (
                                            OU_NAME
                                          , OU_KIND
                                          , SORT_ORDER
                                       -- , MGR_USER_ID
                                          , FSTART
                                          , TXT_USER
                                          , TXT_DATE
                                          , CREATE_USER
                                          , CREATE_DATE
                                          , BRANCH_CODE
                                          , OU_ID
                                          , TXT_MARK
                                          , LOG_USER
                                          , LOG_DATE

                                 ) VALUES (
                                            :ouName
                                          , :ouKind
                                          , :sortOrder
                                          , :fStart
                                      --  , :mgrUserId
                                          , :txtUserId
                                          , SYSDATE
                                          , :createUserId
                                          , SYSDATE
                                          , :branchCode
                                          , :ouId 
                                          , :txtMark 
                                          , :logUser                                           
                                          ,  SYSDATE )"; 

                    var param = new OracleParameter[]
                    {
                        new("ouName", query.OuName),
                        new("ouKind", query.OuKind),
                        new("sortOrder", query.SortOrder ?? (object)DBNull.Value),
                        new("fStart", query.Fstart ?? (object)DBNull.Value),
                      //  new("mgrUserId", query.MgrUserID ?? (object)DBNull.Value),
                        new("txtUserId", loginUserId),
                        new("createUserId", loginUserId),
                        new("branchCode", query.BranchCode),
                        new("ouId", query.OuId),
                        new("txtMark", txtMark?? (object)DBNull.Value),
                        new("logUser", loginUserId),
                       
                    };

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(sql, param, _nLogger, "InsertOrganizationLog");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertOrganizationLog 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新組室別基本資訊
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> UpdateOrganization(OrganizationQuery query, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateOrganization");
            using (ScopeContext.PushProperty("UpdateOrganization", "更新組室別基本資訊"))
            {
                try
                {
                    var sql = @"UPDATE IAMCO_UNIT
                                   SET OU_NAME = :ouName
                                     , OU_KIND = :ouKind
                                     , SORT_ORDER = :sortOrder
                                     , FSTART = :fStart
                                   --  , MGR_USER_ID = :mgrUserId
                                     , TXT_USER = :loginUserId
                                     , TXT_DATE = SYSDATE
                                 WHERE BRANCH_CODE = :branchCode
                                   AND OU_ID = :ouId";

                    var param = new OracleParameter[]
                    {
                        new("ouName", query.OuName),
                        new("ouKind", query.OuKind),
                        new("sortOrder", query.SortOrder ??(object) DBNull.Value),
                        //new("mgrUserId", query.MgrUserID ??(object) DBNull.Value),
                        new("fStart", query.Fstart ??(object) DBNull.Value),
                        new("loginUserId", loginUserId),
                        new("branchCode", query.BranchCode),
                        new("ouId", query.OuId),
                    };

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(sql, param, _nLogger, "UpdateOrganization");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateOrganization 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除組室別基本資訊
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <param name="ouId">組室別代碼</param>
        /// <returns></returns>
        public async Task<bool> DeleteOrganization(string branchCode, string ouId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteOrganization");
            using (ScopeContext.PushProperty("DeleteOrganization", "刪除組室別基本資訊"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMCO_UNIT
                                      WHERE BRANCH_CODE = :branchCode
                                        AND OU_ID = :ouId";

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(
                            sql,
                            new[] {
                                new OracleParameter("branchCode", branchCode),
                                new OracleParameter("ouId", ouId)},
                            _nLogger, "DeleteOrganization");
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteOrganization 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
    }
}
