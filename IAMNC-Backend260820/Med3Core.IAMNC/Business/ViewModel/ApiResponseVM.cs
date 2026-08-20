using Med3Core.IAMNC.Business.Models.Common;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.ViewModel
{
    public class ApiResponseVM<T>
    {
        /// <summary>
        /// 版本控制配置  
        /// ENABLE_API_VERSION=TRUE    版本號會顯示在回應中，前端可用於驗證 API 版本相容性
        /// ENABLE_API_TIMESTAMP=TRUE  回應時間戳記會顯示在回應中，格式為 ISO 8601   
        /// </summary>
        private static readonly bool _enableApiVersion = 
            Environment.GetEnvironmentVariable("ENABLE_API_VERSION")?.ToUpper() == "TRUE";
        
        // 直接設定為 true，如果環境變數明確設定為 FALSE 才停用
        private static readonly bool _enableTimestamp = 
            Environment.GetEnvironmentVariable("ENABLE_API_TIMESTAMP")?.ToUpper() != "FALSE";
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public T? Data { get; set; }

        /// <summary>
        /// 錯誤代碼（失敗時使用，用於前端區分錯誤類型）
        /// </summary>
        [JsonPropertyName("errorCode")]
        public string? ErrorCode { get; set; }

        /// <summary>
        /// 驗證錯誤明細（DataAnnotations 驗證失敗時使用）
        /// </summary>
        [JsonPropertyName("errors")]
        public Dictionary<string, string[]>? Errors { get; set; }

        /// <summary>
        /// API 版本號（用於前端驗證 API 版本相容性）
        /// 需設定環境變數 ENABLE_API_VERSION=TRUE 才會顯示
        /// </summary>
        [JsonPropertyName("apiVersion")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ApiVersion { get; set; }

        /// <summary>
        /// 回應時間戳記（ISO 8601 格式）
        /// 需設定環境變數 ENABLE_API_TIMESTAMP=TRUE 才會顯示
        /// </summary>
        [JsonPropertyName("timestamp")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Timestamp { get; set; }

        /// <summary>
        /// 成功響應
        /// </summary>
        public static ApiResponseVM<T> Ok(string message, T? data = default, string? apiVersion = null)
            => new ApiResponseVM<T> 
            { 
                Success = true, 
                Message = message, 
                Data = data,
                ApiVersion = _enableApiVersion ? (apiVersion ?? "1.0") : null,
                Timestamp = _enableTimestamp ? DateTime.UtcNow.ToString("O") : null
            };

        /// <summary>
        /// 失敗響應（帶錯誤代碼和可選的數據）
        /// </summary>
        public static ApiResponseVM<T> Fail(string message, T? data = default, string? errorCode = null, string? apiVersion = null)
            => new ApiResponseVM<T> 
            { 
                Success = false, 
                Message = message, 
                Data = data, 
                ErrorCode = errorCode,
                ApiVersion = _enableApiVersion ? (apiVersion ?? "1.0") : null,
                Timestamp = _enableTimestamp ? DateTime.UtcNow.ToString("O") : null
            };

        /// <summary>
        /// 驗證失敗響應（簡單的驗證錯誤訊息）
        /// </summary>
        public static ApiResponseVM<T> ValidationFail(string message, string? errorCode = null, string? apiVersion = null)
            => new ApiResponseVM<T>
            {
                Success = false,
                Message = message,
                ErrorCode = errorCode ?? ErrorCodes.VALIDATION_ERROR,
                ApiVersion = _enableApiVersion ? (apiVersion ?? "1.0") : null,
                Timestamp = _enableTimestamp ? DateTime.UtcNow.ToString("O") : null
            };

        /// <summary>
        /// 找不到對應的功能 (錯誤情況)
        /// </summary>
        public static ApiResponseVM<T> NotFound(string message, string? apiVersion = null)
            => new ApiResponseVM<T> 
            { 
                Success = false, 
                Message = message, 
                ErrorCode = ErrorCodes.VALIDATION_ERROR,
                ApiVersion = _enableApiVersion ? (apiVersion ?? "1.0") : null,
                Timestamp = _enableTimestamp ? DateTime.UtcNow.ToString("O") : null
            };

        ///// <summary>
        ///// 驗證錯誤響應（DataAnnotations 驗證失敗，含詳細錯誤明細）
        ///// </summary>
        //public static ApiResponseVM<T> ValidationFail(string message, Dictionary<string, string[]> errors, string? errorCode = null)
        //    => new ApiResponseVM<T>
        //    {
        //        Success = false,
        //        Message = message,
        //        Errors = errors,
        //        ErrorCode = ErrorCodes.VALIDATION_ERROR
        //    };
    }

    /// <summary>
    /// 無資料的響應
    /// </summary>
    public class ApiResponseVM : ApiResponseVM<object>
    {
    }
}