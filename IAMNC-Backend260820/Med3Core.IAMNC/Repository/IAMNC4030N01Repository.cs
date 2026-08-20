using Amazon.Auth.AccessControlPolicy;
using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using Snappier;
using System.Diagnostics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC4030N01Repository : IIAMNC4030N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC4030N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;
        private readonly IKmsRepository _kmsRepository;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC4030N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC4030N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions, IKmsRepository kmsRepository)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
            _kmsRepository = kmsRepository;
        }

        /// <summary>
        /// 讀取密碼原則資料
        /// </summary>
        /// <returns></returns>
        public async Task<RuleLWODEntity?> GetRuleLWOD()
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRuleLWOD");
            using (ScopeContext.PushProperty("GetRuleLWOD", "讀取密碼原則資料"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Select * From IAMCO_RULE_LWOD ");
                    var sql = sb.ToString();
                    var parameters = new List<OracleParameter>();


                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetRuleLWOD");
                    var data = dictList.Select(d => _entityHelper.Convert<RuleLWODEntity>(d)).FirstOrDefault();

                    if (!string.IsNullOrEmpty(data.LWOD))
                    {
                        //本機無法用加解密 測試用明碼
                        var lwod = new[] { data.LWOD };
                        var lwodDecrypted = (await _kmsRepository.GetDecrypted(lwod));
                        data.LWOD = lwodDecrypted.Length > 0 ? lwodDecrypted.First() : "";
                    }
                    return data;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRuleLWOD 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新密碼原則
        /// </summary>
        /// <param name="updateRuleLWODEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> UpdateRuleLWOD(UpdateRuleLWODQueries updateRuleLWODEntity, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateRuleLWOD");
            using (ScopeContext.PushProperty("UpdateRuleLWOD", "更新密碼原則"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("UPDATE IAMCO_RULE_LWOD SET ");
                    sb.AppendLine("       PASS_MIN_LEN = :passMinLen");
                    sb.AppendLine("     , PASS_NO_SAME_ID_NAME = :passNoSameIdName");
                    sb.AppendLine("     , PASS_NO_SPEC_CHAR = :passNoSpecChar");
                    sb.AppendLine("     , PASS_MIX_CHAR_NUM = :passMixCharNum");
                    sb.AppendLine("     , PASS_NO_SAME_TIMES = :passNoSameTimes");
                    sb.AppendLine("     , PASS_NO_DEFAULT = :passNoDefault");
                    sb.AppendLine("     , LWOD = :lwod");
                    sb.AppendLine("     , TXT_DATE = sysdate");
                    sb.AppendLine("     , TXT_USER = :txtUser");

                    if (!string.IsNullOrEmpty(updateRuleLWODEntity.Lwod))
                    {
                        var lwod = new[] { updateRuleLWODEntity.Lwod };
                        var lwodEncrypted = await _kmsRepository.GetEncrypted(lwod);
                        updateRuleLWODEntity.Lwod = lwodEncrypted.First();
                    }

                    var parameters = new
                    {
                        passMinLen = updateRuleLWODEntity.PassMinLen,
                        passNoSameIdName = updateRuleLWODEntity.PassNoSameIdName,
                        passNoSpecChar = updateRuleLWODEntity.PassNoSpecChar,
                        passMixCharNum = updateRuleLWODEntity.PassMixCharNum,
                        passNoSameTimes = updateRuleLWODEntity.PassNoSameTimes,
                        passNoDefault = updateRuleLWODEntity.PassNoDefault,
                        lwod = updateRuleLWODEntity.Lwod,
                        txtUser = userId,
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sb.ToString(), parameters, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateRuleLWOD 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 寫入密碼原則LOG
        /// </summary>
        /// <param name="getRuleLWODEntity"></param>
        /// <returns></returns>
        public async Task<bool> InsertRuleLWODLog(RuleLWODEntity getRuleLWODEntity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRuleLWODLog");
            using (ScopeContext.PushProperty("InsertRuleLWODLog", "寫入密碼原則LOG"))
            {
                try
                {
                    var sb = new StringBuilder();

                    sb.AppendLine("INSERT INTO IAMCO_RULE_LWOD_LOG (");
                    sb.AppendLine("            PASS_MIN_LEN");
                    sb.AppendLine("          , PASS_NO_SAME_ID_NAME");
                    sb.AppendLine("          , PASS_NO_SPEC_CHAR ");
                    sb.AppendLine("          , PASS_MIX_CHAR_NUM");
                    sb.AppendLine("          , PASS_NO_SAME_TIMES");
                    sb.AppendLine("          , PASS_NO_DEFAULT");
                    sb.AppendLine("          , LWOD");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , TXT_MARK");
                    sb.AppendLine("          , LOG_USER");
                    sb.AppendLine("          , LOG_DATE");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :passMinLen");
                    sb.AppendLine("          , :passNoSameIdName");
                    sb.AppendLine("          , :passNoSpecChar");
                    sb.AppendLine("          , :passMixCharNum");
                    sb.AppendLine("          , :passNoSameTimes");
                    sb.AppendLine("          , :passNoDefault");
                    sb.AppendLine("          , :lwod");
                    sb.AppendLine("          , TO_DATE(:createDate, 'YYYY/MM/DD HH24:MI:SS')");
                    sb.AppendLine("          , :createUser");
                    sb.AppendLine("          , TO_DATE(:txtDate, 'YYYY/MM/DD HH24:MI:SS')");
                    sb.AppendLine("          , :txtUser");
                    sb.AppendLine("          , :txtMark");
                    sb.AppendLine("          , :logUser");
                    sb.AppendLine("          , sysdate");
                    sb.AppendLine(")");

                    var lwod = new[] { getRuleLWODEntity.LWOD };
                    var lwodEncrypted = await _kmsRepository.GetEncrypted(lwod);
                    getRuleLWODEntity.LWOD = lwodEncrypted.First();

                    var createDateTime = DateTime.Parse(getRuleLWODEntity.CREATE_DATE).ToString("yyyy/MM/dd HH:mm:ss");
                    var txtDateTime = DateTime.Parse(getRuleLWODEntity.TXT_DATE).ToString("yyyy/MM/dd HH:mm:ss");

                    var parameters = new
                    {
                        passMinLen = getRuleLWODEntity.PASS_MIN_LEN,
                        passNoSameIdName = getRuleLWODEntity.PASS_NO_SAME_ID_NAME,
                        passNoSpecChar = getRuleLWODEntity.PASS_NO_SPEC_CHAR,
                        passMixCharNum = getRuleLWODEntity.PASS_MIX_CHAR_NUM,
                        passNoSameTimes = getRuleLWODEntity.PASS_NO_SAME_TIMES,
                        passNoDefault = getRuleLWODEntity.PASS_NO_DEFAULT,
                        lwod = getRuleLWODEntity.LWOD,
                        createDate = createDateTime,
                        createUser = getRuleLWODEntity.CREATE_USER,
                        txtDate = txtDateTime,
                        txtUser = getRuleLWODEntity.TXT_USER,
                        txtMark = "U",
                        logUser = getRuleLWODEntity.TXT_USER
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sb.ToString(), parameters, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertRuleLWODLog 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 讀取密碼原則資料
        /// </summary>
        /// <returns></returns>
        public async Task<RuleAcctEntity?> FindRuleAcct(string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRuleAcct");
            using (ScopeContext.PushProperty("GetRuleAcct", "讀取帳號與期限原則資料"))
            {
                try
                {
                   
                    var sb = new StringBuilder();
                    sb.AppendLine("Select * From IAMCO_RULE_ACCT");
                    sb.AppendLine("     Where AP_ID = :apId");

                    var sql = sb.ToString();

                    var parameters = new[]
                    {
                        new OracleParameter("apId", apId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetRuleAcct");
                    var data = dictList.Select(d => _entityHelper.Convert<RuleAcctEntity>(d)).FirstOrDefault();

                    return data;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRuleAcct 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 讀取密碼原則資料
        /// </summary>
        /// <returns></returns>
        public async Task<List<RuleAcctEntity>?> GetRuleAcct(string[] apIds)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRuleAcct");
            using (ScopeContext.PushProperty("GetRuleAcct", "讀取帳號與期限原則資料"))
            {
                try
                {

                    var sb = new StringBuilder();
                    sb.AppendLine("Select * From IAMCO_RULE_ACCT");
                    sb.AppendLine("     Where ");
                    sb.AppendLine(BuildApId(apIds));
                    var sql = sb.ToString();

                    var parameters = new List<OracleParameter>();


                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetRuleAcct");
                    var data = dictList.Select(d => _entityHelper.Convert<RuleAcctEntity?>(d)).ToList();

                    return data;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRuleAcct 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 寫入帳號與期限原則
        /// </summary>
        /// <param name="updateRuleAcctEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> InsertRuleAcct(UpdateRuleAcctQueries updateRuleAcctEntity, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRuleAcct");
            using (ScopeContext.PushProperty("InsertRuleAcct", "寫入帳號與期限原則"))
            {
                try
                {
                    var sb = new StringBuilder();

                    sb.AppendLine("INSERT INTO IAMCO_RULE_ACCT (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , USER_ID_MIN_LEN");
                    sb.AppendLine("          , ID_DISABLE_IN_DAYS");
                    sb.AppendLine("          , PASS_CHANGE_IN_DAYS");
                    sb.AppendLine("          , ID_UNLOCK_IN_MINS");
                    sb.AppendLine("          , ID_LOCK_IN_CONT_TIMES");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :apId");
                    sb.AppendLine("          , :userIdMinLen");
                    sb.AppendLine("          , :idDisableInDays");
                    sb.AppendLine("          , :passChangeInDays");
                    sb.AppendLine("          , :idUnlockInMins");
                    sb.AppendLine("          , :idLockInContTimes");
                    sb.AppendLine("          , sysdate");
                    sb.AppendLine("          , :createUser");
                    sb.AppendLine("          , sysdate");
                    sb.AppendLine("          , :txtUser");
                    sb.AppendLine(")");

                    var insertParams = new List<object>();
                    for (int i = 0; i < updateRuleAcctEntity.ApIds.Length; i++)
                    {
                        insertParams.Add(new
                        {
                            apId = updateRuleAcctEntity.ApIds[i],
                            userIdMinLen = updateRuleAcctEntity.UserIdMinLen,
                            idDisableInDays = updateRuleAcctEntity.IdDisableInDays,
                            passChangeInDays = updateRuleAcctEntity.PassChangeInDays,
                            idUnlockInMins = updateRuleAcctEntity.IdUnlockInMins,
                            idLockInContTimes = updateRuleAcctEntity.IdLockInContTimes,
                            createUser = userId,
                            txtUser = userId
                        });
                    }

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sb.ToString(), insertParams, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertRuleAcct 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新帳號與期限原則
        /// </summary>
        /// <param name="updateRuleAcctEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> UpdateRuleAcct(UpdateRuleAcctQueries updateRuleAcctEntity, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateRuleLWOD");
            using (ScopeContext.PushProperty("UpdateRuleLWOD", "更新密碼原則"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("UPDATE IAMCO_RULE_ACCT SET ");
                    sb.AppendLine("       USER_ID_MIN_LEN = :userIdMinLen");
                    sb.AppendLine("     , ID_DISABLE_IN_DAYS = :idDisableInDays");
                    sb.AppendLine("     , PASS_CHANGE_IN_DAYS = :passChangeInDays");
                    sb.AppendLine("     , ID_UNLOCK_IN_MINS = :idUnlockInMins");
                    sb.AppendLine("     , ID_LOCK_IN_CONT_TIMES = :idLockInContTimes");
                    sb.AppendLine("     , TXT_DATE = sysdate");
                    sb.AppendLine("     , TXT_USER = :txtUser");
                    sb.AppendLine("     Where ");
                    sb.AppendLine(BuildApId(updateRuleAcctEntity.ApIds));

                    var parameters = new
                    {
                        userIdMinLen = updateRuleAcctEntity.UserIdMinLen,
                        idDisableInDays = updateRuleAcctEntity.IdDisableInDays,
                        passChangeInDays = updateRuleAcctEntity.PassChangeInDays,
                        idUnlockInMins = updateRuleAcctEntity.IdUnlockInMins,
                        idLockInContTimes = updateRuleAcctEntity.IdLockInContTimes,
                        txtUser = userId,
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sb.ToString(), parameters, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateRuleAcct 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 寫入帳號與期限原則Log
        /// </summary>
        /// <param name="getRuleAcctEntity"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public async Task<bool> InsertRuleAcctLog(List<RuleAcctEntity> getRuleAcctEntitys, string mark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRuleAcctLog");
            using (ScopeContext.PushProperty("InsertRuleAcctLog", "寫入帳號與期限原則Log"))
            {
                try
                {
                    var sb = new StringBuilder();

                    sb.AppendLine("INSERT INTO IAMCO_RULE_ACCT_LOG (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , USER_ID_MIN_LEN");
                    sb.AppendLine("          , ID_DISABLE_IN_DAYS");
                    sb.AppendLine("          , PASS_CHANGE_IN_DAYS");
                    sb.AppendLine("          , ID_UNLOCK_IN_MINS");
                    sb.AppendLine("          , ID_LOCK_IN_CONT_TIMES");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , TXT_MARK");
                    sb.AppendLine("          , LOG_USER");
                    sb.AppendLine("          , LOG_DATE");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :apId");
                    sb.AppendLine("          , :userIdMinLen");
                    sb.AppendLine("          , :IdDisableInDays");
                    sb.AppendLine("          , :passChangeInDays");
                    sb.AppendLine("          , :idUnlockInMins");
                    sb.AppendLine("          , :idLockInContTimes");
                    sb.AppendLine("          , TO_DATE(:createDate, 'YYYY/MM/DD HH24:MI:SS')");
                    sb.AppendLine("          , :createUser");
                    sb.AppendLine("          , TO_DATE(:txtDate, 'YYYY/MM/DD HH24:MI:SS')");
                    sb.AppendLine("          , :txtUser");
                    sb.AppendLine("          , :txtMark");
                    sb.AppendLine("          , :logUser");
                    sb.AppendLine("          , sysdate");
                    sb.AppendLine(")");

                    var insertParams = new List<object>();
                    for (int i = 0; i < getRuleAcctEntitys.Count; i++)
                    {
                        var createDateTime = DateTime.Parse(getRuleAcctEntitys[i].CREATE_DATE).ToString("yyyy/MM/dd HH:mm:ss");
                        var txtDateTime = DateTime.Parse(getRuleAcctEntitys[i].TXT_DATE).ToString("yyyy/MM/dd HH:mm:ss");

                        insertParams.Add(new
                        {
                            apId = getRuleAcctEntitys[i].AP_ID,
                            userIdMinLen = getRuleAcctEntitys[i].USER_ID_MIN_LEN,
                            IdDisableInDays = getRuleAcctEntitys[i].ID_DISABLE_IN_DAYS,
                            passChangeInDays = getRuleAcctEntitys[i].PASS_CHANGE_IN_DAYS,
                            idUnlockInMins = getRuleAcctEntitys[i].ID_UNLOCK_IN_MINS,
                            idLockInContTimes = getRuleAcctEntitys[i].ID_LOCK_IN_CONT_TIMES,
                            createDate = createDateTime,
                            createUser = getRuleAcctEntitys[i].TXT_USER,
                            txtDate = txtDateTime,
                            txtUser = getRuleAcctEntitys[i].TXT_USER,
                            txtMark = mark,
                            logUser = getRuleAcctEntitys[i].TXT_USER
                        });
                    }

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sb.ToString(), insertParams, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertRuleAcctLog 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        private string BuildApId(string[] apId)
        {
            var apIdSql = $"AP_ID IN ('{string.Join("','", apId)}')";
            return apIdSql;
        }


    }
}
