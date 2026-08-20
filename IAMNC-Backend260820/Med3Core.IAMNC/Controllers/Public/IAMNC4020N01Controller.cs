using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC4020N01 作業畫面使用規定說明設定
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者帳號申請恢復使用申請的相關API請求，包含：
    /// 1. 使用者與主管資訊驗證
    /// 2. 角色與權限查詢
    /// 3. 申請單的新增、修改、查詢與刪除
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC4020N01Controller: BaseApiController
    {
        private readonly IIAMNC4020Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC4020N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC4020N01Controller(IIAMCommonService commonService, IIAMNC4020Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 取得醫療子系統列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetSystemCodeList")]
        public async Task<IActionResult> GetSystemCodeList()
        {
            using (var activity = _activitySource.StartActivity("API-GetSystemCodeList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetSystemCodeList"))
                {
                    var result = await _service.GetSystemCodeList();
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
        /// 取得作業畫面代碼列表
        /// </summary>
        /// <param name="syscode">系統代號</param>
        /// <returns></returns>
        [HttpGet("GetProcCodeList")]
        public async Task<IActionResult> GetProcCodeList([FromQuery]string systemCode)
        {
            using (var activity = _activitySource.StartActivity("API-GetProcCodeList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetProcCodeList"))
                {
                    var result = await _service.GetProcCodeList(systemCode);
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
        /// 查詢作業畫面使用規定說明設定清單
        /// </summary>
        /// <param name="systemCode">系統代號</param>
        /// <param name="procCode">作業畫面代碼</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("GetProcDescList")]
        public async Task<IActionResult> GetProcDescList([FromQuery] string systemCode, string? procCode, int pageIndex, int pageSize)
        {
            using (var activity = _activitySource.StartActivity("API-GetProcDescList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetProcDescList"))
                {
                    var result = await _service.GetProcDescList(systemCode, procCode, pageIndex, pageSize);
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
        /// 新增作業畫面使用規定說明設定
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("InsertProcDesciInfo")]
        public async Task<IActionResult> InsertProcDesciInfo([FromForm] ProcDescQuery req)
        {
            using (var activity = _activitySource.StartActivity("API-InsertProcDesciInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("InsertProcDesciInfo"))
                {
                    var result = await _service.InsertProcDesciInfo(req);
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
        /// 更新作業畫面使用規定說明設定
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("UpdateProcDesciInfo")]
        public async Task<IActionResult> UpdateProcDesciInfo([FromForm] ProcDescQuery req)
        {
            using (var activity = _activitySource.StartActivity("API-UpdateProcDesciInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("UpdateProcDesciInfo"))
                {
                    var result = await _service.UpdateProcDesciInfo(req);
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
        /// 刪除作業畫面使用規定說明設定
        /// </summary>
        /// <param name="query">系統代號與作業畫面代碼</param>
        /// <returns></returns>
        [HttpDelete("DeleteProcDesciInfo")]
        //[Route("/{systemCode}/{procCode}")]
        public async Task<IActionResult> DeleteProcDesciInfo([FromBody] DeleteProcDesciInfoEntity query)
        {
            using (var activity = _activitySource.StartActivity("API-DeleteProcDesciInfo"))
            {
                using (NLogHelper.Log_PushCaseScope("DeleteProcDesciInfo"))
                {
                    var result = await _service.DeleteProcDesciInfo(query.systemCode, query.procCode);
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
