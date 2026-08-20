using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1050N01 使用者資料維護 API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者資料管理的相關API請求，包含：
    /// 1. 使用者資料查詢（分頁）
    /// 2. 使用者資料明細查詢
    /// 3. 使用者資料的新增、修改、刪除
    /// 4. 密碼重設、驗證
    /// 5. 批次匯入使用者
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/users")]
    public class IAMNC1050N01Controller : BaseApiController
    {
        private readonly IIAMNC1050Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1050N01Controller");

        public IAMNC1050N01Controller(IIAMCommonService commonService, IIAMNC1050Service service, ILogger<BaseApiController> logger)
            : base(logger, commonService)
        {
            _service = service;
        }

        #region 初始化

        /// <summary>
        /// IAMNC1050S01 初始化
        /// </summary>
        /// <returns></returns>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1050-InitData"))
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
                    _nLogger.Error(ex, "IAMNC1050初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #endregion

        #region 使用者CRUD

        /// <summary>
        /// 查詢使用者清單
        /// </summary>
        /// <returns></returns>
        [HttpPost("search")]
        public async Task<IActionResult> GetUsers([FromBody] SearchUserQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-GetUsers");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.GetUsers(query, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        /// <summary>
        /// 查詢使用者詳細資料
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="userId">使用者代號</param>
        /// <returns></returns>
        [HttpGet("{branchCode}/{userId}")]
        public async Task<IActionResult> GetUserDetail([FromRoute] string branchCode, [FromRoute] string userId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-GetUserDetail");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.GetUserDetail(branchCode, userId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        /// <summary>
        /// 新增使用者
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertUser([FromBody] SubmitUserQuery query)
        {
            //var permissionCheck = await CheckFunctionPermission("IAMNC1050INS");
            //if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-IAMNC1050-InsertUser");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.InsertUser(query, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        /// <summary>
        /// 更新使用者資料
        /// </summary>
        /// <param name="userId">使用者代號</param>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser([FromRoute] string userId, [FromBody] SubmitUserQuery query)
        {
            //var permissionCheck = await CheckFunctionPermission("IAMNC1050UPD");
            //if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-IAMNC1050-UpdateUser");
            try
            {
                if (query.UserId != userId)
                {
                    return BadRequest(new { Success = false, Message = "使用者代號不一致" });
                }

                var loginContext = GetLoginContext();
                var result = await _service.UpdateUser(query, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        /// <summary>
        /// 刪除使用者（會一併移除權限）
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="userId">使用者代號</param>
        /// <returns></returns>
        [HttpDelete("{branchCode}/{userId}")]
        public async Task<IActionResult> DeleteUser([FromRoute] string branchCode, [FromRoute] string userId)
        {
            //var permissionCheck = await CheckFunctionPermission("IAMNC1050DEL");
            //if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-IAMNC1050-DeleteUserWithPermisson");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.DeleteUser(branchCode, userId, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }
        /// <summary>
        /// 刪除使用者應用系統權限（不刪除使用者資料）
        /// </summary>
        /// <param name="query">刪除應用系統清單</param>
        /// <returns></returns>
        [HttpDelete("DeleteUserApp")]
        public async Task<IActionResult> DeleteUserApp([FromBody] List<SubmitDeleteUserApp> query)
        {
            //var permissionCheck = await CheckFunctionPermission("IAMNC1050DEL");
            //if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-IAMNC1050-DeleteUserApp");
            try
            {
                if (query == null || query.Count == 0)
                {
                    return BadRequest(new { Success = false, Message = "刪除清單不可為空" });
                }

                var loginContext = GetLoginContext();
                var result = await _service.DeleteUserApp(query, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "刪除使用者應用系統失敗");
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        #endregion

        #region 密碼相關

        /// <summary>
        /// 重設使用者密碼
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        /// 需在編輯模式/有權限 IAMI1050UPD 權限 / 按下重設密碼按鈕時使用
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetQuery query)
        {
            //var permissionCheck = await CheckFunctionPermission("IAMNC1050UPD");
            //if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-IAMNC1050-ResetPassword");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.ResetPassword(query, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }
        #endregion

        #region 驗證功能

        /// <summary>
        /// 驗證主管ID是否存在
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="mgrId">主管代號</param>
        /// <returns></returns>
        [HttpGet("validate-manager")]
        public async Task<IActionResult> ValidateMgrId([FromQuery] string branchCode, [FromQuery] string mgrId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-ValidateMgrId");
            try
            {
                var result = await _service.ValidateMgrId(branchCode, mgrId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        #endregion

        #region 批次匯入

        /// <summary>
        /// 批次匯入使用者
        /// </summary>
        /// <param name="csvFile"></param>
        /// <returns></returns>
        [HttpPost("import_users")]
        //public async Task<IActionResult> ImportUsers([FromForm] IFormFile? csvFile)
        public async Task<IActionResult> ImportUsers([FromForm] CsvImportUserQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-ImportUsers");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.ImportUsers(query.CsvFile, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }
        /// <summary>
        /// 批次匯入使用者應用系統
        /// </summary>
        /// <param name="csvFile"></param>
        /// <returns></returns>
        [HttpPost("import_apps")]
        //public async Task<IActionResult> ImportUsers([FromForm] IFormFile? csvFile)
        public async Task<IActionResult> ImportUserApps([FromForm] CsvImportUserQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-ImportUserApps");
            try
            {
                var loginContext = GetLoginContext();
                var result = await _service.ImportUserApps(query.CsvFile, loginContext);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }
        #endregion

        #region 印表機
        /// <summary>
        /// 查詢印表機列表
        /// </summary>
        /// <returns></returns>
         
        [HttpGet("GetPrinterGroups/{branchCode}")]
        public async Task<IActionResult> GetPrinterGroups([FromRoute] string branchCode)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1050-GetPrinterGroups");
            try
            {
                var result = await _service.GetPrinterGroups(branchCode);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                return StatusCode(500, "系統錯誤，請稍後再試");
            }
        }

        #endregion

        /// <summary>
        /// 組室別 API
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="ouName">組室別名稱</param>
        /// <returns></returns>
        [HttpGet("GetBranchCode/{branchCode}")]
        public async Task<IActionResult> GetOrganization([FromRoute] string branchCode, [FromQuery] string? ouId, [FromQuery] string? ouName)
        {
            using var activity = _activitySource.StartActivity("API-GetOrganization");
            using (NLogHelper.Log_PushCaseScope("GetOrganization"))
            {
                try
                {
                    var result = await _service.GetOrganization(branchCode, ouId, ouName);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "讀取組室別失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

    }
}
