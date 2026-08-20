using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    //[Authorize]
    [Route("iamncapi/[controller]")]
    [ApiController]
    public class IAMNC3050N01Controller: BaseApiController
    {
        // 移除重複的欄位，使用父類別的 _commonService
        private readonly IIAMNC3050Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC3050N01Controller");


        public IAMNC3050N01Controller(IIAMCommonService commonService, IIAMNC3050Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 3050 初始化資料
        /// </summary>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-3050-InitData");
            using (NLogHelper.Log_PushCaseScope("3050-InitData"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.InitData(loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "3050 初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得審查申請單明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        [HttpGet("CopyPermissionDetail/{applyNo}")]
        public async Task<IActionResult> CopyPermissionDetail(string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-CopyPermissionDetail"))
            {
                using (NLogHelper.Log_PushCaseScope("CopyPermissionDetail"))
                {
                    if (string.IsNullOrEmpty(applyNo))
                    {
                        return BadRequest("申請單號不得為空");
                    }

                    // 確認單號是否存在
                    var isApplyNoExsit = await _commonService.CheckApplyNo(applyNo);
                    if (!isApplyNoExsit)
                    {
                        ModelState.AddModelError("Message", $"查無本申請表單編號資料，請查明後再處理!\n表單編號: {applyNo}");
                        return BadRequest(ModelState);
                    }

                    var result = await _service.CopyPermissionDetail(applyNo);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 送出審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpPost("SubmitCopyPermissionsReviewDetailDecision")]
        //public async Task<IActionResult> SubmitCopyPermissionsReviewDetailDecision([FromBody] SubmitCopyPermissionsReviewDetailDecisionQuery query)
        //{
        //    using (var activity = _activitySource.StartActivity("API-SubmitCopyPermissionsReviewDetailDecision"))
        //    {
        //        using (NLogHelper.Log_PushCaseScope("SubmitCopyPermissionsReviewDetailDecision"))
        //        {
        //            var result = await _service.SubmitCopyPermissionsReviewDetailDecision(query);
        //            return Ok(result);
        //        }
        //    }
        //}
    }
}
