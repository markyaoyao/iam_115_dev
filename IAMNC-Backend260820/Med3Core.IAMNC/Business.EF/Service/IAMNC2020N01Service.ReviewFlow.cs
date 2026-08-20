using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.Log.Common.Logging;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public partial class IAMNC2020N01Service
    {
        /// <summary>
        /// 取得完整審查流程資訊
        /// </summary>
        /// <param name="applyNo">申請單編號</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<ReviewStepDto>>> GetFullReviewFlowByKey(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-GetFullReviewFlowByKey");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetFullReviewFlowByKey",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetFullReviewFlowByKey");
                       var data = await _IAMNCFlowLib.GetFullReviewFlowByKey(applyNo);

                       if (data == null || data.Count == 0)
                       {
                           return ApiResponseVM<List<ReviewStepDto>>.Fail(ErrorCodes.NOT_FOUND);
                       }

                       return ApiResponseVM<List<ReviewStepDto>>.Ok("Success", data);
                   },
                   "完成取得完整審查流程資訊成功",
                   "取得完整審查流程資訊發生失敗"
               );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFullReviewFlowByKey 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}