using Confluent.Kafka;
using Dapper;
using ICSharpCode.SharpZipLib.Zip;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using StackExchange.Redis;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3010N01Repository : IIAMNC3010N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3010N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMCommonRepository _IAMCommonRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC3010N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonRepository IAMCommonRepository, ILogger<IAMNC3010N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMCommonRepository = IAMCommonRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 送出異動審查結果。依據會審清單的簽核狀態，決定是否推進審查流程，
        /// 並在最終核准且決行時，將角色與功能異動寫入正式資料表。
        /// </summary>
        /// <param name="requestDto">審查流程控制資訊，包含申請單號、審查順序、簽核結果及審查意見。</param>
        /// <param name="entity">申請單的聯合審查明細實體。</param>
        /// <param name="query">使用者帳號審查決策查詢物件，包含本次的簽核結果 (DecideMark)。</param>
        /// <param name="customRole">自訂角色申請明細，包含申請類型、系統代碼、角色資訊及功能清單。</param>
        /// <param name="loginUserId">目前登入的使用者 ID；代理人簽核時為代理人 ID，本人簽核時為本人 ID。</param>
        /// <returns>交易執行成功時回傳 <c>true</c>。</returns>
        public async Task<bool> UserAccountReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailByJointEntity entity, UserAccountReviewDecisionQuery query, CustomRoleApplicationDetailDto customRole, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UserAccountReviewDetailDecision");
            using (ScopeContext.PushProperty("UserAccountReviewDetailDecision", "送出異動審查結果"))
            {
                try
                {
                    var jrList = await _IAMNCFlowLibRepository.GetJonintReviewList(requestDto.ApplyNo);

                    // 代理人簽核時，用正式審查主管 ID (ThisReviewerId) 比對；本人簽核時用 loginUserId
                    string effectiveReviewerId = requestDto.ThisReviewerId ?? loginUserId;

                    var isAllApprovedCount = 0;
                    foreach (var jr in jrList)
                    {
                        if (jr.ReviewMgrId == effectiveReviewerId)
                        {
                            jr.DecideMark = query.DecideMark;
                        }

                        if (jr.DecideMark != "0")
                        {
                            isAllApprovedCount++;
                        }
                    }

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        if (requestDto.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                        {
                            // 代理人簽核時以正式審查主管 ID 查找會審紀錄
                            var jointReviewUser = jrList.FirstOrDefault(x => x.ReviewMgrId == effectiveReviewerId);
                            // 更新會審 SQL200
                            await _IAMNCFlowLibRepository.UpdateJointReview(conn, tran, jointReviewUser, requestDto.ApplyNo, requestDto.ReviewComment);
                        }

                        if (jrList.Count == isAllApprovedCount || requestDto.DecideMark == "2" || requestDto.ThisReviewOrder != ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                        {
                            // 更新主檔 SQL200
                            await _IAMNCFlowLibRepository.UpdateReviewRgtMst(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);

                            // 如果同意且決行的話 (代表審查階層為B1)
                            if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
                            {
                                switch (customRole.ApplyType)
                                {
                                    case "A":
                                        await InserRole(conn, tran, customRole.ApplyNo, loginUserId);
                                        break;
                                    case "D":
                                        await UpdateRole(conn, tran, customRole.SystemId, customRole.RoleId, customRole.RoleDesc, loginUserId);
                                        break;
                                }

                                var DelRelUserFun = customRole.FunctionList.Where(x => x.DataTxtMark == "D").ToList();

                                if (DelRelUserFun.Count() > 0)
                                {
                                    await DeleteRelUserFun(conn, tran, customRole.SystemId, customRole.RoleId, DelRelUserFun);
                                }

                                var AddRelUserFun = customRole.FunctionList.Where(x => x.DataTxtMark == "A").ToList();

                                if (AddRelUserFun.Count() > 0)
                                {
                                    // 新增角色功能落地
                                    await InserRelRoleFun(conn, tran, customRole.SystemId, customRole.RoleId, AddRelUserFun, loginUserId);
                                     
                                    
                                    // 如果有按鈕才新增按鈕落地資料
                                    foreach (var fun in AddRelUserFun)
                                    {
                                        // 如果功能代碼不存在於 ICMO_CODE 就新增一筆資料，供 IAMNC3010N01 角色功能按鈕維護使用
                                        if (!await _IAMCommonRepository.CheckIcmcoCodeFunctionExists("IPM", "990", fun.FunctionId))
                                        {                                         
                                            await InserIcmoCodeFunId(conn, tran,fun.FunctionId, loginUserId);
                                        }

                                        // get 此申請單function底下的按鈕清單
                                        var btnId_list = await _IAMNCFlowLibRepository.GetApplyNoBtnId(customRole.ApplyNo, customRole.RoleId, fun.FunctionId);

                                        for (int i = 0; i < btnId_list.Count; i++)
                                        {
                                            // 新增角色功能按鈕落地
                                            await InserRelRoleBtnId(conn, tran, customRole.SystemId, customRole.RoleId, fun.FunctionId, btnId_list[i], loginUserId);
                                        }
                                    }
                                }
                            }

                            ///*寫入權限管理審查結果檔*/
                            await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, requestDto);
                            ///*新增權限管理審查流程管控檔*/
                            await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, requestDto);
                        }
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UserAccountReviewDetailDecision 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task UpdateRole(OracleConnection connection, OracleTransaction transaction, string systemCode, string roleId, string roleDesc, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            try
            {
                var sql = @"    UPDATE IAMNO_ROLE SET
                                    ROLE_DESC = :roledesc
                                    , TXT_DATE = SYSDATE
                                    , TXT_USER_ID = :loginuserid
                                WHERE SYSTEM_CODE = :systemcode
                                AND ROLE_ID = :roleId";

                // 定義 param 變數
                var paramList = new
                {
                    roledesc = string.IsNullOrEmpty(roleDesc) ? null : roleDesc,
                    loginuserid = LoginUserId,
                    systemcode = systemCode,
                    roleid = roleId
                };

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
                throw;
            }

        }

        public async Task DeleteRelUserFun(OracleConnection connection, OracleTransaction transaction, string systemCode, string roleId, List<CustomFunctionDto> query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            try
            {
                var sql = @"    Delete From IAMNO_REL_ROLE_FUN                                
                                WHERE SYSTEM_CODE = :systemcode
                                    AND ROLE_ID = :roleid
                                    AND FUN_ID = :funid";

                // 定義 param 變數
                var paramList = query.Select(x => new
                {
                    systemcode = systemCode,
                    roleid = roleId,
                    funid = x.FunctionId
                });

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
                throw;
            }

        }

        public async Task InserRole(OracleConnection connection, OracleTransaction transaction, string applyNo, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserRole");
            try
            {
                var sql = @"    INSERT INTO IAMNO_ROLE
                                (                                 
                                    SYSTEM_CODE                   
                                    ,ROLE_ID                
                                    ,ROLE_NAME                
                                    ,ROLE_TYPE
                                    ,ROLE_KIND
                                    ,MGR_OU_ID
                                    ,ROLE_DESC
                                    ,CREATE_DATE
                                    ,CREATE_USER_ID
                                    ,TXT_DATE                
                                    ,TXT_USER_ID    
                                )
                                SELECT
                                    SYSTEM_CODE
                                    ,RIGHT_ID
                                    ,RIGHT_NAME
                                    ,RIGHT_TYPE
                                    ,RIGHT_KIND
                                    ,MGR_OU_ID
                                    ,RIGHT_DESC
                                    ,SYSDATE
                                    ,:loginUser
                                    ,SYSDATE
                                    ,:loginUser
                                FROM IAMNO_REVIEW_ROLE_FUN
                                WHERE APPLY_NO = :applyno
                                AND DATA_TYPE = 'R'";

                // 定義 param 變數
                var paramList = new
                {
                    loginUser = LoginUserId,
                    applyno = applyNo
                };

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InserRole 新增 失敗");
                throw;
            }

        }

        public async Task InserRelRoleBtnId(OracleConnection connection, OracleTransaction transaction, string systemCode, string roleId, string funId,string btnId, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserRelRoleBtnId");
            try
            {
                var sql = @"    INSERT INTO IAMNO_REL_FUN_BTN
                                (
                                    SYSTEM_CODE
                                    ,ROLE_ID
                                    ,FUN_ID
                                    ,BTN_ID
                                    ,TXT_DATE
                                    ,TXT_USER_ID
                                )
                                VALUES
                                (
                                    :systemcode
                                    ,:roleid
                                    ,:funid
                                    ,:btnid
                                    ,SYSDATE
                                    ,:loginUser
                                )";

                var paramList =new
                {
                    systemcode = systemCode,
                    roleid = roleId,
                    funid = funId,
                    btnid = btnId,
                    loginUser = LoginUserId
                };

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "OracleDB InserRelRoleBtnId 新增 IAMNO_REL_FUN_BTN 失敗");
                throw;
            }
        }

        public async Task InserRelRoleFun(OracleConnection connection, OracleTransaction transaction, string systemCode, string roleId, List<CustomFunctionDto> query, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserRole");
            try
            {
                var sql = @"    INSERT INTO IAMNO_REL_ROLE_FUN
                                (                                 
                                    SYSTEM_CODE                   
                                    ,ROLE_ID     
                                    ,FUN_ID
                                    ,TXT_DATE                
                                    ,TXT_USER_ID    
                                )
                                VALUES
                                (
                                    :systemcode
                                    ,:roleid
                                    ,:funid
                                    ,SYSDATE
                                    ,:loginUser                                    
                                )";

                // 定義 param 變數
                var paramList = query.Select(x => new
                {
                    systemcode = systemCode,
                    roleid = roleId,
                    funid = x.FunctionId,
                    loginUser = LoginUserId
                });

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InserRole 新增 失敗");
                throw;
            }

        }


        public async Task InserIcmoCodeFunId(OracleConnection connection, OracleTransaction transaction, string funId, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserRelRoleBtnId");

            // 使用獨立的、有寫入權限的連線
            //await using var connection = await _oracleTraceHelper.();
            //await using var transaction = connection.BeginTransaction();

            try
            {

           
                var sql = @"    INSERT INTO ICMCO_CODE
                                (
                                    SUB_SYS
                                    ,DATA_TYPE
                                    ,CODE
                                    ,CODE_CNAME
                                    ,CODE_ENAME
                                    ,VALID_S_DATE
                                    ,VALID_E_DATE
                                    ,TXT_STATUS 
                                    ,EXE_TIME
                                    ,TXT_USR_ID 
                                    ,BRANCH_CODE 
                                )
                                VALUES
                                (
                                    :subSys
                                    ,:dataType
                                    ,:code
                                    ,:codeCname 
                                    ,:codeEname
                                    ,:validSDATE
                                    ,:validEDATE
                                    ,:txtStatus
                                    ,:exeTime
                                    ,:txtUsrId
                                    ,:branchCODE

                                )";

                var paramList = new
                {
                    subSys = "IPM",
                    dataType = "990",
                    code = funId,
                    codeCname= "Add|Update|Delete|Query|Copy|Clear|Back",
                    codeEname= "新增|更正|刪除|查詢|資料複製|清除|回前畫面",
                    validSDATE= DateTime.Now.ToString("yyyyMMdd"),
                    validEDATE= DateTime.Now.AddYears(100).ToString("yyyyMMdd"),
                    txtStatus= "1",
                    exeTime= DateTime.Now.ToString("yyyyMMddHHmmss"),
                    txtUsrId = LoginUserId,
                    branchCODE="0"
                };

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "OracleDB InserIcmoCodeFunId 新增 ICMO_CODE 資料失敗");
                throw;
            }
        }
    }
}
