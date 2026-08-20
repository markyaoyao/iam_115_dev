using Med3Core.JweUi.Common.Business.Interfaces;
using NLog;

namespace Med3Core.IAMNC.Infrastructure.Middleware
{
    /// <summary>
    /// 
    /// </summary>
    public class TokenExpiryCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Logger _logger;

        // 不需要檢查存活時間的路徑（使用小寫比對，支援大小寫不敏感）
        // 注意：Controller 路徑是 [Route("api/[Controller]")]，會產生 /api/IAMNC4001/...
        private static readonly HashSet<string> ExcludedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "/login",
            "/Logout",
            "/swagger",
            "/swagger/index.html",
            "/swagger/v1/swagger.json"
        };

        public TokenExpiryCheckMiddleware(RequestDelegate next)
        {
            _next = next;
            _logger = LogManager.GetCurrentClassLogger();
        }


        /// <summary>
        /// Processes an HTTP request by validating the Bearer token's existence and expiry via Redis.
        /// Requests targeting excluded paths (e.g. login, logout, Swagger) bypass token validation.
        /// If the token is expired or missing, a 401 Unauthorized response is returned immediately.
        /// If the token is valid, its expiry is extended before passing the request to the next middleware.
        /// </summary>
        /// <param name="context">The <see cref="HttpContext"/> for the current HTTP request.</param>
        /// <param name="redisTokenService">The Redis token service injected via method injection.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous middleware operation.</returns>
        public async Task InvokeAsync(HttpContext context, IRedisTokenService redisTokenService)
        {
            var path = context.Request.Path.Value ?? "";
            try
            {
                // 檢查是否為排除的路徑（移除查詢字串，轉為小寫比對）
                // 移除查詢字串並轉為小寫
                var pathWithoutQuery = path.Split('?')[0].ToLower();
                if (ExcludedPaths.Contains(pathWithoutQuery) ||
                    ExcludedPaths.Any(excluded => pathWithoutQuery.StartsWith(excluded, StringComparison.OrdinalIgnoreCase)))
                {
                    await _next(context);
                    return;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Middleware 路徑檢查時發生錯誤: {ex.Message}");
                // 發生錯誤時繼續處理，避免阻擋請求
                await _next(context);
                return;
            }
            // 從 Authorization header 取得 keyId
            var authorization = context.Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                // 如果沒有 Authorization header，繼續處理（可能是匿名請求）
                await _next(context);
                return;
            }
            var keyId = authorization.Substring("Bearer ".Length).Trim();
            if (string.IsNullOrEmpty(keyId))
            {
                await _next(context);
                return;
            }
            try
            {
                // 檢查 Token 是否存在及是否過期
                var tokenInfo = redisTokenService.GetTokenInfoIAM(keyId);
                // 如果回傳 "false" 表示 Token 不存在或已過期
                if (tokenInfo is string strResult && strResult == "false")
                {
                    _logger.Warn($"Token 已過期或不存在: {keyId}, Path: {path}");
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    var response = new
                    {
                        rtnCode = "B4001016",
                        rtnMsg = "loginOut",
                        data = (object?)null
                    };
                    await context.Response.WriteAsJsonAsync(response);
                    return;
                }
                // 如果 Token 存在且未過期，延長存活時間
                if (tokenInfo is Dictionary<string, object>)
                {
                    var extendResult = redisTokenService.ExtendTokenExpiry(keyId);
                    if (extendResult == "0")
                    {
                        _logger.Debug($"Token 存活時間已更新: {keyId}");
                    }
                    else if (extendResult == "2")
                    {
                        // 雖然 GetTokenInfoIWP 說存在，但 ExtendTokenExpiry 說已過期
                        _logger.Warn($"Token 延長失敗，已過期: {keyId}");
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        var response = new
                        {
                            rtnCode = "B4001016",
                            rtnMsg = "loginOut",
                            data = (object?)null
                        };
                        await context.Response.WriteAsJsonAsync(response);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"檢查 Token 存活時間時發生錯誤: {keyId}");
                // 發生錯誤時，繼續處理請求（避免因為 Redis 問題導致所有請求失敗）
            }
            await _next(context);
        }
    }
}
