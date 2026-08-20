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

    public class IAMNC3030N01Controller : BaseApiController
    {
        // 移除重複的欄位，使用父類別的 _commonService
        private readonly IIAMNC3031Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC3030N01Controller");


        public IAMNC3030N01Controller(IIAMCommonService commonService, IIAMNC3031Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        //(1)	因應資安檢查加強防護，於進入本功能作業時需再檢查使用者是否為A1或B1審查層級別，若無則使用和IAC_CheckFunction()函式一樣之登出網頁與錯誤訊息。

        /// <summary>
        /// 取得使用者帳號新增異動審查明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        [HttpGet("UserAccountApplyFormReviewDetail/{applyNo}")]
        public async Task<IActionResult> UserAccountReviewDetailQuery([FromRoute] string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-UserAccountReviewDetailQuery"))
            {
                using (NLogHelper.Log_PushCaseScope("UserAccountReviewDetailQuery"))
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

                    var result = await _service.UserAccountReviewDetailQuery(applyNo);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 送出使用者帳號新增異動審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("submitUserAccountReviewDetailDecision")]
        public async Task<IActionResult> UserAccountReviewDetailDecision([FromBody] UserAccountReviewDecisionQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-UserAccountReviewDetailDecision"))
            {
                using (NLogHelper.Log_PushCaseScope("UserAccountReviewDetailDecision"))
                {
                    var result = await _service.UserAccountReviewDetailDecision(query);
                    return Ok(result);

                }
            }
        }
    }
}
