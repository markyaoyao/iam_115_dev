using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.Log.Common.Logging;
using System.ComponentModel;

namespace Med3Core.IAMNC.Business.EF.Service.ApplyFlow
{
    public partial class IAMNCApplyFlowService
    {
        #region 取得完整審查流程資訊
        /// <summary>
        /// 取得完整審查流程資訊
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<List<ApplyStepDto>> GetFullReviewFlowByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFullReviewFlowByKey",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFullReviewFlowByKey");
                        var context = new List<ApplyStepDto>
                        {
                            InitReviewFlow()
                        };

                        //已審核流程
                        var reviewFlowLogs = await GetExmProcLOG(applyNo);
                       // foreach (var log in reviewFlowLogs.OrderBy(x => DateTime.Parse(x.AddTime)))
                       // {
                       //     context.Add(log);
                       // }

                        //待審核流程
                        var currentReviewFlow = await GetCurrentReviewOrderFlow(applyNo);
                        if (currentReviewFlow.NEXT_REVIEW_ORDER != "Z")
                        {
                            await GetPendingReviewSteps(
                                context,
                                currentReviewFlow,
                                true
                                );
                        }

                        // 結束流程
                        context.Add(GetEndReviewFlow(context));

                        return context;
                    },
                    "查詢現階段審查流程資訊完成",
                    "查詢現階段審查流程資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetFullReviewFlowByKey 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢現階段審查流程
        /// <summary>
        /// 查詢現階段審查流程
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyCurrentReviewFlowEntity> GetCurrentReviewOrderFlow(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetCurrentReviewOrderFlow",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCurrentReviewOrderFlow");

                        var result = await _repository.GetCurrentReviewOrderFlow(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查流程資訊");
                        }

                        return result;
                    },
                    "查詢現階段審查流程資訊完成",
                    "查詢現階段審查流程資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCurrentReviewOrderFlow 發生例外");
                throw;
            }
        }
        #endregion
        #region 查詢新流程的表單主審查表
        /// <summary>
        /// 查詢現階段審查流程
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyFlowCtrlDto?> GetApplyReviewFlowCtrl(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplyReviewFlowCtrl",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplyReviewFlowCtrl");

                        var result = await _repository.GetApplyReviewFlowCtrl(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查流程資訊");
                        }

                        return result;
                    },
                    "查詢現階段審查流程資訊完成",
                    "查詢現階段審查流程資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplyReviewFlowCtrl 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢新流程的表單查表
        /// <summary>
        /// 查詢現階段審查流程
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<List<ApplyAppliedUsersEntity?>> GetApplyReviewUser(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplyReviewUser",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplyReviewFlowCtrl");

                        var result = await _repository.GetApplyReviewUser(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查流程資訊");
                        }

                        return result;
                    },
                    "查詢現階段審查流程資訊完成",
                    "查詢現階段審查流程資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplyReviewFlowCtrl 發生例外");
                throw;
            }
        }
        #endregion

        #region 取得已審查記錄流程
        /// <summary>
        /// 取得已審查記錄流程
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<List<ApplyFlowCtrlDto>> GetExmProcLOG(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                  "Service-GetExmProcLOG",
                  _nLogger,
                  activitySource,
                  async () =>
                  {
                      _nLogger.Info("GetExmProcLOG");                      
                      var logs = (await _repository.GetExmProcLOG(applyNo))
                                .Where(x => x.FlowStatus != null && x.SeqNo == 0) //只查一般表單不包含會審表單
                                .OrderBy(x => x.StepNo )
                                .ToList();

                      var reviewOrderNames = await _repository.GetReviewOrderName();

                      if (reviewOrderNames == null)
                      {
                          throw new InvalidOperationException("Review order names cannot be null.");
                      }

                      var reviewStatusMapping = new Dictionary<string, ReviewStatusEnum>
                      {
                      { "0", ReviewStatusEnum.approved },
                      { "5", ReviewStatusEnum.approved },
                      { "1", ReviewStatusEnum.approved },
                      { "2", ReviewStatusEnum.rejected },
                      { "3", ReviewStatusEnum.canceled },
                      { "R", ReviewStatusEnum.returned }
                      };

                      // 移除 reviewStatusMapping,在 Mapper 中已經用 TryGetValue 處理
                      var result = logs;// ApplyFlowCtrl();//ApproveLogMapper.MapFrom(logs, reviewOrderNames, reviewStatusMapping);

                      return result;
                  },
                  "完成取得已審查記錄流程資訊成功",
                  "取得已審查記錄流程資訊發生失敗"
              );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetExmProcLOG 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢申請人清單資料檔
        /// <summary>
        /// 查詢申請人清單資料檔
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                  "Service-GetAppliedUsersByKey",
                  _nLogger,
                  activitySource,
                  async () =>
                  {
                      _nLogger.Info("GetAppliedUsersByKey");
                      return await _repository.GetAppliedUsersByKey(applyNo);
                  },
                  "完成查詢申請人清單資料檔成功",
                  "查詢申請人清單資料檔發生失敗"
              );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetAppliedUsersByKey 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢該申請單所申請的角色明細
        /// <summary>
        /// 依申請單號查詢該申請單所申請的角色明細
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAppliedRolesByKey",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetAppliedRolesByKey");
                        return await _repository.GetAppliedRolesByKey(applyNo);
                    },
                    "取得申請角色之功能權利申請紀錄完成",
                    "取得申請角色之功能權利申請紀錄發生失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetAppliedRolesByKey 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢審查明細檔
        /// <summary>
        /// SQL100 - 查詢審查明細檔
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<ApplyApplicationDetailEntity> GetApplicationDetailByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplicationDetailByKey",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplicationDetailByKey");
                        var result = await _repository.GetApplicationDetailByKey(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查明細資料");
                        }

                        return result;
                    },
                    "取得審查明細檔完成",
                    "取得審查明細檔發生失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplicationDetailByKey 發生例外");
                throw;
            }
        }

        #endregion

        #region 取得待審核流程步驟
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <param name="isFirstPending"></param>
        /// <returns></returns>
        private async Task GetPendingReviewSteps(List<ApplyStepDto> context, ApplyCurrentReviewFlowEntity entity, bool isFirstPending)
        {
            try
            {
                await TraceHelper.Log_RunWithTracingAndLogAsync(
                  "Service-GetPendingReviewSteps",
                  _nLogger,
                  activitySource,
                  async () =>
                  {
                      _nLogger.Info("GetPendingReviewSteps");
                      var nextReviewer = await GetReviewerInfo(entity.REVIEW_MGR_ID, entity.REVIEW_ORDER, isSelfQuery: false);
                      var nextReviewOrderStep = GetNextReviewOrder(entity.JOINT_REVIEW_MARK == "Y", entity.REVIEW_ORDER, entity.REVIEW_ORG_LEVEL_ID, nextReviewer.OrgLevelId);
                      var reviewOrderNames = await _repository.GetReviewOrderName();

                      if (reviewOrderNames == null)
                      {
                          throw new InvalidOperationException("Review order names cannot be null.");
                      }

                      var nextEntity = new ApplyCurrentReviewFlowEntity
                      {
                          REVIEW_ORDER = nextReviewOrderStep.Order,
                          REVIEW_MGR_ID = nextReviewer.UserId,
                          REVIEW_ORG_LEVEL_ID = nextReviewer.OrgLevelId,
                          JOINT_REVIEW_MARK = entity.JOINT_REVIEW_MARK
                      };

                      switch (nextReviewOrderStep.Order)
                      {
                          case "B1":
                              context.Add(ApproveFlowMapper.MapFrom(nextReviewOrderStep.Order, nextReviewer, reviewOrderNames, isFirstPending));
                              break;
                          case "AX":
                              context.Add(ApproveFlowMapper.MapFrom(nextReviewOrderStep.Order, nextReviewer, reviewOrderNames, isFirstPending));
                              nextEntity.REVIEW_ORDER = "B1";
                              await GetPendingReviewSteps(context, nextEntity, false);
                              break;
                          case "A1":
                              context.Add(ApproveFlowMapper.MapFrom(nextReviewOrderStep.Order, nextReviewer, reviewOrderNames, isFirstPending));

                              if (int.TryParse(nextReviewer.OrgLevelId, out var mgrLevelID) && mgrLevelID > 51)
                              {
                                  nextEntity.REVIEW_ORDER = "A1";
                                  await GetPendingReviewSteps(context, nextEntity, false);
                              }
                              else if (entity.JOINT_REVIEW_MARK == "Y")
                              {
                                  nextEntity.REVIEW_ORDER = "AX";
                                  await GetPendingReviewSteps(context, nextEntity, false);
                              }
                              else
                              {
                                  nextEntity.REVIEW_ORDER = "B1";
                                  await GetPendingReviewSteps(context, nextEntity, false);
                              }
                              break;
                          case "A0":
                              context.Add(ApproveFlowMapper.MapFrom(nextReviewOrderStep.Order, nextReviewer, reviewOrderNames, isFirstPending = false));
                              break;
                      }
                  },
                  "取得待審核流程步驟成功",
                  "取得待審核流程步驟失敗"
              );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetPendingReviewSteps 發生例外");
                throw;
            }
        }
        #endregion

        #region 取得最後階段流程
        /// <summary>
        /// 
        /// </summary>
        /// <param name="steps"></param>
        /// <returns></returns>
        private ApplyStepDto GetEndReviewFlow(List<ApplyStepDto> steps)
        {
            var preStep = steps.Last();
            var preStepStatus = preStep.Status;

            return new ApplyStepDto
            {
                ReviewOrder = "Z",
                ReviewOrderName = "結束",
                Status = preStep.Status switch
                {
                    "reject" or "cancel" => "cancel",
                    "approved" => "approved",
                    _ => "default"
                }
            };
        }
        #endregion

        #region 初始化流程
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ApplyStepDto InitReviewFlow()
        {
            return new ApplyStepDto
            {
                ReviewOrder = "0",
                ReviewOrderName = "開始",
                Status = "approved"
            };
        }
        #endregion


        #region 查詢審查明細檔By會審
        /// <summary>
        /// SQL100 - 查詢審查明細檔
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<ApplyApplicationDetailEntity> GetApplicationDetailByJoint(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplicationDetailByJoint",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplicationDetailByJoint");
                        var result = await _repository.GetApplicationDetailByJoint(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查明細資料");
                        }

                        return result;
                    },
                    "取得審查明細檔完成",
                    "取得審查明細檔發生失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplicationDetailByKey 發生例外");
                throw;
            }
        }

        #endregion

        #region 角色與功能權利對照明細檔
        /// <summary>
        /// 角色與功能權利對照明細檔
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<List<JonintApplyListDto>> GetJonintReviewList(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetJonintReviewList",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetJonintReviewList");
                        var result = await _repository.GetJonintReviewList(applyNo);

                        if (result == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查明細資料");
                        }

                        return result;
                    },
                    "取得審查明細檔完成",
                    "取得審查明細檔發生失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetJonintReviewList 發生例外");
                throw;
            }
        }
        #endregion
    }
}
