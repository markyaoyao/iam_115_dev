using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2010N01 使用者功能權利申請API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者功能權利申請的相關API請求，包含：
    /// 1. 申請單初始化資料查詢
    /// 2. 權責角色清單查詢
    /// 3. 申請單的新增與提交
    /// 4. 申請類別與片語管理
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC4030N01Controller: BaseApiController
    {
        private readonly IIAMNC4030Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC4030N01Controller(IIAMCommonService commonService, IIAMNC4030Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 查詢應用系統選單和密碼規則及帳號期限規則預設資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using (var activity = _activitySource.StartActivity("API-InitData"))
            {
                using (NLogHelper.Log_PushCaseScope("InitData"))
                {
                    var result = await _service.InitData();
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 取得密碼規則資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("RuleLwod")]
        public async Task<IActionResult> GetRuleLWOD()
        {
            using (var activity = _activitySource.StartActivity("API-GetRuleLWOD"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRuleLWOD"))
                {
                    var result = await _service.GetRuleLWOD();
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 更新密碼規則資料
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        [HttpPut("RuleLWOD")]
        public async Task<IActionResult> UpdateRuleLWOD([FromBody] UpdateRuleLWODQueries requset)
        {
            using (var activity = _activitySource.StartActivity("API-UpdateRuleLWOD"))
            {
                using (NLogHelper.Log_PushCaseScope("UpdateRuleLWOD"))
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateRuleLWOD(requset, loginContext);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 取得帳號與期限規則資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("RuleAcct")]
        public async Task<IActionResult> GetRuleAcct([FromQuery] string? ApId)
        {
            using (var activity = _activitySource.StartActivity("API-GetRuleAcct"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRuleAcct"))
                {
                    var result = await _service.GetRuleAcct(ApId);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 更新帳號與期限規則資料
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        [HttpPut("RuleAcct")]
        public async Task<IActionResult> UpdateRuleAcct([FromBody] UpdateRuleAcctQueries requset)
        {
            using (var activity = _activitySource.StartActivity("API-UpdateRuleAcct"))
            {
                using (NLogHelper.Log_PushCaseScope("UpdateRuleAcct"))
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.SummitRuleAcct(requset, loginContext);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }
    }
}
