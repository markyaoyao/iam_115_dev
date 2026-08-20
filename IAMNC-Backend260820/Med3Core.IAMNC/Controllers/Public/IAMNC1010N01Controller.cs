using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1010N01 系統管理API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理系統資料管理的相關API請求，包含：
    /// 1. 系統資料查詢（分頁）
    /// 2. 系統資料明細查詢
    /// 3. 系統資料的新增、修改、刪除
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/systems")]
    public class IAMNC1010N01Controller : BaseApiController
    {
        private readonly IIAMNC1010Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1010N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service">IAMNC1010服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC1010N01Controller(IIAMNC1010Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }


        /// <summary>
        /// 查詢系統資料
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSystemInfo([FromQuery] string? systemId, [FromQuery] string? systemName, [FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1010-GetSystemInfo");
            using (NLogHelper.Log_PushCaseScope("IAMNC1010-GetSystemInfo"))
            {
                try
                {
                    var result = await _service.GetSystemInfo(systemId, systemName, pageIndex, pageSize);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢系統資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 查詢系統資料明細
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <returns></returns>
        [HttpGet]
        [Route("detail")]
        public async Task<IActionResult> GetSystemDetail([FromQuery] string systemId, string systemName)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1010-GetSystemDetail");
            using (NLogHelper.Log_PushCaseScope("IAMNC1010-GetSystemDetail"))
            {
                try
                {
                    var result = await _service.GetSystemDetail(systemId, systemName);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢系統資料明細失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增系統
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateSystem([FromBody] SystemQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1010-CreateSystem");
            using (NLogHelper.Log_PushCaseScope("IAMNC1010-CreateSystem"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateSystem(query, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增系統失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新系統
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{systemId}")]
        public async Task<IActionResult> UpdateSystem([FromRoute] string systemId, [FromBody] SystemQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1010-UpdateSystem");
            using (NLogHelper.Log_PushCaseScope("IAMNC1010-UpdateSystem"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateSystem(systemId, query, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新系統失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除系統
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{systemId}")]
        public async Task<IActionResult> DeleteSystem([FromRoute] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1010-DeleteSystem");
            using (NLogHelper.Log_PushCaseScope("IAMNC1010-DeleteSystem"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteSystem(systemId, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除系統失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}