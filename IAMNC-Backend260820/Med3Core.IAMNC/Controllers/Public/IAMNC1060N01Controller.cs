using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1060N01 代理人設定
    /// </summary>

    [ApiController]
    [Route("iamncapi/[controller]/delegate")]
    public class IAMNC1060N01Controller : BaseApiController
    {
        private readonly IIAMNC1060Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1060N01Controller");

        public IAMNC1060N01Controller(IIAMNC1060Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }

        #region 1060S01-Init
        /// <summary>
        /// IAMNC1060S01 初始化
        /// </summary>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1046-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1060-InitData"))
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
                    _nLogger.Error(ex, "初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        /// <summary>
        /// 讀取代理人設定基本資訊
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> GetDelegate([FromQuery] IAMNC1060QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("API-GetOrganization");
            using (NLogHelper.Log_PushCaseScope("GetOrganization"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetDelegate(loginContext, QueryDto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "讀取代理人設定基本資訊失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得單筆代理人設定明細
        /// </summary>
        /// <param name="RowId">代理人主表資料列識別碼 AAAqnXACRAAAk7fAAE</param>
        [HttpGet("GetDelegateDetail")]
        public async Task<IActionResult> GetDelegateDetail([FromQuery] string RowId)
        {
            using var activity = _activitySource.StartActivity("API-GetDelegateDetail");
            using (NLogHelper.Log_PushCaseScope("GetFunctionDetail"))
            {
                try
                {
                    // 檢查路由參數與內容的一致性
                    if (string.IsNullOrEmpty(RowId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.VALIDATION_ERROR);

                        return BadRequest(errorMsg);
                    }

                    var result = await _service.GetDelegateDetail(RowId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得單筆代理人設定資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增一筆代理人設定
        /// </summary>
        [HttpPost("CreateDelegate")]
        public async Task<IActionResult> InsertDelegate([FromBody] IAMNC1060AddDto AddDto)
        {
            using var activity = _activitySource.StartActivity("API-CreateDelegate");
            using (NLogHelper.Log_PushCaseScope("CreateDelegate"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateDelegate(AddDto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增代理人基本資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新一筆代理人設定
        /// </summary>
        [HttpPut("UpdateDelegate")]
        public async Task<IActionResult> UpdateDelegate([FromBody] IAMNC1060UpdateDto upDto)
        {
            using var activity = _activitySource.StartActivity("API-UpdateDelegate");
            using (NLogHelper.Log_PushCaseScope("UpdateDelegate"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateDelegate(upDto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新代理人基本資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除代理人設定
        /// </summary>
        [HttpDelete]
        [Route("{RowId}")]
        public async Task<IActionResult> DeleteDelegate([FromRoute] string RowId)
        {
            using var activity = _activitySource.StartActivity("API-DeleteDelegate");
            using (NLogHelper.Log_PushCaseScope("DeleteDelegate"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteDelegate(RowId, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除代理人設定");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得同分區的使用者清單
        /// </summary>
        /// <param name="QueryDto">查詢條件</param>
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers([FromQuery] IAMNC1060QueryUnitDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("API-GetUsers");
            using (NLogHelper.Log_PushCaseScope("GetUsers"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetUsers(QueryDto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得同分區使用者失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}
