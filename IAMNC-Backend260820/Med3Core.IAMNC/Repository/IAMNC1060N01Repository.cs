using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using MongoDB.Driver;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC1060N01Repository : IIAMNC1060N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1060N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1060N01Repository(
              ILogger<IAMNC1060N01Repository> logger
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
        /// 取得功能別下拉選單
        /// </summary>
        public async Task<List<OptionDto>> GetFuncationIdList()
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFuncationIdList");
            using (ScopeContext.PushProperty("GetFuncationIdList", "取得功能別"))
            {
                try
                {
                    /*
                    select * from IAMCO_AGENT_TYPE
                    order by TYPE_ID
                     */

                    var sb = new StringBuilder();
                    sb.AppendLine("select TYPE_ID as Value ,TYPE_NAME as Label from IAMCO_AGENT_TYPE order by TYPE_ID ");
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, null, _nLogger, "GetFuncationIdList");

                    var entityList = dictList
                                    .Select(dict => new OptionDto
                                    {
                                        Value = dict["VALUE"]?.ToString(),
                                        Label = dict["LABEL"]?.ToString(),
                                    })
                                    .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetFuncationIdList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 組織單位別下拉清單
        /// </summary>
        public async Task<List<OptionDto>> GetOuIDList(string branchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetCopyOuIDList");
            try
            {
                var sql = @"
                        SELECT 
                             OU_ID as Value
                            ,OU_NAME as Label
                        FROM IAMCO_UNIT
                        WHERE BRANCH_CODE = :branchcode
                        AND FSTART = '1'
                        ORDER BY OU_ID
                    ";

                var parameters = new List<OracleParameter>
                {
                    new("branchcode", branchCode)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetCopyOuIDList");

                return dictList.Select(dict => _entityHelper.Convert<OptionDto>(dict)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetCopyOuIDList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢代理人
        /// </summary>
        public async Task<PagedEntityResult<QyeryResult1060Dto>> GetDelegateEntityList(IAMNC1060QueryDto QueryDto, LoginContext loginContext)
        {

            /* SQL參考
             * 
                select *
                    from (
                        select 
                            a.USER_ID as ReviewUserId --申請人id
                            ,c.USER_NAME as ReviewUserName --申請人名字
                            ,c.OU_ID as OuId --申請人的科別
                            ,g.OU_NAME as OuName --申請人的科別名稱
                            ,a.TYPE_ID as FunId -- 功能id
                            ,b.TYPE_NAME as FunName --功能名稱
                            ,a.AGENT_USER as AgentUserId --代理人id
                            ,d.USER_NAME as AgentUserName  --代理人名稱
                            ,a.VALID_S_DATE as ValidSDate --代理日期起日
                            ,a.VALID_E_DATE as ValidEDate --代理日期迄日
                            ,a.rowid
                            ,row_number() over (
                                    partition by a.USER_ID, a.AGENT_USER, a.VALID_S_DATE, a.VALID_E_DATE
                                    order by a.TYPE_ID
                                ) as rn --明細表同一個id合併為一筆
                            ,a.CREATE_DATE as CreateDate --建立日期
                            ,a.CREATE_USER as CreateUserId --建立人員
                            ,e.USER_NAME  as CreateUserName --建立人員名稱
                            ,a.TXT_DATE as TxtDate --異動日期
                            ,a.TXT_USER as TxtUserId --異動人員
                            ,f.USER_NAME as TxtUserName --異動人員名稱
                        from IAMCO_AGENT a
                        join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                        join IAMCO_USER c on a.USER_ID = c.USER_ID -- 申請人
                        join IAMCO_USER d on d.USER_ID = a.AGENT_USER --代理人
                        join IAMCO_USER e on a.CREATE_USER = e.USER_ID --建立人員
                        join IAMCO_USER f on a.TXT_USER = f.USER_ID --異動人員
                        join IAMCO_UNIT g on c.OU_ID = g.OU_ID --申請人的科別
                        --where a.USER_ID = 'B110858'
                        order by a.VALID_E_DATE desc
                    )
                  where rn = 1
                  order by rowid desc
             * 
             */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetDelegateEntityList");
            using (ScopeContext.PushProperty("GetDelegateEntityList", "讀取代理人設定基本資訊"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            select *
                            from (
                                select 
                                    a.USER_ID as ReviewUserId
                                    ,c.USER_NAME as ReviewUserName
                                    ,c.OU_ID as OuId
                                    ,g.OU_NAME as OuName
                                    ,a.TYPE_ID as FunctionId 
                                    ,b.TYPE_NAME as FunctionName
                                    ,a.AGENT_USER as AgentUserId
                                    ,d.USER_NAME as AgentUserName
                                    ,a.VALID_S_DATE as ValidSDate
                                    ,a.VALID_E_DATE as ValidEDate
                                    ,a.rowid as ROW_ID
                                    ,row_number() over (
                                        partition by a.USER_ID, a.AGENT_USER, a.VALID_S_DATE, a.VALID_E_DATE
                                        order by a.TYPE_ID
                                    ) as rn
                                    ,a.CREATE_DATE as CreateDate
                                    ,a.CREATE_USER as CreateUserId
                                    ,e.USER_NAME  as CreateUserName
                                    ,a.TXT_DATE as TxtDate
                                    ,a.TXT_USER as TxtUserId
                                    ,f.USER_NAME as TxtUserName 
                                    , COUNT(*) OVER () AS TOTAL_COUNT
                                from IAMCO_AGENT a
                                join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                                join IAMCO_USER c on a.USER_ID = c.USER_ID
                                join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                                join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                                join IAMCO_USER f on a.TXT_USER = f.USER_ID
                                join IAMCO_UNIT g on c.OU_ID = g.OU_ID
                                WHERE 1=1
                                ");

                    #region 查詢條件

                    if (QueryDto.FunId.Count > 0)
                    {
                        sb.Append(" AND a.TYPE_ID IN (");

                        for (int n = 0; n < QueryDto.FunId.Count; n++)
                        {
                            if (n > 0)
                            {
                                sb.Append(",");
                            }

                            sb.Append(":FunId");
                            sb.Append(n);
                            parameters.Add(new OracleParameter("FunId" + n, QueryDto.FunId[n]));
                        }

                        sb.Append(") ");
                    }

                    // 功能名稱(如果有需要)
                    //if (!string.IsNullOrEmpty(QueryDto.FunName))
                    //{
                    //    sb.Append(" and d.fun_name like :FunName ");
                    //    parameters.Add(new OracleParameter("FunName", QueryDto.FunName));
                    //}

                    if (!string.IsNullOrEmpty(QueryDto.ReviewUserId))
                    {
                        sb.Append(" and a.USER_ID like :ReviewUserId ");
                        parameters.Add(new OracleParameter("ReviewUserId", $"%{QueryDto.ReviewUserId}%"));
                    }

                    if (!string.IsNullOrEmpty(QueryDto.ReviewUserName))
                    {
                        sb.Append(" and c.USER_NAME like :ReviewUserName ");
                        parameters.Add(new OracleParameter("ReviewUserName", $"%{QueryDto.ReviewUserName}%"));
                    }

                    if (!string.IsNullOrEmpty(QueryDto.AgentUserId))
                    {
                        sb.Append(" and a.AGENT_USER like :AgentUserId ");
                        parameters.Add(new OracleParameter("AgentUserId", $"%{QueryDto.AgentUserId}%"));
                    }

                    if (!string.IsNullOrEmpty(QueryDto.AgentUserName))
                    {
                        sb.Append(" and d.USER_NAME like :AgentUserName ");
                        parameters.Add(new OracleParameter("AgentUserName", $"%{QueryDto.AgentUserName}%"));
                    }

                    if (!string.IsNullOrEmpty(QueryDto.Date))
                    {
                        sb.Append(" and TO_DATE(:QDate, 'yyyy-mm-dd') BETWEEN  a.VALID_S_DATE and a.VALID_E_DATE  ");
                        parameters.Add(new OracleParameter("QDate", QueryDto.Date));
                    }

                    if (QueryDto.Mode == "1060")
                    {
                        // 1060: 只要查詢該登入帳號的資料
                        sb.Append(" and a.USER_ID = :loginUserId ");
                        parameters.Add(new OracleParameter("loginUserId", loginContext.UserId));
                        //parameters.Add(new OracleParameter("loginUserId", "B110858")); // 測試用
                    }

                    if (!string.IsNullOrEmpty(QueryDto.OuId))
                    {
                        sb.Append(" and c.OU_ID = :OuId ");
                        parameters.Add(new OracleParameter("OuId", QueryDto.OuId));
                    }
                    #endregion

                    // 排序
                    sb.AppendLine(" order by a.VALID_E_DATE desc ");                   
                    sb.AppendLine(@" 
                    )
                    ");

                    // 加上排序
                    sb.AppendLine(@" OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY ");

                    // 整合 SQL
                    string sql = sb.ToString();

                    // 給預設值
                    if (QueryDto.PageIndex == 0)
                    {
                        QueryDto.PageIndex = 1;
                    }

                    if (QueryDto.PageSize == 0)
                    {
                        QueryDto.PageSize = 20;
                    }

                    int offset = (QueryDto.PageIndex - 1) * QueryDto.PageSize;
                    parameters.Add(new OracleParameter("offset", (QueryDto.PageIndex - 1) * QueryDto.PageSize));
                    parameters.Add(new OracleParameter("pageSize", QueryDto.PageSize));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetDelegateEntityList");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList();

                    var resultList = entityList
                                        .GroupBy(x => new
                                        {
                                            x.ReviewUserId,
                                            x.ReviewUserName,
                                            x.AgentUserId,
                                            x.AgentUserName,
                                            x.ValidSDate,
                                            x.ValidEDate,
                                        })
                                        .Select(g =>
                                        {
                                            var first = g.First();

                                            return new QyeryResult1060Dto
                                            {
                                                Row_Id = first.Row_Id,
                                                OuId = first.OuId,
                                                OuName = first.OuName,
                                                FunId = g.Select(x => new FunIds
                                                {
                                                    Row_Id = x.Row_Id,
                                                    FunId = x.FunctionId,
                                                    FunName = x.FunctionName,
                                                }).ToList(),
                                                ReviewUserId = first.ReviewUserId,
                                                ReviewUserName = first.ReviewUserName,
                                                AgentUserId = first.AgentUserId,
                                                AgentUserName = first.AgentUserName,
                                                ValidSDate = _dateExtentions.ConvertToROCDateString(first.ValidSDate),
                                                ValidEDate = _dateExtentions.ConvertToROCDateString(first.ValidEDate),
                                                CreateDate = _dateExtentions.ConvertToROCDateString(first.CreateDate) ?? string.Empty,
                                                CreateUserId = first.CreateUserId,
                                                CreateUserName = first.CreateUserName,
                                                TxtDate = _dateExtentions.ConvertToROCDateString(first.TxtDate) ?? string.Empty,
                                                TxtUserId = first.TxtUserId,
                                                TxtUserName = first.TxtUserName
                                            };
                                        })
                                        .ToList();

                    return new PagedEntityResult<QyeryResult1060Dto>
                    {
                        TotalCount = totalCount,
                        Entity = resultList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetDelegateEntityList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得單筆代理人
        /// </summary>
        /// <param name="RowId"></param>
        public async Task<QyeryResult1060Dto> GetDelegateDetail(string RowId)
        {
            /* SQL參考
             * select 
                    a.USER_ID as ReviewUserId --申請人id
                    ,c.USER_NAME as ReviewUserName --申請人名字
                    ,c.OU_ID as OuId --申請人的科別
                    ,g.OU_NAME as OuName --申請人的科別名稱
                    ,a.TYPE_ID as FunId -- 功能id
                    ,b.TYPE_NAME as FunName --功能名稱
                    ,a.AGENT_USER as AgentUserId --代理人id
                    ,d.USER_NAME as AgentUserName  --代理人名稱
                    ,a.VALID_S_DATE as ValidSDate --代理日期起日
                    ,a.VALID_E_DATE as ValidEDate --代理日期迄日
                    ,a.rowid
                    ,a.CREATE_DATE as CreateDate --建立日期
                    ,a.CREATE_USER as CreateUserId --建立人員
                    ,e.USER_NAME  as CreateUserName --建立人員名稱
                    ,a.TXT_DATE as TxtDate --異動日期
                    ,a.TXT_USER as TxtUserId --異動人員
                    ,f.USER_NAME as TxtUserName --異動人員名稱
                from IAMCO_AGENT a
                join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                join IAMCO_USER c on a.USER_ID = c.USER_ID -- 申請人
                join IAMCO_USER d on d.USER_ID = a.AGENT_USER --代理人
                join IAMCO_USER e on a.CREATE_USER = e.USER_ID --建立人員
                join IAMCO_USER f on a.TXT_USER = f.USER_ID --異動人員
                join IAMCO_UNIT g on c.OU_ID = g.OU_ID --申請人的科別
                where a.rowid = 'AAAqnXACRAAAk7fAAB'
             * 
              
            */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetDelegateDetail");
            using (ScopeContext.PushProperty("GetDelegateDetail", "讀取單筆代理人設定基本資訊"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    // 先撈出一筆
                    sb.Append(@"
                             select 
                                a.USER_ID as ReviewUserId
                                ,c.USER_NAME as ReviewUserName
                                ,c.OU_ID as OuId
                                ,g.OU_NAME as OuName
                                ,a.TYPE_ID as FunctionId
                                ,b.TYPE_NAME as FunctionName
                                ,a.AGENT_USER as AgentUserId
                                ,d.USER_NAME as AgentUserName
                                ,a.VALID_S_DATE as ValidSDate
                                ,a.VALID_E_DATE as ValidEDate
                                ,a.rowid as ROW_ID
                                ,a.CREATE_DATE as CreateDate
                                ,a.CREATE_USER as CreateUserId
                                ,e.USER_NAME  as CreateUserName
                                ,a.TXT_DATE as TxtDate
                                ,a.TXT_USER as TxtUserId
                                ,f.USER_NAME as TxtUserName
                            from IAMCO_AGENT a
                            join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                            join IAMCO_USER c on a.USER_ID = c.USER_ID
                            join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                            join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                            join IAMCO_USER f on a.TXT_USER = f.USER_ID
                            join IAMCO_UNIT g on c.OU_ID = g.OU_ID
                             where a.rowid = :P_ROW_ID
                                ");
                    string sql = sb.ToString();

                    parameters.Add(new OracleParameter("P_ROW_ID", RowId));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetDelegateDetail");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList();

                    if (entityList.Count == 0)
                    {
                        return new QyeryResult1060Dto();
                    }

                    // 再撈出其他一樣的申請人+代理人+代理日期起日+代理日期迄日的資料
                    sb.Clear();
                    sb.Append(@"
                             select 
                                a.USER_ID as ReviewUserId
                                ,c.USER_NAME as ReviewUserName
                                ,c.OU_ID as OuId
                                ,g.OU_NAME as OuName
                                ,a.TYPE_ID as FunctionId
                                ,b.TYPE_NAME as FunctionName
                                ,a.AGENT_USER as AgentUserId
                                ,d.USER_NAME as AgentUserName
                                ,a.VALID_S_DATE as ValidSDate
                                ,a.VALID_E_DATE as ValidEDate
                                ,a.rowid as ROW_ID
                                ,a.CREATE_DATE as CreateDate
                                ,a.CREATE_USER as CreateUserId
                                ,e.USER_NAME  as CreateUserName
                                ,a.TXT_DATE as TxtDate
                                ,a.TXT_USER as TxtUserId
                                ,f.USER_NAME as TxtUserName
                            from IAMCO_AGENT a
                            join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                            join IAMCO_USER c on a.USER_ID = c.USER_ID
                            join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                            join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                            join IAMCO_USER f on a.TXT_USER = f.USER_ID
                            join IAMCO_UNIT g on c.OU_ID = g.OU_ID
                            where a.USER_ID = :ReviewUserId AND a.AGENT_USER = :AgentUserId AND TRUNC(a.VALID_S_DATE) = :ValidSDate 
                            AND TRUNC(a.VALID_E_DATE) = :ValidEDate
                            AND a.rowid <> :P_ROW_ID
                                ");
                    sql = sb.ToString();

                    var validSDate = Convert.ToDateTime(entityList[0].ValidSDate).Date;
                    var validEDate = Convert.ToDateTime(entityList[0].ValidEDate).Date;

                    parameters.Add(new OracleParameter("ValidSDate", OracleDbType.Date) { Value = validSDate });
                    parameters.Add(new OracleParameter("ValidEDate", OracleDbType.Date) { Value = validEDate });
                    parameters.Add(new OracleParameter("ReviewUserId", entityList[0].ReviewUserId));
                    parameters.Add(new OracleParameter("AgentUserId", entityList[0].AgentUserId));

                    var dictListDetail = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetDelegateDetail");

                    if (dictListDetail.Count > 0)
                    {
                        entityList.AddRange(dictListDetail
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList());
                    }

                    var first = entityList.First();

                    return new QyeryResult1060Dto
                    {
                        Row_Id = RowId,
                        OuId = first.OuId,
                        OuName = first.OuName,
                        FunId = entityList.Select(x => new FunIds
                        {
                            Row_Id = x.Row_Id,
                            FunId = x.FunctionId,
                            FunName = x.FunctionName
                        }).ToList(),
                        ReviewUserId = first.ReviewUserId,
                        ReviewUserName = first.ReviewUserName,
                        AgentUserId = first.AgentUserId,
                        AgentUserName = first.AgentUserName,
                        ValidSDate = _dateExtentions.ConvertToROCDateString(first.ValidSDate),
                        ValidEDate = _dateExtentions.ConvertToROCDateString(first.ValidEDate),                        
                        CreateDate = _dateExtentions.ConvertToROCDateString(first.CreateDate) ?? string.Empty,
                        CreateUserId = first.CreateUserId,
                        CreateUserName = first.CreateUserName,
                        TxtDate = _dateExtentions.ConvertToROCDateString(first.TxtDate) ?? string.Empty,
                        TxtUserId = first.TxtUserId,
                        TxtUserName = first.TxtUserName
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetDelegateDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認代理人主表，這個代理人的代理期間是否有重疊
        /// </summary>
        public async Task<bool> CheckAgentDateOverLapping(string UserId, string AgentUser, string TypeId, string ValidSDate, string ValidEDate)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckAgentDateOverLapping");
            using (ScopeContext.PushProperty("CheckAgentDateOverLapping", "確認代理人主表，這個代理人的代理期間是否有重疊"))
            {
                try
                {
                    // 主KEY是 USER_ID + TYPE_ID + AGENT_USER + VALID_S_DATE + VALID_E_DATE
                    var sql = @"
                        SELECT COUNT(1) AS CNT
                        FROM IAMCO_AGENT a
                        WHERE a.USER_ID = :USER_ID
                          AND a.TYPE_ID = :TYPE_ID
                          AND a.AGENT_USER = :AGENT_USER
                          AND a.VALID_S_DATE <= :VALID_E_DATE
                          AND a.VALID_E_DATE >= :VALID_S_DATE
                         ";

                    var validSDate = DateTime.ParseExact(ValidSDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    var validEDate = DateTime.ParseExact(ValidEDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

                    var parameters = new OracleParameter[]
                    {
                        new("USER_ID", UserId),
                        new("AGENT_USER", AgentUser),
                        new("TYPE_ID", TypeId),
                        new("VALID_S_DATE", OracleDbType.Date) { Value = validSDate },
                        new("VALID_E_DATE", OracleDbType.Date) { Value = validEDate },
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "CheckAgentDateOverLapping");

                    var count = dictList.Count > 0 && dictList[0].ContainsKey("CNT")
                        ? Convert.ToInt32(dictList[0]["CNT"])
                        : 0;

                    return count > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckAgentDateOverLapping Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認代理人主表有無資料
        /// </summary>
        public async Task<bool> CheckAgentExist(string RowId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckAgentExist");
            using (ScopeContext.PushProperty("CheckAgentExist", "確認代理人主表有無資料"))
            {
                try
                {
                    var sql = @"
                        SELECT COUNT(1) AS CNT
                        FROM IAMCO_AGENT a
                        WHERE a.rowid = :P_ROW_ID
                         ";

                    var parameters = new OracleParameter[]
                    {
                        new("P_ROW_ID", RowId),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "CheckAgentExist");

                    var count = dictList.Count > 0 && dictList[0].ContainsKey("CNT")
                        ? Convert.ToInt32(dictList[0]["CNT"])
                        : 0;

                    // 0 表示沒有資料
                    return count == 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"確認代理人主表有無資料失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認該代理人在 2000 未被使用
        /// </summary>
        public async Task<bool> CheckApplyFlowExist(string UserId, string ValidSDate, string ValidEDate)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckApplyFlowExist");
            using (ScopeContext.PushProperty("CheckApplyFlowExist", "確認該代理人在 2000 未被使用"))
            {
                try
                {
                    // --4.會審結束 9:結案(核定決行/不同意)
                    var sql = @"
                        select COUNT(*) AS CNT
                        from IAMCO_APPLY_FLOW
                        where FLOW_STATUS not in ('4', '9') 
                        and proxy_id = :UserId
                        and TRUNC(APPLY_DATE) >= :VALID_S_DATE and TRUNC(APPLY_DATE) <= :VALID_E_DATE
                         ";

                    var culture = new System.Globalization.CultureInfo("zh-TW");

                    var validSDate = DateTime.Parse(ValidSDate, culture).Date;
                    var validEDate = DateTime.Parse(ValidEDate, culture).Date;

                    //var validSDate = DateTime.ParseExact(ValidSDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    //var validEDate = DateTime.ParseExact(ValidEDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

                    var parameters = new OracleParameter[]
                    {
                        new("UserId", UserId),
                        new("VALID_S_DATE", OracleDbType.Date) { Value = validSDate },
                        new("VALID_E_DATE", OracleDbType.Date) { Value = validEDate },
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "CheckApplyFlowExist");

                    var count = dictList.Count > 0 && dictList[0].ContainsKey("CNT")
                        ? Convert.ToInt32(dictList[0]["CNT"])
                        : 0;

                    // 0 表示沒有資料
                    return count == 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckApplyFlowExist 失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得資料庫中，現有的代理人資料，讓更新作業做比對
        /// </summary>
        public async Task<List<QyeryResult1060Dto>> GetInDbDelegateData(string RowId)
        {
            /* SQL參考
             * select 
                    a.USER_ID as ReviewUserId --申請人id
                    ,c.USER_NAME as ReviewUserName --申請人名字
                    ,a.TYPE_ID as FunId -- 功能id
                    ,b.TYPE_NAME as FunName --功能名稱
                    ,a.AGENT_USER as AgentUserId --代理人id
                    ,d.USER_NAME as AgentUserName  --代理人名稱
                    ,a.VALID_S_DATE as ValidSDate --代理日期起日
                    ,a.VALID_E_DATE as ValidEDate --代理日期迄日
                    ,a.rowid
                    ,a.CREATE_DATE as CreateDate --建立日期
                    ,a.CREATE_USER as CreateUserId --建立人員
                    ,e.USER_NAME  as CreateUserName --建立人員名稱
                    ,a.TXT_DATE as TxtDate --異動日期
                    ,a.TXT_USER as TxtUserId --異動人員
                    ,f.USER_NAME as TxtUserName --異動人員名稱
                from IAMCO_AGENT a
                join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                join IAMCO_USER c on a.USER_ID = c.USER_ID -- 申請人
                join IAMCO_USER d on d.USER_ID = a.AGENT_USER --代理人
                join IAMCO_USER e on a.CREATE_USER = e.USER_ID --建立人員
                join IAMCO_USER f on a.TXT_USER = f.USER_ID --異動人員
                where a.rowid = 'AAAqnXACRAAAk7fAAB'
             * 
            */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetInDbDelegateData");
            using (ScopeContext.PushProperty("GetInDbDelegateData", "讀取目前資料庫中代理人的資料"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    // 先撈出一筆
                    sb.Append(@"
                             select 
                                a.USER_ID as ReviewUserId
                                ,c.USER_NAME as ReviewUserName
                                ,a.TYPE_ID as FunctionId
                                ,b.TYPE_NAME as FunctionName
                                ,a.AGENT_USER as AgentUserId
                                ,d.USER_NAME as AgentUserName
                                ,a.VALID_S_DATE as ValidSDate
                                ,a.VALID_E_DATE as ValidEDate
                                ,a.rowid as ROW_ID
                                ,a.CREATE_DATE as CreateDate
                                ,a.CREATE_USER as CreateUserId
                                ,e.USER_NAME  as CreateUserName
                                ,a.TXT_DATE as TxtDate
                                ,a.TXT_USER as TxtUserId
                                ,f.USER_NAME as TxtUserName
                            from IAMCO_AGENT a
                            join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                            join IAMCO_USER c on a.USER_ID = c.USER_ID
                            join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                            join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                            join IAMCO_USER f on a.TXT_USER = f.USER_ID
                             where a.rowid = :P_ROW_ID
                                ");
                    string sql = sb.ToString();

                    parameters.Add(new OracleParameter("P_ROW_ID", RowId));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetInDbDelegateData");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList();

                    if (entityList.Count == 0)
                    {
                        return new List<QyeryResult1060Dto>();
                    }

                    // 再撈出其他一樣的申請人+代理人+代理日期起日+代理日期迄日的資料
                    sb.Clear();
                    sb.Append(@"
                             select 
                                a.USER_ID as ReviewUserId
                                ,c.USER_NAME as ReviewUserName
                                ,a.TYPE_ID as FunctionId
                                ,b.TYPE_NAME as FunctionName
                                ,a.AGENT_USER as AgentUserId
                                ,d.USER_NAME as AgentUserName
                                ,a.VALID_S_DATE as ValidSDate
                                ,a.VALID_E_DATE as ValidEDate
                                ,a.rowid as ROW_ID
                                ,a.CREATE_DATE as CreateDate
                                ,a.CREATE_USER as CreateUserId
                                ,e.USER_NAME  as CreateUserName
                                ,a.TXT_DATE as TxtDate
                                ,a.TXT_USER as TxtUserId
                                ,f.USER_NAME as TxtUserName
                            from IAMCO_AGENT a
                            join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                            join IAMCO_USER c on a.USER_ID = c.USER_ID
                            join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                            join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                            join IAMCO_USER f on a.TXT_USER = f.USER_ID
                            where a.USER_ID = :ReviewUserId AND a.AGENT_USER = :AgentUserId AND TRUNC(a.VALID_S_DATE) = :ValidSDate 
                            AND TRUNC(a.VALID_E_DATE) = :ValidEDate
                            AND a.rowid <> :P_ROW_ID
                                ");
                    sql = sb.ToString();

                    var validSDate = Convert.ToDateTime(entityList[0].ValidSDate).Date;
                    var validEDate = Convert.ToDateTime(entityList[0].ValidEDate).Date;

                    parameters.Add(new OracleParameter("ValidSDate", OracleDbType.Date) { Value = validSDate });
                    parameters.Add(new OracleParameter("ValidEDate", OracleDbType.Date) { Value = validEDate });
                    parameters.Add(new OracleParameter("ReviewUserId", entityList[0].ReviewUserId));
                    parameters.Add(new OracleParameter("AgentUserId", entityList[0].AgentUserId));

                    var dictListDetail = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetDelegateDetail");

                    if (dictListDetail.Count > 0)
                    {
                        entityList.AddRange(dictListDetail
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList());
                    }

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetDelegateDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新完成後，取得資料庫中，現有的代理人資料，回傳給前端
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="AgentUser"></param>
        /// <param name="ValidSDate"></param>
        /// <param name="ValidEDate"></param>
        public async Task<List<QyeryResult1060Dto>> GetInDbDelegateData2(string UserId, string AgentUser, string ValidSDate, string ValidEDate)
        {
            /* SQL參考
             * select 
                    a.USER_ID as ReviewUserId --申請人id
                    ,c.USER_NAME as ReviewUserName --申請人名字
                    ,a.TYPE_ID as FunId -- 功能id
                    ,b.TYPE_NAME as FunName --功能名稱
                    ,a.AGENT_USER as AgentUserId --代理人id
                    ,d.USER_NAME as AgentUserName  --代理人名稱
                    ,a.VALID_S_DATE as ValidSDate --代理日期起日
                    ,a.VALID_E_DATE as ValidEDate --代理日期迄日
                    ,a.rowid
                    ,a.CREATE_DATE as CreateDate --建立日期
                    ,a.CREATE_USER as CreateUserId --建立人員
                    ,e.USER_NAME  as CreateUserName --建立人員名稱
                    ,a.TXT_DATE as TxtDate --異動日期
                    ,a.TXT_USER as TxtUserId --異動人員
                    ,f.USER_NAME as TxtUserName --異動人員名稱
                from IAMCO_AGENT a
                join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                join IAMCO_USER c on a.USER_ID = c.USER_ID -- 申請人
                join IAMCO_USER d on d.USER_ID = a.AGENT_USER --代理人
                join IAMCO_USER e on a.CREATE_USER = e.USER_ID --建立人員
                join IAMCO_USER f on a.TXT_USER = f.USER_ID --異動人員
                where a.USER_ID = :UserId AND a.AGENT_USER = :AgentUser AND TRUNC(a.VALID_S_DATE) = :ValidSDate AND TRUNC(a.VALID_E_DATE) = :ValidEDate
             * 
            */

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetInDbDelegateData");
            using (ScopeContext.PushProperty("GetInDbDelegateData", "讀取目前資料庫中代理人的資料"))
            {
                try
                {
                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    // 先撈出一筆
                    sb.Append(@"
                             select 
                                a.USER_ID as ReviewUserId
                                ,c.USER_NAME as ReviewUserName
                                ,a.TYPE_ID as FunctionId
                                ,b.TYPE_NAME as FunctionName
                                ,a.AGENT_USER as AgentUserId
                                ,d.USER_NAME as AgentUserName
                                ,a.VALID_S_DATE as ValidSDate
                                ,a.VALID_E_DATE as ValidEDate
                                ,a.rowid as ROW_ID
                                ,a.CREATE_DATE as CreateDate
                                ,a.CREATE_USER as CreateUserId
                                ,e.USER_NAME  as CreateUserName
                                ,a.TXT_DATE as TxtDate
                                ,a.TXT_USER as TxtUserId
                                ,f.USER_NAME as TxtUserName
                            from IAMCO_AGENT a
                            join IAMCO_AGENT_TYPE b on a.TYPE_ID = b.TYPE_ID
                            join IAMCO_USER c on a.USER_ID = c.USER_ID
                            join IAMCO_USER d on d.USER_ID = a.AGENT_USER
                            join IAMCO_USER e on a.CREATE_USER = e.USER_ID
                            join IAMCO_USER f on a.TXT_USER = f.USER_ID
                            where a.USER_ID = :UserId AND a.AGENT_USER = :AgentUser AND TRUNC(a.VALID_S_DATE) = :ValidSDate AND TRUNC(a.VALID_E_DATE) = :ValidEDate
                                ");
                    string sql = sb.ToString();

                    var validSDate = DateTime.ParseExact(ValidSDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date;
                    var validEDate = DateTime.ParseExact(ValidEDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date;

                    parameters.Add(new OracleParameter("ValidSDate", OracleDbType.Date) { Value = validSDate });
                    parameters.Add(new OracleParameter("ValidEDate", OracleDbType.Date) { Value = validEDate });

                    parameters.Add(new OracleParameter("UserId", UserId));
                    parameters.Add(new OracleParameter("AgentUser", AgentUser));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetInDbDelegateData");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<QyeryResult1060Dto>(dict))
                                    .ToList();

                    if (entityList.Count == 0)
                    {
                        return new List<QyeryResult1060Dto>();
                    }

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetDelegateDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 新增代理人設定基本資料
        /// </summary>
        public async Task<int> CreateDelegate(IAMNC1060AddDto AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateDelegate");
            using (ScopeContext.PushProperty("CreateDelegate", "新增代理人設定基本資料"))
            {
                try
                {
                    var Insert = new List<IAMNC1060AddDto>();


                    if (AddDto.FunId.Count > 0)
                    {
                        foreach (var item in AddDto.FunId)
                        {
                            var newAddDto = new IAMNC1060AddDto
                            {
                                FunctionId = item.FunId,
                                ReviewUserId = AddDto.ReviewUserId,
                                AgentUserId = AddDto.AgentUserId,
                                ValidSDate = AddDto.ValidSDate,
                                ValidEDate = AddDto.ValidEDate
                            };
                            Insert.Add(newAddDto);
                        }
                    }

                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertDelegate(conn, tran, Insert, loginContext);

                        // 寫入LOG表
                        await InsertDelegateLog(conn, tran, Insert, loginContext, "I");
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $" 新增代理人設定基本資料失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 寫入代理人主表
        /// </summary>
        private async Task<int> InsertDelegate(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext)
        {

            try
            {
                var sql = @"INSERT INTO IAMCO_AGENT (
                                            USER_ID
                                          , AGENT_USER
                                          , TYPE_ID
                                          , VALID_S_DATE
                                          , VALID_E_DATE
                                          , CREATE_DATE
                                          , CREATE_USER
                                          , TXT_DATE
                                          , TXT_USER
                                 ) VALUES (
                                            :USER_ID
                                          , :AGENT_USER
                                          , :TYPE_ID
                                          , :VALID_S_DATE 
                                          , :VALID_E_DATE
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
                    command.ArrayBindCount = AddDto.Count;

                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, AddDto.Select(x => x.ReviewUserId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("AGENT_USER", OracleDbType.Varchar2, AddDto.Select(x => x.AgentUserId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.Select(x => x.FunctionId).ToArray(), ParameterDirection.Input);

                    command.Parameters.Add("VALID_S_DATE",OracleDbType.Date, AddDto.Select(x => DateTime.ParseExact(x.ValidSDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date).ToArray(),
                                ParameterDirection.Input);
                    command.Parameters.Add("VALID_E_DATE", OracleDbType.Date, AddDto.Select(x => DateTime.ParseExact(x.ValidEDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date).ToArray(),
                                ParameterDirection.Input);

                    command.Parameters.Add("CREATE_USER", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();
                    return rows;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"代理人主表 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 更新代理人設定基本資料
        /// </summary>
        public async Task<int> UpdateDelegate(IAMNC1060UpdateDto UpDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateDelegate");
            using (ScopeContext.PushProperty("UpdateDelegate", "更新代理人設定基本資料"))
            {
                try
                {
                    var inserts = new List<IAMNC1060AddDto>();
                    var updates = new List<IAMNC1060AddDto>();
                    // 更新的資料要寫入LOG表(拿原本的資料去寫)
                    var updateLogs = new List<IAMNC1060AddDto>();                    
                    var deletes = new List<IAMNC1060AddDto>();
                    // 刪除的資料要寫入LOG表(拿原本的資料去寫)
                    var deleteLogs = new List<IAMNC1060AddDto>();

                    // 新增的
                    var insertItems = UpDto.FunId
                                     .Where(x => x != null && string.IsNullOrWhiteSpace(x.Row_Id))
                                     .ToList();

                    // 更新的
                    var updateItems = UpDto.FunId
                                     .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Row_Id))
                                     .ToList();

                    // 目前在資料庫中的
                    var dbRows = await GetInDbDelegateData(UpDto.Row_Id);
                    // 更新的資料將 ROW_ID 拿出來
                    var requestRowIds = UpDto.FunId
                                        .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Row_Id))
                                        .Select(x => x!.Row_Id!)
                                        .ToHashSet();
                    // 更新的資料透過 ROW_ID 拿出來，要放入到 LOG 中
                    var updateLogRowIds = dbRows
                                        .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Row_Id))
                                        .Where(x => requestRowIds.Contains(x.Row_Id!))
                                        .ToList();

                    // 更新的資料 ROW_ID 與目前資料庫中的做比對，找出要刪除的資料
                    var deleteRows = dbRows
                        .Where(x => x != null && !string.IsNullOrWhiteSpace(x.Row_Id))
                        .Where(x => !requestRowIds.Contains(x.Row_Id!))
                        .ToList();

                    #region 處理要新增、更新、刪除的資料
                    foreach (var item in insertItems)
                    {
                        var newAddDto = new IAMNC1060AddDto
                        {
                            FunctionId = item.FunId,
                            ReviewUserId = UpDto.ReviewUserId,
                            AgentUserId = UpDto.AgentUserId,
                            ValidSDate = UpDto.ValidSDate,
                            ValidEDate = UpDto.ValidEDate
                        };
                        inserts.Add(newAddDto);
                    }

                    // 準備要更新的資料
                    foreach (var item in updateItems)
                    {
                        updates.Add(new IAMNC1060AddDto
                        {
                            Row_Id = item.Row_Id,
                            FunctionId = item.FunId,
                            ReviewUserId = UpDto.ReviewUserId,
                            AgentUserId = UpDto.AgentUserId,
                            ValidSDate = UpDto.ValidSDate,
                            ValidEDate = UpDto.ValidEDate
                        });
                    }

                    // 原始的資料，要拿去記錄到 LOG 表，表示這些資料被更新了
                    foreach (var item in updateLogRowIds)
                    {
                        // 日期轉換: 資料庫撈出來的是 2026/10/2 上午 12:00:00 -> 西元年 yyyyMMdd 格式字串（無時間）
                        item.ValidSDate = DateTime.Parse(item.ValidSDate).ToString("yyyyMMdd");
                        item.ValidEDate = DateTime.Parse(item.ValidEDate).ToString("yyyyMMdd");

                        updateLogs.Add(new IAMNC1060AddDto
                        {
                            Row_Id = item.Row_Id,
                            FunctionId = item.FunctionId,
                            ReviewUserId = item.ReviewUserId,
                            AgentUserId = item.AgentUserId,
                            ValidSDate = item.ValidSDate,
                            ValidEDate = item.ValidEDate
                        });
                    }

                    foreach (var item in deleteRows)
                    {
                        // 日期轉換: 資料庫撈出來的是 2026/10/2 上午 12:00:00 -> 西元年 yyyyMMdd 格式字串（無時間）
                        item.ValidSDate = DateTime.Parse(item.ValidSDate).ToString("yyyyMMdd");
                        item.ValidEDate = DateTime.Parse(item.ValidEDate).ToString("yyyyMMdd");

                        deletes.Add(new IAMNC1060AddDto
                        {
                            Row_Id = item.Row_Id,
                            FunctionId = item.FunctionId,
                            ReviewUserId = item.ReviewUserId,
                            AgentUserId = item.AgentUserId,
                            ValidSDate = item.ValidSDate,
                            ValidEDate = item.ValidEDate
                        });
                    }
                    #endregion

                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        if (inserts.Count > 0)
                        {
                            // 寫入主表
                            await InsertDelegate(conn, tran, inserts, loginContext);
                            // 寫入LOG表
                            await InsertDelegateLog(conn, tran, inserts, loginContext, "I");
                        }

                        if (updates.Count > 0)
                        {
                            // 寫入LOG表
                            await InsertDelegateLog(conn, tran, updateLogs, loginContext, "U");
                            // 更新主表
                            await UpdateDelegateTable(conn, tran, updates, loginContext);
                        }

                        if (deletes.Count > 0)
                        {
                            // 寫入LOG表
                            await InsertDelegateLog(conn, tran, deletes, loginContext, "D");
                            // 刪除主表
                            await DeleteDelegateTable(conn, tran, deletes, loginContext);
                        }
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateDelegate 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新代理人主表
        /// </summary>
        public async Task<int> UpdateDelegateTable(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateDelegateTable");
            using (ScopeContext.PushProperty("UpdateDelegateTable", "更新代理人主表"))
            {
                try
                {
                    var sql = @"
                                UPDATE IAMCO_AGENT
                                SET 
                                    AGENT_USER = :AGENT_USER,
                                    TYPE_ID = :TYPE_ID,
                                    VALID_S_DATE = :VALID_S_DATE,
                                    VALID_E_DATE = :VALID_E_DATE,
                                    TXT_DATE = SYSDATE,
                                    TXT_USER = :TXT_USER
                                 WHERE USER_ID = :USER_ID
                                    AND ROWID = :P_ROW_ID
                                ";

                    using var command = connection.CreateCommand();

                    command.Transaction = transaction;
                    command.CommandText = sql;
                    command.BindByName = true;
                    command.ArrayBindCount = AddDto.Count;

                    command.Parameters.Add("USER_ID", OracleDbType.Varchar2, AddDto.Select(x => x.ReviewUserId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("AGENT_USER", OracleDbType.Varchar2, AddDto.Select(x => x.AgentUserId).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.Select(x => x.FunctionId).ToArray(), ParameterDirection.Input);

                    command.Parameters.Add("VALID_S_DATE", OracleDbType.Date, AddDto.Select(x => DateTime.ParseExact(x.ValidSDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date).ToArray(),
                               ParameterDirection.Input);
                    command.Parameters.Add("VALID_E_DATE", OracleDbType.Date, AddDto.Select(x => DateTime.ParseExact(x.ValidEDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).Date).ToArray(),
                                ParameterDirection.Input);

                    command.Parameters.Add("P_ROW_ID", OracleDbType.Varchar2, AddDto.Select(x => x.Row_Id).ToArray(), ParameterDirection.Input);
                    command.Parameters.Add("TXT_USER", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input);

                    var rows = await command.ExecuteNonQueryAsync();

                    return rows;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"Update IAMCO_AGENT 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除代理人資料設定資本資料
        /// </summary>
        public async Task<int> DeleteDelegate(string RowId, LoginContext loginContext)
        {
            // 刪除的資料要寫入LOG表(拿原本的資料去寫)
            var deleteLogs = new List<IAMNC1060AddDto>();

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteDelegate");
            using (ScopeContext.PushProperty("DeleteDelegate", "刪除代理人設定基本資料"))
            {
                try
                {
                    // 目前在資料庫中的
                    var dbRows = await GetInDbDelegateData(RowId);

                    #region 處理要新增、更新、刪除的資料
                    foreach (var item in dbRows)
                    {
                        // 日期轉換: 資料庫撈出來的是 2026/10/2 上午 12:00:00 -> 西元年 yyyyMMdd 格式字串（無時間）
                        item.ValidSDate = DateTime.Parse(item.ValidSDate).ToString("yyyyMMdd");
                        item.ValidEDate = DateTime.Parse(item.ValidEDate).ToString("yyyyMMdd");

                        deleteLogs.Add(new IAMNC1060AddDto
                        {
                            Row_Id = item.Row_Id,
                            FunctionId = item.FunctionId,
                            ReviewUserId = item.ReviewUserId,
                            AgentUserId = item.AgentUserId,
                            ValidSDate = item.ValidSDate,
                            ValidEDate = item.ValidEDate
                        });
                    }
                    #endregion

                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入LOG表
                        await InsertDelegateLog(conn, tran, deleteLogs, loginContext, "D");

                        // 刪除主表
                        await DeleteDelegateTable(conn, tran, deleteLogs, loginContext);

                       
                    });

                    return success ? 1 : 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteDelegate 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除代理人主表
        /// </summary>
        public async Task<int> DeleteDelegateTable(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteDelegateTable");
            using (ScopeContext.PushProperty("DeleteDelegateTable", "刪除代理人主表"))
            {
                try
                {
                    var sql = @"
                                DELETE IAMCO_AGENT
                                 WHERE ROWID = :P_ROW_ID
                                "
                    ;

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sql;
                        command.BindByName = true;
                        command.ArrayBindCount = AddDto.Count;

                        command.Parameters.Add("P_ROW_ID", OracleDbType.Varchar2, AddDto.Select(x => x.Row_Id).ToArray(), ParameterDirection.Input);

                        var rows = await command.ExecuteNonQueryAsync();
                        return rows;
                    }
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteDelegate 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 取得同單位的使用者清單
        /// </summary>
        public async Task<PagedEntityResult<UserSameOuid1060Dto>> GetUsersAsync(IAMNC1060QueryUnitDto query)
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

        #region 新增記錄到 LOG 表
        /// <summary>
        /// 代理人主表的LOG表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        private async Task InsertDelegateLog(OracleConnection connection, OracleTransaction transaction, List<IAMNC1060AddDto> AddDto, LoginContext loginContext, string Acton)
        {
            try
            {
                var Insert = new List<IAMNC1060AddDto>();

                var insertLogSql = @"
                            INSERT INTO IAMCO_AGENT_LOG
                            (
                                  USER_ID
                                , AGENT_USER
                                , TYPE_ID
                                , VALID_S_DATE
                                , VALID_E_DATE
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
                                , AGENT_USER
                                , TYPE_ID
                                , VALID_S_DATE
                                , VALID_E_DATE
                                , CREATE_DATE
                                , CREATE_USER
                                , TXT_DATE
                                , TXT_USER
                                , :TXT_MARK
                                , :LOG_USER_ID
                                , SYSDATE
                            FROM IAMCO_AGENT
                            WHERE USER_ID = :USER_ID AND AGENT_USER = :AGENT_USER AND VALID_S_DATE = :VALID_S_DATE AND VALID_E_DATE = :VALID_E_DATE ";
              

                var validSDate = DateTime.ParseExact(AddDto[0].ValidSDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                var ValidEDate = DateTime.ParseExact(AddDto[0].ValidEDate!, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

                if (Acton.ToUpper() == "U" || Acton.ToUpper() == "D")
                {
                    insertLogSql += " AND TYPE_ID = :TYPE_ID ";

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = insertLogSql;
                        command.BindByName = true;
                        command.ArrayBindCount = AddDto.Count;

                        command.Parameters.Add("TYPE_ID", OracleDbType.Varchar2, AddDto.Select(x => x.FunctionId).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("USER_ID", OracleDbType.Varchar2, Enumerable.Repeat(AddDto[0].ReviewUserId, AddDto.Count).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("AGENT_USER", OracleDbType.Varchar2, Enumerable.Repeat(AddDto[0].AgentUserId, AddDto.Count).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("VALID_S_DATE", OracleDbType.Date, Enumerable.Repeat(validSDate, AddDto.Count).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("VALID_E_DATE", OracleDbType.Date, Enumerable.Repeat(ValidEDate, AddDto.Count).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("TXT_MARK", OracleDbType.Varchar2, Enumerable.Repeat(Acton, AddDto.Count).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input));

                        await command.ExecuteNonQueryAsync();
                    }
                }
                else
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = insertLogSql;
                        command.BindByName = true;

                        command.Parameters.Add(
                               new OracleParameter("TXT_MARK", OracleDbType.Varchar2)
                               {
                                   Value = Acton
                               });
                        //command.Parameters.Add(
                        //  new OracleParameter("TypeId", OracleDbType.Varchar2)
                        //  {
                        //      Value = AddDto.FunId
                        //  });
                        command.Parameters.Add(
                          new OracleParameter("USER_ID", OracleDbType.Varchar2)
                          {
                              Value = AddDto[0].ReviewUserId
                          });
                        command.Parameters.Add(
                         new OracleParameter("AGENT_USER", OracleDbType.Varchar2)
                         {
                             Value = AddDto[0].AgentUserId
                         });
                        command.Parameters.Add(
                         new OracleParameter("VALID_S_DATE", OracleDbType.Date)
                         {
                             Value = validSDate
                         });
                        command.Parameters.Add(
                           new OracleParameter("VALID_E_DATE", OracleDbType.Date)
                           {
                               Value = ValidEDate
                           });
                        command.Parameters.Add(
                          new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2)
                          {
                              Value = loginContext.UserId
                          });

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"代理人主表LOG 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }
        #endregion
    }
}
