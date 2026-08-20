using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1020N01 功能管理API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理功能權限管理的相關API請求，包含：
    /// 1. 功能資料的查詢（分頁、階層結構）
    /// 2. 功能資料的新增、修改、刪除
    /// 3. 功能階層管理
    /// 4. 功能權限驗證
    /// </remarks>
    // 3. 【權限檢查 API】- VB: CheckPrivileges - 功能權限驗證 API
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/functions")]
    public class IAMNC1020N01Controller : BaseApiController
    {
        private readonly IIAMNC1020Service _service;
        // 移除重複的 _commonService 欄位，使用父類別的
        private static readonly ActivitySource _activitySource = new("IAMNC1020N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC1020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC1020N01Controller(IIAMCommonService commonService, IIAMNC1020Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        #region 1020S01-Init
        /// <summary>
        /// 取得初始化資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("init-data")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-InitData"))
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
        /// 取得功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("search")]
        public async Task<IActionResult> GetFunctions([FromBody] FunctionSearchQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetFunctions");
            using (NLogHelper.Log_PushCaseScope("GetFunctions"))
            {
                try
                {
                    //var loginContext = GetLoginContext();                  
                    var result = await _service.GetFunctions(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢功能權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得功能權利明細
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利名稱</param>
        /// <returns></returns>
        [HttpGet]
        [Route("{SystemId}/{functionId}")]
        public async Task<IActionResult> GetFunctionDetail([FromRoute] string SystemId, [FromRoute] string functionId)
        {
            using var activity = _activitySource.StartActivity("API-GetFunctionDetail");
            using (NLogHelper.Log_PushCaseScope("GetFunctionDetail"))
            {
                try
                {
                    var result = await _service.GetFunctionDetail(SystemId, functionId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得功能權利明細失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 新增功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateFunction([FromBody] FunctionSubmitQuery query)
        {
            using var activity = _activitySource.StartActivity("API-CreateFunction");
            using (NLogHelper.Log_PushCaseScope("CreateFunction"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateFunction(query, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增功能權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{SystemId}/{functionId}")]
        public async Task<IActionResult> UpdateFunction([FromBody] FunctionSubmitQuery query, [FromRoute] string SystemId, [FromRoute] string functionId)
        {
            using var activity = _activitySource.StartActivity("API-UpdateFunction");
            using (NLogHelper.Log_PushCaseScope("UpdateFunction"))
            {
                try
                {
                    // 檢查路由參數與內容的一致性
                    if (query.SystemId != SystemId || query.FunctionId != functionId)
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.INVALID_SYSTEM_ID_MISMATCH);

                        return BadRequest(errorMsg);
                    }

                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateFunction(query, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新功能權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能代碼</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{SystemId}/{functionId}")]
        public async Task<IActionResult> DeleteFunction([FromRoute] string SystemId, string functionId)
        {
            using var activity = _activitySource.StartActivity("API-DeleteFunction");
            using (NLogHelper.Log_PushCaseScope("DeleteFunction"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteFunction(SystemId, functionId, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除功能權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除前確認
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能代碼</param>
        /// <returns></returns>
        [HttpGet]
        [Route("{SystemId}/{functionId}/check-before-delete")]
        public async Task<IActionResult> CheckBeforeDelete([FromRoute] string SystemId, string functionId)
        {
            using var activity = _activitySource.StartActivity("API-CheckBeforeDelete");
            using (NLogHelper.Log_PushCaseScope("CheckBeforeDelete"))
            {
                try
                {
                    // 參數驗證
                    if (string.IsNullOrWhiteSpace(SystemId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_SYSTEM);

                        return BadRequest(errorMsg);
                    }

                    if (string.IsNullOrWhiteSpace(functionId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_FUNCTION);

                        return BadRequest(errorMsg);
                    }

                    // 改查 IAMCO_FUN（共用層 CheckFunctionExists 仍讀舊表，不可動）
                    var isExists = await _service.CheckFunctionExists(SystemId, functionId);
                    if (!isExists)
                    {
                        var errorMsg = ApiResponseVM<object>.NotFound(ErrorCodes.Function.NOT_FOUND);

                        return BadRequest(errorMsg);
                    }

                    var result = await _service.CheckBeforeDelete(SystemId, functionId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除前確認失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// CSV 檔案匯入功能
        /// ImportOption:1 => 程式功能，新增 IAMCO_FUN + IAMCO_FUN_LOG
        /// ImportOption:2 => 程式對應按鈕，新增 IAMCO_FUN_BTN + IAMCO_FUN_BTN_LOG
        /// </summary>
        [HttpPost("import-csv")]
        public async Task<IActionResult> ImportCsv([FromForm] CsvImportQuery query)
        {
            using var activity = _activitySource.StartActivity("API-ImportCsv");
            using (NLogHelper.Log_PushCaseScope("ImportCsv"))
            {
                try
                {
                    if (query.File == null || query.File.Length == 0)
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.CsvValidation.CSV_NOT_FOUND);
                        return BadRequest(errorMsg);
                    }

                    var loginContext = GetLoginContext();
                    //query.ClientIpAddr = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";

                    var result = await _service.ImportFunctionsFromCsv(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "CSV檔案匯入功能失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 驗證父功能代號是否存在
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="parentFunctionId">父功能代號</param>
        /// <returns></returns>
        [HttpGet("check-parent/{systemId}/{parentFunctionId}")]
        public async Task<IActionResult> CheckParentFunctionExists([FromRoute] string systemId, [FromRoute] string parentFunctionId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-CheckParentFunctionExists");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-CheckParentFunctionExists"))
            {
                try
                {
                    var result = await _service.CheckParentFunctionExists(systemId, parentFunctionId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "驗證父功能代號失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 獲取父功能選擇資料 - 包含下拉選單選項和TreeView資料  (!! 前端不串這支，改串 GetParentFunctions02 !!)
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>父功能選擇資料</returns>
        /// 對應 VB: IAMI1020S04
        /// 對應VB中的cmdOpenFun_Click觸發的IAMI1020S04功能
        [HttpGet("parent-functions/{systemId}")]
        public async Task<IActionResult> GetParentFunctions([FromRoute] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-GetParentFunctions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-GetParentFunctions"))
            {
                try
                {
                    var result = await _service.GetParentFunctions(systemId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "獲取父功能選擇資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 選取父功能選擇資料 - 包含應用系統(IAMCO_APP)下拉選單選項和TreeView資料
        /// </summary>
        /// <param name="apId">預設帶 MED3</param>
        [HttpGet("parent-functions02/{apId}")]
        public async Task<IActionResult> GetParentFunctions02([FromRoute] string apId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-GetParentFunctions02");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-GetParentFunctions02"))
            {
                try
                {
                    var result = await _service.GetParentFunctions02(apId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "GetParentFunctions02-選取父功能選擇資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 獲取功能樹狀結構資料 (!! 前端不串這支 !!)
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="firstFolderId">首層目錄ID</param>
        /// <returns>功能樹狀結構</returns>
        /// 對應VB中的LoadTreeView和getTreeNode遞迴邏輯
        [HttpGet("{systemId}/tree-view")]
        public async Task<IActionResult> GetFunctionTreeView([FromRoute] string systemId, [FromQuery] string firstFolderId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-GetFunctionTreeView");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-GetFunctionTreeView"))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(systemId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_SYSTEM);
                        return BadRequest(errorMsg);
                    }

                    var result = await _service.GetFunctionTreeView(systemId, firstFolderId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "獲取功能樹狀結構資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 獲取程式路徑清單
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>程式路徑清單</returns>
        /// 對應 VB: cmdOpenFun_Click (與TreeView整合)
        [HttpGet("program-paths/{systemId}")]
        public async Task<IActionResult> GetProgramPaths([FromRoute] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-GetProgramPaths");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-GetProgramPaths"))
            {
                try
                {
                    var result = await _service.GetProgramPaths(systemId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "獲取程式路徑清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 查詢使用特定功能的角色清單
        /// 對應 VB.NET: QueryROLSelectedFun 方法
        /// SQL: SELECT a.rol_id, b.rol_name FROM iami_rel_rol_fun a, iami_role b 
        ///      WHERE a.ap_id = :ap_id AND a.fun_id = :fun_id AND a.rol_id = b.rol_id(+) ORDER BY a.rol_id
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="functionId">功能代號</param>
        /// <returns>使用該功能的角色清單</returns>
        [HttpGet("{systemId}/{functionId}/roles")]
        public async Task<IActionResult> GetRolesByFunction([FromRoute] string systemId, [FromRoute] string functionId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1020-GetRolesByFunction");
            using (NLogHelper.Log_PushCaseScope("IAMNC1020-GetRolesByFunction"))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(systemId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_SYSTEM);
                        return BadRequest(errorMsg);
                    }

                    if (string.IsNullOrWhiteSpace(functionId))
                    {
                        var errorMsg = ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_FUNCTION);
                        return BadRequest(errorMsg);
                    }

                    var result = await _service.GetRolesByFunction(systemId, functionId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢使用特定功能的角色清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}