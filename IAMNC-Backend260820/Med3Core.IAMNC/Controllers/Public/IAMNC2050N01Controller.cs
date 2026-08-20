using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2050N01 複製他人權限申請作業
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理人複製他人權限申請的相關API請求，包含：
    /// 1. 使用者與主管資訊驗證
    /// 2. 角色與權限查詢
    /// 3. 申請單的新增
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC2050N01Controller: BaseApiController
    {
        private readonly IIAMNC2050Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC2050N01Controller(IIAMCommonService commonService, IIAMNC2050Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 2050 初始化
        /// </summary>
        [HttpPost("InitData")]
        public async Task<IActionResult> InitData()
        {
            using (var activity = _activitySource.StartActivity("API-InitData"))
            {
                using (NLogHelper.Log_PushCaseScope("InitData"))
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.InitData(loginContext);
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
        /// 取得片語列表
        /// </summary>
        /// <param name="applyType">申請類型，預設帶A</param>
        /// <returns>符合申請類型的片語選項清單</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選出所有符合條件的片語
        /// </remarks>
        [HttpGet("GetPhraseList")]
        public async Task<IActionResult> GetPhraseList([FromQuery] string applyType)
        {
            using (var activity = _activitySource.StartActivity("API-GetPhraseList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetPhraseList"))
                {
                    var result = await _service.GetPhraseList(applyType);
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
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("GetUsersOfSameUnitByUnit")]
        public async Task<IActionResult> GetUsersOfSameUnitByUnit([FromQuery] IAMNC2050QueryUnitDto query)
        {
            using var activity = _activitySource.StartActivity("API-IAM2050-GetRoleUsersMapping");
            using (NLogHelper.Log_PushCaseScope("IAM2050-GetRoleUsersMapping"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetUsersOfSameUnitByUnit(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢使用者同單位人員列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>  
        /// 提交複製他人權限申請作業
        /// </summary>  
        [HttpPost("InserCopyPermissions")]
        public async Task<IActionResult> InserCopyPermissions([FromBody] InsertCopyPermissionsDto query)
        {
            using (var activity = _activitySource.StartActivity("API-InserCopyPermissions"))
            {
                using (NLogHelper.Log_PushCaseScope("InserCopyPermissions"))
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.InserCopyPermissions(query, loginContext);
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
