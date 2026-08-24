using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1031N01 角色功能權限配發API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理角色功能權限配發的相關API請求，包含：
    /// 1. 角色功能權限查詢
    /// 2. 功能權限樹狀結構查詢
    /// 3. 角色功能權限的新增與刪除
    /// 4. 權限配發初始化資料查詢
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/rolefunction")]
    public class IAMNC1031N01Controller : BaseApiController
    {
        private readonly IIAMNC1031Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1031N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service">IAMNC1031服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC1031N01Controller(IIAMNC1031Service service, ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
        }

        #region 1031S01-Init
        /// <summary>
        /// IAMNC1031S01 初始化
        /// </summary>
        /// <returns></returns>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData([FromQuery]string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-InitData"))
            {
                try
                {
                    var result = await _service.InitData(systemId);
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
        /// 取得可選程式功能清單
        /// </summary>
        /// <param name="query"></param>
        /// <returns>選擇首層目錄</returns>
        [HttpPost("availablefunctions")]
        public async Task<IActionResult> GetAvailableFunctions([FromBody] AvailableFunctionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetAvailableFunctions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetAvailableFunctions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetAvailableFunctions(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得可選程式功能清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得已選程式功能清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns></returns>
        /// 選擇角色才會呼叫
        /// 呼叫 objQIami.QueryROLSelectedFun(SystemId, roleId)
        [HttpGet("selectedfunctions")]
        public async Task<IActionResult> GetSelectedFunctions([FromQuery] string systemId, [FromQuery] string roleId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetSelectedFunctions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetSelectedFunctions"))
            {
                try
                {
                    var result = await _service.GetSelectedFunctions(systemId, roleId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得已選程式功能清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        // 【停用】見 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明
        // /// <summary>
        // /// 更新角色程式功能對照
        // /// </summary>
        // /// <param name="query">角色功能對照查詢物件</param>
        // /// <returns></returns>
        // ///                     1. 驗證必填欄位
        // ///                     2. 檢查功能互斥 (H vs B)
        // ///                     3. 檢查分區權限限制
        // ///                     4. 執行資料庫更新
        // [HttpPost("update")]
        // public async Task<IActionResult> UpdateRoleFunctions([FromBody] RoleFunctionQuery query)
        // {
        //     using var activity = _activitySource.StartActivity("API-IAMNC1031-UpdateRoleFunctions");
        //     using (NLogHelper.Log_PushCaseScope("IAMNC1031-UpdateRoleFunctions"))
        //     {
        //         try
        //         {
        //             var loginContext = GetLoginContext();
        //             var result = await _service.UpdateRoleFunctions(query, loginContext);
        //             return result.Success ? Ok(result) : BadRequest(result);
        //         }
        //         catch (Exception ex)
        //         {
        //             activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //             _nLogger.Error(ex, "更新角色程式功能對照失敗");
        //             return StatusCode(500, "系統錯誤，請稍後再試");
        //         }
        //     }
        // }

        #region 1031S02-Import Functions
        /// <summary>
        /// 取得匯入初始資料 (所有角色和功能清單)
        /// 對應 VB: getImportViewState() - ViewState("FUN")
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>載入所有角色和所有功能，用於後續匯入檔案驗證</returns>
        [HttpGet("import/initdata")]
        public async Task<IActionResult> GetImportInitData([FromQuery] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetImportInitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetImportInitData"))
            {
                try
                {
                    var result = await _service.GetImportInitData(systemId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得匯入初始資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 統一的批次匯入含驗證
        /// </summary>
        /// <param name="query">匯入查詢物件</param>
        /// <returns>統一的匯入結果（包含驗證資料和匯入狀態）</returns> 
        [HttpPost("import")]
        public async Task<IActionResult> ImportRoleFunctions([FromForm] ImportRoleFunctionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-ImportRoleFunctions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-ImportRoleFunctions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.ImportRoleFunctions(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "批次匯入角色功能失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        #region 新-GetFunctions(含按鈕權限)
        /// <summary>
        /// 取得子系統代號
        /// </summary>
        /// <param name="query"></param>
        [HttpGet("getFunctionsBusCode")]
        public async Task<IActionResult> GetFunctionsBusCode([FromQuery] string systemCode)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetFunctionsBusCode");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetFunctionsBusCode"))
            {
                try
                {
                    var result = await _service.GetFunctionsBusCode(systemCode);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得子系統代號清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得可選程式功能清單(含按鈕權限)
        /// </summary>
        /// <param name="query"></param>
        [HttpPost("getFunctionsByPermissions")]
        public async Task<IActionResult> GetFunctionsByPermissions([FromBody] GetFunctionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetFunctionsByPermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetFunctionsByPermissions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetFunctionsByPermissions(query, loginContext.BranchCode);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得可選程式功能清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得已選程式功能清單(含按鈕權限)
        /// </summary>
        /// <param name="query"></param>
        [HttpPost("getSelectedFunctionsByPermissions")]
        public async Task<IActionResult> GetSelectedFunctionsByPermissions([FromBody] GetFunctionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetSelectedFunctionsByPermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetSelectedFunctionsByPermissions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetSelectedFunctionsByPermissions(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得可選程式功能清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 查詢角色已授權功能的按鈕權限狀態（含勾選狀態）
        /// </summary>
        /// <param name="query">查詢條件（系統代碼、角色代碼、子系統代碼等）</param>
        /// <returns>包含按鈕權限勾選狀態的功能清單</returns>
        /// <remarks>
        /// 使用場景：S03 查詢畫面
        /// 前端會得到每個功能的所有按鈕權限，以及每個按鈕的 IsChecked 狀態
        /// </remarks>
        /// <summary>
        /// 取得該角色所有需要資料控管功能的資料權限設定（IAMCO_ROLE_FUN_DATA）
        /// </summary>
        /// <param name="query">角色四段鍵，subSys 可省略（由後端沿用既有的系統別）</param>
        [HttpPost("dataPermissions/query")]
        public async Task<IActionResult> GetRoleDataPermissions([FromBody] DataPermissionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-GetRoleDataPermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetRoleDataPermissions"))
            {
                try
                {
                    var result = await _service.GetRoleDataPermissions(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    _nLogger.Error(ex, "GetFunctionDataPermissions 發生例外");
                    return StatusCode(500, $"{ex}");
                }
            }
        }

        /// <summary>
        /// 匯入角色權限。ImportType=BUTTON 為按鈕功能設定、DATA 為資料權限設定。
        /// 全有全無：檔案中任一筆驗證不通過就完全不寫入資料庫。
        /// </summary>
        [HttpPost("permissions/import")]
        public async Task<IActionResult> ImportRolePermissions([FromForm] ImportRoleFunctionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-ImportRolePermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-ImportRolePermissions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.ImportRolePermissions(query, loginContext.UserId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    _nLogger.Error(ex, "ImportRolePermissions 發生例外");
                    return StatusCode(500, $"{ex}");
                }
            }
        }

        // 【停用】見 IAMNC1031N01Repository.GetDataSubSystems 的停用說明
        // /// <summary>
        // /// 取得系統別清單，供資料權限設定的上方選單使用
        // /// </summary>
        // [HttpPost("dataPermissions/subSystems")]
        // public async Task<IActionResult> GetDataSubSystems()
        // {
        //     using var activity = _activitySource.StartActivity("API-IAMNC1031-GetDataSubSystems");
        //     using (NLogHelper.Log_PushCaseScope("IAMNC1031-GetDataSubSystems"))
        //     {
        //         try
        //         {
        //             var result = await _service.GetDataSubSystems();
        //             return result.Success ? Ok(result) : BadRequest(result);
        //         }
        //         catch (Exception ex)
        //         {
        //             _nLogger.Error(ex, "GetDataSubSystems 發生例外");
        //             return StatusCode(500, $"{ex}");
        //         }
        //     }
        // }

        /// <summary>
        /// 更新某支功能的資料功能權限
        /// </summary>
        [HttpPost("dataPermissions/update")]
        public async Task<IActionResult> UpdateFunctionDataPermissions([FromBody] DataPermissionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-UpdateFunctionDataPermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-UpdateFunctionDataPermissions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateFunctionDataPermissions(query, loginContext.UserId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    _nLogger.Error(ex, "UpdateFunctionDataPermissions 發生例外");
                    return StatusCode(500, $"{ex}");
                }
            }
        }

        [HttpPost("queryRoleAuthorizedFunctionsWithButtonState")]
        public async Task<IActionResult> QueryRoleAuthorizedFunctionsWithButtonState([FromBody] GetFunctionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-QueryRoleAuthorizedFunctionsWithButtonState");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-QueryRoleAuthorizedFunctionsWithButtonState"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.QueryRoleAuthorizedFunctionsWithButtonState(query, loginContext.BranchCode);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢角色已授權功能按鈕權限狀態失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("updateByPermissions")]
        public async Task<IActionResult> UpdateRoleFunctionsByPermissions([FromBody] RoleFunctionByPermissionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-UpdateRoleFunctionsByPermissions");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-UpdateRoleFunctionsByPermissions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateRoleFunctionsByPermissions(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新角色程式功能對照失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        #region Validation Functions
        /// <summary>
        /// 驗證功能互斥性
        /// </summary>
        /// <param name="query">功能互斥驗證查詢物件</param>
        /// <returns></returns>
        /// 檢查是否同時選擇了 H (本局專用) 和 B (分區專用) 功能

        [HttpPost("functions/validateexclusive")]
        public async Task<IActionResult> ValidateFunctionExclusive([FromBody] List<string> query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1031-ValidateFunctionExclusive");
            using (NLogHelper.Log_PushCaseScope("IAMNC1031-ValidateFunctionExclusive"))
            {
                try
                {
                    var result = await _service.ValidateFunctionExclusive(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "驗證功能互斥性失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion
    }
}
