using Confluent.Kafka;
using Dapper;
using DnsClient;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1050;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using Pipelines.Sockets.Unofficial;
using Snappier;
using StackExchange.Redis;
using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Transactions;
using static Amazon.S3.Util.S3EventNotification;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC1050 使用者資料維護 Repository 實作
    /// </summary>
    public class IAMNC1050N01Repository : IIAMNC1050N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1050N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1050N01Repository(ILogger<IAMNC1050N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        #region 使用者基本CRUD操作實作

        /// <summary>
        /// 取得使用者ID最小長度設定
        /// </summary>
        public async Task<int> GetUserIdMinLength(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserIdMinLength");
            using (ScopeContext.PushProperty("GetUserIdMinLength", "取得使用者ID最小長度設定"))
            {

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT ID_MIN_LEN");
                    sb.AppendLine("  FROM IAMNO_USER_POLICY");
                    sb.AppendLine("  WHERE POLICY_ID = :systemId");

                    var sql = sb.ToString();
                    var parameters = new[]
                    {
                        new OracleParameter("systemId", systemId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetUserIdMinLength");

                    if (dictList.Count > 0 && dictList[0].TryGetValue("ID_MIN_LEN", out var idMinLength) && idMinLength != null)
                    {
                        return Convert.ToInt32(idMinLength);
                    }

                    return 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetUserIdMinLength 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得密碼規則檢查設定
        /// </summary>
        /// <param name="policyId"></param>
        /// <returns></returns>
        public async Task<PasswordPolicyEntity?> GetPasswordPolicy(string policyId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetPasswordPolicy");
            using (ScopeContext.PushProperty("GetPasswordPolicy", "取得密碼規則檢查設定"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT POLICY_ID");
                    sb.AppendLine("     , PASS_MIN_LEN");
                    sb.AppendLine("     , PASS_NO_SAME_ID_NAME");
                    sb.AppendLine("     , PASS_NO_SPEC_CHAR");
                    sb.AppendLine("     , PASS_MIX_CHAR_NUM");
                    sb.AppendLine("     , PASS_NO_SAME_PAST_TIMES");
                    sb.AppendLine("     , ID_LOCK_IN_CONT_TIMES");
                    sb.AppendLine("     , ID_DISABLE_IN_NONCONT_TIMES");
                    sb.AppendLine("  FROM IAMNO_USER_POLICY");
                    sb.AppendLine(" WHERE POLICY_ID = :policyId");
                    sb.AppendLine("   AND ROWNUM = 1");
                    var sql = sb.ToString();

                    var parameters = new[]
                    {
                        new OracleParameter("policyId", policyId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetPasswordPolicy");
                    return dictList.Select(dict => _entityHelper.Convert<PasswordPolicyEntity>(dict)).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetPasswordPolicy 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary> 沒有這個table
        /// 確認登入者是否有組織組織權限 (對應VB.NET SQL900方法)
        /// </summary>
        public async Task<bool> CheckOrganizationPermission(string loginBranchCode, string loginUserId, string ouId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckOrganizationPermission");
            using (ScopeContext.PushProperty("CheckOrganizationPermission", "確認登入者是否有組織組織權限"))
            {
                try
                {
                    var sql = "SELECT COUNT(*) FROM IAMNO_USER WHERE MGR_USER_ID = :loginUserId AND OU_ID = :ouId AND BRANCH_CODE = :branchCode";

                    var parameters = new[]
                    {
                        new OracleParameter("branchCode", loginBranchCode.Trim()),
                        new OracleParameter("loginUserId", loginUserId.Trim()),
                        new OracleParameter("ouId", ouId.Trim())
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql, parameters);
                    _nLogger.Info("CheckOrganizationPermission 執行完成");

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckOrganizationPermission 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 確認使用者應用系統有無資料
        /// </summary>
        public async Task<bool> CheckUserAppExist(string userId, string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserAppExist");
            using (ScopeContext.PushProperty("CheckUserAppExist", "確認使用者應用系統有無資料"))
            {
                try
                {
                    var sql = "SELECT COUNT(*) FROM IAMCO_USER_APP WHERE USER_ID = :userId AND AP_ID = :apId";

                    var parameters = new[]
                    {
                        new OracleParameter("userId", userId.Trim()),
                        new OracleParameter("apId", apId.Trim())
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql, parameters);
                    _nLogger.Info("CheckUserAppExist 執行完成");

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckUserAppExist 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得單一使用者應用系統資料
        /// </summary>
        public async Task<UserAppEntity> GetUserAppSingle(string userId, string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserAppSingle");
            using (ScopeContext.PushProperty("GetUserAppSingle", "取得單一使用者應用系統資料"))
            {
                try
                {
                    var sbUserApp = new StringBuilder();
                    sbUserApp.Append(" SELECT USER_ID ");
                    sbUserApp.Append("      , AP_ID ");
                    sbUserApp.Append("      , VALID_S_DATE ");
                    sbUserApp.Append("      , VALID_E_DATE ");
                    sbUserApp.Append("      , WLIST_MARK ");
                    sbUserApp.Append("      , WLIST_S_DATE ");
                    sbUserApp.Append("      , WLIST_E_DATE ");
                    sbUserApp.Append("      , ID_LOCK_STATE ");
                    sbUserApp.Append("      , LAST_SUCCLOGIN ");
                    sbUserApp.Append("      , LAST_FAILLOGIN ");
                    sbUserApp.Append("      , LAST_LOCK_DATE ");
                    sbUserApp.Append("      , CNT_FAULT ");
                    sbUserApp.Append("      , TXT_DATE ");
                    sbUserApp.Append("      , TXT_USER ");
                    sbUserApp.Append("      , CREATE_DATE ");
                    sbUserApp.Append("      , CREATE_USER ");
                    sbUserApp.Append("      , LOGIN_KIND ");
                    sbUserApp.Append("   FROM IAMCO_USER_APP ");
                    sbUserApp.Append("  WHERE USER_ID = :userId ");
                    sbUserApp.Append("    AND AP_ID = :apId ");

                    var parameters = new[]
                    {
                        new OracleParameter("userId", userId.Trim()),
                        new OracleParameter("apId", apId.Trim())
                    };

                    var sqlUserApp = sbUserApp.ToString();
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlUserApp, parameters, _nLogger, "GetUserAppSingle");

                    _nLogger.Info("GetUserAppSingle 執行完成，UserId:{UserId}, ApId:{ApId}", userId, apId);

                    return dictList.Select(dict => _entityHelper.Convert<UserAppEntity>(dict)).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserAppSingle 讀取失敗 UserId:{userId}, ApId:{apId}, Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 密碼重設
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ResetPassword(ResetPasswordEntity entity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ResetPassword");
            using (ScopeContext.PushProperty("ResetPassword", "重設密碼"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("UPDATE IAMCO_USER");
                    sb.AppendLine("   SET PSWD = :pswd");
                    sb.AppendLine("     , PSWD_SALT = :pswdSalt");
                    sb.AppendLine("     , TXT_USER = :loginUserId");
                    sb.AppendLine("     , TXT_DATE = SYSDATE");
                    sb.AppendLine("     , LAST_CHANPSWD = SYSDATE");
                    sb.AppendLine(" WHERE BRANCH_CODE = :branchCode");
                    sb.AppendLine("   AND USER_ID = :userId");
                    var sql = sb.ToString();


                    var parameters = new[]
                    {
                        new OracleParameter("pswd", entity.PASSWORD),
                        new OracleParameter("pswdSalt", entity.SALT),
                        new OracleParameter("loginUserId", entity.TXT_USER),
                        new OracleParameter("branchCode", entity.BRANCH_CODE),
                        new OracleParameter("userId", entity.USER_ID),
                    };

                    var result = await _oracleTraceHelper.ExecuteNonQueryAsync(sql, parameters, _nLogger, "ResetPassword");
                    _nLogger.Info("ResetPassword 執行完成結果:{result}:", result);

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"ResetPassword 執行失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 匯入使用者到IAMCO_USER_
        /// </summary>
        /// <param name="users"></param>
        /// <param name="branchCode"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>

        public async Task<bool> BulkInsertUsers(List<UserImportDto> users)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-BulkInsertUsers");
            using (ScopeContext.PushProperty("BulkInsertUsers", "匯入使用者"))
            {
                try
                {
                    foreach (var user in users)
                    {
                        //user.ValidDate = DateTime.Now.AddYears(10).ToString("yyyy-MM-dd");
                        user.CreateDate = DateTime.Now.ToString("yyyy-MM-dd");
                        user.TxtDate = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    var sbUser = new StringBuilder();
                    sbUser.AppendLine("INSERT INTO IAMCO_USER (");
                    sbUser.AppendLine("            BRANCH_CODE");
                    sbUser.AppendLine("          , USER_ID");
                    sbUser.AppendLine("          , USER_NAME");
                    sbUser.AppendLine("          , PSWD");
                    sbUser.AppendLine("          , LAST_CHANPSWD");
                    sbUser.AppendLine("          , PSWD_SALT");
                    sbUser.AppendLine("          , PRSN_ID");
                    sbUser.AppendLine("          , APPRO_LEVEL");
                    sbUser.AppendLine("          , USER_EMAIL");
                    sbUser.AppendLine("          , MGR_ID");
                    sbUser.AppendLine("          , USER_KIND");
                    sbUser.AppendLine("          , OU_ID");
                    sbUser.AppendLine("          , TXT_DATE");
                    sbUser.AppendLine("          , TXT_USER");
                    sbUser.AppendLine("          , CREATE_DATE");
                    sbUser.AppendLine("          , CREATE_USER");
                    sbUser.AppendLine("          , PRINTER_GROUP");
                    sbUser.AppendLine("          , APPLY_USER");
                    sbUser.AppendLine(") VALUES (");
                    sbUser.AppendLine("            :branchCode");
                    sbUser.AppendLine("          , :userId");
                    sbUser.AppendLine("          , :userName");
                    sbUser.AppendLine("          , :pswd");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :passSalt");
                    sbUser.AppendLine("          , :prsnId");
                    sbUser.AppendLine("          , :approLevel");
                    sbUser.AppendLine("          , :userEmail");
                    sbUser.AppendLine("          , :mgrId");
                    sbUser.AppendLine("          , :userKind");
                    sbUser.AppendLine("          , :ouId");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine("          , :printerGroup");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine(")");

                    var sql = sbUser.ToString();
                    int successCount = 0;

                    await _oracleTraceHelper.ExecuteTransactionAsync(async (connection, transaction) =>
                    {
                        // 逐筆執行，方便定位哪一筆失敗
                        foreach (var (user, index) in users.Select((u, i) => (u, i + 1)))
                        {

                            var oracleParams = new[]
                            {
                                new OracleParameter( "branchCode",  user.BranchCode) ,
                                new OracleParameter(   "userId" , user.UserId),
                                   new OracleParameter("userName" , user.UserName),
                                   new OracleParameter("pswd" , user.Pswd) ,
                                   new OracleParameter("passSalt" , user.PswdSalt ),
                                   new OracleParameter("prsnId" , user.PrsnId  ?? (object)DBNull.Value),
                                   new OracleParameter("approLevel" , user.ApproLevel ?? (object)DBNull.Value),
                                   new OracleParameter("userEmail" , user.UserEmail ?? (object)DBNull.Value),
                                   new OracleParameter("mgrId" , user.MgrId ?? (object)DBNull.Value), // 依據您的 Entity 屬性修正為 MGR_ID
                                   new OracleParameter("userKind" , user.UserKind),
                                   new OracleParameter("ouId" , user.OuId),
                                   new OracleParameter("loginUserId" , user.TxtUser ?? (object)DBNull.Value), // 依據您的 Entity 屬性修正為 TXT_USER
                                   new OracleParameter("printerGroup" , user.PrinterGroup ?? (object)DBNull.Value),
                             };


                            _nLogger.Warn("BulkInsertUsers 第 {index} 筆參數: branchCode={b}, userId={u}, userName={n}, userKind={k}, ouId={o}, mgrId={m}, validDate={v}, txtDate={td}",
                                index, user.BranchCode, user.UserId, user.UserName,
                                user.UserKind, user.OuId, user.MgrId, user.TxtDate);

                            // 在 Transaction 內使用 connection 直接執行
                            var affectedRows = await connection.ExecuteAsync(sql, oracleParams.ToDictionary(p => p.ParameterName, p => p.Value), transaction);

                            if (affectedRows > 0)
                            {
                                successCount++;
                                _nLogger.Info("BulkInsertUsers 第 {index} 筆成功, userId={userId}", index, user.UserId);
                            }
                            else
                            {
                                _nLogger.Warn("BulkInsertUsers 第 {index} 筆 affectedRows=0, userId={userId}", index, user.UserId);
                            }
                        }
                    });

                    _nLogger.Info("BulkInsertUsers 執行完成, 共 {total} 筆, 成功 {success} 筆", users.Count, successCount);
                    return successCount > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"BulkInsertUsers 匯入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;

                }
            }
        }
        /// <summary>
        /// 匯入使用者應用系統到IAMCO_USER_APP
        /// </summary>
        /// <param name="users"></param>
        /// <param name="branchCode"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>

        public async Task<bool> BulkInsertUserApps(List<UserAppImportDto> app)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-BulkInsertUserApps");
            using (ScopeContext.PushProperty("BulkInsertUserApps", "匯入使用者應用系統"))
            {
                try
                {
                    var sbApp = new StringBuilder();
                    sbApp.AppendLine("INSERT INTO IAMCO_USER_APP (");
                    sbApp.AppendLine("            USER_ID");
                    sbApp.AppendLine("          , AP_ID");
                    sbApp.AppendLine("          , VALID_S_DATE");
                    sbApp.AppendLine("          , VALID_E_DATE");
                    sbApp.AppendLine("          , WLIST_MARK");
                    sbApp.AppendLine("          , WLIST_S_DATE");
                    sbApp.AppendLine("          , WLIST_E_DATE");
                    sbApp.AppendLine("          , ID_LOCK_STATE");
                    sbApp.AppendLine("          , TXT_DATE");
                    sbApp.AppendLine("          , TXT_USER");
                    sbApp.AppendLine("          , CREATE_DATE");
                    sbApp.AppendLine("          , CREATE_USER");
                    sbApp.AppendLine(") VALUES (");
                    sbApp.AppendLine("            :userId");
                    sbApp.AppendLine("          , :apId");
                    sbApp.AppendLine("          , TO_DATE(:sDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:eDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :wListMark");
                    sbApp.AppendLine("          , TO_DATE(:wListSDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:wListEDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :accountLocked");
                    sbApp.AppendLine("          , sysdate");
                    sbApp.AppendLine("          , :procUserId");
                    sbApp.AppendLine("          , sysdate");
                    sbApp.AppendLine("          , :createUser");
                    sbApp.AppendLine(")");

                    var sql = sbApp.ToString();
                    int successCount = 0;

                    await _oracleTraceHelper.ExecuteTransactionAsync(async (connection, transaction) =>
                    {
                        // 逐筆執行，方便定位哪一筆失敗
                        foreach (var (app, index) in app.Select((u, i) => (u, i + 1)))
                        {
                            var oracleParams = new[]
                         {
                        new OracleParameter( "userId" , app.UserId),
                        new OracleParameter("apId" , app.ApId),
                        new OracleParameter("sDate" ,  DateTime.Now.AddYears(10).ToString("yyyyMMdd")),
                        new OracleParameter("eDate" , DateTime.Now.AddYears(10).ToString("yyyyMMdd")), // 預設10年後                                
                        new OracleParameter("wListMark" , app.WListMark ?? "N"),
                        new OracleParameter("wListSDate" , app.WListMark == "Y" && !string.IsNullOrEmpty(app.WListSDate)
                                   ? app.WListSDate
                                  : (object)DBNull.Value),
                        new OracleParameter("wListEDate" , app.WListMark == "Y" && !string.IsNullOrEmpty(app.ValidEDate)
                                  ? app.WListEDate
                                  : (object)DBNull.Value),
                        new OracleParameter("accountLocked" , "N"),
                        new OracleParameter("procUserId" , app.TxtUser),
                        new OracleParameter("createUser" , app.CreateUser)
                       };


                            _nLogger.Warn("BulkInsertUsers 第 {index} 筆參數:userId={u}, userApId={n}", index, app.UserId, app.ApId);


                            // 在 Transaction 內使用 connection 直接執行
                            var affectedRows = await connection.ExecuteAsync(sql, oracleParams.ToDictionary(p => p.ParameterName, p => p.Value), transaction);

                            if (affectedRows > 0)
                            {
                                successCount++;
                                _nLogger.Info("BulkInsertUsers 第 {index} 筆成功, userId={userId}", index, app.UserId);
                            }
                            else
                            {
                                _nLogger.Warn("BulkInsertUsers 第 {index} 筆 affectedRows=0, userId={userId}", index, app.UserId);
                            }
                        }
                    });

                    _nLogger.Info("BulkInsertUsers 執行完成, 共 {total} 筆, 成功 {success} 筆", app.Count, successCount);
                    return successCount > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"BulkInsertUsers 匯入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;

                }
            }
        }



        #region BulkInsertUsers 原先寫法，保留參考但不使用
        /// <summary>
        /// 此功能因為寫入一直無法成功所以重構，但保留原先寫法供參考
        /// </summary>
        /// <param name="users"></param>
        /// <param name="branchCode"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>
#if false
        public async Task<bool> BulkInsertUsers_Original(List<UserImportDto> users)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-BulkInsertUsers");
            using (ScopeContext.PushProperty("BulkInsertUsers", "匯入使用者"))
            {
                try
                {

                    foreach (var user in users)
                    {
                        user.ValidDate = DateTime.Now.AddYears(10).ToString("yyyy-MM-dd");
                        user.TxtDate = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMNO_USER (");
                    sb.AppendLine("    BRANCH_CODE,");
                    sb.AppendLine("    USER_ID,");
                    sb.AppendLine("    USER_NAME,");
                    sb.AppendLine("    USER_KIND,");
                    sb.AppendLine("    OU_ID,");
                    sb.AppendLine("    MGR_USER_ID,");
                    sb.AppendLine("    TXT_USER_ID,");
                    sb.AppendLine("    USER_DESC,");
                    sb.AppendLine("    PASSWORD,");
                    sb.AppendLine("    VALID_E_DATE,");
                    sb.AppendLine("    TXT_DATE,");
                    sb.AppendLine("    SUBMIT_USER_ID");
                    sb.AppendLine(") VALUES(");
                    sb.AppendLine("    :branchCode,");
                    sb.AppendLine("    :userId,");
                    sb.AppendLine("    :userName,");
                    sb.AppendLine("    :userKind,");
                    sb.AppendLine("    :ouId,");
                    sb.AppendLine("    :mgrId,");
                    sb.AppendLine("    :txtUserId,");  //? txt_user_id
                    sb.AppendLine("    :userDesc,");
                    sb.AppendLine("    :password,");
                    sb.AppendLine("    TO_DATE(:validDate, 'YYYY-MM-DD'),");  // ✅ 明確轉換
                    sb.AppendLine("    TO_DATE(:txtDate,   'YYYY-MM-DD'),");  // ✅ 明確轉換
                    sb.AppendLine("    :submitUserId"); //? submit_user_id
                    sb.AppendLine(")"); // 移除分號
                    var sql = sb.ToString();

                    var parameters = users.Select(u => new
                    {
                        branchCode = u.BranchCode,
                        userId = u.UserId,
                        userName = u.UserName,
                        userKind = u.UserKind,
                        ouId = u.OuId,
                        mgrId = u.MgrId,
                        txtUserId = u.MgrId,       // TXT_USER_ID 對應 MgrId
                        userDesc = u.UserDesc,
                        password = u.Password,
                        validDate = u.ValidDate,
                        txtDate = u.TxtDate,
                        submitUserId = u.MgrId       // SUBMIT_USER_ID 對應 MgrId
                    }).ToList();

  

                    bool success = false;
                    
                    await _oracleTraceHelper.ExecuteTransactionAsync(async (connection, transaction) =>
                    {
                        // 批次插入所有功能資料 - 使用 Dapper 的批次功能
                        //var affectedRows = await connection.ExecuteAsync(sql, users, transaction);
                        var affectedRows = await connection.ExecuteAsync(sql, parameters, transaction);
                        success = affectedRows > 0;
                        _nLogger.Info("BulkInsertUsers affectedRows:{rows}", affectedRows);
                    });

                    _nLogger.Info("BulkInsertUsers 執行完成結果:{result}:", success);
                    return success;
                   
                    

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"BulkInsertUsers 匯入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;

                 


                }
                
            }
        }
         
#endif
        #endregion

        /// <summary>
        /// 新增使用者並指派預設角色
        /// </summary>
        /// <param name="userEntity"></param>
        /// <param name="userAppEntityList"></param>
        /// <param name="defaultRoles"></param>
        /// <param name="supportUserEntity"></param>
        /// <returns></returns>
        public async Task<bool> InsertUserWithDefaultRoles(UserEntity userEntity, List<UserAppEntity> userAppEntityList, List<OptionDto> defaultRoles, List<SupportUserEntity> supportUserEntity = null)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertUserWithDefaultRoles");
            using (ScopeContext.PushProperty("InsertUserWithDefaultRoles", "新增使用者並指派預設角色"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        try
                        {
                            await InsertUser(conn, tran, userEntity, userAppEntityList);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "新增使用者主檔失敗 UserId:{UserId}, Message:{Message}", userEntity.USER_ID, ex.Message);
                            throw new InvalidOperationException($"新增使用者主檔失敗: {ex.Message}", ex);
                        }

                        try
                        {
                            await AssignUserRoles(conn, tran, userEntity.BRANCH_CODE, userEntity.USER_ID, defaultRoles, userEntity.TXT_USER);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "指派使用者角色失敗 UserId:{UserId}, RoleCount:{RoleCount}, Message:{Message}",
                                userEntity.USER_ID, defaultRoles?.Count ?? 0, ex.Message);
                            throw new InvalidOperationException($"指派使用者角色失敗: {ex.Message}", ex);
                        }

                        try
                        {
                            await UpdateSupportUser(conn, tran, userEntity.USER_ID, supportUserEntity, userEntity.TXT_USER);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "更新支援分區別失敗 UserId:{UserId}, SupportBranchCount:{SupportBranchCount}, Message:{Message}",
                                userEntity.USER_ID, supportUserEntity?.Count ?? 0, ex.Message);
                            throw new InvalidOperationException($"更新支援分區別失敗: {ex.Message}", ex);
                        }
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertUserWithDefaultRoles 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新使用者資料此部分不使用,用角色代替
        /// </summary>
        /// <param name="updateEntity">使用者實體</param>
        /// <param name="userAppEntityList">應用系統列表</param>
        /// <param name="supportUserEntity">支援的分區別實體</param>
        /// <returns>是否更新成功</returns>
        public async Task<bool> UpdateUserWithSupportBranch(UserEntity updateEntity, List<UserAppEntity> userAppEntityList, List<SupportUserEntity> supportUserEntity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            using (ScopeContext.PushProperty("UpdateUser", "更新使用者資料"))
            {
                try
                {
                    _nLogger.Info("開始更新使用者資訊: UserId={UserId}", updateEntity.USER_ID);

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        //await UpdateUser(conn, tran, updateEntity, userAppEntityList);
                        //await UpdateSupportUser(conn, tran, updateEntity.USER_ID, supportUserEntity, updateEntity.TXT_USER);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertUserWithDefaultRoles 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除使用者與相關權限
        /// </summary>
        public async Task<bool> DeleteUserWithPermisson(string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUserWithPermisson");
            using (ScopeContext.PushProperty("DeleteUserWithPermisson", "刪除使用者與相關權限"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await DeleteUser(conn, tran, branchCode, userId);
                        await DeleteUserApp(userId, null);
                        await RemoveUserRoles(conn, tran, branchCode, userId);
                        await RemoveUserFunPermissions(conn, tran, branchCode, userId);
                        await DeleteSupportUser(conn, tran, userId);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"DeleteUserWithPermisson 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 讀取使用者列表
        /// </summary>
        /// <summary>
        /// 讀取使用者列表
        /// </summary>
        public async Task<PagedEntityResult<UserListEntity>> GetUsers(SearchUserQuery queryParams, LoginContext loginContext, bool blMgrRight = false)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-QueryUsers");
            using (ScopeContext.PushProperty("QueryUsers", "讀取使用者列表"))
            {
                try
                {
                    // ==========================================
                    // STEP 1: 讀取使用者主檔 (IAMCO_USER)
                    // ==========================================
                    var sb = new StringBuilder();
                    var parameters = new List<OracleParameter>();

                    sb.Append("SELECT * FROM ( ");
                    sb.Append("    SELECT ");
                    sb.Append("        INNER_QUERY.* ");
                    sb.Append("        , ROW_NUMBER() OVER (ORDER BY INNER_QUERY.USER_ID) AS RN ");
                    sb.Append("    FROM ( ");
                    sb.Append("        SELECT distinct");
                    sb.Append("              a.BRANCH_CODE ");
                    sb.Append("            , a.USER_ID ");
                    sb.Append("            , a.USER_NAME ");
                    sb.Append("            , a.USER_KIND ");
                    sb.Append("            , a.OU_ID ");
                    sb.Append("            , a.MGR_ID ");
                    sb.Append("            , a.APPRO_LEVEL ");
                    sb.Append("            , a.LAST_CHANPSWD");
                    sb.Append("            , COUNT(DISTINCT a.USER_ID) OVER () AS TOTAL_COUNT ");
                    sb.Append("         FROM IAMCO_USER a");
                    sb.Append("         join IAMCO_USER_APP b on a.USER_ID = b.USER_ID");
                    sb.Append("        WHERE a.BRANCH_CODE = :branchCode ");

                    parameters.Add(new OracleParameter("branchCode", queryParams.BranchCode));

                    // 使用者ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserId))
                    {
                        sb.AppendLine("       AND a.USER_ID LIKE :userId");
                        parameters.Add(new OracleParameter("userId", queryParams.UserId.Trim() + "%"));
                    }

                    // 使用者名稱過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserName))
                    {
                        sb.AppendLine("       AND a.USER_NAME LIKE :userName");
                        parameters.Add(new OracleParameter("userName", "%" + queryParams.UserName.Trim() + "%"));
                    }

                    // 使用者類型過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserKind))
                    {
                        sb.AppendLine("       AND a.USER_KIND = :userKind");
                        parameters.Add(new OracleParameter("userKind", queryParams.UserKind.Trim()));
                    }

                    // 組織ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.OuId))
                    {
                        sb.AppendLine("       AND a.OU_ID = :ouId");
                        parameters.Add(new OracleParameter("ouId", queryParams.OuId.Trim()));
                    }

                    // 主管ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.MgrId))
                    {
                        sb.AppendLine("       AND a.MGR_ID LIKE :mgrId");
                        parameters.Add(new OracleParameter("mgrId", queryParams.MgrId.Trim() + "%"));
                    }

                    if (queryParams.IdEnable == "Y")
                    {
                        sb.AppendLine("        AND (b.VALID_S_DATE <= sysdate AND b.VALID_E_DATE >= sysdate)");
                    }
                    else if (queryParams.IdEnable == "N")
                    {
                        sb.AppendLine("        AND (b.VALID_S_DATE > sysdate OR b.VALID_E_DATE < sysdate)");
                    }


                    sb.AppendLine("     ORDER BY a.USER_ID");
                    sb.AppendLine("  ) INNER_QUERY");
                    sb.AppendLine("  WHERE ROWNUM <= (:pageIndex * :pageSize)");
                    sb.AppendLine(")");
                    sb.AppendLine("WHERE RN > ((:pageIndex - 1) * :pageSize)");

                    parameters.Add(new OracleParameter("pageIndex", queryParams.PageIndex));
                    parameters.Add(new OracleParameter("pageSize", queryParams.PageSize));
                    var sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "QueryUsers");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<UserListEntity>(dict))
                                    .ToList();

                    // ==========================================
                    // STEP 2: 根據 USER_ID 及 BRANCH_CODE 讀取應用系統資料 (IAMCO_USER_APP)
                    // ==========================================
                    if (entityList.Count > 0)
                    {
                        var sbApp = new StringBuilder();
                        sbApp.AppendLine("SELECT ");
                        sbApp.AppendLine("      USER_ID");
                        sbApp.AppendLine("    , AP_ID");
                        sbApp.AppendLine("    , TO_CHAR(VALID_S_DATE, 'YYYYMMDD') AS VALID_S_DATE");
                        sbApp.AppendLine("    , TO_CHAR(VALID_E_DATE, 'YYYYMMDD') AS VALID_E_DATE");
                        sbApp.AppendLine("    , WLIST_MARK");
                        sbApp.AppendLine("    , TO_CHAR(WLIST_S_DATE, 'YYYYMMDD') AS WLIST_S_DATE");
                        sbApp.AppendLine("    , TO_CHAR(WLIST_E_DATE, 'YYYYMMDD') AS WLIST_E_DATE");
                        sbApp.AppendLine("    , ID_LOCK_STATE");
                        // sbApp.AppendLine("    , TO_CHAR(LAST_CHANPSWD, 'YYYYMMDDHH24MISS') AS LAST_CHANPSWD");
                        sbApp.AppendLine("    , TO_CHAR(LAST_SUCCLOGIN, 'YYYYMMDDHH24MISS') AS LAST_SUCCLOGIN");
                        sbApp.AppendLine("    , TO_CHAR(LAST_FAILLOGIN, 'YYYYMMDDHH24MISS') AS LAST_FAILLOGIN");
                        sbApp.AppendLine("    , TO_CHAR(LAST_LOCK_DATE, 'YYYYMMDDHH24MISS') AS LAST_LOCK_DT");
                        sbApp.AppendLine("    , CNT_FAULT");
                        sbApp.AppendLine("    , TO_CHAR(TXT_DATE, 'YYYYMMDD') AS TXT_DATE");
                        sbApp.AppendLine("    , TXT_USER");
                        sbApp.AppendLine("    , TO_CHAR(CREATE_DATE, 'YYYYMMDD') AS CREATE_DATE");
                        sbApp.AppendLine("    , CREATE_USER");
                        sbApp.AppendLine("    , LOGIN_KIND");
                        sbApp.AppendLine("FROM IAMCO_USER_APP");
                        sbApp.AppendLine("WHERE USER_ID IN (");

                        var appParameters = new List<OracleParameter>();
                        for (int i = 0; i < entityList.Count; i++)
                        {
                            if (i > 0) sbApp.Append(", ");
                            sbApp.Append($":userId{i}");
                            appParameters.Add(new OracleParameter($"userId{i}", entityList[i].USER_ID));
                        }
                        sbApp.AppendLine(")");

                        // 應用系統ID過濾（如果有提供）
                        if (!string.IsNullOrWhiteSpace(queryParams.ApId))
                        {
                            sbApp.AppendLine("AND AP_ID = :apId");
                            appParameters.Add(new OracleParameter("apId", queryParams.ApId.Trim()));
                        }

                        sbApp.AppendLine("ORDER BY USER_ID, AP_ID");

                        var appDictList = await _oracleTraceHelper.ExecuteReaderAsync(sbApp.ToString(), appParameters, _nLogger, "QueryUserApps");

                        var userAppList = appDictList
                                        .Select(dict => _entityHelper.Convert<UserAppEntity>(dict))
                                        .ToList();

                        // 將 USER_APP 資料填入對應的 UserListEntity
                        foreach (var user in entityList)
                        {
                            user.USER_APP = userAppList
                                            .Where(app => app.USER_ID == user.USER_ID)
                                            .ToList();
                        }
                    }

                    return new PagedEntityResult<UserListEntity>
                    {
                        TotalCount = totalCount,
                        Entity = entityList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUsers 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task<PagedEntityResult<UserListEntity>> GetUsersByAppId(SearchUserQuery queryParams, LoginContext loginContext, bool blMgrRight = false)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-QueryUsers");
            using (ScopeContext.PushProperty("QueryUsers", "讀取使用者列表"))
            {
                try
                {
                    var sb = new StringBuilder();
                    var parameters = new List<OracleParameter>();

                    // 外層查詢：分頁處理
                    sb.AppendLine("SELECT * FROM (");
                    sb.AppendLine("  SELECT INNER_QUERY.*, ROWNUM AS RN FROM (");

                    // 內層查詢：實際資料查詢
                    sb.AppendLine("    SELECT COUNT(*) OVER() AS TOTAL_COUNT,");
                    sb.AppendLine("           a.BRANCH_CODE, a.USER_ID, a.USER_NAME, a.USER_KIND,");
                    sb.AppendLine("           a.OU_ID, a.MGR_ID AS MGR_ID, a.APPRO_LEVEL,");
                    sb.AppendLine("           b.AP_ID, b.VALID_S_DATE, b.VALID_E_DATE,");
                    sb.AppendLine("           b.WLIST_MARK, b.WLIST_S_DATE, b.WLIST_E_DATE,");
                    sb.AppendLine("           b.ID_LOCK_STATE,");
                    sb.AppendLine("           a.LAST_CHANPSWD");
                    // sb.AppendLine("           b.LAST_CHANPSWD, b.LAST_SUCCLOGIN,");
                    sb.AppendLine("           b.LAST_SUCCLOGIN,");
                    sb.AppendLine("           b.LAST_FAILLOGIN, b.LAST_LOCK_DATE");
                    sb.AppendLine("      FROM IAMCO_USER a");
                    sb.AppendLine("     INNER JOIN IAMCO_USER_APP b");
                    sb.AppendLine("            ON a.BRANCH_CODE = b.BRANCH_CODE");
                    sb.AppendLine("           AND a.USER_ID = b.USER_ID");
                    sb.AppendLine("     WHERE a.BRANCH_CODE = :branchCode");

                    parameters.Add(new OracleParameter("branchCode", queryParams.BranchCode));

                    // 應用系統ID過濾（如果有提供）
                    if (!string.IsNullOrWhiteSpace(queryParams.ApId))
                    {
                        sb.AppendLine("       AND b.AP_ID = :apId");
                        parameters.Add(new OracleParameter("apId", queryParams.ApId.Trim()));
                    }

                    // 使用者ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserId))
                    {
                        sb.AppendLine("       AND a.USER_ID LIKE :userId");
                        parameters.Add(new OracleParameter("userId", queryParams.UserId.Trim() + "%"));
                    }

                    // 使用者名稱過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserName))
                    {
                        sb.AppendLine("       AND a.USER_NAME LIKE :userName");
                        parameters.Add(new OracleParameter("userName", "%" + queryParams.UserName.Trim() + "%"));
                    }

                    // 使用者類型過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.UserKind))
                    {
                        sb.AppendLine("       AND a.USER_KIND = :userKind");
                        parameters.Add(new OracleParameter("userKind", queryParams.UserKind.Trim()));
                    }

                    // 組織ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.OuId))
                    {
                        sb.AppendLine("       AND a.OU_ID = :ouId");
                        parameters.Add(new OracleParameter("ouId", queryParams.OuId.Trim()));
                    }

                    // 主管ID過濾
                    if (!string.IsNullOrWhiteSpace(queryParams.MgrId))
                    {
                        sb.AppendLine("       AND a.MGR_ID LIKE :mgrId");
                        parameters.Add(new OracleParameter("mgrId", queryParams.MgrId.Trim() + "%"));
                    }

                    sb.AppendLine("     ORDER BY a.USER_ID");
                    sb.AppendLine("  ) INNER_QUERY");
                    sb.AppendLine("  WHERE ROWNUM <= (:pageIndex * :pageSize)");
                    sb.AppendLine(")");
                    sb.AppendLine("WHERE RN > ((:pageIndex - 1) * :pageSize)");

                    parameters.Add(new OracleParameter("pageIndex", queryParams.PageIndex));
                    parameters.Add(new OracleParameter("pageSize", queryParams.PageSize));
                    var sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "QueryUsers");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<UserListEntity>(dict))
                                    .ToList();

                    return new PagedEntityResult<UserListEntity>
                    {
                        TotalCount = totalCount,
                        Entity = entityList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUsers 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 讀取使用者明細
        /// </summary>
        public async Task<UserEntity> GetUserDetail(string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserDetail");
            using (ScopeContext.PushProperty("GetUserDetail", "讀取使用者明細"))
            {
                try
                {
                    // ==========================================
                    // STEP 1: 讀取使用者主檔 (IAMNO_USER)
                    // ==========================================
                    var sbUser = new StringBuilder();
                    var parameters = new List<OracleParameter>();

                    sbUser.Append(" SELECT a.BRANCH_CODE ");
                    sbUser.Append("      , a.PSWD ");
                    sbUser.Append("      , a.LAST_CHANPSWD"); // 2024-06-12 新增 LAST_CHANPSWD 欄位
                    sbUser.Append("      , a.PSWD_SALT ");
                    sbUser.Append("      , a.USER_ID ");
                    sbUser.Append("      , a.USER_NAME ");
                    sbUser.Append("      , a.PRSN_ID ");
                    sbUser.Append("      , a.USER_KIND ");
                    sbUser.Append("      , a.OU_ID ");
                    sbUser.Append("      , a.APPRO_LEVEL ");
                    sbUser.Append("      , a.MGR_ID ");
                    sbUser.Append("      , a.USER_EMAIL ");
                    sbUser.Append("      , a.LEAVE_DATE ");
                    sbUser.Append("      , a.PRINTER_GROUP ");
                    sbUser.Append("      , a.CHG_PSWD ");
                    sbUser.Append("      , a.PIN_CODE ");
                    sbUser.Append("      , a.TXT_DATE ");
                    sbUser.Append("      , a.TXT_USER ");
                    sbUser.Append("      , a.CREATE_DATE ");
                    sbUser.Append("      , a.CREATE_USER ");
                    sbUser.Append("      , a.APPLY_USER ");
                    sbUser.Append("   FROM IAMCO_USER a ");
                    sbUser.Append("  WHERE a.BRANCH_CODE = :branchCode ");
                    sbUser.Append("    AND a.USER_ID = :userId ");

                    parameters.Add(new OracleParameter("branchCode", branchCode));
                    parameters.Add(new OracleParameter("userId", userId.Trim()));

                    var sqlUser = sbUser.ToString();
                    var userDictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlUser, parameters, _nLogger, "GetUserDetail-User");
                    var userEntity = userDictList.Select(dict => _entityHelper.Convert<UserEntity>(dict)).FirstOrDefault();

                    if (userEntity == null)
                    {
                        _logger.LogWarning("找不到使用者資料 BranchCode:{BranchCode}, UserId:{UserId}", branchCode, userId);
                        return null;
                    }

                    // ==========================================
                    // STEP 2: 讀取使用者應用系統資料 (IAMNO_USER_APP)
                    // ==========================================
                    var sbUserApp = new StringBuilder();
                    sbUserApp.Append(" SELECT USER_ID ");
                    sbUserApp.Append("      , AP_ID ");
                    sbUserApp.Append("      , VALID_S_DATE ");
                    sbUserApp.Append("      , VALID_E_DATE ");
                    sbUserApp.Append("      , WLIST_MARK ");
                    sbUserApp.Append("      , WLIST_S_DATE ");
                    sbUserApp.Append("      , WLIST_E_DATE ");
                    sbUserApp.Append("      , ID_LOCK_STATE ");
                    // sbUserApp.Append("      , LAST_CHANPSWD ");
                    sbUserApp.Append("      , LAST_SUCCLOGIN ");
                    sbUserApp.Append("      , LAST_FAILLOGIN ");
                    sbUserApp.Append("      , LAST_LOCK_DATE ");
                    sbUserApp.Append("      , CNT_FAULT ");
                    sbUserApp.Append("      , TXT_DATE ");
                    sbUserApp.Append("      , TXT_USER ");
                    sbUserApp.Append("      , CREATE_DATE ");
                    sbUserApp.Append("      , CREATE_USER ");
                    sbUserApp.Append("      , LOGIN_KIND ");
                    sbUserApp.Append("   FROM IAMCO_USER_APP ");
                    sbUserApp.Append("  WHERE USER_ID = :userId  ");

                    var sqlUserApp = sbUserApp.ToString();
                    var userAppDictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlUserApp, parameters, _nLogger, "GetUserDetail-UserApp");

                    userEntity.USER_APP = userAppDictList
                        .Select(dict => _entityHelper.Convert<UserAppEntity>(dict))
                        .ToList();

                    _logger.LogInformation("讀取使用者明細成功 UserId:{UserId}, UserAppCount:{Count}", userId, userEntity.USER_APP.Count);

                    return userEntity;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 讀取使用者明細
        /// </summary>
        public async Task<IEnumerable<UserAppEntity>> GetUserApp(string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserApp");
            using (ScopeContext.PushProperty("GetUserApp", "讀取使用者明細"))
            {
                try
                {
                    // ==========================================
                    // STEP 1: 讀取使用者應用系統資料 (IAMNO_USER_APP)
                    // ==========================================
                    var parameters = new List<OracleParameter>();

                    var sbUserApp = new StringBuilder();
                    sbUserApp.Append(" SELECT USER_ID ");
                    sbUserApp.Append("      , AP_ID ");
                    sbUserApp.Append("      , VALID_S_DATE ");
                    sbUserApp.Append("      , VALID_E_DATE ");
                    sbUserApp.Append("      , WLIST_MARK ");
                    sbUserApp.Append("      , WLIST_S_DATE ");
                    sbUserApp.Append("      , WLIST_E_DATE ");
                    sbUserApp.Append("      , ID_LOCK_STATE ");
                    // sbUserApp.Append("      , LAST_CHANPSWD ");
                    sbUserApp.Append("      , LAST_SUCCLOGIN ");
                    sbUserApp.Append("      , LAST_FAILLOGIN ");
                    sbUserApp.Append("      , LAST_LOCK_DATE ");
                    sbUserApp.Append("      , CNT_FAULT ");
                    sbUserApp.Append("      , TXT_DATE ");
                    sbUserApp.Append("      , TXT_USER ");
                    sbUserApp.Append("      , CREATE_DATE ");
                    sbUserApp.Append("      , CREATE_USER ");
                    sbUserApp.Append("      , LOGIN_KIND ");
                    sbUserApp.Append("   FROM IAMCO_USER_APP ");
                    sbUserApp.Append("   WHERE USER_ID = :userId ");

                    parameters.Add(new OracleParameter("userId", userId.Trim()));

                    var sqlUserApp = sbUserApp.ToString();
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlUserApp, parameters, _nLogger, "GetUserApp-UserApp");

                    _logger.LogInformation("讀取使用者明細成功 UserId:{UserId}, UserAppCount:{Count}", userId, dictList.Count);

                    return dictList.Select(dict => _entityHelper.Convert<UserAppEntity>(dict));

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserApp 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得使用者支援分區別
        /// </summary>
        /// <param name="branchCode"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<SupportUserEntity>?> GetSupportBranchCodeByKey(string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSupportBranchCodeByKey");
            using (ScopeContext.PushProperty("GetSupportBranchCodeByKey", "取得使用者支援分區別"))
            {
                try
                {
                    var sb = new StringBuilder();
                    var parameters = new List<OracleParameter>();
                    sb.AppendLine("     SELECT USER_ID");
                    sb.AppendLine("          , SUP_BRANCH_CODE");
                    sb.AppendLine("          , SDATE");
                    sb.AppendLine("          , EDATE");
                    sb.AppendLine("          , USER_DESC");
                    sb.AppendLine("       FROM IAMNO_SUPPORT_USER");
                    sb.AppendLine("      WHERE USER_ID = :userId");

                    parameters.Add(new OracleParameter("userId", userId.Trim()));

                    var sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetSupportBranchCodeByKey");

                    return dictList.Select(dict => _entityHelper.Convert<SupportUserEntity>(dict));
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetOrganizationInfo 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #endregion

        #region 使用者相關操作實作

        /// <summary>
        /// 新增使用者
        /// </summary>
        private async Task InsertUser(OracleConnection connection, OracleTransaction transaction, UserEntity userEntity, List<UserAppEntity> userAppList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertUser");
            using (ScopeContext.PushProperty("InsertUser", "新增使用者"))
            {
                try
                {
                    // ==========================================
                    // STEP 1: 新增使用者主檔 (IAMCO_USER)
                    // ==========================================
                    var sbUser = new StringBuilder();
                    sbUser.AppendLine("INSERT INTO IAMCO_USER (");
                    sbUser.AppendLine("            BRANCH_CODE");
                    sbUser.AppendLine("          , USER_ID");
                    sbUser.AppendLine("          , USER_NAME");
                    sbUser.AppendLine("          , PSWD");
                    sbUser.AppendLine("          , LAST_CHANPSWD");
                    sbUser.AppendLine("          , PSWD_SALT");
                    sbUser.AppendLine("          , PRSN_ID");
                    sbUser.AppendLine("          , APPRO_LEVEL");
                    sbUser.AppendLine("          , USER_EMAIL");
                    sbUser.AppendLine("          , MGR_ID");
                    sbUser.AppendLine("          , USER_KIND");
                    sbUser.AppendLine("          , OU_ID");
                    sbUser.AppendLine("          , TXT_DATE");
                    sbUser.AppendLine("          , TXT_USER");
                    sbUser.AppendLine("          , CREATE_DATE");
                    sbUser.AppendLine("          , CREATE_USER");
                    sbUser.AppendLine("          , PRINTER_GROUP");
                    sbUser.AppendLine("          , APPLY_USER");
                    sbUser.AppendLine(") VALUES (");
                    sbUser.AppendLine("            :branchCode");
                    sbUser.AppendLine("          , :userId");
                    sbUser.AppendLine("          , :userName");
                    sbUser.AppendLine("          , :pswd");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :passSalt");
                    sbUser.AppendLine("          , :prsnId");
                    sbUser.AppendLine("          , :approLevel");
                    sbUser.AppendLine("          , :userEmail");
                    sbUser.AppendLine("          , :mgrId");
                    sbUser.AppendLine("          , :userKind");
                    sbUser.AppendLine("          , :ouId");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine("          , :printerGroup");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine(")");

                    var userParameters = new
                    {
                        branchCode = userEntity.BRANCH_CODE,
                        userId = userEntity.USER_ID,
                        userName = userEntity.USER_NAME,
                        pswd = userEntity.PSWD,
                        lastChanPswd = userEntity.LAST_CHANPSWD,
                        passSalt = userEntity.PSWD_SALT,
                        prsnId = userEntity.PRSN_ID ?? (object)DBNull.Value,
                        approLevel = userEntity.APPRO_LEVEL ?? (object)DBNull.Value,
                        userEmail = userEntity.USER_EMAIL ?? (object)DBNull.Value,
                        mgrId = userEntity.MGR_ID ?? (object)DBNull.Value, // 依據您的 Entity 屬性修正為 MGR_ID
                        userKind = userEntity.USER_KIND,
                        ouId = userEntity.OU_ID,
                        loginUserId = userEntity.TXT_USER ?? (object)DBNull.Value, // 依據您的 Entity 屬性修正為 TXT_USER
                        printerGroup = userEntity.PRINTER_GROUP ?? (object)DBNull.Value
                    };

                    await connection.ExecuteAsync(sbUser.ToString(), userParameters, transaction);

                    // ==========================================
                    // STEP 2: 批次新增應用系統對應檔 (IAMNO_USER_APP)
                    // ==========================================
                    if (userAppList != null && userAppList.Count > 0)
                    {
                        var sbApp = new StringBuilder();
                        sbApp.AppendLine("INSERT INTO IAMCO_USER_APP (");
                        sbApp.AppendLine("            USER_ID");
                        //  sbApp.AppendLine("          , AP_ID");
                        sbApp.AppendLine("          , VALID_S_DATE");
                        sbApp.AppendLine("          , VALID_E_DATE");
                        sbApp.AppendLine("          , WLIST_MARK");
                        sbApp.AppendLine("          , WLIST_S_DATE");
                        sbApp.AppendLine("          , WLIST_E_DATE");
                        sbApp.AppendLine("          , ID_LOCK_STATE");
                        sbApp.AppendLine("          , TXT_DATE");
                        sbApp.AppendLine("          , TXT_USER");
                        sbApp.AppendLine("          , CREATE_DATE");
                        sbApp.AppendLine("          , CREATE_USER");
                        sbApp.AppendLine(") VALUES (");
                        sbApp.AppendLine("            :userId");
                        //  sbApp.AppendLine("          , :AP_ID");
                        sbApp.AppendLine("          , TO_DATE(:VALID_S_DATE, 'YYYYMMDD')");
                        sbApp.AppendLine("          , TO_DATE(:VALID_E_DATE, 'YYYYMMDD')");
                        sbApp.AppendLine("          , :WLIST_MARK");
                        sbApp.AppendLine("          , TO_DATE(:WLIST_S_DATE, 'YYYYMMDD')");
                        sbApp.AppendLine("          , TO_DATE(:WLIST_E_DATE, 'YYYYMMDD')");
                        sbApp.AppendLine("          , :ID_LOCK_STATE");
                        sbApp.AppendLine("          , sysdate");
                        sbApp.AppendLine("          , :TXT_USER");
                        sbApp.AppendLine("          , sysdate");
                        sbApp.AppendLine("          , :CREATE_USER");
                        sbApp.AppendLine(")");

                        // 透過 Dapper 傳入 IEnumerable，它會自動為 List 中的每個元素執行一次 Insert（效能佳的批次處理）
                        var appParameters = userAppList.Select(app => new
                        {
                            userId = app.USER_ID,
                            //app.AP_ID,
                            app.VALID_S_DATE,
                            app.VALID_E_DATE,
                            app.WLIST_MARK,
                            WLIST_S_DATE = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_S_DATE) ? app.WLIST_S_DATE : (object)DBNull.Value,
                            WLIST_E_DATE = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_E_DATE) ? app.WLIST_E_DATE : (object)DBNull.Value,
                            ID_LOCK_STATE = app.ID_LOCK_STATE ?? (object)DBNull.Value,
                            app.TXT_USER,
                            app.CREATE_USER
                        });

                        await connection.ExecuteAsync(sbApp.ToString(), appParameters, transaction);
                    }
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertUser 新增失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 新增使用者
        /// </summary>
        public async Task<bool> InsertUserApp(UserAppEntity app)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertUserApp");
            using (ScopeContext.PushProperty("InsertUserApp", "新增使用者"))
            {
                try
                {

                    // ==========================================
                    // 新增應用系統對應檔 (IAMCO_USER_APP)
                    // ==========================================

                    var sbApp = new StringBuilder();
                    sbApp.AppendLine("INSERT INTO IAMCO_USER_APP (");
                    sbApp.AppendLine("            USER_ID");
                    sbApp.AppendLine("          , AP_ID");
                    sbApp.AppendLine("          , VALID_S_DATE");
                    sbApp.AppendLine("          , VALID_E_DATE");
                    sbApp.AppendLine("          , WLIST_MARK");
                    sbApp.AppendLine("          , WLIST_S_DATE");
                    sbApp.AppendLine("          , WLIST_E_DATE");
                    sbApp.AppendLine("          , ID_LOCK_STATE");
                    sbApp.AppendLine("          , TXT_DATE");
                    sbApp.AppendLine("          , TXT_USER");
                    sbApp.AppendLine("          , CREATE_DATE");
                    sbApp.AppendLine("          , CREATE_USER");
                    sbApp.AppendLine(") VALUES (");
                    sbApp.AppendLine("            :userId");
                    sbApp.AppendLine("          , :apId");
                    sbApp.AppendLine("          , TO_DATE(:sDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:eDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :wListMark");
                    sbApp.AppendLine("          , TO_DATE(:wListSDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:wListEDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :accountLocked");
                    sbApp.AppendLine("          , sysdate");
                    sbApp.AppendLine("          , :procUserId");
                    sbApp.AppendLine("          , sysdate");
                    sbApp.AppendLine("          , :createUser");
                    sbApp.AppendLine(")");


                    bool isUnlocking = string.IsNullOrEmpty(app.ID_LOCK_STATE) || app.ID_LOCK_STATE == "N";
                    bool isLocking = !string.IsNullOrEmpty(app.ID_LOCK_STATE) && app.ID_LOCK_STATE != "N" && new[] { "1", "2", "9", "A" }.Contains(app.ID_LOCK_STATE);


                    var userParameters = new
                    {
                        userId = app.USER_ID,
                        apId = app.AP_ID,
                        sDate = !string.IsNullOrEmpty(app.VALID_S_DATE)
                               ? app.VALID_S_DATE
                               : (object)DBNull.Value,
                        eDate = !string.IsNullOrEmpty(app.VALID_E_DATE)
                               ? app.VALID_E_DATE
                               : DateTime.Now.AddYears(10).ToString("yyyyMMdd"), // 預設10年後
                        wListMark = app.WLIST_MARK ?? "N",
                        wListSDate = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_S_DATE)
                                   ? app.WLIST_S_DATE
                                  : (object)DBNull.Value,
                        wListEDate = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_E_DATE)
                                  ? app.WLIST_E_DATE
                                  : (object)DBNull.Value,
                        accountLocked = isLocking ? app.ID_LOCK_STATE : (isUnlocking ? "N" : app.ID_LOCK_STATE),
                        procUserId = app.TXT_USER ?? (object)DBNull.Value,
                        createUser = app.CREATE_USER ?? app.TXT_USER ?? (object)DBNull.Value
                    };


                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                     {
                         await conn.ExecuteAsync(sbApp.ToString(), userParameters, tran);

                     });



                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertUserApp 新增失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新使用者
        /// </summary>
        public async Task<bool> UpdateUserrWithDefaultRoles(UserEntity updateUserEntity, SubmitUserQuery query, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUserrWithDefaultRoles");
            using (ScopeContext.PushProperty("UpdateUserrWithDefaultRoles", "更新使用者及應用系統參數"))
            {
                try
                {
                    bool success = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        try
                        {
                            // 寫入主表
                            await UpdateUser(updateUserEntity);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "更新使用者主檔失敗 UserId:{UserId}, Message:{Message}", updateUserEntity.USER_ID, ex.Message);
                            throw new InvalidOperationException($"更新使用者主檔失敗: {ex.Message}", ex);
                        }

                        var userEntity = await GetUserDetail(updateUserEntity.BRANCH_CODE, updateUserEntity.USER_ID);

                        try
                        {
                            // 寫入LOG表
                            await InsertUserLog(userEntity, "U");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "新增使用者主檔LOG失敗 UserId:{UserId}, Message:{Message}", updateUserEntity.USER_ID, ex.Message);
                            throw new InvalidOperationException($"新增使用者主檔LOG失敗: {ex.Message}", ex);
                        }

                        foreach (var item in query.UserAppList)
                        {
                            // 在此處逐筆將個別系統的民國年轉為西元年字串
                            var validSDate = _dateExtentions.ConvertROCToGregorianString(item.ValidSDate);
                            var validEDate = _dateExtentions.ConvertROCToGregorianString(item.ValidEDate);

                            string? wListSDate = null;
                            string? wListEDate = null;

                            if (item.WListMark == "Y")
                            {
                                wListSDate = _dateExtentions.ConvertROCToGregorianString(item.WListSDate);
                                wListEDate = _dateExtentions.ConvertROCToGregorianString(item.WListEDate);
                            }

                            // 檢查該使用者應用系統是否存在
                            var userAppEntity = await GetUserAppSingle(item.UserId, item.ApId);

                            try
                            {
                                // 更新模式：先記錄舊資料到 log，再執行更新
                                await InsertUserAppLog(userAppEntity, "U");
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "新增應用系統LOG失敗 UserId:{UserId},ApId:{ApId}, Message:{Message}", item.UserId, item.ApId, ex.Message);
                                throw new InvalidOperationException($"新增應用系統LOG失敗: {ex.Message}", ex);
                            }

                            var userApp = new UserAppEntity
                            {
                                USER_ID = item.UserId,
                                AP_ID = item.ApId,
                                VALID_S_DATE = validSDate,
                                VALID_E_DATE = validEDate,
                                WLIST_MARK = item.WListMark,
                                WLIST_S_DATE = wListSDate,
                                WLIST_E_DATE = wListEDate,
                                ID_LOCK_STATE = item.IdLockState, // 新增帳號預設皆為未鎖定 "N"
                                TXT_USER = loginContext.UserId
                            };

                            try
                            {
                                await UpdateUserApp(userApp);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "更新應用系統失敗 UserId:{UserId},ApId:{ApId}, Message:{Message}", item.UserId, item.ApId, ex.Message);
                                throw new InvalidOperationException($"更新應用系統失敗: {ex.Message}", ex);
                            }
                        }

                    });

                    return success;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateUserrWithDefaultRoles 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新使用者
        /// </summary>
        public async Task<bool> UpdateUser(UserEntity userEntity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            using (ScopeContext.PushProperty("UpdateUser", "更新使用者"))
            {
                try
                {
                    // ==========================================================
                    // STEP 1: 更新使用者主檔 (IAMCO_USER)
                    // ==========================================================
                    var sbUser = new StringBuilder();
                    sbUser.AppendLine("UPDATE IAMCO_USER SET ");
                    sbUser.AppendLine("       USER_NAME = :userName");
                    sbUser.AppendLine("     , OU_ID = :ouId");
                    sbUser.AppendLine("     , MGR_ID = :mgrId");
                    sbUser.AppendLine("     , PRSN_ID=:prsnId");
                    sbUser.AppendLine("     , APPRO_LEVEL=:approLevel");
                    sbUser.AppendLine("     , USER_EMAIL = :userEmail");
                    sbUser.AppendLine("     , USER_KIND = :userKind");
                    sbUser.AppendLine("     , PRINTER_GROUP = :printerGroup");
                    sbUser.AppendLine("     , LEAVE_DATE = CASE WHEN :leaveDate IS NOT NULL THEN TO_DATE(:leaveDate, 'YYYYMMDD') ELSE NULL END");
                    sbUser.AppendLine("     , TXT_DATE = sysdate");
                    sbUser.AppendLine("     , TXT_USER = :procUserId");

                    // 如果有傳入新密碼，才進行密碼欄位更新
                    if (!string.IsNullOrEmpty(userEntity.PSWD))
                    {
                        sbUser.AppendLine("     , PSWD = :pswd");
                        sbUser.AppendLine("     , PSWD_SALT = :salt"); // 若原本有 salt 欄位
                    }

                    sbUser.AppendLine(" WHERE USER_ID = :userId AND BRANCH_CODE = :branchCode");

                    var userParameters = new
                    {
                        userName = userEntity.USER_NAME,
                        ouId = userEntity.OU_ID,
                        mgrId = userEntity.MGR_ID ?? (object)DBNull.Value, // 依據您的 Entity 定義
                        prsnId = userEntity.PRSN_ID ?? (object)DBNull.Value,
                        approLevel = userEntity.APPRO_LEVEL ?? (object)DBNull.Value,
                        userEmail = userEntity.USER_EMAIL ?? (object)DBNull.Value,
                        userKind = userEntity.USER_KIND,
                        printerGroup = userEntity.PRINTER_GROUP ?? (object)DBNull.Value,
                        procUserId = userEntity.TXT_USER ?? (object)DBNull.Value, // 依據您的 Entity 定義
                        userId = userEntity.USER_ID,
                        branchCode = userEntity.BRANCH_CODE,
                        pswd = userEntity.PSWD,
                        leaveDate = userEntity.LEAVE_DATE,
                        salt = userEntity.PSWD_SALT // 依據您的 Entity 定義
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await conn.ExecuteAsync(sbUser.ToString(), userParameters, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateUser 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 更新使用者應用系統資料 (IAMCO_USER_APP)            
        /// </summary>
        public async Task<bool> UpdateUserApp(UserAppEntity app)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUserApp");
            using (ScopeContext.PushProperty("UpdateUserApp", "更新使用者應用系統"))
            {
                try
                {


                    // ==========================================================
                    //  更新應用系統對應檔 (IAMCO_USER_APP)
                    // ==========================================================


                    var sbApp = new StringBuilder();
                    sbApp.AppendLine("UPDATE IAMCO_USER_APP SET ");
                    sbApp.AppendLine("       VALID_S_DATE = TO_DATE(:sDate, 'YYYYMMDD')");
                    sbApp.AppendLine("     , VALID_E_DATE = TO_DATE(:eDate, 'YYYYMMDD')");
                    sbApp.AppendLine("     , WLIST_MARK = :wListMark");
                    sbApp.AppendLine("     , WLIST_S_DATE = TO_DATE(:wListSDate, 'YYYYMMDD')");
                    sbApp.AppendLine("     , WLIST_E_DATE = TO_DATE(:wListEDate, 'YYYYMMDD')");
                    sbApp.AppendLine("     , ID_LOCK_STATE = :accountLocked");
                    sbApp.AppendLine("     , TXT_DATE = sysdate");
                    sbApp.AppendLine("     , TXT_USER = :procUserId");
                    sbApp.AppendLine(" WHERE USER_ID = :userId AND AP_ID = :apId");

                    bool isUnlocking = string.IsNullOrEmpty(app.ID_LOCK_STATE) || app.ID_LOCK_STATE == "N";
                    bool isLocking = !string.IsNullOrEmpty(app.ID_LOCK_STATE) && app.ID_LOCK_STATE != "N" && new[] { "1", "2", "9", "A" }.Contains(app.ID_LOCK_STATE);


                    var userParameters = new
                    {
                        sDate = !string.IsNullOrEmpty(app.VALID_S_DATE)
                               ? app.VALID_S_DATE
                               : (object)DBNull.Value,
                        eDate = !string.IsNullOrEmpty(app.VALID_E_DATE)
                               ? app.VALID_E_DATE
                               : DateTime.Now.AddYears(10).ToString("yyyMMdd"), // 預設10年後
                        wListMark = app.WLIST_MARK ?? "N",
                        wListSDate = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_S_DATE)
                                   ? app.WLIST_S_DATE
                                  : (object)DBNull.Value,
                        wListEDate = app.WLIST_MARK == "Y" && !string.IsNullOrEmpty(app.WLIST_E_DATE)
                                  ? app.WLIST_E_DATE
                                  : (object)DBNull.Value,
                        accountLocked = isLocking ? app.ID_LOCK_STATE : (isUnlocking ? "N" : app.ID_LOCK_STATE),
                        // accountLocked = app.ID_LOCK_STATE ?? "N", // 如果 ID_LOCK_STATE 為 null，則預設為 "N"
                        //isUnlocking = isUnlocking ? "Y" : "N",
                        procUserId = app.TXT_USER ?? (object)DBNull.Value,
                        userId = app.USER_ID,
                        apId = app.AP_ID
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                     {
                         await conn.ExecuteAsync(sbApp.ToString(), userParameters, tran);
                     });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateUserApp 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        private async Task DeleteUser(OracleConnection connection, OracleTransaction transaction, string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUser");
            using (ScopeContext.PushProperty("DeleteUser", "刪除使用者"))
            {
                try
                {
                    _logger.LogInformation("開始刪除使用者: {UserId}", userId);

                    var sb = new StringBuilder();
                    sb.Append("DELETE FROM IAMCO_USER");
                    sb.Append("      WHERE BRANCH_CODE = :branchCode");
                    sb.Append("        AND USER_ID = :userId");
                    var sql = sb.ToString();

                    var parameters = new
                    {
                        branchCode = branchCode,
                        userId = userId
                    };


                    await connection.ExecuteAsync(sql, parameters, transaction);

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"DeleteUser 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 刪除使用者應用系統對應檔 (IAMCO_USER_APP) 
        /// </summary>
        /// <param name="connection">The Oracle database connection to use for executing the delete operation. The connection must be open.</param>
        /// <param name="transaction">The Oracle transaction within which the delete operation will be executed. This ensures the operation is
        /// part of the specified transaction scope.</param>
        /// <param name="branchCode">The branch code identifying the branch from which the user will be deleted. Cannot be null or empty.</param>
        /// <param name="userId">The user ID of the user to delete. Cannot be null or empty.</param>
        /// <param name="appId">The user ID of the user to delete. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>

        public async Task<bool> DeleteUserApp(string userId, string appId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUser");
            using (ScopeContext.PushProperty("DeleteUserApp", "刪除使用者應用系統"))
            {
                try
                {
                    _logger.LogInformation("開始刪除使用者應用系統: {UserId}", userId);

                    var sb = new StringBuilder();
                    sb.Append("DELETE FROM IAMCO_USER_APP");
                    sb.Append("      WHERE USER_ID = :userId");
                    if (appId != null)
                    {
                        sb.Append("        AND AP_ID = :appId");
                    }

                    var sql = sb.ToString();

                    var parameters = new
                    {
                        userId = userId,
                        appId = appId
                    };

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {

                        await conn.ExecuteAsync(sql, parameters, tran);
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"DeleteUserApp 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }



        /// <summary>
        /// 刪除使用者支援分區別
        /// </summary>
        private async Task DeleteSupportUser(OracleConnection connection, OracleTransaction transaction, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteSupportUser");
            using (ScopeContext.PushProperty("DeleteSupportUser", "刪除使用者支援分區別"))
            {
                try
                {
                    _logger.LogInformation("開始刪除使用者支援分區別: {UserId}", userId);

                    var sql = "DELETE FROM IAMNO_SUPPORT_USER WHERE USER_ID = :userId";
                    await connection.ExecuteAsync(sql, new { userId }, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"DeleteSupportUser 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新使用者支援分區別 (先刪除再新增)
        /// 如果有值entityList就delete後insert，如果沒有值就直接delete不用insert
        /// </summary>
        private async Task UpdateSupportUser(OracleConnection connection, OracleTransaction transaction, string userId, List<SupportUserEntity> entityList, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateSupportUser");
            using (ScopeContext.PushProperty("UpdateSupportUser", "更新使用者支援分區別"))
            {
                try
                {
                    _logger.LogInformation("開始更新使用者支援分區別: {UserId}, 記錄數: {Count}", userId, entityList?.Count ?? 0);

                    var sb = new StringBuilder();

                    // 先刪除現有記錄
                    string deleteSql = "DELETE FROM IAMNO_SUPPORT_USER WHERE USER_ID = :userId";
                    await connection.ExecuteAsync(deleteSql, new { userId }, transaction);

                    // 如果有新資料，則新增
                    if (entityList != null && entityList.Count > 0)
                    {
                        sb.AppendLine();
                        sb.AppendLine("INSERT INTO IAMNO_SUPPORT_USER (");
                        sb.AppendLine("            USER_ID");
                        sb.AppendLine("          , SUP_BRANCH_CODE");
                        sb.AppendLine("          , SDATE");
                        sb.AppendLine("          , EDATE");
                        sb.AppendLine("          , TXT_DATE");
                        sb.AppendLine("          , TXT_USR_ID");
                        sb.AppendLine("          , USER_DESC");
                        sb.AppendLine(") VALUES (");
                        sb.AppendLine("            :userId");
                        sb.AppendLine("          , :supBranchCode");
                        sb.AppendLine("          , TO_DATE(:sDate, 'YYYYMMDD')");
                        sb.AppendLine("          , TO_DATE(:eDate, 'YYYYMMDD')");
                        sb.AppendLine("          , SYSDATE");
                        sb.AppendLine("          , :loginUserId");
                        sb.AppendLine("          , :userDesc");
                        sb.AppendLine(")");

                        var sql = sb.ToString();

                        // 使用 Dapper 批次執行
                        var parameters = entityList.Select(e => new
                        {
                            deleteUserId = userId,  // DELETE 用的參數
                            userId = e.USER_ID,
                            supBranchCode = e.SUP_BRANCH_CODE,
                            sDate = e.SDATE,
                            eDate = e.EDATE,
                            loginUserId = loginUserId,
                            userDesc = e.USER_DESC ?? (object)DBNull.Value
                        }).ToList();

                        await connection.ExecuteAsync(sql, parameters, transaction);

                        _logger.LogInformation("使用者支援分區別更新成功: {UserId}, 新增 {Count} 筆記錄", userId, entityList.Count);
                    }
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateSupportUser 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #endregion

        #region 權限相關操作
        /// <summary>
        /// 指派使用者角色
        /// </summary>
        private async Task AssignUserRoles(OracleConnection connection, OracleTransaction transaction, string branchCode, string userId, List<OptionDto> defaultRoles, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-AssignUserRoles");
            using (ScopeContext.PushProperty("AssignUserRoles", "指派使用者角色"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMNO_REL_USER_ROLE (");
                    sb.AppendLine("            SYSTEM_CODE");
                    sb.AppendLine("          , BRANCH_CODE");
                    sb.AppendLine("          , USER_ID");
                    sb.AppendLine("          , ROLE_ID");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER_ID");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :systemId");
                    sb.AppendLine("          , :branchCode");
                    sb.AppendLine("          , :userId");
                    sb.AppendLine("          , :roleId");
                    sb.AppendLine("          , sysdate");
                    sb.AppendLine("          , :loginUserId");
                    sb.AppendLine(")");
                    var sql = sb.ToString();

                    var parameters = defaultRoles.Select(role => new
                    {
                        systemId = role.Label,
                        branchCode = branchCode,
                        userId = userId,
                        roleId = role.Value,
                        loginUserId = loginUserId
                    }).ToArray();

                    await connection.ExecuteAsync(sql, parameters, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"AssignUserRoles 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 移除使用者角色
        /// </summary>
        private async Task RemoveUserRoles(OracleConnection connection, OracleTransaction transaction, string branchCode, string userId)
        {

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-RemoveUserRoles");
            using (ScopeContext.PushProperty("RemoveUserRoles", "移除使用者角色"))
            {
                try
                {
                    _nLogger.Info("移除使用者角色: {UserId}", userId);

                    var sb = new StringBuilder();
                    sb.Append("DELETE FROM IAMNO_REL_USER_ROLE");
                    sb.Append("      WHERE BRANCH_CODE = :branchCode");
                    sb.Append("        AND USER_ID = :userId");
                    var sql = sb.ToString();

                    var parameters = new
                    {
                        branchCode = branchCode,
                        userId = userId
                    };

                    await connection.ExecuteAsync(sql, parameters, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"RemoveUserRoles 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 移除使用者功能權限
        /// </summary>
        private async Task RemoveUserFunPermissions(OracleConnection connection, OracleTransaction transaction, string branchCode, string userId)
        {

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-RemoveUserRoles");
            using (ScopeContext.PushProperty("RemoveUserRoles", "移除使用者功能權限時發生錯誤"))
            {
                try
                {
                    _nLogger.Info("移除使用者功能權限: {UserId}", userId);

                    var sb = new StringBuilder();
                    sb.Append("DELETE FROM IAMNO_REL_USER_FUN");
                    sb.Append("      WHERE BRANCH_CODE = :branchCode");
                    sb.Append("        AND USER_ID = :userId");
                    var sql = sb.ToString();

                    var parameters = new
                    {
                        branchCode = branchCode,
                        userId = userId
                    };

                    await connection.ExecuteAsync(sql, parameters, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"RemoveUserFunPermissions 移除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        #endregion

        #region 印表機
        /// <summary>
        /// 取得印表機
        /// </summary>
        /// <returns></returns>
        public async Task<List<PrinterDto>> GetPrinterGroups(string branch_code)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-GetPrinterGroups");
            using (ScopeContext.PushProperty("GetPrinterGroups", "取得印表機時發生錯誤"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.Append("SELECT CODE, CODE_CNAME, BRANCH_CODE");
                    sb.Append("    FROM ICMCO_CODE");
                    sb.Append("   WHERE SUB_SYS = 'IRS'");
                    sb.Append("     AND DATA_TYPE = '101'");
                    sb.Append("     AND BRANCH_CODE = :branchCode");
                    var sql = sb.ToString();

                    var parameters = new[]
                    {
                        new OracleParameter("branchCode", branch_code)
                    };

                    var result = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetPrinterGroups");
                    _nLogger.Info("GetPrinterGroups 執行完成");

                    var dtoList = result.Select(row => new PrinterDto
                    {
                        Code = row["CODE"]?.ToString(),
                        CodeCname = row["CODE_CNAME"]?.ToString(),
                    }).ToList();

                    return dtoList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "GetPrinterGroups 發生例外: {0}", ex.ToString());
                    throw;
                }
            }
        }

        #endregion

        #region log相關

        /// <summary>
        /// 新增使用者操作log
        /// </summary>
        /// <param name="userEntity"></param>
        /// <param name="txtMark"></param>
        /// <returns></returns>
        public async Task<bool> InsertUserLog(UserEntity userEntity, string txtMark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertUserLog");
            using (ScopeContext.PushProperty("InsertUserLog", "新增使用者操作log"))
            {
                try
                {

                    //string targetPassword = logKind == "C" ? userEntity.PASSWORD : userEntity.USER_ID;

                    // ==========================================
                    // STEP 1: 新增使用者主檔 (IAMCO_USER)
                    // ==========================================
                    var sbUser = new StringBuilder();
                    sbUser.AppendLine("INSERT INTO IAMCO_USER_LOG (");
                    sbUser.AppendLine("            BRANCH_CODE");
                    sbUser.AppendLine("          , USER_ID");
                    sbUser.AppendLine("          , USER_NAME");
                    sbUser.AppendLine("          , PSWD");
                    sbUser.AppendLine("          , PSWD_SALT");
                    sbUser.AppendLine("          , PRSN_ID");
                    sbUser.AppendLine("          , APPRO_LEVEL");
                    sbUser.AppendLine("          , USER_EMAIL");
                    sbUser.AppendLine("          , MGR_ID");
                    sbUser.AppendLine("          , USER_KIND");
                    sbUser.AppendLine("          , OU_ID");
                    sbUser.AppendLine("          , TXT_DATE");
                    sbUser.AppendLine("          , TXT_USER");
                    sbUser.AppendLine("          , CREATE_DATE");
                    sbUser.AppendLine("          , CREATE_USER");
                    sbUser.AppendLine("          , PRINTER_GROUP");
                    sbUser.AppendLine("          , TXT_MARK");
                    sbUser.AppendLine("          , LOG_USER");
                    sbUser.AppendLine("          , LOG_DATE");
                    sbUser.AppendLine("          , APPLY_USER");

                    sbUser.AppendLine(") VALUES (");
                    sbUser.AppendLine("            :branchCode");
                    sbUser.AppendLine("          , :userId");
                    sbUser.AppendLine("          , :userName");
                    sbUser.AppendLine("          , :pswd");
                    sbUser.AppendLine("          , :passSalt");
                    sbUser.AppendLine("          , :prsnId");
                    sbUser.AppendLine("          , :approLevel");
                    sbUser.AppendLine("          , :userEmail");
                    sbUser.AppendLine("          , :mgrId");
                    sbUser.AppendLine("          , :userKind");
                    sbUser.AppendLine("          , :ouId");
                    sbUser.AppendLine("          , TO_DATE(:txtDate, 'YYYYMMDD')");
                    sbUser.AppendLine("          , :loginUserId");
                    sbUser.AppendLine("          , TO_DATE(:createDate, 'YYYYMMDD')");
                    sbUser.AppendLine("          , :createUserId");
                    sbUser.AppendLine("          , :printerGroup");
                    sbUser.AppendLine("          , :txtMark");
                    sbUser.AppendLine("          , :logUser");
                    sbUser.AppendLine("          , sysdate");
                    sbUser.AppendLine("          , :applyUser");
                    sbUser.AppendLine(")");


                    var txt_date = _dateExtentions.CheckConvertToGregorianString(userEntity.TXT_DATE);
                    var create_date = _dateExtentions.CheckConvertToGregorianString(userEntity.CREATE_DATE);


                    var parameters = new OracleParameter[]
                    {
                       new("branchCode" , userEntity.BRANCH_CODE),
                       new("userId" , userEntity.USER_ID),
                       new("userName" , userEntity.USER_NAME),
                       new("pswd" , userEntity.PSWD),
                       new("passSalt" , userEntity.PSWD_SALT?? (object)DBNull.Value),
                       new("prsnId" , userEntity.PRSN_ID ?? (object)DBNull.Value),
                       new("approLevel" , userEntity.APPRO_LEVEL ?? (object)DBNull.Value),
                       new("userEmail" , userEntity.USER_EMAIL ?? (object)DBNull.Value),
                       new("mgrId" , userEntity.MGR_ID ?? (object)DBNull.Value), // 依據您的 Entity 屬性修正為 MGR_ID
                       new("userKind" , userEntity.USER_KIND),
                       new("ouId" , userEntity.OU_ID),
                       new("txtDate" , !string.IsNullOrEmpty(txt_date) ?  txt_date: (object)DBNull.Value),
                       new("loginUserId" , userEntity.TXT_USER ?? (object)DBNull.Value), // 依據您的 Entity 屬性修正為 TXT_USER
                       new("createDate" , !string.IsNullOrEmpty(create_date) ?  create_date: (object)DBNull.Value),
                       new("createUserId" , userEntity.TXT_USER ?? (object)DBNull.Value), // 依據您的 Entity 屬性修正為 TXT_USER
                       new("printerGroup" , userEntity.PRINTER_GROUP ?? (object)DBNull.Value),
                       new("txtMark" , txtMark ?? (object)DBNull.Value),
                       new("logUser" , userEntity.TXT_USER ?? (object)DBNull.Value),
                       new("applyUser" , userEntity.APPLY_USER ?? (object)DBNull.Value),
                    };



                    var result = await _oracleTraceHelper.ExecuteNonQueryAsync(sbUser.ToString(), parameters, _nLogger, "InsertUserLog");
                    _nLogger.Info("InsertUserLog 執行完成結果:{result}:", result);

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertUserLog 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增使用者操作log
        /// </summary>
        /// <param name="userEntity"></param>
        /// <param name="txtMark"></param>
        /// <returns></returns>
        public async Task<bool> InsertUserAppLog(UserAppEntity app, string txtMark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertUserAppLog");
            using (ScopeContext.PushProperty("InsertUserAppLog", "新增使用者操作Applog"))
            {
                try
                {

                    //string targetPassword = logKind == "C" ? userEntity.PASSWORD : userEntity.USER_ID;

                    // ==========================================
                    // 新增應用系統對應檔 (IAMCO_USER_APP_LOG)
                    // ==========================================

                    var sbApp = new StringBuilder();
                    sbApp.AppendLine("INSERT INTO NHI_ADMIN.IAMCO_USER_APP_LOG (");
                    //sbApp.AppendLine("INSERT INTO IAMCO_USER_APP_LOG_TEST (");
                    sbApp.AppendLine("            USER_ID");
                    sbApp.AppendLine("          , AP_ID");
                    sbApp.AppendLine("          , VALID_S_DATE");
                    sbApp.AppendLine("          , VALID_E_DATE");
                    sbApp.AppendLine("          , WLIST_MARK");
                    sbApp.AppendLine("          , WLIST_S_DATE");
                    sbApp.AppendLine("          , WLIST_E_DATE");
                    sbApp.AppendLine("          , ID_LOCK_STATE");
                    sbApp.AppendLine("          , TXT_DATE");
                    sbApp.AppendLine("          , TXT_USER");
                    sbApp.AppendLine("          , CREATE_DATE");
                    sbApp.AppendLine("          , CREATE_USER");
                    sbApp.AppendLine("          , TXT_MARK");
                    sbApp.AppendLine("          , LOG_USER");
                    sbApp.AppendLine("          , LOG_DATE");
                    sbApp.AppendLine("          , CNT_FAULT");
                    sbApp.AppendLine("          , LOGIN_KIND");
                    sbApp.AppendLine(") VALUES (");
                    sbApp.AppendLine("            :userId");
                    sbApp.AppendLine("          , :apId");
                    sbApp.AppendLine("          , TO_DATE(:sDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:eDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :wListMark");
                    sbApp.AppendLine("          , TO_DATE(:wListSDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , TO_DATE(:wListEDate, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :accountLocked");
                    sbApp.AppendLine("          , TO_DATE(:txt_date, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :txtUserId");
                    sbApp.AppendLine("          , TO_DATE(:create_date, 'YYYYMMDD')");
                    sbApp.AppendLine("          , :createUser");
                    sbApp.AppendLine("          , :txtMark");
                    sbApp.AppendLine("          , :logUser");
                    sbApp.AppendLine("          , sysdate");
                    sbApp.AppendLine("          , :cntFault");
                    sbApp.AppendLine("          , :loginKind");
                    sbApp.AppendLine(")");


                    bool isUnlocking = string.IsNullOrEmpty(app.ID_LOCK_STATE) || app.ID_LOCK_STATE == "N";
                    bool isLocking = !string.IsNullOrEmpty(app.ID_LOCK_STATE) && app.ID_LOCK_STATE != "N" && new[] { "1", "2", "9", "A" }.Contains(app.ID_LOCK_STATE);
                    //先處理日期格式，避免轉換錯誤
                    var valid_s_date = _dateExtentions.CheckConvertToGregorianString(app.VALID_S_DATE);
                    var valid_e_date = _dateExtentions.CheckConvertToGregorianString(app.VALID_E_DATE);
                    var wlist_s_date = _dateExtentions.CheckConvertToGregorianString(app.WLIST_S_DATE);
                    var wlist_e_date = _dateExtentions.CheckConvertToGregorianString(app.WLIST_E_DATE);
                    var txt_date = _dateExtentions.CheckConvertToGregorianString(app.TXT_DATE);
                    var create_date = _dateExtentions.CheckConvertToGregorianString(app.CREATE_DATE);

                    var parameters = new OracleParameter[]
                    {
                       new("userId" ,app.USER_ID),
                       new("apId" , app.AP_ID),
                       new("sDate" , !string.IsNullOrEmpty(valid_s_date) ?  valid_s_date: (object)DBNull.Value),
                       new("eDate" , !string.IsNullOrEmpty(valid_e_date) ?  valid_e_date: (object)DBNull.Value),
                       new("wListMark" , app.WLIST_MARK ?? (object)DBNull.Value),
                       new("wListSDate" , !string.IsNullOrEmpty(wlist_s_date) ?  wlist_s_date: (object)DBNull.Value),
                       new("wListEDate" , !string.IsNullOrEmpty(wlist_e_date) ?  wlist_e_date: (object)DBNull.Value),
                       new("accountLocked" , isLocking ? app.ID_LOCK_STATE : (isUnlocking ? "N" : app.ID_LOCK_STATE)),
                       new("txt_date" , !string.IsNullOrEmpty(txt_date) ?  txt_date: (object)DBNull.Value),
                       new("txtUserId" , app.TXT_USER ?? (object)DBNull.Value),
                       new("create_date" , !string.IsNullOrEmpty(create_date) ?  create_date: (object)DBNull.Value),
                       new("createUser" , app.CREATE_USER ?? app.TXT_USER ?? (object)DBNull.Value),
                       new("txtMark" , txtMark ?? (object)DBNull.Value),
                       new("logUser" , app.TXT_USER ),
                       new("cntFault" , app.CNT_FAULT ?? "0" ),
                       new("loginKind" , app.LOGIN_KIND ?? (object)DBNull.Value),
                    };



                    var result = await _oracleTraceHelper.ExecuteNonQueryAsync(sbApp.ToString(), parameters, _nLogger, "InsertUserAppLog");
                    _nLogger.Info("InsertUserAppLog 執行完成結果:{result}:", result);

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertUserAppLog 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        #endregion

        /// <summary>
        /// 建立更新使用者的 SQL 語句
        /// </summary>
        private string BuildUpdateUserSql(string? password, string? idLockState)
        {
            var sb = new StringBuilder();

            sb.AppendLine("UPDATE IAMCO_USER");
            sb.AppendLine("SET USER_NAME = :userName");

            //// 密碼欄位（條件式）
            if (!string.IsNullOrEmpty(password))
            {
                sb.AppendLine("  , PASSWORD = :password");
                sb.AppendLine("  , PSWD_SALT = :salt");
            }

            // 基本欄位
            sb.AppendLine("  , USER_DESC = :userDesc");
            sb.AppendLine("  , ID_ENABLE = :idEnabled");

            // ==================== 帳戶鎖定狀態處理 ====================
            // lockState 可能值：NULL(未鎖定), '1', '2', '9', 'A'
            if (string.IsNullOrEmpty(idLockState) || idLockState == "N")
            {
                sb.AppendLine("  , ID_LOCK_STATE = NULL");  // 解鎖
            }
            else
            {
                //sb.AppendLine("  , ID_LOCK_STATE = :accountLocked");  // 鎖定
            }

            // 使用者資訊
            sb.AppendLine("  , USER_KIND = :userKind");
            sb.AppendLine("  , NEED_CHANPSWD = :changePassword");
            sb.AppendLine("  , VALID_S_DATE = TO_DATE(:sDate, 'YYYYMMDD')");
            sb.AppendLine("  , VALID_E_DATE = TO_DATE(:eDate, 'YYYYMMDD')");
            sb.AppendLine("  , PSWD_ALLRIGHT = :passwordAllright");
            sb.AppendLine("  , EMP_ID = :empId");
            sb.AppendLine("  , USER_EMAIL = :userEmail");
            sb.AppendLine("  , MGR_USER_ID = :mgrUserId");
            sb.AppendLine("  , SYSTEM_CODE = :systemId");
            sb.AppendLine("  , OU_ID = :ouId");

            // ==================== 最後成功登入時間 ====================
            // 當以下情況時更新為當前時間：
            // 1. 從鎖定變為解鎖 (ID_LOCK_STATE: '1'/'2'/'9'/'A' → NULL)
            // 2. 從停用變為啟用 (ID_ENABLE: 'N' → 'Y')
            sb.AppendLine("  , LAST_SUCCLOGIN = CASE");
            sb.AppendLine("        WHEN (ID_LOCK_STATE IS NOT NULL AND :isUnlocking = 'Y')");
            sb.AppendLine("          OR (NVL(ID_ENABLE, 'N') = 'N' AND :idEnabled = 'Y')");
            sb.AppendLine("        THEN SYSDATE");
            sb.AppendLine("        ELSE LAST_SUCCLOGIN");
            sb.AppendLine("    END");

            // ==================== 連續失敗次數 ====================
            // 對齊 VB 邏輯：當解鎖時清零（任何鎖定狀態 → NULL）
            sb.AppendLine("  , CON_FAULT = CASE");
            sb.AppendLine("        WHEN ID_LOCK_STATE IS NOT NULL AND :isUnlocking = 'Y'");
            sb.AppendLine("        THEN 0");
            sb.AppendLine("        ELSE CON_FAULT");
            sb.AppendLine("    END");

            // ==================== 非連續失敗次數 ====================
            // 對齊 VB 邏輯：當解鎖時清零（任何鎖定狀態 → NULL）
            sb.AppendLine("  , NONCON_FAULT = CASE");
            sb.AppendLine("        WHEN ID_LOCK_STATE IS NOT NULL AND :isUnlocking = 'Y'");
            sb.AppendLine("        THEN 0");
            sb.AppendLine("        ELSE NONCON_FAULT");
            sb.AppendLine("    END");

            // ==================== 最後鎖定日期 ====================
            // 當從未鎖定變為鎖定時，記錄當前時間
            //sb.AppendLine("  , LAST_LOCK_DATE = CASE");
            //sb.AppendLine("        WHEN ID_LOCK_STATE IS NULL AND :accountLocked IS NOT NULL");
            //sb.AppendLine("        THEN SYSDATE");
            //sb.AppendLine("        ELSE LAST_LOCK_DATE");
            //sb.AppendLine("    END");

            // 修改人員和時間
            sb.AppendLine("  , TXT_DATE = SYSDATE");
            sb.AppendLine("  , TXT_USER_ID = :procUserId");

            // 白名單
            sb.AppendLine("  , WLIST_MARK = :wListMark");

            //if (string.IsNullOrEmpty(wlistMark) || wlistMark == "N")
            //{
            //    // 如果沒有白名單，日期設為 NULL
            //    sb.AppendLine("  , WLIST_S_DATE = DECODE(:wListMark, 'Y', TO_DATE(:wListSDate, 'YYYYMMDD'), NULL)");
            //    sb.AppendLine("  , WLIST_E_DATE = DECODE(:wListMark, 'Y', TO_DATE(:wListEDate, 'YYYYMMDD'), NULL)");
            //}
            //else
            //{
            //    sb.AppendLine("  , WLIST_S_DATE = TO_DATE(:wListSDate, 'YYYYMMDD')");
            //    sb.AppendLine("  , WLIST_E_DATE = TO_DATE(:wListEDate, 'YYYYMMDD')");
            //}

            sb.AppendLine("  , WLIST_S_DATE = CASE WHEN :wListMark = 'Y' AND :wListSDate IS NOT NULL THEN TO_DATE(:wListSDate, 'YYYYMMDD') ELSE NULL END");
            sb.AppendLine("  , WLIST_E_DATE = CASE WHEN :wListMark = 'Y' AND :wListEDate IS NOT NULL THEN TO_DATE(:wListEDate, 'YYYYMMDD') ELSE NULL END");


            sb.AppendLine("  , PRINTER_GROUP = :printerGroup");

            // WHERE 條件
            sb.AppendLine(" WHERE BRANCH_CODE = :branchCode");
            sb.AppendLine("  AND USER_ID = :userId");

            return sb.ToString();
        }

        #region 取得 IAMCO_UNIT 組織 API
        /// <summary>
        /// 組室別 API
        /// </summary>
        public async Task<List<OptionDto>> GetOrganizationList(string branchCode, string? ouId, string? ouName)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-GetOrganizationList");
            using (ScopeContext.PushProperty("GetOrganizationList", "取得印表機時發生錯誤"))
            {
                try
                {
                    //底下因志敏修改欄位先遮蔽
                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT ");
                    sb.AppendLine("       OU_ID AS VALUE ");
                    sb.AppendLine("     , OU_NAME AS LABEL");
                    sb.AppendLine("     , FSTART");
                    sb.AppendLine("  FROM IAMCO_UNIT");
                    sb.AppendLine(" WHERE BRANCH_CODE = :branchCode");
                    sb.AppendLine(" ORDER BY OU_ID");

                    var param = new OracleParameter[]
                    {
                        new("branchCode", branchCode),
                        new("ouId", ouId),
                        new("ouName", ouName),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sb.ToString(), param, _nLogger, "GetOrganizationList");

                    var dtoList = dictList.Select(row => new OptionDto
                    {
                        Value = row["VALUE"]?.ToString(),
                        Label = row["LABEL"]?.ToString(),
                    }).ToList();

                    return dtoList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "GetOrganizationList 發生例外: {0}", ex.ToString());
                    throw;
                }
            }
        }
        #endregion
    }
}
