using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC2050N01Repository: IIAMNC2050N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2050N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCApplyFlowRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC2050N01Repository(IIAMNCApplyFlowRepository IAMNCFlowLibRepository, ILogger<IAMNC2050N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 新增複製他人權限申請
        /// </summary>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <param name="reviewFlow"></param>
        /// <returns></returns>
        public async Task<bool> InserCopyPermissions(string applyNo, InsertCopyPermissionsDto request, ApplyFlowCtrlDto reviewFlow, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserCopyPermissions");
            using (ScopeContext.PushProperty("InserCopyPermissions", "新增複製他人權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 新增-申請複製權限資料檔
                        await InsertApplyPermCopy(conn, tran, applyNo, request, loginContext);
                        await InsertApplyPermCopyLog(conn, tran, applyNo, request, loginContext, "I");

                        /*寫入權限管理審查結果檔*/
                        reviewFlow.CreateDate = DateTime.Now.ToString("yyyyMMdd HHmmss");  //新增審查流程管控檔時，CreateDate為當下時間
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, reviewFlow);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, reviewFlow);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InserCopyPermissions 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得同單位的使用者清單
        /// </summary>
        public async Task<PagedEntityResult<UserSameOuid1060Dto>> GetUsersAsync(IAMNC2050QueryUnitDto query)
        {
            /* SQL參考
             * SELECT 
                    a.OU_ID,  b.OU_NAME, a.USER_ID, a.USER_NAME 
                FROM IAMCO_USER a
                join IAMCO_UNIT b on a.OU_ID = b.OU_ID
                WHERE a.BRANCH_CODE = '1'
                AND a.OU_ID IN ('BSL0D')
                ORDER BY a.OU_ID , a.USER_ID
           */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUsersAsync");
            using (ScopeContext.PushProperty("GetUsersAsync", "讀取同單位使用者清單"))
            {
                try
                {
                    int n = 0;
                    var parameters = new List<OracleParameter>();
                    string sql = "";

                    sql += @"  SELECT  
                                    a.OU_ID as OuId, b.OU_NAME as OuName, a.USER_ID as UserId, a.USER_NAME as UserName
                                    , COUNT(*) OVER () AS TOTAL_COUNT
                               FROM IAMCO_USER a
                               join IAMCO_UNIT b on a.OU_ID = b.OU_ID
                               WHERE a.user_kind = '0'
                               AND a.OU_ID IN (";

                    foreach (var item in query.OuId)
                    {
                        sql += (n != 0 ? "," : "") + @" :applyOuId" + n;
                        parameters.Add(new OracleParameter("applyOuId" + n, item));
                        n++;
                    }

                    sql += @")                   
                    ";

                    if (!string.IsNullOrEmpty(query.UserId))
                    {
                        sql += @" AND a.USER_ID LIKE :userID";
                        parameters.Add(new OracleParameter("userID", query.UserId + "%"));
                    }

                    sql += @" ORDER BY a.OU_ID , a.USER_ID ";

                    // 加上排序
                    sql += @" OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY ";

                    // 給預設值
                    if (query.PageIndex == 0)
                    {
                        query.PageIndex = 1;
                    }

                    if (query.PageSize == 0)
                    {
                        query.PageSize = 20;
                    }

                    int offset = (query.PageIndex - 1) * query.PageSize;
                    parameters.Add(new OracleParameter("offset", (query.PageIndex - 1) * query.PageSize));
                    parameters.Add(new OracleParameter("pageSize", query.PageSize));

                    //parameters.Add(new OracleParameter("branchCode", query.BranchCode));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                           sql, parameters, _nLogger, "GetUsersAsync");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<UserWithOrgIdDto>(dict))
                                    .ToList();

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    if (entityList.Count == 0)
                        return new PagedEntityResult<UserSameOuid1060Dto>();

                    var result = entityList.Select(e => new UserSameOuid1060Dto()
                    {
                        UserId = e.UserId,
                        OuId = e.OuId,
                        UserName = e.UserName,
                        OuName = e.OuName,
                    }).ToList();

                    return new PagedEntityResult<UserSameOuid1060Dto>
                    {
                        TotalCount = totalCount,
                        Entity = result
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUsersAsync 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增表單-申請複製權限資料檔
        /// </summary>
        private async Task InsertApplyPermCopy(OracleConnection connection, OracleTransaction transaction, string applyNo, InsertCopyPermissionsDto request, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertApplyPermCopy");
            try
            {
                var sql = @"
                        INSERT INTO IAMCO_APPLY_PERM_COPY
                                ( APPLY_NO
                                , AP_ID
                                , FROM_USER_ID
                                , OU_ID
                                , COPY_TYPE
                                , USER_ID

                                , CREATE_USER
                                , CREATE_DATE
                                , TXT_USER
                                , TXT_DATE
                            ) VALUES (
                                 :APPLY_NO
                                , :AP_ID
                                , :FROM_USER_ID
                                , :OU_ID
                                , :COPY_TYPE
                                , :USER_ID

                                , :CREATE_USER
                                , SYSDATE
                                , :CREATE_USER
                                , SYSDATE
                            ) ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = sql;
                    command.BindByName = true;

                    command.Parameters.Add("APPLY_NO", OracleDbType.Varchar2, applyNo, ParameterDirection.Input);
                    command.Parameters.Add("AP_ID", OracleDbType.Varchar2, request.ApId, ParameterDirection.Input);
                    command.Parameters.Add("FROM_USER_ID", OracleDbType.Varchar2, request.CopyUserId, ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, request.CopyOuId, ParameterDirection.Input);
                    command.Parameters.Add("COPY_TYPE", OracleDbType.Varchar2, request.CopyType, ParameterDirection.Input);
                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, request.ApplyUserId, ParameterDirection.Input);
                    command.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertApplyPermCopy 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增表單-申請複製權限記錄檔
        /// </summary>
        private async Task InsertApplyPermCopyLog(OracleConnection connection, OracleTransaction transaction, string applyNo, InsertCopyPermissionsDto request, LoginContext loginContext, string Acton)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertApplyPermCopyLog");
            try
            {
                var sql = @"
                        INSERT INTO IAMCO_APPLY_PERM_COPY_LOG
                                ( APPLY_NO
                                , AP_ID
                                , FROM_USER_ID
                                , OU_ID
                                , COPY_TYPE
                                , USER_ID

                                , CREATE_USER
                                , CREATE_DATE
                                , TXT_USER
                                , TXT_DATE
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            ) 
                            SELECT
                                  APPLY_NO
                                , AP_ID
                                , FROM_USER_ID
                                , OU_ID
                                , COPY_TYPE
                                , USER_ID

                                , CREATE_USER
                                , CREATE_DATE
                                , TXT_USER
                                , TXT_DATE
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_APPLY_PERM_COPY
                            WHERE APPLY_NO = :APPLY_NO
                            ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = sql;
                    command.BindByName = true;

                    command.Parameters.Add("APPLY_NO", OracleDbType.Varchar2, applyNo, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertApplyPermCopyLog 寫入失敗");
                throw;
            }
        }

    }
}
