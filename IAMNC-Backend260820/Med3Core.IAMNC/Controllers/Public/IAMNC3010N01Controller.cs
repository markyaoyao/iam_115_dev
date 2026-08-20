using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    //[Authorize]
    [Route("iamncapi/[controller]")]
    [ApiController]
    public class IAMNC3010N01Controller : BaseApiController
    {
        // 移除重複的欄位，使用父類別的 _commonService
        private readonly IIAMNC3010Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC3010N01Controller");


        public IAMNC3010N01Controller(IIAMCommonService commonService, IIAMNC3010Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 取得審查申請單明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        [HttpGet("CustomRoleFunPermissionDetail/{applyNo}")]
        public async Task<IActionResult> CustomRoleFunPermissionDetail(string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-CustomRoleFunPermissionDetail"))
            {
                using (NLogHelper.Log_PushCaseScope("CustomRoleFunPermissionDetail"))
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

                    var result = await _service.CustomRoleFunPermissionDetail(applyNo);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 送出審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("SubmitCustomRoleFunPermissionDecision")]
        public async Task<IActionResult> SubmitCustomRoleFunPermissionDecision([FromBody] UserAccountReviewDecisionQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-SubmitCustomRoleFunPermissionDecision"))
            {
                using (NLogHelper.Log_PushCaseScope("SubmitCustomRoleFunPermissionDecision"))
                {
                    var result = await _service.SubmitCustomRoleFunPermissionDecision(query);
                    return Ok(result);
                }
            }
        }
    }
}
