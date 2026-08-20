using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2030N01 使用者帳號新增異動申請作業
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者角色授權申請的相關API請求，包含：
    /// 1. 使用者與主管資訊驗證
    /// 2. 角色與權限查詢
    /// 3. 申請單的新增、修改、查詢與刪除
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]")]
    public class IAMNC2030N01Controller : BaseApiController
    {
        //private readonly IIAMNC2030Service _service;
        private readonly IIAMNC2031Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC2030N01Controller(IIAMCommonService commonService, IIAMNC2031Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        /// <summary>
        /// 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
        /// </summary>
        /// <param name="query"></param>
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

        /// <summary>
        /// 取得片語列表
        /// </summary>
        /// <param name="applyType">申請類型</param>
        /// <returns>符合申請類型的片語選項清單</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選出所有符合條件的片語
        /// </remarks>
        [HttpGet("GetPhraseList")]
        public async Task<IActionResult> GetPhraseList([FromQuery] string applyType)
        {
            using (var activity = _activitySource.StartActivity("API-GetPhraseList"))
            {
                using (NLogHelper.Log_PushCaseScope("GetPhraseList"))
                {
                    var result = await _service.GetPhraseList(applyType);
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
        /// 查詢使用者帳號新增異動申請作業資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetUserAccountChangeApplication")]
        public async Task<IActionResult> GetUserAccountChangeApplication([FromBody] UserAccountChangeApplyQuery data)
        {
            using (var activity = _activitySource.StartActivity("API-GetUserAccountChangeApplication"))
            {
                using (NLogHelper.Log_PushCaseScope("GetUserAccountChangeApplication"))
                {
                    var result = await _service.GetUserAccountChangeApplication(data);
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
        /// 確認使用者是否存在
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="branchCode">分區別</param>
        /// <returns></returns>
        [HttpGet("CheckUserIdExist/{userId}")]
        public async Task<IActionResult> CheckUserIdExist([FromRoute] string userId)
        {
            using (var activity = _activitySource.StartActivity("API-CheckUserIdExist"))
            {
                using (NLogHelper.Log_PushCaseScope("CheckUserIdExist"))
                {
                    var result = await _service.CheckUserIdExist(userId);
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
        /// 提交使用者帳號新增異動申請作業
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("SubmitAccountChangeApplicationReqest")]
        public async Task<IActionResult> SubmitAccountChangeApplicationReqest([FromBody] UserAccountChangeApplyInsertDto query)
        {
            using (var activity = _activitySource.StartActivity("API-SummitUserAccountChangeApplicationReqest"))
            {
                using (NLogHelper.Log_PushCaseScope("SummitUserAccountChangeApplicationReqest"))
                {
                    if (query.UserDetailList == null || query.UserDetailList.Count == 0)
                    {
                        ModelState.AddModelError("Message", "未輸入使用者帳號資料");
                        return BadRequest(ModelState);
                    }

                    if (string.IsNullOrEmpty(query.UserDetailList[0].UserId))
                    {
                        ModelState.AddModelError("Message", "未選擇使用者代號/名稱");
                        return BadRequest(ModelState);
                    }

                    if (string.IsNullOrEmpty(query.UserDetailList[0].OuId))
                    {
                        ModelState.AddModelError("Message", "未選擇隸屬組織單位");
                        return BadRequest(ModelState);
                    }

                    if (string.IsNullOrEmpty(query.UserDetailList[0].UserKind))
                    {
                        ModelState.AddModelError("Message", "未選擇使用者身分別");
                        return BadRequest(ModelState);
                    }
                    /*
                    if (string.IsNullOrEmpty(query.ApplyDesc))
                    {
                        ModelState.AddModelError("Message", "未輸入申請原因說明");
                        return BadRequest(ModelState);
                    }
                    */
                    /*
                    if (string.IsNullOrEmpty(query.SDate) || string.IsNullOrEmpty(query.EDate))
                    {
                        ModelState.AddModelError("Message", "未輸入帳號有效期間");
                        return BadRequest(ModelState);
                    }
                    */
                    if (string.IsNullOrEmpty(query.UserDetailList[0].WListMark) && (query.UserDetailList[0].WListMark=="Y"))
                    {
                        if (string.IsNullOrEmpty(query.UserDetailList[0].WListSDate) || string.IsNullOrEmpty(query.UserDetailList[0].WListEDate))
                        {
                            ModelState.AddModelError("Message", "未輸入白名單帳號有效期間");
                            return BadRequest(ModelState);
                        }
                    }
                    
                    var result = await _service.SummitUserAccountChangeApplicationReqest(query);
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
        /// 刪除使用者帳號新增異動申請作業
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpDelete("DeleteUserAccountChangeApplication/{applyNo}")]
        public async Task<IActionResult> DeleteUserAccountChangeApplication([FromRoute] string applyNo)
        {
            using (var activity = _activitySource.StartActivity("API-DeleteUserAccountChangeApplication"))
            {
                using (NLogHelper.Log_PushCaseScope("DeleteUserAccountChangeApplication"))
                {
                    var checkResult = await _commonService.CheckApplicationDeletable(applyNo);

                    if (!checkResult.CanDelete)
                    {
                        return BadRequest(checkResult.ErrorMsg);
                    }

                    var result = await _service.DeleteUserAccountChangeApplication(applyNo);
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
