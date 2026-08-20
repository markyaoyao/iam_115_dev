using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2050N01 使用者帳號申請恢復使用申請作業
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
    public class IAMNC2060N01Controller : BaseApiController
    {
        private readonly IIAMNC2060Service _service;
        // 移除重複的欄位，使用父類別的 _commonService
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2020服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC2060N01Controller(IIAMCommonService commonService, IIAMNC2060Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }

        #region 初始化與基礎資料
        /// <summary>
        /// 使用者資訊
        /// </summary>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        [HttpPost("InitData")]
        public async Task<IActionResult> InitData()
        {
            using (var activity = _activitySource.StartActivity("API-InitData"))
            {
                using (NLogHelper.Log_PushCaseScope("InitData"))
                {
                    var loginContext = GetLoginContext();
                    loginContext.UserId = "B110700";
                    loginContext.BranchCode = "1";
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
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("GetUsersOfSameUnitByUnit")]
        public async Task<IActionResult> GetUsersOfSameUnitByUnit([FromBody] GetUserInfo query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-GetRoleUsersMapping");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-GetRoleUsersMapping"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetUsersOfSameUnitByUnit(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢使用者同單位人員列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        ///// <summary>
        ///// 取得已選取使用者列表
        ///// </summary>
        ///// <param name="applyNo">申請單號</param>
        ///// <returns></returns>
        //[HttpGet("GetSelectedUserList")]
        //public async Task<IActionResult> GetSelectedUserList([FromQuery] string applyNo)
        //{
        //    using var activity = _activitySource.StartActivity("API-IAMI2060-GetSelectedUserList");
        //    using (NLogHelper.Log_PushCaseScope("IAMI2060-GetSelectedUserList"))
        //    {
        //        try
        //        {
        //            var result = await _service.GetSelectedUserList(applyNo);
        //            return result.Success ? Ok(result) : BadRequest(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //            _nLogger.Error(ex, "查詢已選取使用者列表失敗");
        //            return StatusCode(500, "系統錯誤，請稍後再試");
        //        }
        //    }
        //}

        ///// <summary>
        ///// 查詢使用者帳號申請恢復使用申請清單
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>
        //[HttpPost("GetUserAccountRecoveryApplication")]
        //public async Task<IActionResult> GetUserAccountRecoveryApplication([FromBody] UserAccountRecoveryApplicationQuery data)
        //{
        //    using (var activity = _activitySource.StartActivity("API-GetUserAccountRecoveryApplication"))
        //    {
        //        using (NLogHelper.Log_PushCaseScope("GetUserAccountRecoveryApplication"))
        //        {
        //            var result = await _service.GetUserAccountRecoveryApplication(data);
        //            if (!result.Success)
        //            {
        //                ModelState.AddModelError("Error", result.Message);
        //                return BadRequest(ModelState);
        //            }

        //            return Ok(result);
        //        }
        //    }
        //}

        /// <summary>  
        /// 新增使用者帳號申請恢復使用申請
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("InsertUserAccountRecoveryApplication")]
        public async Task<IActionResult> InsertUserAccountRecoveryApplication([FromBody] ApplyAcctResetApplyInsertDto query)
        {
            using (var activity = _activitySource.StartActivity("API-InsertUserAccountRecoveryApplication"))
            {
                using (NLogHelper.Log_PushCaseScope("InsertUserAccountRecoveryApplication"))
                {
                    if (query.ApplyAcctReset == null)
                    {
                        ModelState.AddModelError("Message", "未輸入使用者帳號資料");
                        return BadRequest(ModelState);
                    }

                    if (query.ApplyAcctReset.UserId == null || query.ApplyAcctReset.UserId.Count() ==0)
                    {
                        ModelState.AddModelError("Message", "未選擇人員");
                        return BadRequest(ModelState);
                    }

                    if (query.ApplyAcctReset.UnLock != "Y" && query.ApplyAcctReset.ExtAccount != "Y" && query.ApplyAcctReset.ExtLogin != "Y")
                    {
                        ModelState.AddModelError("Message", "未選擇申請項目");
                        return BadRequest(ModelState);
                    }

                    if (query.ApplyAcctReset.ExtAccount == "Y" && (string.IsNullOrEmpty(query.ApplyAcctReset.ValidSDate) || string.IsNullOrEmpty(query.ApplyAcctReset.ValidEDate)))
                    {
                        ModelState.AddModelError("Message", "未輸入帳號使用期限");
                        return BadRequest(ModelState);
                    }

                    if ( query.ApplyAcctReset.ExtLogin == "Y" && (string.IsNullOrEmpty(query.ApplyAcctReset.LoginSDate) || string.IsNullOrEmpty(query.ApplyAcctReset.LoginEDate)))
                    {
                        ModelState.AddModelError("Message", "未輸入密碼登入期限");
                        return BadRequest(ModelState);
                    }

                    if (string.IsNullOrEmpty(query.ApplyDesc))
                    {
                        ModelState.AddModelError("Message", "未輸入申請原因說明");
                        return BadRequest(ModelState);
                    }

                    var result = await _service.InsertUserAccountRecoveryApplication(query);
                    if (!result.Success)
                    {
                        ModelState.AddModelError("Error", result.Message);
                        return BadRequest(ModelState);
                    }

                    return Ok(result);
                }
            }
        }

        //// <summary>
        ///// 刪除使用者帳號申請恢復使用申請
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>
        //[HttpDelete("DeleteUserAccountRecoveryApplication/{applyNo}")]
        //public async Task<IActionResult> DeleteUserAccountRecoveryApplication([FromRoute] string applyNo)
        //{
        //    using (var activity = _activitySource.StartActivity("API-DeleteUserAccountRecoveryApplication"))
        //    {
        //        using (NLogHelper.Log_PushCaseScope("DeleteUserAccountRecoveryApplication"))
        //        {
        //            var checkResult = await _commonService.CheckApplicationDeletable(applyNo);

        //            if (!checkResult.CanDelete)
        //            {
        //                return BadRequest(checkResult.ErrorMsg);
        //            }

        //            var result = await _service.DeleteApplyAcctReset(applyNo);
        //            if (!result.Success)
        //            {
        //                ModelState.AddModelError("Error", result.Message);
        //                return BadRequest(ModelState);
        //            }

        //            return Ok(result);
        //        }
        //    }
        //}
    }
}
