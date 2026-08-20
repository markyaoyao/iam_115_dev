using Amazon.Runtime.Internal;
using Dapper;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
 
using NLog;
using Oracle.ManagedDataAccess.Client;
using Snappier;
using StackExchange.Redis;
using System.Data;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Infrastructure.Models.BatchProcessLogModels;

namespace Med3Core.IAMNC.Repository.ApplyFlow
{
    public partial class IAMNCApplyFlowRepository
    {
        //private readonly IDateExtentions _dateExtentions;
        //private readonly IKmsRepository _kmsRepository;

        //public IAMNCFlowLibRepository(IDateExtentions dateExtentions, IKmsRepository kmsRepository)
        //{
        //    _dateExtentions = dateExtentions;
        //    _kmsRepository = kmsRepository;
        //}

        /// SQLF110
        /*寫入申請權限主檔*/
        //IAMNO_REVIEW_RGT_MST
        public async Task InserReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRgtMst");
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("INSERT INTO IAMNO_REVIEW_RGT_MST (");
                sb.AppendLine("    APPLY_NO,");
                sb.AppendLine("    FORM_TYPE,");
                sb.AppendLine("    SYSTEM_CODE,");
                sb.AppendLine("    BRANCH_CODE,");
                sb.AppendLine("    USER_ID,");
                sb.AppendLine("    APPLY_DATE,");
                sb.AppendLine("    APPLY_TYPE,");
                sb.AppendLine("    REMOVE_MARK,");
                sb.AppendLine("    APPLY_DESC,");
                sb.AppendLine("    APPLY_STATUS,");
                sb.AppendLine("    DECIDE_DATE,");
                sb.AppendLine("    ROLE_CNT,");
                sb.AppendLine("    FUN_CNT,");
                sb.AppendLine("    CREATE_DATE,");
                sb.AppendLine("    CREATE_USER_ID,");
                sb.AppendLine("    TXT_DATE,");
                sb.AppendLine("    TXT_USER_ID,");
                sb.AppendLine("    MULTI_USER_MARK");
                sb.AppendLine(") VALUES (");
                sb.AppendLine("    :ApplyNo,");
                sb.AppendLine("    :FormType,");
                sb.AppendLine("    :SystemId,");
                sb.AppendLine("    :SubmitBranchCode,");
                sb.AppendLine("    :SubmitterId,");
                sb.AppendLine("    trunc(SYSDATE),");
                sb.AppendLine("    :ApplyType,");
                sb.AppendLine("    'N',");
                sb.AppendLine("    :ApplyDesc,");
                sb.AppendLine("    'A',");
                sb.AppendLine("    NULL,");
                sb.AppendLine("    :selectedRoleCount,");
                sb.AppendLine("    :selectedFunCount,");
                sb.AppendLine("    SYSDATE,");
                sb.AppendLine("    :gLoginUserID,");
                sb.AppendLine("    SYSDATE,");
                sb.AppendLine("    :gLoginUserID,");
                sb.AppendLine("    :mutiUserMark");
                sb.AppendLine(")");

                var sql = sb.ToString();

                // 定義 param 變數
                var param = new
                {
                    ApplyNo = applyNo,
                    request.FormType,
                    request.SystemId,
                    request.SubmitBranchCode,
                    request.SubmitterId,
                    request.ApplyType,
                    request.ApplyDesc,
                    selectedRoleCount = request.SelectedRolesId.Count,
                    selectedFunCount = request.SelectedFunsId != null && request.SelectedFunsId.Count > 0 ? request.SelectedFunsId.Count : 0,
                    gLoginUserID = request.SubmitterId,
                    mutiUserMark = request.MultiUserMark ? "Y" : "N",
                };

                await connection.ExecuteAsync(sql, param, transaction);

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertRgtMst 寫入失敗");
                throw;
            }
        }

        public async Task InsertReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewUser");
            try
            {
                var sql = @"
                        INSERT INTO IAMNO_REVIEW_USER
                                ( APPLY_NO
                                , FORM_TYPE
                                , APPLY_TYPE
                                , APPLY_DATE
                                , MULTI_USER_MARK
                                , BRANCH_CODE
                                , USER_ID
                                , OU_ID
                                , SDATE
                                , EDATE
                                , ADD_TIME
                                , TXT_DATE
                                , TXT_USER_ID
                            ) VALUES (
                                 :ApplyNo             
                               , :FormType      
                               , :ApplyType        
                               , trunc(SYSDATE)      
                               , :MutiUserMark                 
                               , :SubmitterBranchCode          
                               , :SelectedUserIds        
                               , :SelectedUserOuId          
                               , NULL
                               , NULL
                               , SYSDATE
                               , SYSDATE
                               , :gLoginUserID       
                            ) ";

                // 定義 param 變數
                var param = new
                {
                    ApplyNo = applyNo,
                    FormType = request.FormType,
                    ApplyType = request.ApplyType,
                    MutiUserMark = request.MultiUserMark ? 'Y' : 'N',
                    SubmitterBranchCode = request.SubmitBranchCode,
                    SelectedUserIds = request.MultiUserMark ? request.SelectedUsersId.First() : request.ApplyerId,
                    SelectedUserOuId = request.ApplyerOuId,
                    gLoginUserID = request.SubmitterId
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUser 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增事前審查申請項目記錄檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo">申請單號</param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertReviewUserList(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewUserList");
            try
            {
                var sql = @"
                        INSERT INTO IAMNO_REVIEW_USER_LIST (
                                    APPLY_NO
                                  , FORM_TYPE
                                  , SYSTEM_CODE
                                  , BRANCH_CODE
                                  , USER_ID
                                  , MAIN_USER_MARK
                                  , ADD_TIME
                                  , TXT_DATE
                                  , TXT_USER_ID
                         ) VALUES (
                                    :ApplyNo                -- 申請表單編號
                                  , :FormType          -- 申請表單類別
                                  , :SystemId         -- 應用系統 
                                  , :SubmitBranchCode         --填表人原屬分區別
                                  , :SelectUserId                   -- :已選取使用者代號[i]
                                  , :tmpIsMainUserMark     -- ? main_user_mark 是否為主要申請者，預設N-否 ?
                                  , SYSDATE
                                  , SYSDATE
                                  , :gLoginUserID     -- :登入者Id ? 填表人id? :IACGVarLib.gLoginUserID
                              ) ";

                if (request.MultiUserMark)
                {
                    var insertParams = new List<object>();
                    for (int i = 0; i < request.SelectedUsersId.Count; i++)
                    {
                        insertParams.Add(new
                        {
                            ApplyNo = applyNo,
                            FormType = request.FormType,
                            SystemId = request.SystemId,
                            SubmitBranchCode = request.SubmitBranchCode,
                            SelectUserId = request.SelectedUsersId[i],
                            tmpIsMainUserMark = request.SelectedUsersId[i] == request.SubmitterId ? 'Y' : 'N',
                            gLoginUserID = request.SubmitterId,
                        });
                    }
                    await connection.ExecuteAsync(sql, insertParams, transaction);
                }
                else
                {
                    var param = new
                    {
                        ApplyNo = applyNo,
                        FormType = request.FormType,
                        SystemId = request.SystemId,
                        SubmitBranchCode = request.SubmitBranchCode,
                        SelectUserId = request.ApplyerId,
                        tmpIsMainUserMark = 'N',
                        gLoginUserID = request.SubmitterId,

                    };

                    await connection.ExecuteAsync(sql, param, transaction);
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUserList 新增事前審查申請項目記錄檔失敗");
                throw;
            }
        }

        /// <summary>
        /// SQLF120 新增寫入一筆申請角色資料至申請(自訂)角色資料明細檔 (DATA_TYPE = 'R')
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertRoleDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleDetail");
            try
            {
                if (request.SelectedFunsId == null || request.SelectedFunsId.Count == 0)
                {
                    _nLogger.Warn($"InsertReviewButtonDetail: SelectedFunsId is null or empty. ApplyNo={applyNo}");
                    return;
                }
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("INSERT INTO IAMNO_REVIEW_ROLE_FUN (");
                sqlBuilder.AppendLine("    APPLY_NO");
                sqlBuilder.AppendLine("  , FORM_TYPE");
                sqlBuilder.AppendLine("  , APPLY_TYPE");
                sqlBuilder.AppendLine("  , SYSTEM_CODE");
                sqlBuilder.AppendLine("  , DATA_TYPE");
                sqlBuilder.AppendLine("  , RIGHT_ID");
                sqlBuilder.AppendLine("  , MGR_OU_ID");
                sqlBuilder.AppendLine("  , DATA_TXT_MARK");
                sqlBuilder.AppendLine("  , RIGHT_TYPE");
                sqlBuilder.AppendLine("  , RIGHT_NAME");
                sqlBuilder.AppendLine("  , RIGHT_KIND");
                sqlBuilder.AppendLine("  , RIGHT_DESC");
                sqlBuilder.AppendLine("  , TXT_DATE");
                sqlBuilder.AppendLine("  , TXT_USER_ID");
                sqlBuilder.AppendLine(") VALUES (");
                sqlBuilder.AppendLine("    :ApplyNo");
                sqlBuilder.AppendLine("  , :FormType");
                sqlBuilder.AppendLine("  , :ApplyType");
                sqlBuilder.AppendLine("  , :SystemId");
                sqlBuilder.AppendLine("  , 'R'");
                sqlBuilder.AppendLine("  , :CustomRoleId");
                sqlBuilder.AppendLine("  , :CustomRoleMgrOuId");
                sqlBuilder.AppendLine("  , DECODE(:ApplyType, 'A', 'A', NULL)");
                sqlBuilder.AppendLine("  , :RoleType");
                sqlBuilder.AppendLine("  , :RoleName");
                sqlBuilder.AppendLine("  , :RoleKind");
                sqlBuilder.AppendLine("  , :RoleDesc");
                sqlBuilder.AppendLine("  , SYSDATE");
                sqlBuilder.AppendLine("  , :SubmitterId");
                sqlBuilder.AppendLine(")");
                var sql = sqlBuilder.ToString();

                var param = new
                {
                    ApplyNo = applyNo,
                    FormType = request.FormType,
                    ApplyType = request.ApplyType,
                    SystemId = request.SystemId,
                    CustomRoleId = request.RoleId,
                    CustomRoleMgrOuId = request.AuthOuId,
                    RoleType = request.RoleType,
                    RoleName = request.RoleName,
                    RoleKind = request.RoleKind,
                    RoleDesc = request.RoleDesc,
                    SubmitterId = request.SubmitterId
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertRgtMst 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// SQLF120 寫入新申請或異動之功能權利資料(包含不變動之舊資料) DATA_TYPE = 'F'
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertReviewFunctionDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewFunctionDetail");
            try
            {
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("INSERT INTO IAMNO_REVIEW_ROLE_FUN (");
                sqlBuilder.AppendLine("    APPLY_NO");
                sqlBuilder.AppendLine("  , FORM_TYPE");
                sqlBuilder.AppendLine("  , APPLY_TYPE");
                sqlBuilder.AppendLine("  , SYSTEM_CODE");
                sqlBuilder.AppendLine("  , DATA_TYPE");
                sqlBuilder.AppendLine("  , RIGHT_ID");
                sqlBuilder.AppendLine("  , MGR_OU_ID");
                sqlBuilder.AppendLine("  , DATA_TXT_MARK");
                sqlBuilder.AppendLine("  , RIGHT_TYPE");
                sqlBuilder.AppendLine("  , RIGHT_NAME");
                sqlBuilder.AppendLine("  , RIGHT_KIND");
                sqlBuilder.AppendLine("  , RIGHT_DESC");
                sqlBuilder.AppendLine("  , TXT_DATE");
                sqlBuilder.AppendLine("  , TXT_USER_ID");
                sqlBuilder.AppendLine(") VALUES (");
                sqlBuilder.AppendLine("    :ApplyNo");
                sqlBuilder.AppendLine("  , :FormType");
                sqlBuilder.AppendLine("  , :ApplyType");
                sqlBuilder.AppendLine("  , :SystemId");
                sqlBuilder.AppendLine("  , 'F'");
                sqlBuilder.AppendLine("  , :RightId");
                sqlBuilder.AppendLine("  , :MgrOuId");
                sqlBuilder.AppendLine("  , :DataTxtMark");
                sqlBuilder.AppendLine("  , NULL");
                sqlBuilder.AppendLine("  , :RightName");
                sqlBuilder.AppendLine("  , NULL");
                sqlBuilder.AppendLine("  , :RightDesc");
                sqlBuilder.AppendLine("  , SYSDATE");
                sqlBuilder.AppendLine("  , :SubmitterId");
                sqlBuilder.AppendLine(")");
                var sql = sqlBuilder.ToString();

                // 改用迴圈逐筆插入，避免 Oracle 參數綁定問題
                var insertCount = 0;
                foreach (var func in request.SelectedFunsId)
                {
                    // 驗證必要欄位
                    if (string.IsNullOrWhiteSpace(func.FunctionId))
                    {
                        _nLogger.Warn("InsertReviewFunctionDetail - 跳過空的 FunctionId");
                        continue;
                    }

                    var param = new
                    {
                        ApplyNo = applyNo,
                        FormType = request.FormType,
                        ApplyType = request.ApplyType,
                        SystemId = request.SystemId,
                        RightId = func.FunctionId,
                        MgrOuId = func.MgrOuId,
                        DataTxtMark = func.DataTxtMark,
                        RightName = func.FunctionName,
                        RightDesc = func.FunctionDesc,
                        SubmitterId = request.SubmitterId
                    };

                    await connection.ExecuteAsync(sql, param, transaction);
                    insertCount++;
                }

                _nLogger.Debug($"InsertReviewFunctionDetail 完成，共插入 {insertCount} 筆功能權限");
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewFunctionDetail 寫入失敗");
                throw;
            }
        }


        /// <summary>
        /// SQLF120 寫入新申請或異動之功能權利資料(包含不變動之舊資料) DATA_TYPE = 'F'
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertReviewButtonDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewButtonDetail");
            try
            {
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("INSERT INTO IAMNO_REVIEW_FUN_BTN (");
                sqlBuilder.AppendLine("           APPLY_NO");
                sqlBuilder.AppendLine("          , SYSTEM_CODE");
                sqlBuilder.AppendLine("          , ROLE_ID");
                sqlBuilder.AppendLine("          , FUN_ID");
                sqlBuilder.AppendLine("          , BTN_ID");
                sqlBuilder.AppendLine("          , TXT_DATE");
                sqlBuilder.AppendLine("          , TXT_USER_ID");

                sqlBuilder.AppendLine(") VALUES (");
                sqlBuilder.AppendLine("            :ApplyNo");
                sqlBuilder.AppendLine("          , :SystemId");
                sqlBuilder.AppendLine("          , :RoleId");
                sqlBuilder.AppendLine("          , :FunId");
                sqlBuilder.AppendLine("          , :BtnId");
                sqlBuilder.AppendLine("          , :TxtDate");
                sqlBuilder.AppendLine("          , :TxtUserId)");
                var sql = sqlBuilder.ToString();

                // 改用迴圈逐筆插入，避免 Oracle 參數綁定問題
                var insertCount = 0;
                foreach (var func in request.SelectedFunsId)
                {
                    // 驗證必要欄位
                    if (string.IsNullOrWhiteSpace(func.FunctionId))
                    {
                        _nLogger.Warn("InsertReviewButtonDetail - 跳過空的 FunctionId");
                        continue;
                    }
                    if (func.ButtonId == null || func.ButtonId.Count == 0)
                    {
                        _nLogger.Warn($"InsertReviewButtonDetail - Function {func.FunctionId} has no ButtonId values, skipping.");
                        continue;
                    }

                    for (int i = 0; i < func.ButtonId.Count ; i++)
                    {
                        if (string.IsNullOrWhiteSpace(func.ButtonId[i]))
                        {
                            _nLogger.Warn($"InsertReviewButtonDetail - 跳過空的 ButtonId at index {i}");
                            continue;
                        }
                        
                        ButtonReviewDto query=new ButtonReviewDto
                        {
                            ApplyNo = applyNo,
                            SystemId = request.SystemId,
                            RoleId = request.RoleId,
                            FunctionId = func.FunctionId,
                            ButtonId = func.ButtonId[i]
                        };

                        // 檢查按鈕權限是否已存在，避免重複插入
                        if (await CheckButtonReviewExists(query)) continue;

                        var param = new
                        {
                            ApplyNo = applyNo,
                            SystemId = request.SystemId,
                            RoleId = request.RoleId,
                            FunId = func.FunctionId,
                            BtnId = func.ButtonId[i],
                            TxtDate = DateTime.Now,
                            TxtUserId = request.SubmitterId
                        };

                        await connection.ExecuteAsync(sql, param, transaction);
                        insertCount++;
 
                    }
                   
                }

                _nLogger.Debug($"InsertReviewButtonDetail 完成，共插入 {insertCount} 筆功能權限");
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewButtonDetail 寫入失敗");
                throw;
            }
        }


        /// <summary>
        /// 查詢申請單按鈕權限清單
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <param name="roleId">角色代號</param>
        /// <param name="funId">功能權利代號</param>
        /// <returns>符合條件的 BTN_ID 清單</returns>
        public async Task<List<string>> GetApplyNoBtnId(string applyNo, string roleId, string funId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplyNoBtnId");
            try
            {
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("SELECT BTN_ID");
                sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FUN_BTN");
                sqlBuilder.AppendLine(" WHERE APPLY_NO = :applyNo");
                sqlBuilder.AppendLine("   AND ROLE_ID  = :roleId");
                sqlBuilder.AppendLine("   AND FUN_ID   = :funId");

                var parameters = new[]
                {
                    new OracleParameter("applyNo", applyNo),
                    new OracleParameter("roleId",  roleId),
                    new OracleParameter("funId",   funId),
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters, _nLogger, "GetApplyNoBtnId");

                return dictList
                    .Select(dict => dict.TryGetValue("BTN_ID", out var val) ? val?.ToString() : null)
                    .Where(v => !string.IsNullOrEmpty(v))
                    .ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _nLogger.Error(ex, "OracleDB GetApplyNoBtnId 查詢失敗");
                throw;
            }
        }

        /// <summary>
        /// 確認申請角色按鈕權限是否存在，避免重複插入
        /// </summary>
        /// <param name="ApplyNo" >申請單號</param>
        /// <param name="RoleId" >角色代號</param>
        /// <param name="FunctionId" >功能權利代號</param>
        /// <param name="ButtonId" >按鈕功能代號</param>      
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<bool> CheckButtonReviewExists(ButtonReviewDto query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckButtonReviewExists");
            using (ScopeContext.PushProperty("CheckButtonReviewExists", "檢查申請角色按鈕權限是否存在"))
            {
                try
                {

                    _logger.LogDebug("CheckButtonReviewExists: ApplyNo={ApplyNo}, RoleId={RoleId}, FunctionId={FunctionId}, ButtonId={ButtonId}",
                        query.ApplyNo, query.RoleId, query.FunctionId, query.ButtonId);

                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("  APPLY_NO   AS ApplyNo,");
                    sqlBuilder.AppendLine("  SYSTEM_CODE    AS SystemId,");
                    sqlBuilder.AppendLine("  ROLE_ID    AS RoleId,");
                    sqlBuilder.AppendLine("  FUN_ID     AS FunctionId,");
                    sqlBuilder.AppendLine("  BTN_ID     AS ButtonId,");
                    sqlBuilder.AppendLine("  TXT_DATE   AS TxtDate,");
                    sqlBuilder.AppendLine("  TXT_USER_ID AS TxtUserId");
                    sqlBuilder.AppendLine(" FROM IAMNO_REVIEW_FUN_BTN");
                    sqlBuilder.AppendLine(" WHERE APPLY_NO = :applyNo");
                    sqlBuilder.AppendLine("  AND SYSTEM_CODE = :systemId");
                    sqlBuilder.AppendLine("  AND ROLE_ID = :roleId");
                    sqlBuilder.AppendLine("  AND BTN_ID  = :buttonId");
                    sqlBuilder.AppendLine("  AND FUN_ID  = :functionId");
                    sqlBuilder.AppendLine("ORDER BY FUN_ID, BTN_ID");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("applyNo", query.ApplyNo),
                        new OracleParameter("systemId", query.SystemId),
                        new OracleParameter("roleId", (object?)query.RoleId ?? DBNull.Value),
                        new OracleParameter("buttonId", (object?)query.ButtonId ?? DBNull.Value),
                        new OracleParameter("functionId", (object?)query.FunctionId ?? DBNull.Value),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "CheckButtonReviewExists");

                    var result = dictList.Select(dict => _entityHelper.Convert<ButtonReviewDto>(dict)).ToList();

                    if (result != null && result.Count > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "CheckButtonReviewExists 發生例外: ApplyNo={ApplyNo}, Error={Error}", query?.ApplyNo, ex.ToString());
                    throw;
                }
            }
        }
        /// <summary>
        /// SQLF130 寫入會審單位
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertJointReviewList(OracleConnection connection, OracleTransaction transaction, string applyNo, string formType, string loginUserId, IEnumerable<ApplyExmUserInfoEntity> managers)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertJointReviewList");
            try
            {
                if (!managers.Any())
                {
                    return;
                }
                var baseSqlBuilder = new StringBuilder();
                baseSqlBuilder.AppendLine("INSERT INTO IAMNO_JOINT_REVIEW_LIST (");
                baseSqlBuilder.AppendLine("    APPLY_NO, FORM_TYPE, REVIEW_ORDER, AUTH_OU_ID,");
                baseSqlBuilder.AppendLine("    REVIEW_ORG_LEVEL_ID, REVIEW_BRANCH_CODE, REVIEW_OU_ID, REVIEW_MGR_ID,");
                baseSqlBuilder.AppendLine("    EXEC_BRANCH_CODE, EXEC_OU_ID, EXEC_USER_ID, REVIEW_DATE,");
                baseSqlBuilder.AppendLine("    DECIDE_MARK, REVIEW_COMMENT, ADD_TIME, TXT_DATE, TXT_USER_ID");
                baseSqlBuilder.AppendLine(")");

                var valuesSqlBuilder = new StringBuilder();
                var parameters = new List<OracleParameter>();

                for (int i = 0; i < managers.ToList().Count; i++)
                {
                    var manager = managers.ToList()[i];

                    if (i > 0)
                        valuesSqlBuilder.AppendLine(" UNION ALL");

                    valuesSqlBuilder.Append($" SELECT :applyNo{i}, :formType{i}, 'AX', :authOuId{i}, ");
                    valuesSqlBuilder.Append($":reviewOrgLevelId{i}, :reviewBranchCode{i}, :reviewOuId{i}, :reviewMgrId{i}, ");
                    valuesSqlBuilder.Append($"null, null, null, null, '0', null, sysdate, sysdate, :txtUserId{i} FROM DUAL");

                    parameters.Add(new OracleParameter($"applyNo{i}", applyNo));
                    parameters.Add(new OracleParameter($"formType{i}", formType));
                    parameters.Add(new OracleParameter($"authOuId{i}", manager.OU_ID));
                    parameters.Add(new OracleParameter($"reviewOrgLevelId{i}", manager.APPRO_LEVEL));
                    parameters.Add(new OracleParameter($"reviewBranchCode{i}", manager.BRANCH_CODE));
                    parameters.Add(new OracleParameter($"reviewOuId{i}", manager.OU_ID));
                    parameters.Add(new OracleParameter($"reviewMgrId{i}", manager.USER_ID));
                    parameters.Add(new OracleParameter($"txtUserId{i}", loginUserId));
                }

                baseSqlBuilder.AppendLine(valuesSqlBuilder.ToString());

                _nLogger.Info("批次新增會審記錄: ApplyNo={ApplyNo}, 數量={Count}", applyNo, managers.ToList().Count);

                await _oracleTraceHelper.ExecuteNonQueryAsync(
                    baseSqlBuilder.ToString(),
                    parameters.ToArray(),
                    _nLogger,
                    "BatchInsertJointReviewList");
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertJointReviewList 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 查詢會審單位
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<IEnumerable<OrganizationEntity>> GetJointReviewListByKey(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetJointReviewListByKey");
            try
            {
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("   SELECT A.REVIEW_OU_ID AS OU_ID");
                sqlBuilder.AppendLine("        , U.OU_NAME");
                sqlBuilder.AppendLine("     FROM IAMNO_JOINT_REVIEW_LIST A");
                sqlBuilder.AppendLine("LEFT JOIN IAMNO_UNIT U");
                sqlBuilder.AppendLine("       ON A.REVIEW_OU_ID = U.OU_ID");
                sqlBuilder.AppendLine("    WHERE A.APPLY_NO = :applyNo");

                var valuesSqlBuilder = new StringBuilder();

                _nLogger.Info("查詢會審單位: ApplyNo={ApplyNo}", applyNo);

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    sqlBuilder.ToString(),
                    new[] { new OracleParameter("applyNo", applyNo) },
                    _nLogger,
                    "GetJointReviewListByKey");

                return dict.Select(_entityHelper.Convert<OrganizationEntity>);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertJointReviewList 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 更新會審
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="execBranchCode"></param>
        /// <param name="execOuId"></param>
        /// <param name="execUserId"></param>
        /// <param name="decideMark"></param>
        /// <param name="reviewComment"></param>
        /// <returns></returns>
        public async Task UpdateJointReview(OracleConnection connection, OracleTransaction transaction, JonintApplyListDto requestDto, string applyNo, string? ReviewComment)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertJointReviewList");
            try
            {
                var sql = @"UPDATE IAMNO_JOINT_REVIEW_LIST        
                            SET
                                EXEC_BRANCH_CODE = :branchcode
                                , EXEC_OU_ID = :ouid
                                , EXEC_USER_ID = :userid 
                                , REVIEW_DATE = SYSDATE
                                , DECIDE_MARK = :decidemark
                                , REVIEW_COMMENT = :reviewcomment
                                , TXT_DATE = SYSDATE
                                , TXT_USER_ID = :userId 
                            WHERE APPLY_NO = :applyno  
                                AND REVIEW_BRANCH_CODE = :branchcode
                                AND REVIEW_OU_ID = :ouid 
                                AND REVIEW_MGR_ID = :userid ";

                var paramList = new
                {
                    applyno = applyNo,
                    ouid = requestDto.ReviewOuId,
                    branchCode = requestDto.ReviewBranchCode,
                    userid = requestDto.ReviewMgrId,
                    decidemark = requestDto.DecideMark,
                    reviewcomment = (string.IsNullOrEmpty(ReviewComment) ? (object)DBNull.Value : ReviewComment)
                };

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertJointReviewList 更新失敗");
                throw;
            }
        }

        /// <summary>
        /// SQL200 使用者權限申請主檔
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateRgtMst");
            try
            {
                var sql = @"
                     UPDATE IAMNO_REVIEW_RGT_MST
                        SET APPLY_STATUS = DECODE(:decideMark,'','A','0','A','1','G','C'), --:s.核定註記,'0'或空值表申請中
                            DECIDE_USER_ID = :loginUserId,
                            DECIDE_DATE    = sysdate,
                            TXT_USER_ID    = :loginUserId,
                            TXT_DATE       = sysdate
                      WHERE APPLY_NO       = :applyNo ";

                // 定義 param 變數
                var param = new
                {
                    decideMark,
                    loginUserId,
                    applyNo
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateRgtMst 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增人員異動審請記錄檔
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task<int> InsertReviewFlowRecord(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertApplyFlowLog");
            try
            {
                var sql = @"
                    INSERT INTO IAMCO_APPLY_FLOW_LOG (
                                APPLY_NO
                                , SEQ_NO
                                , FORM_TYPE
                                , APPLY_TYPE
                                , APPLY_DATE             
                                , AGENT_BRANCH_CODE
                                , AGENT_USER_ID
                                , AGENT_OU_ID
                                , APPLY_DESC
                                , MULTI_USER_MARK
                                , JOINT_TRAIL_MARK
                                , FLOW_STATUS
                                , REVIEW_USER_ID
                                , REVIEW_OU_ID
                                , REVIEW_BRANCH_CODE
                                , APPRO_LEVEL
                                , REVIEW_DATE
                                , REVIEW_MARK
                                , REVIEW_DESC
                                , EXECURE_MARK
                                , NEXT_REVIEW_ID
                                , NEXT_APPRO_LEVEL
                                , NEXT_OU_ID
                                , NEXT_BRANCH_CODE
                                , PROXY_ID
                                , CREATE_USER
                                , CREATE_DATE
                                , TXT_USER
                                , TXT_DATE
                                , TXT_MARK
                                , LOG_USER
                                , LOG_DATE
                                , STEP_NO
                       ) VALUES (
                                :applyNo
                                , :applySeq
                                , :formType
                                , :applyType
                                , TO_DATE(:applyDate, 'YYYYMMDD')
                                , :agentBranchCode
                                , :agentUserId
                                , :agentOuId    
                                , :applyDesc
                                , :multiUserMark
                                , :jointReviewMark
                                , :flowStatus
                                , :thisReviewerId
                                , :thisReviewOuId
                                , :thisReviewBranchCode
                                , :thisReviewOrgLevel
                                , SYSDATE
                                , :decideMark 
                                , :reviewComment
                                , :execureMark                                  
                                , :nextReviewerId 
                                , :nextReviewOrgLevel 
                                , :nextReviewOuId 
                                , :nextReviewBranchCode 
                                , :proxyId 
                                , :createUser 
                                , TO_DATE(:createDate, 'YYYYMMDD HH24MISS')
                                , :txtUser 
                                , SYSDATE
                                , :txtMark 
                                , :logUser 
                                , SYSDATE
                                , :stepNo
                       ) ";   
                 
                var param = new
                {
                    applyNo = dto.ApplyNo,
                    applySeq = dto.SeqNo,
                    formType = dto.FormType,
                    applyType = dto.ApplyType,
                    applyDate = string.IsNullOrEmpty(dto.ApplyDate) ? DateTime.Now.ToString("yyyyMMdd") : UtilityHelper.ConvertRocToAd(dto.ApplyDate),
                    agentBranchCode = dto.AgentBranchCode,
                    agentUserId = dto.AgentUserId,
                    agentOuId = (object)(string.IsNullOrEmpty(dto.AgentOuId) ? DBNull.Value : dto.AgentOuId),
                    applyDesc = (object)(string.IsNullOrEmpty(dto.ApplyDesc) ? DBNull.Value : dto.ApplyDesc),
                    multiUserMark = dto.MultiUserMark ? "Y" : "N",
                    jointReviewMark = dto.JointReveiwMark ? "Y" : "N",
                    flowStatus = dto.FlowStatus ,
                    thisReviewerId = dto.ReviewUserId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewUserId,
                    thisReviewOuId = dto.ReviewOuId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewOuId,
                    thisReviewBranchCode = dto.ReviewBranchCode == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewBranchCode,
                    thisReviewOrgLevel = dto.ApproLevel == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ApproLevel,
                    decideMark = (object)(string.IsNullOrEmpty(dto.ReviewMark) ? DBNull.Value : dto.ReviewMark),
                    reviewComment = dto.ReviewDesc,
                    execureMark = (object)(string.IsNullOrEmpty(dto.ExecureMark) ? DBNull.Value : dto.ExecureMark),
                    nextReviewerId = dto.NextReviewId,
                    nextReviewOrgLevel = dto.NextApproLevel,
                    nextReviewOuId = dto.NextReviewOuId,
                    nextReviewBranchCode = dto.NextBranchCode,
                    proxyId = dto.ProxyId,
                    createUser = dto.CreateUser, 
                    createDate=dto.CreateDate,
                    txtUser = !string.IsNullOrEmpty(dto.LoginUserId) ? dto.LoginUserId : dto.ReviewUserId,
                    txtMark = "U",
                    logUser = !string.IsNullOrEmpty(dto.LoginUserId) ? dto.LoginUserId : dto.ReviewUserId,
                    stepNo = dto.StepNo
                };

                return await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertApplyFlowLog 新增 IAMCO_APPLY_FLOW_LOG 失敗");
                throw;
            }
        }

        /// <summary>
        /// SQL9210 新增人員異動申請管理流程檔
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task<int> InsertReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertApplyFlowCrtl");
            try
            {
                var sql = @"
                    INSERT INTO IAMCO_APPLY_FLOW (
                                APPLY_NO
                                , SEQ_NO
                                , FORM_TYPE
                                , APPLY_TYPE
                                , APPLY_DATE             
                                , AGENT_BRANCH_CODE
                                , AGENT_USER_ID
                                , AGENT_OU_ID
                                , APPLY_DESC
                                , MULTI_USER_MARK
                                , JOINT_TRAIL_MARK                    
                                , FLOW_STATUS
                                , REVIEW_USER_ID
                                , REVIEW_OU_ID
                                , REVIEW_BRANCH_CODE
                                , APPRO_LEVEL
                                , REVIEW_DATE
                                , REVIEW_MARK
                                , REVIEW_DESC
                                , EXECURE_MARK
                                , NEXT_REVIEW_ID
                                , NEXT_APPRO_LEVEL
                                , NEXT_OU_ID
                                , NEXT_BRANCH_CODE
                                , PROXY_ID
                                , CREATE_USER
                                , CREATE_DATE
                                , TXT_USER
                                , TXT_DATE
                                , STEP_NO

                       ) VALUES (
                                  :applyNo
                                , :applySeq
                                , :formType
                                , :applyType
                                , SYSDATE 
                                , :agentBranchCode
                                , :agentUserId
                                , :agentOuId
                                , :applyDesc
                                , :multiUserMark
                                , :jointReviewMark
                                , :flowStatus
                                , :thisReviewerId
                                , :thisReviewOuId
                                , :thisReviewBranchCode
                                , :thisReviewOrgLevel
                                , SYSDATE
                                , :DecideMark 
                                , :ReviewComment
                                ,  : execureMark                                  
                                ,  : nextReviewerId 
                                ,  : nextReviewOrgLevel 
                                ,  : nextReviewOuId 
                                ,  : nextReviewBranchCode 
                                ,  : proxyId 
                                ,  : createUser 
                                ,   SYSDATE
                                ,  : txtUser 
                                ,   SYSDATE
                                ,  :stepNo
                               ) ";

                var param = new
                {
                    applyNo = dto.ApplyNo,
                    applySeq = dto.SeqNo,
                    formType = dto.FormType,
                    applyType = dto.ApplyType,
                    agentBranchCode = dto.AgentBranchCode,
                    agentUserId = dto.AgentUserId,
                    agentOuId = (object)(string.IsNullOrEmpty(dto.AgentOuId) ? DBNull.Value : dto.AgentOuId),
                    applyDesc = (object)(string.IsNullOrEmpty(dto.ApplyDesc) ? DBNull.Value : dto.ApplyDesc),
                    multiUserMark = dto.MultiUserMark ? "Y" : "N",
                    jointReviewMark = dto.JointReveiwMark ? "Y" : "N",
                    flowStatus = "1",// (object)(string.IsNullOrEmpty(dto.FlowStatus) ? DBNull.Value : dto.FlowStatus),
                    thisReviewerId = dto.ReviewUserId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewUserId,
                    thisReviewOuId = dto.ReviewOuId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewOuId,
                    thisReviewBranchCode = dto.ReviewBranchCode == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewBranchCode,
                    thisReviewOrgLevel = dto.ApproLevel == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ApproLevel,
                    decideMark = (object)(string.IsNullOrEmpty(dto.ReviewMark) ? DBNull.Value : dto.ReviewMark),
                    reviewComment = dto.ReviewDesc,
                    execureMark = (object)(string.IsNullOrEmpty(dto.ExecureMark) ? DBNull.Value : dto.ExecureMark),
                    nextReviewerId = dto.NextReviewId,
                    nextReviewOrgLevel = dto.NextApproLevel,
                    nextReviewOuId = dto.NextReviewOuId,
                    nextReviewBranchCode = dto.NextBranchCode,
                    proxyId = dto.ProxyId,                  
                    createUser = !string.IsNullOrEmpty(dto.LoginUserId) ? dto.LoginUserId : dto.AgentUserId, // 當前登入者或執行人
                                                                                                                                                 //  createDate =dto.CreateDate,
                    txtUser = !string.IsNullOrEmpty(dto.LoginUserId) ? dto.LoginUserId : dto.AgentUserId, // 當前登入者或執行人
                    stepNo = 1                                                                 
                                                                                                            //WListSDate = (object)(reviewFlowCtrl.WListSDate == null ? DBNull.Value : reviewFlowCtrl.WListSDate),
                                                                                                            //WListEDate = (object)(reviewFlowCtrl.WListEDate == null ? DBNull.Value : reviewFlowCtrl.WListEDate)
                };

                // 執行查詢
                return await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertApplyFlowCrtl 新增 IAMCO_APPLY_FLOW 失敗");
                throw;
            }
        }

        /// <summary>
        ///  SQL9220 更新權限管理審查流程管控檔
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task<int> UpdateReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateReviewFlowCrtl");
            try
            {
                var sql = @"
                    UPDATE IAMCO_APPLY_FLOW
                       SET SEQ_NO                 = :applySeq,
                           FORM_TYPE              = :formType,
                           APPLY_TYPE             = :applyType,
                           APPLY_DATE             = TO_DATE(:applyDate, 'YYYYMMDD'),
                           AGENT_BRANCH_CODE      = :agentBranchCode,
                           AGENT_USER_ID          = :agentUserId,
                           AGENT_OU_ID            = :agentOuId,
                           APPLY_DESC             = :applyDesc,
                           MULTI_USER_MARK        = :multiUserMark,
                           JOINT_TRAIL_MARK       = :jointReviewMark,
                           FLOW_STATUS            = :flowStatus,
                           REVIEW_USER_ID         = :thisReviewerId,
                           REVIEW_OU_ID           = :thisReviewOuId,
                           REVIEW_BRANCH_CODE     = :thisReviewBranchCode,
                           APPRO_LEVEL            = :thisReviewOrgLevel,
                           REVIEW_DATE            = SYSDATE,
                           REVIEW_MARK            = :decideMark,
                           REVIEW_DESC            = :reviewComment,
                           EXECURE_MARK           = :execureMark,
                           NEXT_REVIEW_ID         = :nextReviewerId,
                           NEXT_APPRO_LEVEL       = :nextReviewOrgLevel,
                           NEXT_OU_ID             = :nextReviewOuId,
                           NEXT_BRANCH_CODE       = :nextReviewBranchCode,
                           PROXY_ID               = :proxyId,
                           TXT_USER               = :txtUser,
                           TXT_DATE               = SYSDATE,
                           STEP_NO                = :stepNo  
                     WHERE APPLY_NO               = :applyNo ";

                // 定義 param 變數
                var param = new
                {
                    applyNo = dto.ApplyNo,
                    applySeq = dto.SeqNo,
                    formType = dto.FormType,
                    applyType = dto.ApplyType,
                    applyDate = string.IsNullOrEmpty(dto.ApplyDate) ? DateTime.Now.ToString("yyyyMMdd") : UtilityHelper.ConvertRocToAd(dto.ApplyDate),
                    agentBranchCode = dto.AgentBranchCode,
                    agentUserId = dto.AgentUserId,
                    agentOuId = dto.AgentOuId,
                    applyDesc = dto.ApplyDesc,
                    multiUserMark = dto.MultiUserMark ? "Y" : "N",
                    jointReviewMark = dto.JointReveiwMark ? "Y" : "N",
                    flowStatus = dto.FlowStatus,
                    thisReviewerId = dto.ReviewUserId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewUserId,
                    thisReviewOuId = dto.ReviewOuId == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewOuId,
                    thisReviewBranchCode = dto.ReviewBranchCode == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ReviewBranchCode,
                    thisReviewOrgLevel = dto.ApproLevel == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "X" : dto.ApproLevel,
                    decideMark = (object)(string.IsNullOrEmpty(dto.ReviewMark) ? DBNull.Value : dto.ReviewMark),
                    reviewComment = dto.ReviewDesc,
                    execureMark = (object)(string.IsNullOrEmpty(dto.ExecureMark) ? DBNull.Value : dto.ExecureMark),
                    nextReviewerId = dto.NextReviewId,
                    nextReviewOrgLevel = dto.NextApproLevel,
                    nextReviewOuId = dto.NextReviewOuId,
                    nextReviewBranchCode = dto.NextBranchCode,
                    proxyId = dto.ProxyId,
                    txtUser = !string.IsNullOrEmpty(dto.LoginUserId) ? dto.LoginUserId : dto.ReviewUserId,
                    stepNo = dto.StepNo
                };

                // 執行查詢
                return await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateReviewFlowCrtl 更新 IAMCO_APPLY_FLOW 失敗");
                throw;
            }
        }

        /// <summary>
        /// 更新主檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="loginUserId"></param>
        /// <param name="decideMark"></param>
        /// <returns></returns>
        public async Task UpdateReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateReviewUser");
            try
            {
                var sql = @"
                     UPDATE IAMCO_APPLY_USER
                        SET DECIDE_MARK  = :decideMark,
                            DECIDE_DATE  = sysdate,
                            TXT_USER_ID  = :loginUserId,
                            TXT_DATE     = sysdate
                      WHERE APPLY_NO     = :applyNo ";

                // 定義 param 變數
                var param = new
                {
                    decideMark,
                    loginUserId,
                    applyNo
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateReviewUser 寫入失敗");
                throw;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="systemId"></param>
        /// <param name="branchCode"></param>
        /// <param name="userId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task DeleteRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUserRole");
            try
            {
                var sql = @"
                    DELETE FROM IAMNO_REL_USER_ROLE
                          WHERE SYSTEM_CODE  = :SystemId
                            AND BRANCH_CODE = :branchCode
                            AND USER_ID = :userId
                            AND ROLE_ID = :roleId ";
                // 定義 param 變數
                foreach (var user in appliedUsers)
                {
                    foreach (var role in selectedRoleList)
                    {
                        var param = new
                        {
                            systemId,
                            branchCode,
                            userId = user.USER_ID,
                            roleId = role
                        };
                        await connection.ExecuteAsync(sql, param, transaction);
                    }
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteUserRole 寫入失敗");
                throw;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="systemId"></param>
        /// <param name="branchCode"></param>
        /// <param name="userId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task InsertRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, string SubmitterId, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteUserRole");
            try
            {
                var sql = @"
                INSERT INTO IAMNO_REL_USER_ROLE (
                            SYSTEM_CODE
                          , BRANCH_CODE
                          , USER_ID
                          , ROLE_ID
                          , TXT_USER_ID
                          , TXT_DATE
                ) VALUES (
                            :systemId
                          , :branchCode
                          , :userId
                          , :roleId
                          , :txtuserId
                          , sysdate
                        ) ";

                // 定義 param 變數
                //var paramList = selectedRoleList.Select(roleId => new
                //{
                //    systemId,
                //    branchCode,
                //    userId,
                //    roleId = selectedRoleList
                //});

                foreach (var user in appliedUsers)
                {
                    foreach (var role in selectedRoleList)
                    {
                        var param = new
                        {
                            systemId,
                            branchCode,
                            userId = user.USER_ID,
                            roleId = role,
                            txtuserId = SubmitterId
                        };
                        await connection.ExecuteAsync(sql, param, transaction);
                    }
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertRelUserRole 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增申请角色资料明细档 - 插入到 IAMNO_REVIEW_ROLE_FUN (DATA_TYPE = 'R')
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertAppliedRoles(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertAppliedRoles");
            try
            {
                if (request.SelectedRolesId == null || request.SelectedRolesId.Count == 0)
                {
                    _nLogger.Warn($"InsertAppliedRoles: SelectedRolesId 为空或数量为 0，跳过插入。ApplyNo={applyNo}");
                    return;
                }

                var sql = @"
                    INSERT INTO IAMNO_REVIEW_ROLE_FUN (
                                APPLY_NO
                              , FORM_TYPE
                              , APPLY_TYPE
                              , SYSTEM_CODE
                              , DATA_TYPE
                              , RIGHT_ID
                              , MGR_OU_ID
                              , TXT_DATE
                              , TXT_USER_ID
                    ) VALUES (
                                :ApplyNo
                              , :FormType
                              , :ApplyType
                              , :SystemCode
                              , 'R'
                              , :RightId
                              , NULL
                              , SYSDATE
                              , :TxtUserId
                    )";

                // 为每个选取的角色创建参数
                var paramList = request.SelectedRolesId.Select(roleId => new
                {
                    ApplyNo = applyNo,
                    FormType = request.FormType,
                    ApplyType = request.ApplyType,
                    SystemCode = request.SystemId,
                    RightId = roleId,
                    TxtUserId = request.SubmitterId
                }).ToList();

                await connection.ExecuteAsync(sql, paramList, transaction);

                _nLogger.Info($"InsertAppliedRoles 成功插入 {paramList.Count} 笔角色资料到 IAMNO_REVIEW_ROLE_FUN");
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, $"OracleDB InsertAppliedRoles 新增申请角色资料明细档失败。ApplyNo={applyNo}");
                throw;
            }
        }

        /// <summary>
        /// 新增IAMI_USER
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task<int> InsertUser(OracleConnection connection, OracleTransaction transaction, ApplyAppliedUsersEntity entity, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewFlowRecord");
            try
            {
                var sql = @"
                        INSERT INTO IAMCO_USER (
                            BRANCH_CODE
                            , USER_ID
                            , USER_NAME
                          --  , PASSWORD
                          --  , USER_DESC
                           -- , ID_ENABLE
                            , NEED_CHANPSWD
                          --  , VALID_S_DATE
                          --  , VALID_E_DATE
                            , MGR_USER_ID
                            , USER_KIND
                            , OU_ID
                            , TXT_DATE
                            , TXT_USER_ID
                            , WLIST_MARK
                            , WLIST_S_DATE
                            , WLIST_E_DATE
                            , PRINTER_GROUP
                        ) VALUES (
                            :branchCode
                            , :userId   
                            , :userName
                            , :password    
                         --   , :userDesc
                         --   , 'Y'
                            , 'Y'
                         --   , :SDate
                         --   , :EDate
                            , :mgrId
                            , :userKind
                            , :ouId
                            , SYSDATE                               -- TXT_DATE
                            , :procUserId
                            , :wlistMark
                            , :wlistSDate
                            , :wlistEDate
                            , :PrinterGroup
                        )";

                var param = new
                {
                    branchCode = entity.BRANCH_CODE?.Trim(),      // 分行/分區別
                    userId = entity.USER_ID?.Trim(),          // 使用者帳號
                    userName = entity.USER_NAME?.Trim(),              // 使用者名稱

                    // 明碼密碼，交給 change_v1.encrypt() 處理
                    //password = entity.PRSN_ID ,                       // 密碼

                    //userDesc = string.IsNullOrWhiteSpace(entity.)
                    //                ? null
                    //                : entity.USER_DESC.Trim(),          // 使用者說明

                    // 你的 _dateExtentions 轉成 yyyy/MM/dd 字串
                    //SDate = entity.SDATE_GregorianYear,
                    //EDate = entity.EDATE_GregorianYear,

                    mgrId = string.IsNullOrWhiteSpace(entity.MGR_ID)
                                    ? null
                                    : entity.MGR_ID.Trim(),
                    userKind = entity.USER_KIND,                        // 使用者類別
                    ouId = entity.OU_ID,                      // 單位代碼

                    procUserId = loginUserId,                           // 當前處理人

                    wlistMark = entity.WLIST_MARK,                    // 白名單註記

                    // 白名單日期：有值才轉，沒值就傳 null
                    wlistSDate = string.IsNullOrEmpty(entity.WLIST_S_DATE)
                        ? null
                        : entity.WLIST_S_DATE,

                    wlistEDate = string.IsNullOrEmpty(entity.WLIST_E_DATE)
                        ? null
                        : entity.WLIST_E_DATE,

                    PrinterGroup = string.IsNullOrEmpty(entity.PRINTER_GROUP)
                        ? null
                        : entity.PRINTER_GROUP
                };

                return await connection.ExecuteAsync(sql, param, transaction);

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, $"OracleDB InsertAppliedRoles 新增申请角色资料明细档失败。ApplyNo={entity.APPLY_NO}");
                throw;
            }

        }

        // <summary>
        /// 修改IAMI_USER
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task<int> UpdateUser(OracleConnection connection, OracleTransaction transaction, ApplyApplicationDetailEntity entity, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewFlowRecord");
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("UPDATE IAMNO_USER");
                sb.AppendLine("   SET USER_NAME = :userName,");

                // 只有 RESET_PWD_MARK = 'Y' 且 password 不為空時才更新密碼
                if (entity.RESET_PWD_MARK == "Y" && !string.IsNullOrWhiteSpace(entity.PASSWORD))
                {
                    sb.AppendLine(" PASSWORD = :password,");
                }

                if (!string.IsNullOrWhiteSpace(entity.USER_DESC))
                {
                    sb.AppendLine(" USER_DESC = :userDesc,");
                }
                sb.AppendLine(" ID_ENABLE = 'Y',");

                //// ID_LOCK_STATE 部分：N = 清掉鎖定，其它 = 寫入對應碼
                //if (accountLocked == "N")
                //{
                //    sb.AppendLine(" ID_LOCK_STATE = NULL,");
                //}
                //else
                //{
                //    sb.AppendLine(" ID_LOCK_STATE = :accountLocked,");
                //}

                sb.AppendLine(" USER_KIND = :userKind,");
                sb.AppendLine(" NEED_CHANPSWD = :changePassword,");
                sb.AppendLine(" VALID_S_DATE = :sDate,");
                sb.AppendLine(" VALID_E_DATE = :eDate,");
                sb.AppendLine(" MGR_USER_ID = :mgrId,");
                sb.AppendLine(" OU_ID = :ouId,");

                // ===== 鎖定/解鎖相關欄位（直接沿用 VB 版邏輯） =====
                //sb.AppendLine(" LAST_SUCCLOGIN  = CASE");
                //sb.AppendLine(" WHEN (ID_LOCK_STATE IS NOT NULL AND :accountLocked = 'N')");
                //sb.AppendLine(" OR (NVL(ID_ENABLE, '@') = 'N' AND :idEnabled = 'Y')");
                //sb.AppendLine(" THEN SYSDATE");
                //sb.AppendLine(" ELSE LAST_SUCCLOGIN");
                //sb.AppendLine(" END,");

                //sb.AppendLine(" CON_FAULT = DECODE(");
                //sb.AppendLine(" ID_LOCK_STATE,");
                //sb.AppendLine(" NULL, CON_FAULT,");
                //sb.AppendLine(" DECODE(:accountLocked, 'N', 0, CON_FAULT)");
                //sb.AppendLine(" ),");

                //sb.AppendLine(" NONCON_FAULT = DECODE(");
                //sb.AppendLine(" ID_LOCK_STATE,");
                //sb.AppendLine(" NULL, NONCON_FAULT,");
                //sb.AppendLine(" DECODE(:accountLocked, 'N', 0, NONCON_FAULT)");
                //sb.AppendLine(" ),");

                //sb.AppendLine(" LAST_LOCK_DATE  = DECODE(");
                //sb.AppendLine(" ID_LOCK_STATE,");
                //sb.AppendLine(" NULL, DECODE(:accountLocked, '9', SYSDATE, LAST_LOCK_DATE),");
                //sb.AppendLine(" LAST_LOCK_DATE");
                //sb.AppendLine(" ),");

                // ===== 共同欄位 =====
                sb.AppendLine(" TXT_USER_ID = :procUserId,");
                sb.AppendLine(" TXT_DATE = SYSDATE,");
                sb.AppendLine(" WLIST_MARK = :wlistMark,");
                sb.AppendLine(" WLIST_S_DATE = CASE");
                sb.AppendLine(" WHEN :wlistSDate IS NULL THEN NULL");
                sb.AppendLine(" ELSE :wlistSDate");
                sb.AppendLine(" END,");
                sb.AppendLine(" WLIST_E_DATE = CASE");
                sb.AppendLine(" WHEN :wlistEDate IS NULL THEN NULL");
                sb.AppendLine(" ELSE :wlistEDate");
                sb.AppendLine(" END,");
                sb.AppendLine(" PRINTER_GROUP = :PrinterGroup");
                sb.AppendLine(" WHERE BRANCH_CODE = :branchCode");
                sb.AppendLine(" AND USER_ID = :userId");

                var sql = sb.ToString();

                var param = new
                {
                    branchCode = entity.APPLY_BRANCH_CODE?.Trim(),
                    userId = entity.APPLY_USER_ID?.Trim(),
                    userName = entity.USER_NAME?.Trim(),
                    password = entity.PASSWORD,
                    userDesc = (entity.USER_DESC ?? string.Empty).Trim(),
                    //accountLocked = accountLocked,
                    userKind = entity.USER_KIND,
                    changePassword = entity.RESET_PWD_MARK, // Y/N
                    sDate = entity.SDATE_GregorianYear,
                    eDate = entity.EDATE_GregorianYear,
                    mgrId = (entity.MGR_USER_ID ?? string.Empty).Trim(),
                    ouId = entity.APPLY_OU_ID,
                    procUserId = loginUserId,
                    wlistMark = entity.WLIST_MARK,   // Y/N
                    // 白名單日期：有值才轉，沒值就傳 null
                    wlistSDate = string.IsNullOrEmpty(entity.WLIST_S_DATE)
                        ? null
                        : entity.WLIST_S_DATE_GregorianYear,

                    wlistEDate = string.IsNullOrEmpty(entity.WLIST_E_DATE)
                        ? null
                        : entity.WLIST_E_DATE_GregorianYear,
                    PrinterGroup = string.IsNullOrEmpty(entity.PRINTER_GROUP)
                        ? null
                        : entity.PRINTER_GROUP,
                };

                return await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB IAMNO_USER 新增 IAMNO_REVIEW_PROC_REC 失敗");
                throw;
            }

        }

        /// <summary>
        /// 新增表單審核流程到 BatchLog
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> InsertBatchProcessLog(List<BatchProcessLog> request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertBatchProcessLog");
            try
            {
                if (request == null || request.Count == 0)
                {
                    _nLogger.Warn("InsertBatchProcessLog: request 為空或數量為 0，跳過插入。");
                    return false;
                }

                var sql = @"
                    INSERT INTO IAMCO_APPLY_BATCH_LOG (
                                BATCH_ID
                              , APPLY_NO
                              , REVIEW_DATE
                              , SUCCESS
                              , MESSAGE 
                              , REVIEW_USER_ID
                    ) VALUES (
                                :BatchId
                              , :ApplyNo
                              , :BatchDateTime
                              , :Success
                              , :ErrorMessage
                              , :ReviewId
                    )";

                int successCount = 0;
                int failedCount = 0;
                
                foreach (var log in request)
                {
                    try
                    {
                        var parameters = new OracleParameter[]
                        {
                            new("BatchId", log.BatchId.ToString()),
                            new("ApplyNo", log.ApplyNo),
                            new("BatchDateTime", log.BatchDateTime),
                            new("Success", log.Success ? "Y" : "N"),
                            new("ErrorMessage", string.IsNullOrEmpty(log.ErrorMessage) ? (object)DBNull.Value : log.ErrorMessage),
                            new("ReviewId", log.ReviewId)
                        };

                        var result = await _oracleTraceHelper.ExecuteNonQueryAsync(sql, parameters, _nLogger, "InsertBatchProcessLog");
                        
                        if (result)
                        {
                            successCount++;
                        }
                        else
                        {
                            failedCount++;
                            _nLogger.Warn("插入 BatchLog 失敗: ApplyNo={ApplyNo}, BatchId={BatchId}", log.ApplyNo, log.BatchId);
                        }
                    }
                    catch (Exception ex)
                    {
                        failedCount++;
                        _nLogger.Error(ex, "插入單筆 BatchLog 時發生錯誤: ApplyNo={ApplyNo}, BatchId={BatchId}", log.ApplyNo, log.BatchId);
                    }
                }

                _nLogger.Info("InsertBatchProcessLog 完成: 成功 {Success} 筆，失敗 {Failed} 筆，共 {Total} 筆", 
                    successCount, failedCount, request.Count);

                return successCount > 0;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertBatchProcessLog 新增批次處理記錄檔失敗");
                return false;
            }
        }

    }
}