using Med3Core.IAMNC.Business.EF.Service;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers
{
    /// <summary>
    /// API控制器基底類別
    /// </summary>
    /// <remarks>
    /// 提供所有API控制器的共用功能，包含：
    /// 1. 統一的錯誤處理
    /// 2. 使用者上下文資訊擷取
    /// 3. 功能權限檢查
    /// 4. 日誌記錄功能
    /// </remarks>
    /// <param name="logger">日誌記錄器（必要）</param>
    /// <param name="commonService">通用服務（選用，部分功能如權限檢查需要此服務）</param>
    [Route("iamncapi/[controller]")]
    [ApiController]
    public abstract class BaseApiController(ILogger<BaseApiController> logger, IIAMCommonService commonService = null) : ControllerBase
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        protected readonly IIAMCommonService _commonService = commonService;
        protected readonly ILogger<BaseApiController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// 執行非同步API操作並統一處理例外
        /// </summary>
        /// <param name="func">要執行的非同步函式</param>
        /// <returns>IActionResult結果</returns>
        /// <remarks>
        /// 捕捉所有例外並回傳HTTP 500錯誤，包含詳細錯誤訊息
        /// </remarks>
        protected async Task<IActionResult> ApiResultAsync(Func<Task<IActionResult>> func)
        {
            try
            {
                var result = await func();
                return result;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex}");
            }
        }

        /// <summary>
        /// 執行同步API操作並統一處理例外
        /// </summary>
        /// <param name="func">要執行的同步函式</param>
        /// <returns>IActionResult結果</returns>
        /// <remarks>
        /// 捕捉所有例外並回傳HTTP 500錯誤，包含詳細錯誤訊息
        /// </remarks>
        protected IActionResult ApiResult(Func<IActionResult> func)
        {
            try
            {
                var result = func();
                return result;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"{ex}");
            }
        }

        /// <summary>
        /// 從當前 HTTP 請求中取得登入使用者上下文資訊
        /// </summary>
        /// <returns>登入使用者資訊 (UserId, BranchCode)</returns>
        /// <remarks>
        /// TODO: 未來實作方式待確認
        /// </remarks>
        protected LoginContext GetLoginContext()
        {
            // TODO: 暫時實作 - 需要根據實際驗證機制調整
            // 暫時從 Query String 或 Header 取得，方便開發測試

            // 使用 TryGetValue 不區分大小寫讀取 Header
            string userId = "SA"; // 預設值
            string branchCode = "0"; // 預設值
            string ouId = ""; // 預設值
            string source = "Default"; // 記錄資料來源

            // 優先從 Query String 讀取
            if (!string.IsNullOrEmpty(Request.Query["loginUserId"]))
            {
                userId = Request.Query["loginUserId"].ToString();
                source = "QueryString";
                _nLogger.Info($"GetLoginContext - UserId from QueryString: {userId}");
            }
            // 從 Header 讀取 (支援多種格式: x-user-id, X-User-Id, X-USER-ID)
            else if (Request.Headers.TryGetValue("x-user-id", out var userIdHeader) && !string.IsNullOrEmpty(userIdHeader))
            {
                userId = userIdHeader.ToString();
                source = "Header";
                _nLogger.Info($"GetLoginContext - UserId from Header: {userId}");
            }
            else
            {
                _nLogger.Warn($"GetLoginContext - UserId not found in QueryString or Header, using default: {userId}");
                // 列出所有 Headers 供除錯
                foreach (var header in Request.Headers)
                {
                    _nLogger.Debug($"Request Header: {header.Key} = {header.Value}");
                }
            }

            // 優先從 Query String 讀取
            if (!string.IsNullOrEmpty(Request.Query["loginBranchCode"]))
            {
                branchCode = Request.Query["loginBranchCode"].ToString();
                _nLogger.Info($"GetLoginContext - BranchCode from QueryString: {branchCode}");
            }
            // 從 Header 讀取 (支援多種格式: x-branch-code, X-Branch-Code, X-BRANCH-CODE)
            else if (Request.Headers.TryGetValue("x-branch-code", out var branchCodeHeader) && !string.IsNullOrEmpty(branchCodeHeader))
            {
                branchCode = branchCodeHeader.ToString();
                _nLogger.Info($"GetLoginContext - BranchCode from Header: {branchCode}");
            }
            else
            {
                _nLogger.Warn($"GetLoginContext - BranchCode not found in QueryString or Header, using default: {branchCode}");
            }

            // Todo: 優先從 Query String 讀取 業務單位
            //if (!string.IsNullOrEmpty(Request.Query["ouId"]))
            //{
            //    ouId = Request.Query["ouId"].ToString();
            //    _nLogger.Info($"GetLoginContext - OuID from QueryString: {ouId}");
            //}
            //// 從 Header 讀取 (支援多種格式: x-branch-code, X-Branch-Code, X-BRANCH-CODE)
            //else if (Request.Headers.TryGetValue("x-ou-id", out var ouIdHeader) && !string.IsNullOrEmpty(ouIdHeader))
            //{
            //    ouId = ouIdHeader.ToString();
            //    _nLogger.Info($"GetLoginContext - OuID from Header: {ouId}");
            //}
            //else
            //{
            //    _nLogger.Warn($"GetLoginContext - OuID not found in QueryString or Header, using default: {ouId}");
            //}

            var loginContext = new LoginContext(userId, branchCode);
            _nLogger.Info($"GetLoginContext - Final: UserId={loginContext.UserId}, BranchCode={loginContext.BranchCode}, Source={source}");

            return loginContext;
        }
        
        
        protected async Task<IActionResult> CheckUserAndManager()
        {
            try
            {
                // 檢查 _commonService 是否為 null
                if (_commonService == null)
                {
                    _nLogger.Error("CheckUserAndManager Error: _commonService is null. Please ensure IIAMCommonService is injected in the controller constructor.");
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "系統錯誤：未正確初始化權限檢查服務",
                        errorCode = "SERVICE_NOT_INITIALIZED"
                    });
                }

                var loginContext = GetLoginContext();
                if (loginContext == null)
                {
                    _nLogger.Error("CheckUserAndManager Error: GetLoginContext returned null");
                    return StatusCode(401, new
                    {
                        success = false,
                        message = "無法取得登入使用者資訊",
                        errorCode = "UNAUTHORIZED"
                    });
                }

                var loginUserId = loginContext.UserId;
                var result = await _commonService.CheckUserAndManager(loginUserId);
                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }

                return StatusCode(403, new
                {
                    success = false,
                    message = result,
                    errorCode = "FORBIDDEN",
                });
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, $"CheckUserAndManager Error");
                throw;
            }
        }

        #region 初始化權限檢查（對應 VB.NET CheckPrivileges）

        /// <summary>
        /// 取得頁面初始化權限配置
        /// </summary>
        /// <param name="functionIds">功能權限代碼陣列</param>
        /// <returns>權限配置結果（格式：{ functionId: hasPermission }）</returns>
        /// <remarks>
        /// 對應VB.NET的CheckPrivileges方法，用於頁面初始化時一次性檢查多個功能權限
        /// </remarks>
        protected async Task<IActionResult> GetPageInitPermissions(params string[] functionIds)
        {
            try
            {
                // 檢查 _commonService 是否為 null
                if (_commonService == null)
                {
                    _nLogger.Error("GetPageInitPermissions Error: _commonService is null. Please ensure IIAMCommonService is injected in the controller constructor.");
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "系統錯誤：未正確初始化權限檢查服務",
                        errorCode = "SERVICE_NOT_INITIALIZED"
                    });
                }

                var loginContext = GetLoginContext();
                if (loginContext == null)
                {
                    _nLogger.Error("GetPageInitPermissions Error: GetLoginContext returned null");
                    return StatusCode(401, new
                    {
                        success = false,
                        message = "無法取得登入使用者資訊",
                        errorCode = "UNAUTHORIZED"
                    });
                }

                var loginUserId = loginContext.UserId;
                var loginBranchCode = loginContext.BranchCode;

                var permissions = new Dictionary<string, bool>();

                foreach (var functionId in functionIds)
                {
                    if (string.IsNullOrEmpty(functionId))
                    {
                        permissions[functionId ?? ""] = true;
                    }
                    else
                    {
                        var hasPermission = await _commonService.CheckFunctionPermission(functionId, loginUserId, loginBranchCode);
                        permissions[functionId] = hasPermission;
                    }
                }

                // 使用標準 API 回傳格式
                return Ok(new
                {
                    success = true,
                    message = "Success",
                    data = permissions
                });
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, $"GetPageInitPermissions Error");
                throw;
            }
        }

        #endregion

        #region 操作權限檢查（對應 VB.NET CheckPermissionByFuncID）

        /// <summary>
        /// 功能權限檢查（對應 VB.NET 的 CheckPermissionByFuncID）
        /// </summary>
        /// <param name="functionId">功能代碼</param>
        /// <param name="logoutMessage">自訂錯誤訊息（選填）</param>
        /// <returns>如果無權限回傳HTTP 403 IActionResult，有權限回傳null</returns>
        /// <remarks>
        /// 檢查當前登入使用者是否擁有指定功能的權限
        /// - 若functionId為空或null，視為不需特定權限，直接通過
        /// - 若無權限，回傳HTTP 403 Forbidden
        /// - 若有權限，回傳null表示檢查通過
        /// </remarks>
        protected async Task<IActionResult> CheckFunctionPermission(string? functionId, string? logoutMessage = null)
        {
            if (string.IsNullOrWhiteSpace(functionId))
            {
                return null; // null/empty = 不需特定權限
            }

            // 檢查 _commonService 是否為 null
            if (_commonService == null)
            {
                _nLogger.Error("CheckFunctionPermission Error: _commonService is null. Please ensure IIAMCommonService is injected in the controller constructor.");
                return StatusCode(500, new
                {
                    success = false,
                    message = "系統錯誤：未正確初始化權限檢查服務",
                    errorCode = "SERVICE_NOT_INITIALIZED"
                });
            }

            var loginContext = GetLoginContext();
            if (loginContext == null)
            {
                _nLogger.Error("CheckFunctionPermission Error: GetLoginContext returned null");
                return StatusCode(401, new
                {
                    success = false,
                    message = "無法取得登入使用者資訊",
                    errorCode = "UNAUTHORIZED"
                });
            }

            var loginUserId = loginContext.UserId;
            var loginBranchCode = loginContext.BranchCode;

            var canTrust = await _commonService.CheckFunctionPermission(functionId, loginUserId, loginBranchCode);
            if (!canTrust)
            {
                var errorMessage = !string.IsNullOrEmpty(logoutMessage)
                    ? logoutMessage
                    : "無權限存取功能或作業，強制登出。";

                _nLogger.Warn($"Permission denied - UserId: {loginUserId}, FunctionId: {functionId}");

                // 使用標準 API 回傳格式
                return StatusCode(403, new
                {
                    success = false,
                    message = errorMessage,
                    errorCode = "FORBIDDEN",
                });
            }

            return null; // 通過檢查
        }

        #endregion
    }
}