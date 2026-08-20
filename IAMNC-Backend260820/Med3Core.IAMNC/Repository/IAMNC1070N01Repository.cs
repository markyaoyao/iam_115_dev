using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070;
using Med3Core.IAMNC.Business.Queries.IAMNC1070;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC1070N01Repository : IIAMNC1070N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1070N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1070N01Repository(
              ILogger<IAMNC1070N01Repository> logger
            , IOracleTracingHelper oracleTraceHelper
            , IDictionaryToEntityHelper entityHelper
            , IDateExtentions dateExtentions)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 檢查 TYPE_ID 是否已存在，新增前要先檢查，不可重複
        /// </summary>
        public async Task<bool> CheckTypeIdExists(string TypeId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckTypeIdExists");
            using (ScopeContext.PushProperty("CheckTypeIdExists", "確認業務代碼是否已存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMCO_AGENT_TYPE WHERE TYPE_ID = :TYPE_ID ",
                            new[] {
                               new OracleParameter("TYPE_ID", TypeId)
                            });

                    _nLogger.Info("CheckTypeIdExists 執行完成, TYPE_ID: {0}, 存在: {1}",
                     TypeId, result != null && Convert.ToInt32(result) > 0);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckTypeIdExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查是否有業務類別已經被代理人的單據使用，已使用就不可以刪除
        /// </summary>
        public async Task<bool> CheckTypeIdExistsIn1060(string TypeId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckTypeIdExistsIn1060");
            using (ScopeContext.PushProperty("CheckTypeIdExistsIn1060", "檢查是否有業務類別已經被代理人的單據使用"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMCO_AGENT WHERE TYPE_ID = :TYPE_ID",
                            new[] {
                               new OracleParameter("TYPE_ID", TypeId)
                            });

                    _nLogger.Info("CheckTypeIdExistsIn1060 執行完成, TYPE_ID: {0}, 存在: {1}",
                     TypeId, result != null && Convert.ToInt32(result) > 0);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckTypeIdExistsIn1060 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢列表
        /// </summary>
        public async Task<PagedEntityResult<QyeryResult1070Dto>> GetAgentTypeList(IAMNC1070QueryDto QueryDto, LoginContext loginContext)
        {

            /*  SQL參考
                select 
                    a.type_id as TypeId
                    ,a.type_name as TypeName
                    ,a.type_code as TypeCode
                    ,a.CREATE_USER as CreateUserId
                    ,b.user_name as CreateUserName
                    ,a.CREATE_DATE as CreateDate
                    ,a.TXT_USER as TxtUserId
                    ,c.user_name as TxtUserName
                    ,a.TXT_DATE as TxtDate
                from IAMCO_AGENT_TYPE a
                join IAMCO_USER b on a.create_user = b.user_id
                join IAMCO_USER c on a.TXT_USER = c.user_id
                where 1=1
                order by type_id
                OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY

             */
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAgentTypeList");
            using (ScopeContext.PushProperty("GetAgentTypeList", "讀取業務類別列表"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select 
                                 a.type_id as TypeId
                                ,a.type_name as TypeName
                                ,a.type_code as TypeCode
                                ,a.CREATE_USER as CreateUserId
                                ,b.user_name as CreateUserName
                                ,a.CREATE_DATE as CreateDate
                                ,a.TXT_USER as TxtUserId
                                ,c.user_name as TxtUserName
                                ,a.TXT_DATE as TxtDate
                                , COUNT(*) OVER () AS TOTAL_COUNT
                            from IAMCO_AGENT_TYPE a
                            join IAMCO_USER b on a.create_user = b.user_id
                            join IAMCO_USER c on a.TXT_USER = c.user_id
                            where 1=1
                            AND (:TYPE_ID IS NULL OR TYPE_ID LIKE '%' || :TYPE_ID || '%')
                            AND (:TYPE_NAME IS NULL OR TYPE_NAME LIKE '%' || :TYPE_NAME || '%')
                            AND (:TYPE_CODE IS NULL OR TYPE_CODE LIKE '%' || :TYPE_CODE || '%')
                            order by a.type_id
                            OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY
                                ");

                    int offset = (QueryDto.PageIndex - 1) * QueryDto.PageSize;
                    parameters.Add(new OracleParameter("TYPE_ID", QueryDto.TypeId ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("TYPE_NAME", QueryDto.TypeName ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("TYPE_CODE", QueryDto.TypeCode ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("offset", offset));
                    parameters.Add(new OracleParameter("pageSize", QueryDto.PageSize));

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetAgentTypeList");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1070Dto>(dict))
                                    .ToList();

                    var resultList = entityList
                                        .Select(g => new QyeryResult1070Dto
                                        {
                                            TypeId = g.TypeId,
                                            TypeName = g.TypeName,
                                            TypeCode = g.TypeCode,
                                            CreateDate = _dateExtentions.ConvertToROCDateString(g.CreateDate),
                                            CreateUserId = g.CreateUserId,
                                            CreateUserName = g.CreateUserName,
                                            TxtDate = _dateExtentions.ConvertToROCDateString(g.TxtDate) ?? string.Empty,
                                            TxtUserId = g.TxtUserId,
                                            TxtUserName = g.TxtUserName,
                                        })
                                        .ToList();

                    return new PagedEntityResult<QyeryResult1070Dto>
                    {
                        TotalCount = totalCount,
                        Entity = resultList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetAgentTypeList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得單筆
        /// </summary>
        public async Task<QyeryResult1070Dto> GetAgentTypeDetail(string TypeId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAgentTypeDetail");
            using (ScopeContext.PushProperty("GetAgentTypeDetail", "1070 取得單筆"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select 
                                 a.type_id as TypeId
                                ,a.type_name as TypeName
                                ,a.type_code as TypeCode
                                ,a.CREATE_USER as CreateUserId
                                ,b.user_name as CreateUserName
                                ,a.CREATE_DATE as CreateDate
                                ,a.TXT_USER as TxtUserId
                                ,c.user_name as TxtUserName
                                ,a.TXT_DATE as TxtDate
                            from IAMCO_AGENT_TYPE a
                            left join IAMCO_USER b on a.create_user = b.user_id
                            left join IAMCO_USER c on a.TXT_USER = c.user_id
                            where 1=1
                            AND type_id = :TYPE_ID
                                ");

                    parameters.Add(new OracleParameter("TYPE_ID", TypeId));

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetAgentTypeDetail");

                    var entity = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1070Dto>(dict))
                                    .FirstOrDefault();

                    if (entity == null)
                    {
                        return new QyeryResult1070Dto();
                    }

                    return new QyeryResult1070Dto
                    {
                        TypeId = entity.TypeId,
                        TypeName = entity.TypeName,
                        TypeCode = entity.TypeCode,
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
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetAgentTypeDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<int> CreateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateDelegate");
            using (ScopeContext.PushProperty("CreateDelegate", "新增業務類別"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertAgentType(conn, tran, AddDto, loginContext);

                        // 寫入LOG表
                        await InsertAgentTypeLog(conn, tran, AddDto, loginContext, "I");
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"新增業務類別失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        public async Task<int> UpdateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateAgentType");
            using (ScopeContext.PushProperty("UpdateAgentType", "更新業務類別"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入LOG表
                        await InsertAgentTypeLog(conn, tran, AddDto, loginContext, "U");

                        // 更新主表
                        await UpdateAgentType(conn, tran, AddDto, loginContext);
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"更新業務類別失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        public async Task<int> DeleteAgentType(string TypeId, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteAgentType");
            using (ScopeContext.PushProperty("DeleteAgentType", "刪除業務類別"))
            {
                try
                {
                    var deleteDto = new IAMNC1070AddDto
                    {
                        TypeId = TypeId
                    };

                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入LOG表
                        await InsertAgentTypeLog(conn, tran, deleteDto, loginContext, "D");

                        // 刪除主表
                        await DelAgentType(conn, tran, deleteDto, loginContext);
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteAgentType Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #region TABLE

        /// <summary>
        /// 新增業務類別主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        private async Task<int> InsertAgentType(OracleConnection connection, OracleTransaction transaction, IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            try
            {
                var sql = @"INSERT INTO IAMCO_AGENT_TYPE (
                                              TYPE_ID
                                            , TYPE_NAME
                                            , TYPE_CODE
                                            , CREATE_DATE
                                            , CREATE_USER
                                            , TXT_DATE
                                            , TXT_USER
                                 ) VALUES (
                                            :TYPE_ID
                                          , :TYPE_NAME
                                          , :TYPE_CODE
                                          , SYSDATE
                                          , :CREATE_USER
                                          , SYSDATE
                                          ,:CREATE_USER
                                            )";

                using (var command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = transaction;
                    command.CommandText = sql;

                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.TypeId, ParameterDirection.Input);
                    command.Parameters.Add("TYPE_NAME", OracleDbType.Varchar2, AddDto.TypeName, ParameterDirection.Input);
                    command.Parameters.Add("TYPE_CODE", OracleDbType.Varchar2, AddDto.TypeCode, ParameterDirection.Input);
                    command.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);
        
                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertAgentType 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 更新業務類別主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        private async Task<int> UpdateAgentType(OracleConnection connection, OracleTransaction transaction, IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            try
            {
                var sql = @" UPDATE IAMCO_AGENT_TYPE
                            SET TYPE_NAME = :TYPE_NAME
                              , TYPE_CODE = :TYPE_CODE
                              , TXT_DATE = SYSDATE
                              , TXT_USER = :CREATE_USER
                            WHERE TYPE_ID = :TYPE_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = transaction;
                    command.CommandText = sql;

                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.TypeId, ParameterDirection.Input);
                    command.Parameters.Add("TYPE_NAME", OracleDbType.Varchar2, AddDto.TypeName, ParameterDirection.Input);
                    command.Parameters.Add("TYPE_CODE", OracleDbType.Varchar2, AddDto.TypeCode, ParameterDirection.Input);
                    command.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"UpdateAgentType 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 刪除業務類別主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        private async Task<int> DelAgentType(OracleConnection connection, OracleTransaction transaction, IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            try
            {
                var sql = @" DELETE IAMCO_AGENT_TYPE
                             WHERE TYPE_ID = :TYPE_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = transaction;
                    command.CommandText = sql;

                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.TypeId, ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"DelAgentType 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 業務類別主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertAgentTypeLog(OracleConnection connection, OracleTransaction transaction, IAMNC1070AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var Insert = new IAMNC1070AddDto();

                var insertLogSql = @"
                            INSERT INTO IAMCO_AGENT_TYPE_LOG
                            (
                                  TYPE_ID
                                , TYPE_NAME
                                , TYPE_CODE
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                            )
                            SELECT
                                  TYPE_ID
                                , TYPE_NAME
                                , TYPE_CODE
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_AGENT_TYPE
                            WHERE TYPE_ID = :TYPE_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;

                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.TypeId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input);
                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertAgentTypeLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }
        #endregion
    }
}
