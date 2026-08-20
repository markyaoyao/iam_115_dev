using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3050N01Repository : IIAMNC3050N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3050N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IDateExtentions _dateExtentions;
        private readonly IDictionaryToEntityHelper _entityHelper;

        public IAMNC3050N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC3050N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDateExtentions dateExtentions, IDictionaryToEntityHelper entityHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 取得 2050申請單 明細
        /// </summary>
        /// <returns></returns>
        public async Task<Review3050Dto> GetApplyPermCopy(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplyPermCopy");
            using (ScopeContext.PushProperty("GetApplyPermCopy", "取得2050申請單明細"))
            {
                try
                {
                    #region
                    /*
                     SELECT  a.APPLY_NO ApplyNo,
                            a.AP_ID ApId,
                            a.FROM_USER_ID FromUserId, --複製來源帳號代號
                            b.USER_NAME  FromUserName, --複製來源帳號名稱
                            a.OU_ID FromOuId,
                            a.COPY_TYPE CopyType,
                            a.apply_desc ApplyDesc,
                            x.USER_ID ApplyUserId, --申請者帳號id(可能多筆)
                            c.USER_NAME ApplyUserName, --申請者帳號名稱(可能多筆)
                            a.create_user CreateUser, --建立者
                            d.USER_NAME CreateName, --建立者名稱
                            a.create_date CreateDate --建立日期
                    FROM IAMCO_APPLY_PERM_COPY a
                    CROSS APPLY (
                        SELECT REGEXP_SUBSTR(a.USER_ID, '[^;]+', 1, LEVEL) AS USER_ID
                        FROM dual
                        CONNECT BY REGEXP_SUBSTR(a.USER_ID, '[^;]+', 1, LEVEL) IS NOT NULL
                    ) x
                    join IAMCO_USER b on a.FROM_USER_ID = b.USER_ID
                    join IAMCO_USER c on x.USER_ID = c.USER_ID
                    join IAMCO_USER d on d.USER_ID = a.create_user

                    where a.apply_no= 'EA20260818_100005132'
                    */
                    #endregion

                    StringBuilder sb = new();
                    var parameters = new List<OracleParameter>();

                    sb.Append(@"
                            SELECT  a.APPLY_NO ApplyNo,
                                a.AP_ID ApId,
                                a.FROM_USER_ID FromUserId,
                                b.USER_NAME  FromUserName,
                                a.OU_ID FromOuId,
                                a.COPY_TYPE CopyType,
                                x.USER_ID ApplyUserId,
                                c.USER_NAME ApplyUserName,
                                a.CREATE_USER CreateUser,
                                d.USER_NAME CreateName,
                                a.CREATE_DATE CreateDate,
                                a.TXT_USER TxtUser,
                                a.TXT_DATE TxtDate
                        FROM IAMCO_APPLY_PERM_COPY a
                        CROSS APPLY (
                            SELECT REGEXP_SUBSTR(a.USER_ID, '[^;]+', 1, LEVEL) AS USER_ID
                            FROM dual
                            CONNECT BY REGEXP_SUBSTR(a.USER_ID, '[^;]+', 1, LEVEL) IS NOT NULL
                        ) x
                        LEFT JOIN IAMCO_USER b ON a.FROM_USER_ID = b.USER_ID
                        LEFT JOIN IAMCO_USER c ON x.USER_ID = c.USER_ID
                        LEFT JOIN IAMCO_USER d ON d.USER_ID = a.CREATE_USER
                        WHERE a.APPLY_NO = :applyNo
                                ");

                    parameters.Add(new OracleParameter("applyNo", applyNo));

                    // 整合 SQL
                    string sql = sb.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, parameters, _nLogger, "GetApplyPermCopy");

                    var entity = dictList
                                   .Select(dict => _entityHelper.Convert<Review3050Dto>(dict))
                                   .ToList();

                    if (entity.Count == 0)
                    {
                        return new Review3050Dto();
                    }

                    var first = entity[0];

                    return new Review3050Dto
                    {
                        CreateDate = _dateExtentions.ConvertToROCDateString(first.CreateDate),
                        ApplyNo = first.ApplyNo,
                        ApId = first.ApId,
                        CopyType = first.CopyType,
                        FromUserId = first.FromUserId,
                        FromUserName = first.FromUserName,
                        FromOuId = first.FromOuId,
                        ApplyUserId = string.Join("；", entity.Select(x => x.ApplyUserId).Distinct()),
                        ApplyUserName = string.Join("；", entity.Select(x => x.ApplyUserName).Distinct()),
                        ApplyUserNameList = string.Join("；", entity
                            .Select(x => $"{x.ApplyUserId}-{x.ApplyUserName}")
                            .Distinct()),
                        CreateUser = first.CreateUser,
                        CreateName = first.CreateName,
                        TxtUser = first.TxtUser,
                        TxtDate = _dateExtentions.ConvertToROCDateString(first.TxtDate),
                        ApplyCount = entity.Select(x => x.ApplyUserId).Distinct().Count()
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetApplyPermCopy 取得失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #region 舊程式，先註解
        ///// <summary>
        ///// 送出複製他人權限審查結果
        ///// </summary>
        ///// <param name="requestDto"></param>
        ///// <param name="systemId"></param>
        ///// <param name="selectedRoleList"></param>
        ///// <returns></returns>
        //public async Task<bool> CopyPermissionsReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-UserAccountReviewDetailDecision");
        //    using (ScopeContext.PushProperty("UserAccountReviewDetailDecision", "送出使用者帳號新增異動審查結果"))
        //    {
        //        try
        //        {
        //            return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
        //            {
        //                // 更新主檔 SQL200
        //                await _IAMNCFlowLibRepository.UpdateReviewUser(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);


        //                // 如果同意且決行的話 (代表審查階層為B1)
        //                if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
        //                {
        //                    if (entity.CopyType == "0") // 0:完全取代
        //                    {
        //                        //await DeleteRelUserFun(conn, tran, entity, selectedUserList);
        //                        //await DeleteRelUserRol(conn, tran, entity, selectedUserList);

        //                        await DeleteRelUserFun(conn, tran, entity, selectedUserList);
        //                        await DeleteRelUserRol(conn, tran, entity, selectedUserList);
        //                        await UpdateRelUserFun(conn, tran, entity, selectedUserList, requestDto.LoginUserId);
        //                        await UpdateRelUserRol(conn, tran, entity, selectedUserList, requestDto.LoginUserId);
        //                    }
        //                    else
        //                    {
        //                        // 1:額外附加

        //                        await AddRelUserFun(conn, tran, entity, selectedUserList, requestDto.LoginUserId);
        //                        await AddRelUserRol(conn, tran, entity, selectedUserList, requestDto.LoginUserId);
        //                    }
        //                }

        //                ///*寫入權限管理審查結果檔*/
        //                await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, requestDto);
        //                ///*新增權限管理審查流程管控檔*/
        //                await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, requestDto);
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
        //            _logger.LogError(ex, $"UserAccountReviewDetailDecision 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
        //            throw;
        //        }
        //    }
        //}

        //public async Task DeleteRelUserFun(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
        //    try
        //    {
        //        var sql = @"    Delete From IAMNO_REL_USER_FUN                                
        //                        WHERE BRANCH_CODE = :branchCode
        //                            AND USER_ID = :userId";

        //        foreach (var user in selectedUserList)
        //        {
        //            // 定義 param 變數
        //            var paramList = new
        //            {
        //                branchCode = entity.SUBMIT_BRANCH_CODE,
        //                userId = user
        //            };

        //            await connection.ExecuteAsync(sql, paramList, transaction);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
        //        throw;
        //    }

        //}

        //public async Task DeleteRelUserRol(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
        //    try
        //    {
        //        var sql = @"    DELETE FROM IAMNO_REL_USER_ROLE
        //                        WHERE USER_ID = :userId";
        //        foreach (var user in selectedUserList)
        //        {
        //            // 定義 param 變數
        //            var paramList = new
        //            {
        //                branchCode = entity.SUBMIT_BRANCH_CODE,
        //                userId = user
        //            };

        //            await connection.ExecuteAsync(sql, paramList, transaction);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
        //        throw;
        //    }

        //}

        //public async Task UpdateRelUserFun(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList, string LoginUserId)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
        //    try
        //    {
        //        var sql = @"    INSERT INTO IAMNO_REL_USER_FUN
        //                        (                                 
        //                            SYSTEM_CODE                   
        //                            ,BRANCH_CODE                
        //                            ,USER_ID                
        //                            ,FUN_ID                
        //                            ,TXT_DATE                
        //                            ,TXT_USER_ID    
        //                        )
        //                        SELECT 
        //                            SYSTEM_CODE
        //                            ,BRANCH_CODE
        //                            ,:userId
        //                            ,FUN_ID
        //                            ,SYSDATE
        //                            ,:loginUser
        //                        FROM IAMNO_REL_USER_FUN
        //                        WHERE USER_ID = :copyUserID";

        //        foreach (var user in selectedUserList)
        //        {
        //            // 定義 param 變數
        //            var paramList = new
        //            {
        //                userId = user,
        //                loginUser = LoginUserId,
        //                copyUserID = entity.COPY_USER_ID,
        //            };

        //            await connection.ExecuteAsync(sql, paramList, transaction);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
        //        throw;
        //    }

        //}

        //public async Task UpdateRelUserRol(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList, string LoginUserId)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
        //    try
        //    {
        //        var sql = @"    INSERT INTO IAMNO_REL_USER_ROLE
        //                        (                                 
        //                            SYSTEM_CODE                   
        //                            ,BRANCH_CODE                
        //                            ,USER_ID                
        //                            ,ROLE_ID                
        //                            ,TXT_DATE                
        //                            ,TXT_USER_ID    
        //                        )
        //                        SELECT 
        //                            SYSTEM_CODE
        //                            ,BRANCH_CODE
        //                            ,:userId
        //                            ,ROLE_ID
        //                            ,SYSDATE
        //                            ,:loginUser
        //                        FROM IAMNO_REL_USER_ROLE
        //                        WHERE USER_ID = :copyUserID";
        //        foreach (var user in selectedUserList)
        //        {
        //            // 定義 param 變數
        //            var paramList = new
        //            {
        //                userId = user,
        //                loginUser = LoginUserId,
        //                copyUserID = entity.COPY_USER_ID,
        //            };

        //            await connection.ExecuteAsync(sql, paramList, transaction);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
        //        throw;
        //    }

        //}

        //public async Task AddRelUserFun(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList, string loginUserId)
        //{
        //    /*
        //     1.	查詢來源使用者（B）擁有的功能/角色清單。
        //     2.	查詢目標使用者（A）目前擁有的功能/角色清單。
        //     3.	比對兩者，找出來源有但目標沒有的項目。
        //     4.	只針對這些差異項目進行 INSERT。
        //     */

        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-AddUserFun");
        //    try
        //    {
        //        // 取得來源使用者的功能
        //        var sourceFunSql = @"SELECT SYSTEM_CODE, BRANCH_CODE, FUN_ID FROM IAMNO_REL_USER_FUN WHERE USER_ID = :copyUserID";
        //        var sourceFunList = (await connection.QueryAsync<(string SYSTEM_CODE, string BRANCH_CODE, string FUN_ID)>(
        //            sourceFunSql, new { copyUserID = entity.COPY_USER_ID }, transaction)).ToList();

        //        foreach (var user in selectedUserList)
        //        {
        //            // 取得目標使用者的功能
        //            var targetFunSql = @"SELECT FUN_ID FROM IAMNO_REL_USER_FUN WHERE USER_ID = :userId";
        //            var targetFunList = (await connection.QueryAsync<string>(
        //                targetFunSql, new { userId = user }, transaction)).ToHashSet();

        //            // 找出來源有但目標沒有的功能
        //            var toAdd = sourceFunList.Where(f => !targetFunList.Contains(f.FUN_ID)).ToList();

        //            foreach (var fun in toAdd)
        //            {
        //                var insertSql = @"INSERT INTO IAMNO_REL_USER_FUN
        //                            (SYSTEM_CODE, BRANCH_CODE, USER_ID, FUN_ID, TXT_DATE, TXT_USER_ID)
        //                          VALUES
        //                            (:systemCode, :branchCode, :userId, :funId, SYSDATE, :loginUser)";
        //                await connection.ExecuteAsync(insertSql, new
        //                {
        //                    systemCode = fun.SYSTEM_CODE,
        //                    branchCode = fun.BRANCH_CODE,
        //                    userId = user,
        //                    funId = fun.FUN_ID,
        //                    loginUser = loginUserId
        //                }, transaction);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _nLogger.Error(ex, "OracleDB AddUserFun 新增 IAMNO_REL_USER_FUN 失敗");
        //        throw;
        //    }
        //}

        //public async Task AddRelUserRol(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList, string loginUserId)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-AddUserRol");
        //    try
        //    {
        //        // 取得來源使用者的角色
        //        var sourceRoleSql = @"SELECT SYSTEM_CODE, BRANCH_CODE, ROLE_ID FROM IAMNO_REL_USER_ROLE WHERE USER_ID = :copyUserID";
        //        var sourceRoleList = (await connection.QueryAsync<(string SYSTEM_CODE, string BRANCH_CODE, string ROLE_ID)>(
        //            sourceRoleSql, new { copyUserID = entity.COPY_USER_ID }, transaction)).ToList();

        //        foreach (var user in selectedUserList)
        //        {
        //            // 取得目標使用者的角色
        //            var targetRoleSql = @"SELECT ROLE_ID FROM IAMNO_REL_USER_ROLE WHERE USER_ID = :userId";
        //            var targetRoleList = (await connection.QueryAsync<string>(
        //                targetRoleSql, new { userId = user }, transaction)).ToHashSet();

        //            // 找出來源有但目標沒有的角色
        //            var toAdd = sourceRoleList.Where(r => !targetRoleList.Contains(r.ROLE_ID)).ToList();

        //            foreach (var role in toAdd)
        //            {
        //                var insertSql = @"INSERT INTO IAMNO_REL_USER_ROLE
        //                            (SYSTEM_CODE, BRANCH_CODE, USER_ID, ROLE_ID, TXT_DATE, TXT_USER_ID)
        //                          VALUES
        //                            (:systemCode, :branchCode, :userId, :roleId, SYSDATE, :loginUser)";
        //                await connection.ExecuteAsync(insertSql, new
        //                {
        //                    systemCode = role.SYSTEM_CODE,
        //                    branchCode = role.BRANCH_CODE,
        //                    userId = user,
        //                    roleId = role.ROLE_ID,
        //                    loginUser = loginUserId
        //                }, transaction);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _nLogger.Error(ex, "OracleDB AddUserRol 新增 IAMNO_REL_USER_ROLE 失敗");
        //        throw;
        //    }
        //}
        #endregion
    }
}
