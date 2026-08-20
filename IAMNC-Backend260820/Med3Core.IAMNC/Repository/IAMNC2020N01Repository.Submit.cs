using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public partial class IAMNC2020N01Repository
    {
        public async Task<bool> InsertRolePermissionApplication(string applyNo, ApprovalRequestDto request, ReviewFlowCtrl reviewFlow)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRolePermissionApplication");
            using (ScopeContext.PushProperty("InsertRolePermissionApplication", "新增角色權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        //SQLF110
                        await _IAMNCFlowLibRepository.InsertReviewUser(conn, tran, applyNo, request);
                        await _IAMNCFlowLibRepository.InserReviewRgtMst(conn, tran, applyNo, request);
                        await _IAMNCFlowLibRepository.InsertReviewUserList(conn, tran, applyNo, request);
                        
                        /*新增申請角色資料檔 */
                        await _IAMNCFlowLibRepository.InsertAppliedRoles(conn, tran, applyNo, request);
                        /*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, reviewFlow);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, reviewFlow);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertRolePermissionApplication 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="transaction"></param>
        ///// <param name="applyNo"></param>
        ///// <param name="request"></param>
        ///// <returns></returns>
        ///*寫入申請相關資料檔*/
        //public async Task InsertReviewUser(IDbTransaction transaction, string applyNo, ApprovalRequestDto request)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewUser");
        //    var conn = transaction.Connection;
        //    try
        //    {
        //        var sql = @"
        //                INSERT INTO IAMNO_REVIEW_USER
        //                        ( APPLY_NO
        //                        , FORM_TYPE
        //                        , APPLY_TYPE
        //                        , APPLY_DATE
        //                        , MULTI_USER_MARK
        //                        , BRANCH_CODE
        //                        , USER_ID
        //                        , OU_ID
        //                        , SDATE
        //                        , EDATE
        //                        , ADD_TIME
        //                        , TXT_DATE
        //                        , TXT_USER_ID
        //                    ) VALUES (
        //                         :ApplyNo             
        //                       , :FormType      
        //                       , :ApplyType        
        //                       , trunc(SYSDATE)      
        //                       , :MutiUserMark                 
        //                       , :SubmitterBranchCode          
        //                       , :SelectedUserIds        
        //                       , :SelectedUserOuId          
        //                       , NULL
        //                       , NULL
        //                       , SYSDATE
        //                       , SYSDATE
        //                       , :gLoginUserID       
        //                    ) ";

        //        // 定義 param 變數
        //        var param = new
        //        {
        //            ApplyNo = applyNo,
        //            FormType = request.FormType,
        //            ApplyType = request.ApplyType,
        //            MutiUserMark = request.MultiUserMark ? 'Y' : 'N',
        //            SubmitterBranchCode = request.SubmitBranchCode,
        //            SelectedUserIds = request.MultiUserMark ? request.SelectedUsersId.First() : request.ApplyerId,
        //            SelectedUserOuId = request.ApplyerOuId,
        //            gLoginUserID = request.SubmitterId
        //        };

        //        await conn.ExecuteAsync(sql, param, transaction);

        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB InsertReviewUser 寫入失敗");
        //        throw;
        //    }
        //}

        /////
        ///*寫入申請權限主檔*/
        ////IAMNO_REVIEW_RGT_MST
        //public async Task InsertRgtMst(IDbTransaction transaction, string applyNo, ApprovalRequestDto request)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRgtMst");
        //    var conn = transaction.Connection;
        //    try
        //    {
        //        var sql = @"
        //        INSERT INTO IAMNO_REVIEW_RGT_MST(
        //                    APPLY_NO
        //                  , FORM_TYPE
        //                  , SYSTEM_CODE
        //                  , BRANCH_CODE
        //                  , USER_ID
        //                  , APPLY_DATE
        //                  , APPLY_TYPE
        //                  , REMOVE_MARK
        //                  , APPLY_DESC
        //                  , APPLY_STATUS
        //                  , DECIDE_DATE
        //                  , ROLE_CNT
        //                  , FUN_CNT
        //                  , CREATE_DATE
        //                  , CREATE_USER_ID
        //                  , TXT_DATE
        //                  , TXT_USER_ID
        //                  , MULTI_USER_MARK
        //         ) VALUES (
        //                    :ApplyNo                -- 申請表單編號
        //                  , :FormType          -- 申請表單類別
        //                  , :SystemId         -- 應用系統 
        //                  , :SubmitBranchCode         --填表人原屬分區別
        //                  , :SubmitterId                   -- :申請人代號
        //                  , trunc(SYSDATE)         
        //                  , :ApplyType                   -- :申請類型
        //                  , 'N'
        //                  , :ApplyDesc                            --  :s.申請原因,
        //                  , 'A'
        //                  , NULL
        //                  , :SelectedRoleCount                 -- 畫面已選取角色數
        //                  , 0
        //                  , SYSDATE
        //                  , :gLoginUserID     -- :登入者Id ? 填表人id? :IACGVarLib.gLoginUserID
        //                  , SYSDATE
        //                  , :gLoginUserID     -- :登入者Id ? 填表人id? :IACGVarLib.gLoginUserID
        //                  , :MutiUserMark    -- g.多人申請註記
        //                  ) ";

        //        // 定義 param 變數
        //        var param = new
        //        {
        //            ApplyNo = applyNo,
        //            FormType = request.FormType,
        //            SystemId = request.SystemId,
        //            SubmitBranchCode = request.SubmitBranchCode,
        //            SubmitterId = request.SubmitterId,
        //            ApplyType = request.ApplyType,
        //            ApplyDesc = request.ApplyDesc,
        //            SelectedRoleCount = request.SelectedRolesId.Count,
        //            gLoginUserID = request.SubmitterId,
        //            MutiUserMark = request.MultiUserMark ? 'Y' : 'N',
        //        };

        //        await conn.ExecuteAsync(sql, param, transaction);

        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB InsertRgtMst 寫入失敗");
        //        throw;
        //    }
        //}


        ////IAMNO_REVIEW_ROLE_FUN
        ///// <summary>
        ///// 新增申請角色資料明細檔
        ///// </summary>
        ///// <param name="transaction"></param>
        ///// <param name="applyNo"></param>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task InsertRoleFun(IDbTransaction transaction, string applyNo, ApprovalRequestDto request)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB - INSERT_IAMNO_REVIEW_ROLE_FUN");
        //    var conn = transaction.Connection;
        //    try
        //    {
        //        var sql = @"
        //                INSERT INTO IAMNO_REVIEW_ROLE_FUN(
        //                            APPLY_NO
        //                          , FORM_TYPE
        //                          , APPLY_TYPE
        //                          , SYSTEM_CODE
        //                          , DATA_TYPE
        //                          , RIGHT_ID
        //                          , MGR_OU_ID
        //                          , TXT_DATE
        //                          , TXT_USER_ID
        //                 ) VALUES (
        //                            :ApplyNo                -- 申請表單編號
        //                          , :FormType          -- 申請表單類別
        //                          , :ApplyType         -- 申請類型 
        //                          , :SystemId         --應用系統
        //                          , 'R'
        //                          , :SelectedRoleId          -- :已選取角色[i]
        //                          , :MgrOuId     -- :已選取角色隸屬單位代碼
        //                          , SYSDATE
        //                          , :gLoginUserID     -- :登入者Id ? 填表人id? :IACGVarLib.gLoginUserID
        //                      ) ";

        //        var insertParams = new List<object>();
        //        for (int i = 0; i < request.SelectedRolesId.Count; i++)
        //        {
        //            insertParams.Add(new
        //            {
        //                ApplyNo = applyNo,
        //                FormType = request.FormType,
        //                ApplyType = request.ApplyType,
        //                SystemId = request.SystemId,
        //                SelectedRoleId = request.SelectedRolesId[i],
        //                MgrOuId = request.ApplyerOuId,
        //                gLoginUserID = request.SubmitterId
        //            });
        //        }

        //        await conn.ExecuteAsync(sql, insertParams, transaction);
        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "OracleDB INSERT_IAMNO_REVIEW_ROLE_FUN 新增申請角色資料明細檔失敗");
        //        throw;
        //    }
        //}
    }
}
