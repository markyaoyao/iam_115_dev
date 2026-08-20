using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080;
using Med3Core.IAMNC.Business.Queries.IAMNC1080;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure;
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
    public class IAMNC1080N01Repository : IIAMNC1080N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1080N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1080N01Repository(
              ILogger<IAMNC1080N01Repository> logger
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
        /// 更新/刪除前先檢查是否有資料存在，是否可更新/刪除
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="LeaveDate"></param>
        /// <param name="LeaveKind"></param>
        /// <param name="Action">
        /// I => 新增
        /// U => 更新
        /// D => 刪除
        /// </param>
        /// <returns>
        /// true : 可新增/更新/刪除
        /// false : 不可更新/刪除
        /// </returns>
        public async Task<bool> CheckUserExterCanEdit(string UserId, string LeaveDate, string LeaveKind, string Action)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserExterCanEdit");
            using (ScopeContext.PushProperty("CheckUserExterCanEdit", "確認代理人主表有無資料"))
            {
                try
                {
                    // proc_mark = N => 才能更新/刪除
                    var sql = @"
                        SELECT COUNT(1) AS CNT
                        FROM IAMCO_USER_EXTER a
                        WHERE A.user_id = :user_id
                        AND A.leave_kind = :leave_kind
                        AND TRUNC(a.leave_date) = :leave_date
                         ";

                    if (Action == "U" || Action == "D")
                    {
                        // 更新/刪除時，檢查 proc_mark 是否為 N
                        sql += @"
                            AND A.proc_mark = 'N'
                            )";
                    }

                    var parameters = new List<OracleParameter>();
                    var leaveDate = DateTime.ParseExact(LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

                    parameters.Add(new OracleParameter("user_id", UserId ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("leave_date", OracleDbType.Date) { Value = leaveDate });
                    parameters.Add(new OracleParameter("leave_kind", LeaveKind ?? (object)DBNull.Value));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "CheckUserExterCanEdit");

                    var count = dictList.Count > 0 && dictList[0].ContainsKey("CNT")
                        ? Convert.ToInt32(dictList[0]["CNT"])
                        : 0;

                    // 0 表示沒有資料
                    return count == 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"1080 CheckUserExterCanEdit 失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 利用 ROWID 查詢單筆，取得目前資料，主要是用於更新/刪除前
        /// </summary>
        public async Task<QyeryResult1080Dto> GetUserExterDetailByRowId(string RowId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserExterDetailByRowId");
            using (ScopeContext.PushProperty("GetUserExterDetailByRowId", "1080 RowId查詢單筆"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select 
                                 a.user_id as UserId
                                ,b.user_name as UserName
                                ,a.leave_kind as LeaveKind
                                ,a.leave_date as LeaveDate
                                ,a.ou_id as OuId
                                ,d.ou_name as OuName
                                ,a.create_date as CreateDate
                                ,e.user_name as CreateUserName
                                ,a.txt_user as TxtUserId
                                ,c.user_name as TxtUserName
                                ,a.proc_mark as ProcMark
                                ,a.proc_user as ProcUserId
                                ,a.proc_date as ProcDate
                            from IAMCO_USER_EXTER a
                            join IAMCO_USER b on a.user_id = b.user_id
                            left join IAMCO_USER c on a.txt_user = c.user_id
                            left join IAMCO_USER e on a.create_user = e.user_id
                            join IAMCO_UNIT d on a.ou_id = d.ou_id
                            where 1=1
                            and A.rowid = :P_ROW_ID
                                ");

                    parameters.Add(new OracleParameter("P_ROW_ID", OracleDbType.Varchar2) { Value = RowId });

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetUserExterDetailByRowId");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1080Dto>(dict))
                                    .ToList();

                    var resultList = entityList
                                        .Select(g => new QyeryResult1080Dto
                                        {
                                            UserId = g.UserId,
                                            UserName = g.UserName,
                                            LeaveKind = g.LeaveKind,
                                            LeaveDate = _dateExtentions.ConvertToROCDateString(g.LeaveDate),
                                            OuId = g.OuId,
                                            OuName = g.OuName,
                                            ProcMark = g.ProcMark,
                                            CreateDate = _dateExtentions.ConvertToROCDateString(g.CreateDate) ?? string.Empty,
                                            CreateUserId = g.CreateUserId,
                                            CreateUserName = g.CreateUserName,
                                            TxtDate = _dateExtentions.ConvertToROCDateString(g.TxtDate) ?? string.Empty,
                                            TxtUserId = g.TxtUserId,
                                            TxtUserName = g.TxtUserName,
                                            ProcUserId = g.ProcUserId,
                                            ProcDate = _dateExtentions.ConvertToROCDateString(g.ProcDate) ?? string.Empty,
                                            Row_Id = g.Row_Id,
                                        })
                                        .FirstOrDefault();

                    return resultList ?? new QyeryResult1080Dto();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserExterDetailByRowId 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 查詢列表
        /// </summary>
        public async Task<PagedEntityResult<QyeryResult1080Dto>> GetUserExterList(IAMNC1080QueryDto QueryDto, LoginContext loginContext)
        {
            /* SQL參考
             * 
                    select 
                         a.user_id as UserId
                        ,b.user_name as UserName
                        ,a.leave_kind as LeaveKind
                        ,a.leave_date as LeaveDate
                        ,a.ou_id as OuId
                        ,d.ou_name as OuName
                        ,a.CREATE_USER as CreateUserId
                        ,a.create_date as CreateDate
                        ,e.user_name as CreateUserName
                        ,a.txt_user as TxtUserId
                        ,c.user_name as TxtUserName
                        ,a.proc_mark as ProcMark
                        ,a.proc_user as ProcUserId
                        ,a.proc_date as ProcDate
                    from IAMCO_USER_EXTER a
                    join IAMCO_USER b on a.user_id = b.user_id --調離職人員
                    left join IAMCO_USER c on a.txt_user = c.user_id --異動人員
                    left join IAMCO_USER e on a.create_user = e.user_id --建立人員
                    join IAMCO_UNIT d on a.ou_id = d.ou_id
                    where 1=1
                    And b.branch_code = :branch_code
                    and (:user_id IS NULL OR A.user_id LIKE '%' || :user_id || '%')
                    and (:sDate IS NULL OR TRUNC(a.leave_date) >= :sDate)
                    and (:eDate IS NULL OR TRUNC(a.leave_date) <= :eDate)
                    and (:ou_id IS NULL OR A.ou_id LIKE '%' || :ou_id || '%')
                    ORDER BY A.leave_date desc
                    OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY
             * 
             */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserExterList");
            using (ScopeContext.PushProperty("GetUserExterList", "1080 查詢列表"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select 
                                 a.user_id as UserId
                                ,b.user_name as UserName
                                ,a.leave_kind as LeaveKind
                                ,a.leave_date as LeaveDate
                                ,a.ou_id as OuId
                                ,d.ou_name as OuName
                                ,a.CREATE_USER as CreateUserId
                                ,a.create_date as CreateDate
                                ,e.user_name as CreateUserName
                                ,a.txt_user as TxtUserId
                                ,a.TXT_DATE as TxtDate
                                ,c.user_name as TxtUserName
                                ,a.proc_mark as ProcMark
                                ,a.proc_user as ProcUserId
                                ,a.proc_date as ProcDate
                                , COUNT(*) OVER () AS TOTAL_COUNT
                                ,a.rowid as ROW_ID
                            from IAMCO_USER_EXTER a
                            join IAMCO_USER b on a.user_id = b.user_id
                            left join IAMCO_USER c on a.txt_user = c.user_id
                            left join IAMCO_USER e on a.create_user = e.user_id
                            join IAMCO_UNIT d on a.ou_id = d.ou_id
                            where 1=1
                            And b.branch_code = :branch_code
                            and (:user_id IS NULL OR A.user_id LIKE '%' || :user_id || '%')
                            and (:sDate IS NULL OR TRUNC(a.leave_date) >= :sDate)
                            and (:eDate IS NULL OR TRUNC(a.leave_date) <= :eDate)
                            and (:ou_id IS NULL OR A.ou_id LIKE '%' || :ou_id || '%')
                            ORDER BY A.leave_date desc
                            OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY
                                ");

                    int offset = (QueryDto.PageIndex - 1) * QueryDto.PageSize;
                    parameters.Add(new OracleParameter("branch_code", loginContext.BranchCode ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("user_id", QueryDto.UserId ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("sDate", QueryDto.LeaveSDate ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("eDate", QueryDto.LeaveEDate ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("ou_id", QueryDto.OU_ID ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("offset", offset));
                    parameters.Add(new OracleParameter("pageSize", QueryDto.PageSize));

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetUserExterList");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1080Dto>(dict))
                                    .ToList();

                    var resultList = entityList
                                        .Select(g => new QyeryResult1080Dto
                                        {
                                            UserId = g.UserId,
                                            UserName = g.UserName,
                                            LeaveKind = g.LeaveKind,
                                            LeaveDate = _dateExtentions.ConvertToROCDateString(g.LeaveDate),
                                            OuId = g.OuId,
                                            OuName = g.OuName,
                                            ProcMark = g.ProcMark,
                                            CreateDate = _dateExtentions.ConvertToROCDateString(g.CreateDate) ?? string.Empty,
                                            CreateUserId = g.CreateUserId,
                                            CreateUserName = g.CreateUserName,
                                            TxtDate = _dateExtentions.ConvertToROCDateString(g.TxtDate) ?? string.Empty,
                                            TxtUserId = g.TxtUserId,
                                            TxtUserName = g.TxtUserName,
                                            ProcUserId = g.ProcUserId,
                                            ProcDate = _dateExtentions.ConvertToROCDateString(g.ProcDate) ?? string.Empty,
                                            Row_Id = g.Row_Id,
                                        })
                                        .ToList();

                    return new PagedEntityResult<QyeryResult1080Dto>
                    {
                        TotalCount = totalCount,
                        Entity = resultList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserExterList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢單筆
        /// </summary>
        public async Task<QyeryResult1080Dto> GetUserExterDetail(string UserId, string LeaveDate, string LeaveKind)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserExterDetail");
            using (ScopeContext.PushProperty("GetUserExterDetail", "1080 查詢單筆"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select 
                                 a.user_id as UserId
                                ,b.user_name as UserName
                                ,a.leave_kind as LeaveKind
                                ,a.leave_date as LeaveDate
                                ,a.ou_id as OuId
                                ,d.ou_name as OuName
                                ,a.create_date as CreateDate
                                ,e.user_name as CreateUserName
                                ,a.txt_date as TxtDate
                                ,a.txt_user as TxtUserId
                                ,c.user_name as TxtUserName
                                ,a.proc_mark as ProcMark
                                ,a.proc_user as ProcUserId
                                ,a.proc_date as ProcDate
                                ,a.rowid as ROW_ID
                            from IAMCO_USER_EXTER a
                            join IAMCO_USER b on a.user_id = b.user_id
                            left join IAMCO_USER c on a.txt_user = c.user_id
                            left join IAMCO_USER e on a.create_user = e.user_id
                            join IAMCO_UNIT d on a.ou_id = d.ou_id
                            where 1=1
                            and A.user_id = :user_id
                            and TRUNC(a.leave_date) = :leave_date
                            and A.leave_kind = :leave_kind
                                ");

                    var leaveDate = DateTime.ParseExact(LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    parameters.Add(new OracleParameter("user_id", UserId ?? (object)DBNull.Value));
                    parameters.Add(new OracleParameter("leave_date", OracleDbType.Date) { Value = leaveDate });
                    parameters.Add(new OracleParameter("leave_kind", LeaveKind ?? (object)DBNull.Value));

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetUserExterDetail");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1080Dto>(dict))
                                    .ToList();

                    var resultList = entityList
                                        .Select(g => new QyeryResult1080Dto
                                        {
                                            UserId = g.UserId,
                                            UserName = g.UserName,
                                            LeaveKind = g.LeaveKind,
                                            LeaveDate = _dateExtentions.ConvertToROCDateString(g.LeaveDate),
                                            OuId = g.OuId,
                                            OuName = g.OuName,
                                            ProcMark = g.ProcMark,
                                            CreateDate = _dateExtentions.ConvertToROCDateString(g.CreateDate) ?? string.Empty,
                                            CreateUserId = g.CreateUserId,
                                            CreateUserName = g.CreateUserName,
                                            TxtDate = _dateExtentions.ConvertToROCDateString(g.TxtDate) ?? string.Empty,
                                            TxtUserId = g.TxtUserId,
                                            TxtUserName = g.TxtUserName,
                                            ProcUserId = g.ProcUserId,
                                            ProcDate = _dateExtentions.ConvertToROCDateString(g.ProcDate) ?? string.Empty,
                                            Row_Id = g.Row_Id,
                                        })
                                        .FirstOrDefault();

                    return resultList ?? new QyeryResult1080Dto();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserExterDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<int> CreateUserExter(IAMNC1080AddDto AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateUserExter");
            using (ScopeContext.PushProperty("CreateUserExter", "新增人員轉調離職"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertUserExter(conn, tran, AddDto, loginContext);

                        // 寫入LOG表
                        await InsertUserExterLog(conn, tran, AddDto, loginContext, "I");
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"新增人員轉調離職失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        public async Task<int> UpdateUserExter(IAMNC1080AddDto AddDto, string Row_Id, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUserExter");
            using (ScopeContext.PushProperty("UpdateUserExter", "更新人員轉調離職"))
            {
                try
                {
                    var dto = await GetUserExterDetailByRowId(Row_Id);

                    // 再次確認這筆資料是否可以更改
                    if (dto.ProcMark == "N") // N 代表 9002 這隻批次還沒處理，可以更改
                    {
                        var OldDto = new IAMNC1080AddDto()
                        {
                            UserId = dto.UserId,

                            // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                            // 民國轉西元
                            LeaveDate = _dateExtentions.ConvertROCToGregorianString(dto.LeaveDate),
                            LeaveKind = dto.LeaveKind,
                            OuId = dto.OuId,
                        };

                        bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                        {
                            // 寫入LOG表
                            await InsertUserExterLog(conn, tran, OldDto, loginContext, "U");

                            // 更新主表
                            await UpdateUserExter(conn, tran, AddDto, OldDto, loginContext);
                        });

                        return success ? 1 : 0;
                    }
                    else
                    {
                        _logger.LogWarning($@"此筆資料不可更新: UserId={dto.UserId}, LeaveDate={dto.LeaveDate}, LeaveKind={dto.LeaveKind} ,ProcMark={dto.ProcMark}");
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"更新人員轉調離職失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        public async Task<int> DeleteUserExter(string RowId, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUserExter");
            using (ScopeContext.PushProperty("DeleteUserExter", "刪除人員轉調離職"))
            {
                try
                {
                    var dto = await GetUserExterDetailByRowId(RowId);

                    var OldDto = new IAMNC1080AddDto()
                    {
                        UserId = dto.UserId,

                        // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                        // 民國轉西元
                        LeaveDate = _dateExtentions.ConvertROCToGregorianString(dto.LeaveDate),
                        LeaveKind = dto.LeaveKind,
                        OuId = dto.OuId,
                    };

                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入LOG表
                        await InsertUserExterLog(conn, tran, OldDto, loginContext, "D");

                        // 刪除主表
                        await DelUserExter(conn, tran, RowId, loginContext);
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"刪除人員轉調離職失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #region TABLE
        /// <summary>
        /// 人員調轉/離職主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        private async Task<int> InsertUserExter(OracleConnection connection, OracleTransaction transaction, IAMNC1080AddDto AddDto, LoginContext loginContext)
        {
            try
            {
                var sql = @"INSERT INTO IAMCO_USER_EXTER (
                                              USER_ID
                                            , LEAVE_DATE
                                            , LEAVE_KIND
                                            , OU_ID
                                            , CREATE_DATE
                                            , CREATE_USER
                                            , TXT_DATE
                                            , TXT_USER
                                 ) VALUES (
                                            :USER_ID
                                          , :LEAVE_DATE
                                          , :LEAVE_KIND
                                          , :OU_ID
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

                    var leaveDate = DateTime.ParseExact( AddDto.LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date;

                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, AddDto.UserId, ParameterDirection.Input);
                    command.Parameters.Add("LEAVE_DATE", OracleDbType.Date, leaveDate, ParameterDirection.Input);
                    command.Parameters.Add("LEAVE_KIND", OracleDbType.Varchar2, AddDto.LeaveKind, ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, AddDto.OuId, ParameterDirection.Input);
                    command.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserExter 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 更新人員調轉/離職主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto">此次要更新的資料</param>
        /// <param name="OldDto">目前在table中的資料</param>
        private async Task<int> UpdateUserExter(OracleConnection connection, OracleTransaction transaction, IAMNC1080AddDto AddDto, IAMNC1080AddDto OldDto, LoginContext loginContext)
        {
            try
            {
                var sql = @" UPDATE IAMCO_USER_EXTER
                            SET   LEAVE_DATE = :LEAVE_DATE
                                , LEAVE_KIND = :LEAVE_KIND
                                , OU_ID = :OU_ID
                                , TXT_DATE = SYSDATE
                                , TXT_USER = :TXT_USER
                            WHERE USER_ID = :USER_ID
                            AND TRUNC(LEAVE_DATE) = :OLD_LEAVE_DATE
                            AND LEAVE_KIND = :OLD_LEAVE_KIND
                            AND OU_ID = :OLD_OU_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = transaction;
                    command.CommandText = sql;

                    var leaveDate = DateTime.ParseExact(AddDto.LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date;
                    var oldLeaveDate = DateTime.ParseExact(OldDto.LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date;

                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, AddDto.UserId, ParameterDirection.Input);
                    command.Parameters.Add("LEAVE_DATE", OracleDbType.Date, leaveDate, ParameterDirection.Input);
                    command.Parameters.Add("LEAVE_KIND", OracleDbType.Varchar2, AddDto.LeaveKind, ParameterDirection.Input);
                    command.Parameters.Add("OU_ID", OracleDbType.Varchar2, AddDto.OuId, ParameterDirection.Input);
                    command.Parameters.Add("TXT_USER", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input);

                    command.Parameters.Add("OLD_LEAVE_DATE", OracleDbType.Date, oldLeaveDate, ParameterDirection.Input);
                    command.Parameters.Add("OLD_LEAVE_KIND", OracleDbType.Varchar2, OldDto.LeaveKind, ParameterDirection.Input);
                    command.Parameters.Add("OLD_OU_ID", OracleDbType.Varchar2, OldDto.OuId, ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserExter 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 刪除人員調轉/離職主表
        /// </summary>
        private async Task<int> DelUserExter(OracleConnection connection, OracleTransaction transaction, string RowId, LoginContext loginContext)
        {
            try
            {
                var sql = @" DELETE IAMCO_USER_EXTER
                             WHERE ROWID = :P_ROW_ID ";

                using (var command = connection.CreateCommand())
                {
                    command.BindByName = true;
                    command.Transaction = transaction;
                    command.CommandText = sql;

                    command.Parameters.Add("P_ROW_ID", OracleDbType.Varchar2, RowId, ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"DelUserExter 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 人員調轉/離職主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertUserExterLog(OracleConnection connection, OracleTransaction transaction, IAMNC1080AddDto AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var insertLogSql = @"
                            INSERT INTO IAMCO_USER_EXTER_LOG
                            (
                                  USER_ID
                                , LEAVE_DATE
                                , LEAVE_KIND
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                                , PROC_MARK
                                , PROC_DATE
                                , PROC_USER
                            )
                            SELECT
                                  USER_ID
                                , LEAVE_DATE
                                , LEAVE_KIND
                                , OU_ID
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                                , PROC_MARK
                                , PROC_DATE
                                , PROC_USER
                            FROM IAMCO_USER_EXTER
                            WHERE USER_ID = :USER_ID
                            and TRUNC(LEAVE_DATE) = :LEAVE_DATE
                            and LEAVE_KIND = :LEAVE_KIND ";

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = insertLogSql;
                    command.BindByName = true;

                    var leaveDate = DateTime.ParseExact(AddDto.LeaveDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

                    command.Parameters.Add(new OracleParameter("TXT_MARK", OracleDbType.Varchar2, Acton, ParameterDirection.Input));
                    command.Parameters.Add(new OracleParameter("USER_ID", OracleDbType.Varchar2, AddDto.UserId, ParameterDirection.Input));
                    command.Parameters.Add(new OracleParameter("LEAVE_DATE", OracleDbType.Date, ParameterDirection.Input) { Value = leaveDate });
                    command.Parameters.Add(new OracleParameter("LEAVE_KIND", OracleDbType.Varchar2, AddDto.LeaveKind, ParameterDirection.Input));
                    command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, loginContext.UserId, ParameterDirection.Input));

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertUserExterLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }
        #endregion
    }
}
