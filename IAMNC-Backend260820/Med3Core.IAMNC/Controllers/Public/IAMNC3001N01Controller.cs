using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC3001;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{

    /// <summary>
    /// IAMNC3001N01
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
    public class IAMNC3001N01Controller: BaseApiController
    {
        private readonly IIAMNC3001Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC30001N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC3001N01Controller(IIAMCommonService commonService, IIAMNC3001Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        #region 初始化
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        [HttpPost("InitData")]
        public async Task<IActionResult> InitData([FromBody] LoginContext loginContext)
        {
            using (var activity = _activitySource.StartActivity("API-InitData"))
            {
                using (NLogHelper.Log_PushCaseScope("InitData"))
                {
                    var result = await _service.InitData(loginContext);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }
        #endregion

        /// <summary>
        /// 取得組織單位
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetMgrOuIDList")]
        public async Task<IActionResult> GetMgrOuIDList([FromBody] SelMgrOuIdEntity query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI3001-GetMgrOuIDList");
            using (NLogHelper.Log_PushCaseScope("IAMI3001-GetMgrOuIDList"))
            {
                try
                {
                    var result = await _service.GetMgrOuIDList(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得組織單位失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 依表單產製批次號欄位選項重新讀取變更s.表單產製日期欄位顯示資料
        /// </summary>
        /// <param name="branchCode">產製批次號</param>
        /// <returns></returns>
        [HttpGet("GetApplyNoDate/{branchCode}")]
        public async Task<IActionResult> GetApplyNoDate(string branchCode)
        {
            using (var activity = _activitySource.StartActivity("API-GetPermissionReviewDetail"))
            {
                using (NLogHelper.Log_PushCaseScope("GetPermissionReviewDetail"))
                {
                    var result = await _service.GetApplyNoDate(branchCode);
                    return Ok(result);
                }
            }
        }

        /// <summary>
        /// 查詢清單
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetPermissionReviewCasesList")]
        public async Task<IActionResult> GetPermissionReviewCasesList([FromBody] PermissionReviewCasesEntity query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI3001-GetPermissionReviewCasesList");
            using (NLogHelper.Log_PushCaseScope("IAMI3001-GetPermissionReviewCasesList"))
            {
                try
                {
                    var result = await _service.GetPermissionReviewCasesList(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 定期權限確認審查確認(單筆)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetPermissionReviewCasesForOne")]
        public async Task<IActionResult> GetPermissionReviewCasesForOne([FromBody] GetPermissionReviewCasesForOneEntity query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI3001-GetPermissionReviewCasesForOne");
            using (NLogHelper.Log_PushCaseScope("IAMI3001-GetPermissionReviewCasesForOne"))
            {
                try
                {
                    var result = await _service.GetPermissionReviewCasesForOne(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "定期權限確認審查確認(單筆)失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>  
        /// 更新s01
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("SubmitOK")]
        public async Task<IActionResult> SubmitOK([FromBody] List<SubmitOKEntity> query)
        {
            using (var activity = _activitySource.StartActivity("API-SubmitOK"))
            {
                using (NLogHelper.Log_PushCaseScope("SubmitOK"))
                {
                    var result = await _service.SubmitOK(query);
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
        /// 更新s02
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("SubmitDecide")]
        public async Task<IActionResult> SubmitDecide([FromBody] SubmitDecideEntity query)
        {
            using (var activity = _activitySource.StartActivity("API-SubmitDecide"))
            {
                using (NLogHelper.Log_PushCaseScope("SubmitDecide"))
                {
                    var result = await _service.SubmitDecide(query);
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
