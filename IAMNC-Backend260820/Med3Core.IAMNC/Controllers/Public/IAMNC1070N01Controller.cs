using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070;
using Med3Core.IAMNC.Business.Queries.IAMNC1070;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1070N01 業務類別設定
    /// </summary>

    [ApiController]
    [Route("iamncapi/[controller]/AgentType")]
    public class IAMNC1070N01Controller : BaseApiController
    {
        private readonly IIAMNC1070Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1070N01Controller");

        public IAMNC1070N01Controller(IIAMNC1070Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }

        /// <summary>
        /// 查詢列表
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> GetAgentTypeList([FromQuery] IAMNC1070QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("API-GetAgentTypeList");
            using (NLogHelper.Log_PushCaseScope("GetAgentTypeList"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetAgentTypeList(loginContext, QueryDto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢業務類別列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得單筆
        /// </summary>
        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] string TypeId)
        {
            using var activity = _activitySource.StartActivity("API-GetDetail");
            using (NLogHelper.Log_PushCaseScope("GetDetail"))
            {
                try
                {
                    if (string.IsNullOrEmpty(TypeId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.VALIDATION_ERROR);

                        return BadRequest(errorMsg);
                    }
                    var result = await _service.GetAgentTypeDetail(TypeId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢業務類別單筆資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> Insert([FromBody] IAMNC1070AddDto Dto)
        {
            using var activity = _activitySource.StartActivity("API-Insert");
            using (NLogHelper.Log_PushCaseScope("Insert"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateAgentType(Dto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增業務類別失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] IAMNC1070AddDto Dto)
        {
            using var activity = _activitySource.StartActivity("API-Update");
            using (NLogHelper.Log_PushCaseScope("Update"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateAgentType(Dto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新業務類別失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        [HttpDelete("Delete/{TypeId}")]
        public async Task<IActionResult> Delete([FromRoute] string TypeId)
        {
            using var activity = _activitySource.StartActivity("API-Delete");
            using (NLogHelper.Log_PushCaseScope("Delete"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteAgentType(TypeId, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除業務資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}
