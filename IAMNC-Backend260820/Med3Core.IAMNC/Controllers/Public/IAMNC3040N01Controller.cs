using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    //[Authorize]
    [Route("iamncapi/[controller]")]
    [ApiController]
    public class IAMNC3040N01Controller: BaseApiController
    {
        // 移除重複的欄位，使用父類別的 _commonService
        private readonly IIAMNC3040Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC3040N01Controller");


        public IAMNC3040N01Controller(IIAMCommonService commonService, IIAMNC3040Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 取得審查申請單明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        [HttpGet("PersonnelExtensionOfPeriodDetail/{applyNo}")]
        public async Task<IActionResult> PersonnelExtensionOfPeriodDetail(string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-PersonnelExtensionOfPeriodDetail"))
            {
                using (NLogHelper.Log_PushCaseScope("PersonnelExtensionOfPeriodDetail"))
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

                    var result = await _service.PersonnelExtensionOfPeriodDetail(applyNo);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 送出審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("SubmitPersonnelExtensionOfPeriodDetailDecision")]
        public async Task<IActionResult> SubmitPersonnelExtensionOfPeriodDetailDecision([FromBody] SubmitPersonnelExtensionOfPeriodQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-SubmitPersonnelExtensionOfPeriodDetailDecision"))
            {
                using (NLogHelper.Log_PushCaseScope("SubmitPersonnelExtensionOfPeriodDetailDecision"))
                {
                    var result = await _service.SubmitPersonnelExtensionOfPeriodDetailDecision(query);
                    return Ok(result);
                }
            }
        }
    }
}
