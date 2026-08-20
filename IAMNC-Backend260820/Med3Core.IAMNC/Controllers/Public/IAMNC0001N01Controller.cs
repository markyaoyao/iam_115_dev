using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Security.Authentication;

namespace Med3Core.IAMNC.Controllers.Public
{
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/")]
    public class IAMNC0001N01Controller : BaseApiController
    {
        private readonly IMenuService _service;
        private static readonly ActivitySource _activitySource = new("IAMNC0001N01Controller");
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public class TargetApiRequest 
        {
            [System.Text.Json.Serialization.JsonPropertyName("branchCode")]
            public string BranchCode { get; set; } = string.Empty;
        }

        public IAMNC0001N01Controller(IMenuService service, ILogger<BaseApiController> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory) : base(logger)
        {
            _service = service;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// 生成menutree
        /// </summary>
        /// <returns></returns>
        [HttpGet("menu")]
        public async Task<IActionResult> GetMenuTree()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC0001-GetMenuTree");
            using (NLogHelper.Log_PushCaseScope("IAMNC0001-GetMenuTree"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetUserMenuTree(loginContext);

                    if (result != null)
                    {
                        return Ok(result);
                    }

                    return BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢系統資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        /// <summary>
        /// 此為測試使用
        /// </summary>
        /// <returns></returns>        
        [HttpPost("IAMNC4100")]
        public async Task<IActionResult> CallExternalApi()
        {

            var handler = new HttpClientHandler
            {

                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; }

            };


            using (var client = new HttpClient(handler))
            {

                // 1.U
                string apiurl = "https://med3appdev.intra.nhi.gov.tw/iamnc4100/api/IANNC0000N01/OrganizationList";
               

                // 2. 準備你要送過去的 Body 資料
                var requestBody = new TargetApiRequest
                {
                    BranchCode = "1"
                };

                try
                {
                    // 3. 發送 POST 請求
                    // PostAsJsonAsync 會自動將物件序列化為 JSON，並自動加上 Content-Type: application/json
                    HttpResponseMessage response = await client.PostAsJsonAsync(apiurl, requestBody);

                    // 4. 檢查狀態碼是否成功 (200~299)
                    if (response.IsSuccessStatusCode)
                    {
                        // 假設對方回傳的是字串，或是你可以用 ReadFromJsonAsync<T>() 轉成特定物件
                        string responseData = await response.Content.ReadAsStringAsync();
                        return Ok(new { message = "呼叫成功", data = responseData });
                    }
                    else
                    {
                        return StatusCode((int)response.StatusCode, $"對方 API 回傳錯誤: {response.ReasonPhrase}");
                    }
                }
                catch (HttpRequestException ex)
                {
                    // 處理網路連線異常
                    return StatusCode(500, $"網路連線異常: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    // 處理 Timeout 逾時
                    return StatusCode(508, $"呼叫對方 API 超時: {ex.Message}");
                }
            }
        }

    }
}
