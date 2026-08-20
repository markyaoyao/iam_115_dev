using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080;
using Med3Core.IAMNC.Business.Queries.IAMNC1080;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1080N01 人員轉調離職設定
    /// </summary>
    public class IAMNC1080N01Controller: BaseApiController
    {
        private readonly IIAMNC1080Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1080N01Controller");

        public IAMNC1080N01Controller(IIAMNC1080Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1080-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1080-InitData"))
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

        /// <summary>
        /// 查詢列表
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> GetUserExterList([FromQuery] IAMNC1080QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("API-GetAgentTypeList");
            using (NLogHelper.Log_PushCaseScope("GetAgentTypeList"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetUserExterList(loginContext, QueryDto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢人員調離職列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 查詢明細
        /// </summary>
        /// <param name="UserId">B150441</param>
        /// <param name="LeaveDate">115/10/01</param>
        /// <param name="LeaveKind">2</param>
        [HttpGet]
        public async Task<IActionResult> GetUserExterDetail([FromQuery] string UserId, [FromQuery] string LeaveDate, [FromQuery] string LeaveKind)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1080-GetUserExterDetail");
            using (NLogHelper.Log_PushCaseScope("IAMNC1080-GetUserExterDetail"))
            {
                try
                {
                    var result = await _service.GetUserExterDetail(UserId, LeaveDate, LeaveKind);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "1080 查詢明細失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> Insert([FromBody] IAMNC1080AddDto Dto)
        {
            using var activity = _activitySource.StartActivity("API-Insert");
            using (NLogHelper.Log_PushCaseScope("Insert"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateUserExter(Dto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增人員轉調離職失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        [HttpPut("Update/{RowId}")]
        public async Task<IActionResult> Update([FromBody] IAMNC1080AddDto Dto, [FromRoute] string RowId)
        {
            using var activity = _activitySource.StartActivity("API-Update");
            using (NLogHelper.Log_PushCaseScope("Update"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateUserExter(Dto, RowId, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新人員轉調離職失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        [HttpDelete("Delete/{RowId}")]
        public async Task<IActionResult> Delete([FromRoute] string RowId)
        {
            using var activity = _activitySource.StartActivity("API-Delete");
            using (NLogHelper.Log_PushCaseScope("Delete"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteUserExter(RowId, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除人員轉調離職失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

    }
}
