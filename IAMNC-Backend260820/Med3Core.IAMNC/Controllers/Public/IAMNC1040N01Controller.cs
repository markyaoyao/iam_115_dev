using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/organization")]
    public class IAMNC1040N01Controller : BaseApiController
    {
        private readonly IIAMNC1040Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1040N01Controller");

        public IAMNC1040N01Controller(IIAMNC1040Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }

        #region 1040S01-Init
        /// <summary>
        /// IAMNC1040S01 初始化
        /// </summary>
        /// <returns></returns>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1040-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1040-InitData"))
            {
                try
                {
                    var result = await _service.InitData();
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion


        /// <summary>
        /// 讀取組室別基本資訊
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="ouName">組室別名稱</param>
        /// <param name="pageIndex">目前所在頁面。預設為1</param>
        /// <param name="pageSize">每頁頁數</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetOrganization([FromQuery] string branchCode, [FromQuery] string? ouId, [FromQuery] string? ouName, [FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            using var activity = _activitySource.StartActivity("API-GetOrganization");
            using (NLogHelper.Log_PushCaseScope("GetOrganization"))
            {
                try
                {
                    var result = await _service.GetOrganizationInfo(branchCode, ouId, ouName, pageIndex, pageSize);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "讀取組室別基本資訊失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增組室別基本資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrganization([FromBody] OrganizationQuery query)
        {
            using var activity = _activitySource.StartActivity("API-CreateOrganization");
            using (NLogHelper.Log_PushCaseScope("CreateOrganization"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    loginContext.UserId = query.MgrUserID; //因為GetLoginContext抓不到loginid
                    var result = await _service.CreateOrganization(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增組室別基本資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


        /// <summary>
        /// 更新組室別基本資料
        /// </summary>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{ouId}")]
        public async Task<IActionResult> UpdateOrganization([FromRoute] string ouId, [FromBody] OrganizationQuery query)
        {
            using var activity = _activitySource.StartActivity("API-UpdateOrganization");
            using (NLogHelper.Log_PushCaseScope("UpdateOrganization"))
            {
                try
                {
                    // 檢查路由參數與內容的一致性
                    if (query.OuId != ouId)
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.INVALID_SYSTEM_ID_MISMATCH);
                        return BadRequest(errorMsg);
                    }

                    var loginContext = GetLoginContext();
                    loginContext.UserId = query.MgrUserID; //因為GetLoginContext抓不到loginid
                    var result = await _service.UpdateOrganization(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新組室別基本資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


        /// <summary>
        /// 刪除組室別基本資料
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{branchCode}/{ouId}")]
        public async Task<IActionResult> DeleteOrganization([FromRoute] string branchCode, [FromRoute] string ouId)
        {
            using var activity = _activitySource.StartActivity("API-DeleteOrganization");
            using (NLogHelper.Log_PushCaseScope("DeleteOrganization"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteOrganization(branchCode, ouId,loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除組室別基本資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}
