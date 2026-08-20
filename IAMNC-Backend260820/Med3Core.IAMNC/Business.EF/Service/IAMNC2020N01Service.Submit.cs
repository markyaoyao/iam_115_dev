using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Enums;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public partial class IAMNC2020N01Service
    {
        /// <summary>
        /// 新增角色權限申請單
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> SummitRolePermissionReqest(ApprovalRequestDto requestDto)
        {
            try
            {
                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(requestDto.FormType, requestDto.ApplyType, requestDto.BranchCode);

                // 建立流程參數
                var flowParameter = await _IAMNCFlowLib.BuildReviewFlowParameter(requestDto, applyNo);

                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                flowParameter.TxtSourseID = sourceId;
                flowParameter.UserRoleBranchCode = requestDto.UserRoleBranchCode;
                var insertResult = await _repository.InsertRolePermissionApplication(applyNo, requestDto, flowParameter);

                if (insertResult)
                {
                    // 發信通知

                    string errorMsg = string.Empty;
                    var result = await _IAMNCFlowLib.SendReviewMail(applyNo, flowParameter, errorMsg);

                    // 發信API有問題 先註解
                    //if (result != 0)
                    //{
                    //    return ApiResponseVM<ApprovalSuccessResponse>.Ok("信件發送失敗", null);
                    //}

                    // 取得審查階段中文名稱
                    var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                    var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);

                    // 流程階段對照：currentFlowOrder 保留代碼(如 A1)，currentFlowOrderName 存放中文名稱(如 單位主管審查中)
                    string? currentFlowOrderName = null;
                    if (!string.IsNullOrEmpty(flowParameter.ThisReviewOrder))
                    {
                        currentFlowOrderName = string.Empty;

                        if (reviewOrderMap.TryGetValue(flowParameter.ThisReviewOrder, out var orderName))
                        {
                            if (flowParameter.ThisReviewOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                            {
                                currentFlowOrderName = orderName;
                            }
                            else
                            {
                                if (flowParameter.ThisReviewOrder == ReviewFlowKeyEnums.ApplicantSubmit.GetReviewFlowKey())
                                {
                                    currentFlowOrderName = orderName + "待確認";
                                }
                                else
                                {
                                    currentFlowOrderName = orderName + "審查中";
                                }
                            }
                        }

                        //if (flowParameter.ThisReviewOrder == "Z")
                        //{
                        //    currentFlowOrderName = "結束流程";
                        //}
                        //else if (reviewOrderMap.TryGetValue(flowParameter.ThisReviewOrder, out var orderName))
                        //{
                        //    if (flowParameter.ThisReviewOrder == "A0")
                        //    {
                        //        currentFlowOrderName = orderName + "待確認";
                        //    }
                        //    else
                        //    {
                        //        currentFlowOrderName = orderName + "審查中";
                        //    }
                        //}
                        //else
                        //{
                        //    currentFlowOrderName = string.Empty;
                        //}
                    }

                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = applyNo,
                        ThisFlowOrder = flowParameter.ThisReviewOrder,
                        ThisFlowOrderName = flowParameter.ThisReviewOrder == "A0" ? "申請者(填表人)送單" : string.Empty
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增角色權限申請單失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增申請單失敗 : " + ex.Message);
            }
        }
    }
}