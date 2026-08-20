using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC4010N01 作業畫面使用規定說明設定控制器
    /// </summary>
    /// <remarks>
    /// 此控制器提供與「作業畫面使用規定說明」相關的公開 API：
    /// - 取得系統列表
    /// - 取得公告清單與單筆公告
    /// - 新增、更新與刪除公告事項
    /// 
    /// 控制器會使用 IIAMNC4010Service 執行實際的業務邏輯，並透過 BaseApiController 提供共用功能（例如共用服務與日誌）。
    /// 所有方法均會在失敗時回傳 BadRequest(ModelState) 並在成功時回傳 Ok(result)。
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC4010N01Controller: BaseApiController
    {
        private readonly IIAMNC4010Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC4010N01Controller");

        /// <summary>
        /// 建構式，注入共用服務、IAMNC4010 業務服務與日誌記錄器
        /// </summary>
        /// <param name="commonService">IIAMCommonService：共用 IAM 相關服務</param>
        /// <param name="service">IIAMNC4010Service：處理公告與系統清單的業務邏輯</param>
        /// <param name="logger">ILogger&lt;BaseApiController&gt;：日誌記錄</param>
        public IAMNC4010N01Controller(IIAMCommonService commonService, IIAMNC4010Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 取得系統列表
        /// </summary>
        /// <remarks>
        /// 呼叫 IIAMNC4010Service.GetSystemList 以取得系統清單。
        /// 回傳範例：
        /// - 成功：200 OK 與包含資料的結果物件
        /// - 失敗：400 Bad Request 與 ModelState（含錯誤訊息）
        /// </remarks>
        /// <returns>ActionResult 包含服務回應物件</returns>
        [HttpGet("GetSystemList")]
        public async Task<IActionResult> GetSystemList()
        {
            using (var activity = _activitySource.StartActivity("API-GetSystemList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetSystemList"))
                {
                    var result = await _service.GetSystemList();
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 讀取公告清單（分頁或搜尋條件由 BulletinQuery 定義）
        /// </summary>
        /// <param name="query">BulletinQuery：包含查詢條件（例如分頁、關鍵字、系統代碼等）</param>
        /// <remarks>
        /// 使用 POST 的原因通常是傳遞複雜查詢條件或搜尋物件。
        /// 回傳 200 表示成功並包含查詢結果，失敗則回傳 400 並附上錯誤訊息。
        /// </remarks>
        /// <returns>ActionResult 包含公告清單的服務回應</returns>
        [HttpPost("GetBulletinsList")]
        public async Task<IActionResult> GetBulletinsList([FromBody] BulletinQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetBulletinsList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetBulletinsList"))
                {
                    var result = await _service.GetBulletinsList(query);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 讀取單筆公告
        /// </summary>
        /// <param name="msgseq">公告序號（字串）</param>
        /// <remarks>
        /// 透過查詢參數傳入公告序號以取得單筆公告明細。
        /// 成功回傳 200 與該公告資料，失敗回傳 400 並附上錯誤訊息。
        /// </remarks>
        /// <returns>ActionResult 包含單筆公告的服務回應</returns>
        [HttpGet("GetBulletins")]
        public async Task<IActionResult> GetBulletins([FromQuery] string msgseq)
        {
            using (var activity = _activitySource.StartActivity("API-GetBulletins"))
            {
                using (NLogHelper.Log_PushCaseScope("GetBulletins"))
                {
                    var result = await _service.GetBulletins(msgseq);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>  
        /// 新增公告事項
        /// </summary>  
        /// <param name="query">BulletinInsertEntity：包含公告標題、內容、有效期間及相關檔案等表單資料</param>
        /// <remarks>
        /// 接受 multipart/form-data（使用 [FromForm]）以便上傳檔案與其他欄位。
        /// 新增成功回傳 200，失敗回傳 400 並附上錯誤訊息。
        /// </remarks>
        /// <returns>ActionResult 包含新增結果的服務回應</returns>  
        [HttpPost("InsertBulletiInfo")]
        public async Task<IActionResult> InsertBulletiInfo([FromForm] BulletinInsertEntity query)
        {
            using (var activity = _activitySource.StartActivity("API-InsertBulletiInfoAsync"))
            {
                using (NLogHelper.Log_PushCaseScope("InsertBulletiInfoAsync"))
                {
                    var result = await _service.InsertBulletiInfoAsync(query);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>  
        /// 更新公告事項
        /// </summary>  
        /// <param name="query">BulletinUpdateEntity：包含要更新的公告序號以及要修改的欄位</param>
        /// <remarks>
        /// 使用 [FromForm] 支援檔案更新與其他表單欄位。
        /// 更新成功回傳 200，失敗回傳 400 並附上錯誤訊息。
        /// </remarks>
        /// <returns>ActionResult 包含更新結果的服務回應</returns>  
        [HttpPost("UpdateBulletiInfo")]
        public async Task<IActionResult> UpdateBulletiInfo([FromForm] BulletinUpdateEntity query)
        {
            using (var activity = _activitySource.StartActivity("API-UpdateBulletiInfoAsync"))
            {
                using (NLogHelper.Log_PushCaseScope("UpdateBulletiInfoAsync"))
                {
                    var result = await _service.UpdateBulletiInfoAsync(query);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 刪除公告事項
        /// </summary>
        /// <param name="msgseq">公告序號（路由參數）</param>
        /// <remarks>
        /// 刪除指定序號的公告。成功回傳 200，失敗回傳 400 並附上錯誤訊息。
        /// </remarks>
        /// <returns>ActionResult 包含刪除結果的服務回應</returns>
        [HttpDelete("DeleteBulletiInfo/{msgseq}")]
        public async Task<IActionResult> DeleteBulletiInfo([FromRoute] string msgseq)
        {
            using (var activity = _activitySource.StartActivity("API-DeleteBulletiInfoAsync"))
            {
                using (NLogHelper.Log_PushCaseScope("DeleteBulletiInfoAsync"))
                {
                    var result = await _service.DeleteBulletiInfoAsync(msgseq);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }
    }
}
