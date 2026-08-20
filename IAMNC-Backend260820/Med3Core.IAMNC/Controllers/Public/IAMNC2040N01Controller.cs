using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2040N01 人員延長使用期限申請作業
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理人員延長使用期限申請的相關API請求，包含：
    /// 1. 使用者與主管資訊驗證
    /// 2. 角色與權限查詢
    /// 3. 申請單的新增、修改、查詢與刪除
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC2040N01Controller: BaseApiController
    {
        private readonly IIAMNC2040Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC2040N01Controller(IIAMCommonService commonService, IIAMNC2040Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 使用者資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("InitData")]
        public async Task<IActionResult> InitData([FromBody] LoginContext loginContext)
        {
            using (var activity = _activitySource.StartActivity("API-InitData"))
            {
                using (NLogHelper.Log_PushCaseScope("InitData"))
                {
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
        /// <param name="applyType">申請類型</param>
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
        /// 查詢人員延長使用期限申請資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetPersonnelExtensionOfPeriod")]
        public async Task<IActionResult> GetPersonnelExtensionOfPeriod([FromBody] PersonnelExtensionOfPeriodQuery data)
        {
            using (var activity = _activitySource.StartActivity("API-GetPersonnelExtensionOfPeriod"))
            {
                using (NLogHelper.Log_PushCaseScope("GetPersonnelExtensionOfPeriod"))
                {
                    var result = await _service.GetPersonnelExtensionOfPeriod(data);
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
        [HttpPost("GetUsersOfSameUnitByUnit")]
        public async Task<IActionResult> GetUsersOfSameUnitByUnit([FromBody] UsersOfSameUnitByQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-GetRoleUsersMapping");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-GetRoleUsersMapping"))
            {
                try
                {

                    query.searchMethod = "2";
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
        /// 取得已選取使用者列表
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        [HttpGet("GetSelectedUserList")]
        public async Task<IActionResult> GetSelectedUserList([FromQuery] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-IAMI2040-GetSelectedUserList");
            using (NLogHelper.Log_PushCaseScope("IAMI2040-GetSelectedUserList"))
            {
                try
                {
                    var result = await _service.GetSelectedUserList(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢已選取使用者列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>  
        /// 提交人員延長使用期限申請作業
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("SummitPersonnelExtensionOfPeriodyReqest")]
        public async Task<IActionResult> SummitPersonnelExtensionOfPeriodyReqest([FromBody] PersonnelExtensionOfPeriodRequsetDto query)
        {
            using (var activity = _activitySource.StartActivity("API-SummitPersonnelExtensionOfPeriodyReqest"))
            {
                using (NLogHelper.Log_PushCaseScope("SummitPersonnelExtensionOfPeriodyReqest"))
                {                   
                    var result = await _service.SummitPersonnelExtensionOfPeriodyReqest(query);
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
        /// 刪除使用者帳號新增異動申請作業
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpDelete("DeletePersonnelExtensionOfPeriodyRequest/{applyNo}")]
        public async Task<IActionResult> DeletePersonnelExtensionOfPeriodyRequest([FromRoute] string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-DeletePersonnelExtensionOfPeriodyRequest"))
            {
                using (NLogHelper.Log_PushCaseScope("DeletePersonnelExtensionOfPeriodyRequest"))
                {
                    var checkResult = await _commonService.CheckApplicationDeletable(applyNo);

                    if (!checkResult.CanDelete)
                    {
                        return BadRequest(checkResult.ErrorMsg);
                    }

                    var result = await _service.DeletePersonnelExtensionOfPeriodyRequest(applyNo);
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
