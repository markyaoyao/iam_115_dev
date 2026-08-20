using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC共用API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器提供IAM系統的共用API功能，包含：
    /// 1. 使用者與主管驗證
    /// 2. 系統共用資料查詢
    /// 3. 其他跨模組共用功能
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNCCommonController : BaseApiController
    {
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNCCommonController");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNCCommonController(IIAMCommonService commonService, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
        }

        
 
        /// <summary>
        /// 確認申請者與其主管是否存在於BPM
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <returns></returns>
        [HttpGet("CheckUserAndManager")]
        public async Task<IActionResult> CheckUserAndManager([FromQuery] string userId)
        {
            using var activity = _activitySource.StartActivity("API-CheckUserAndManager");
            using (NLogHelper.Log_PushCaseScope("CheckUserAndManager"))
            {
                var result = await _commonService.CheckUserAndManager(userId);
                return Ok(result);
            }
        }


        /// <summary>
        /// 取得完整審查流程資訊
        /// </summary>
        /// <param name="applyNo">申請單編號</param>
        /// <returns></returns>
        [HttpGet("ReviewFlow/{applyNo}")]
        public async Task<IActionResult> GetReviewFlowByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-GetReviewFlowByKey");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetReviewFlowByKey"))
            {
                try
                {
                    var result = await _commonService.GetFullReviewFlowByKey(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得完整審查流程資訊失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 使用UserID 取得Role 資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetRouterInfo")]
        public async Task<IActionResult> GetRouterInfo([FromBody] LoginUserInfoQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetRouterInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRouterInfo"))
                {
                    try
                    {
                        var result = await _commonService.GetRouterInfo(query);
                        return result.Success ? Ok(result) : BadRequest(result);
                    }
                    catch (Exception ex)
                    {
                        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                        _nLogger.Error(ex, "取得取得Router相關資料失敗");
                        return StatusCode(500, "系統錯誤，請稍後再試");
                    }
                }
            }
        }

        /// <summary>
        /// 使用UserID 取得Role 資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetRoleFunctionInfo")]
        public async Task<IActionResult> GetRoleFunctionInfo([FromBody] LoginUserInfoQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetRouterInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRouterInfo"))
                {
                    try
                    {
                        var result = await _commonService.GetRoleFunctionInfo(query);
                        return result.Success ? Ok(result) : BadRequest(result);
                    }
                    catch (Exception ex)
                    {
                        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                        _nLogger.Error(ex, "取得取得Router相關資料失敗");
                        return StatusCode(500, "系統錯誤，請稍後再試");
                    }
                }
            }
        }

        /// <summary>
        /// 使用UserID 取得Role Id
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetRoleId")]
        public async Task<IActionResult> GetRoleById([FromBody] LoginUserInfoQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetRoleId"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRoleId"))
                {
                    try
                    {
                        var result = await _commonService.GetRoleListById(query.userId ,query.branchCode);
                        return result.Success ? Ok(result) : BadRequest(result);
                       
                    }
                    catch (Exception ex)
                    {
                        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                        _nLogger.Error(ex, "取得取得RoleId相關資料失敗");
                        return StatusCode(500, "系統錯誤，請稍後再試");
                    }
                }
            }
        }
        /// <summary>
        /// 使用Role ID 取得Role資訊
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpPost("GetRoleInfo/{roleId}")]
        public async Task<IActionResult> GetRoleInfo([FromRoute] string roleId)
        {
            using (var activity = _activitySource.StartActivity("API-GetRoleInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("GetRoleInfo"))
                {
                    try
                    {
                        var result = await _commonService.GetRoleInfoByRoleId(roleId);
                        return result.Success ? Ok(result) : BadRequest(result);
                    }
                    catch (Exception ex)
                    {
                        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                        _nLogger.Error(ex, "取得取得Role相關資料失敗");
                        return StatusCode(500, "系統錯誤，請稍後再試");
                    }
                }
            }
        }

        /// <summary>
        /// 查詢主管列表
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組織單位代碼可以空值</param>
        /// <returns></returns>               
        [HttpPost("GetSupervisorList")]
        public async Task<IActionResult> GetSupervisorList([FromBody]  MgListQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetSupervisorList");
            using (NLogHelper.Log_PushCaseScope("GetSupervisorList"))
            {
                try
                {
                    var result = await _commonService.GetSupervisorList(query.branchCode, query.OuId);
                    return result.Success ? Ok(result) : BadRequest(result);
                    //return Ok(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得主管列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


    }
}