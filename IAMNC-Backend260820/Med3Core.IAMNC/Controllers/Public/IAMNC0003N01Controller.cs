using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1031N01 角色功能權限配發資料庫存取層
    /// </summary>
    /// <remarks>
    /// 此Repository負責處理角色功能權限配發相關的資料庫操作，包含：
    /// 1. 角色資料查詢
    /// 2. 功能權限查詢
    /// 3. 角色功能關聯的查詢、新增、刪除
    /// 4. 權限配發相關驗證
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC0003N01Controller : BaseApiController
    {
        private readonly IIAMNC0003Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC0003N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC0003N01Controller(IIAMCommonService commonService, IIAMNC0003Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetBullientData")]
        public async Task<IActionResult> GetBullientData([FromBody] BullientDataQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetBullientData"))
            {
                using (NLogHelper.Log_PushCaseScope("GetBullientData"))
                {
                    var result = await _service.GetBullientData(query);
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
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetPopNotificationsData")]
        public async Task<IActionResult> GetPopNotificationsData([FromBody] PopNotificationsQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-GetPopNotificationsData"))
            {
                using (NLogHelper.Log_PushCaseScope("GetPopNotificationsData"))
                {
                    var result = await _service.GetPopNotificationsData(query);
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
        /// 
        /// </summary>
        /// <param name="attSeq"></param>
        /// <returns></returns>
        [HttpPost("DownloadFile")]
        public async Task<IActionResult> DownloadFile([FromBody] DownloadFileQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-DownloadFile"))
            {
                using (NLogHelper.Log_PushCaseScope("DownloadFile"))
                {
                    var result = await _service.DownloadFile(query);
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
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("UpdatePopNotifications")]
        public async Task<IActionResult> UpdatePopNotifications([FromBody] UpdatePopNotificationsQuery query)
        {
            using (var activity = _activitySource.StartActivity("API-UpdatePopNotifications"))
            {
                using (NLogHelper.Log_PushCaseScope("UpdatePopNotifications"))
                {
                    var result = await _service.UpdatePopNotifications(query);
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
