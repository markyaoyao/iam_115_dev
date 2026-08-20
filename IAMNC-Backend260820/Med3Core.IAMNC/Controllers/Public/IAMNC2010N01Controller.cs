using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Queries.IAMNC2010;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2010N01 使用者功能權利申請API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者功能權利申請的相關API請求，包含：
    /// 1. 申請單初始化資料查詢
    /// 2. 權責角色清單查詢
    /// 3. 申請單的新增與提交
    /// 4. 申請類別與片語管理
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/customRoleFunction")]
    public class IAMNC2010N01Controller : BaseApiController
    {

        private readonly IIAMNC2010Service _service;
        private readonly IIAMNC1020Service _iAMNC1020Service;
        private static readonly ActivitySource _activitySource = new("IAMNC2010N01Controller");

        /// <summary>
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC2010服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC2010N01Controller(IIAMNC1020Service iAMNC1020Service, IIAMCommonService commonService, IIAMNC2010Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _iAMNC1020Service = iAMNC1020Service;
            _service = service;
        }

        #region 2010S01-Init
        /// <summary>
        /// 取得初始化資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("initData")]
        public async Task<IActionResult> InitData()
        {
            // 確認登入者與其審查者是否在BPM表中
            var permissionCheck = await CheckUserAndManager();
            if (permissionCheck != null) return permissionCheck;

            using var activity = _activitySource.StartActivity("API-InitData");
            using (NLogHelper.Log_PushCaseScope("InitData"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.InitData(loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        /// <summary>
        /// 取得新增申請類別相關資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("applicationType/add")]
        public async Task<IActionResult> RadioButtonAddAction([FromQuery] string systemId, [FromQuery] string applyType)
        {
            using var activity = _activitySource.StartActivity("API-RadioButtonAddAction");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-RadioButtonAddAction"))
            {
                try
                {
                    var result = await _service.RadioButtonAddAction(systemId, applyType);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得新增申請類別相關資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得變更建立角色功能權利定義相關資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("applicationType/remove")]
        public async Task<IActionResult> RadioButtonRemoveAction([FromQuery] string systemId, [FromQuery] string applyType, [FromQuery] string? roleKind, [FromQuery] string submitOuId)
        {
            using var activity = _activitySource.StartActivity("API-RadioButtonRemoveAction");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-RadioButtonRemoveAction"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.RadioButtonRemoveAction(systemId, applyType, roleKind, submitOuId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得變更建立角色功能權利定義相關資料");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        // 取得角色可新增的程式的首層
        [HttpGet("functions/firstFolder")]
        public async Task<IActionResult> GetFirstFolders([FromQuery] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-GetFirstFolders");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-GetFirstFolders"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetFirstFolders(systemId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得變更建立角色功能權利定義相關資料");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// 取得角色可新增的程式
        [HttpPost("availablefunctions")]
        public async Task<IActionResult> GetAvailableFunctions([FromBody] AvailableFunctionsQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetAvailableFunctions");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-GetAvailableFunctions"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetFunctionsByParent(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得角色可新增的程式相關資料");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// 取得已選取的程式代碼按鈕清單
        [HttpPost("selectedFunBtn")]
        public async Task<IActionResult> SelectedFunBtnQuery([FromBody] SelectedFunBtnQuery query)
        {
            using var activity = _activitySource.StartActivity("API-selectedFunBtn");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-selectedFunBtn"))
            {
                try
                {
                    var result = await _service.GetSelectedFunBtn(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得已選取的程式按鈕明細清單");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #region 申請角色按鈕權利相關API 2026-05-14
        /// <summary>
        /// 取得角色申請按鈕權利清單
        /// </summary>
        /// <returns></returns>
        [HttpPost("ButtonReivewQuery")]
        public async Task<IActionResult> ButtonReivewQuery([FromBody] ButtonReviewQuery query)
        {
            using var activity = _activitySource.StartActivity("API-BtnReivewQuery");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-BtnReivewQuery"))
            {
                try
                {
                    var result = await _service.GetButtonReviewInfo(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得已選取的程式按鈕權限清單");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


        /// <summary>
        /// 新增角色申請按鈕權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("ButtonReivewCreate")]
        public async Task<IActionResult> ButtonReivewCreate([FromBody] ButtonReviewDto query)
        {
            using var activity = _activitySource.StartActivity("API-ButtonReivewCreate");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-BtnReivewCreate"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.CreateButtonReviewInfo(query, loginContext);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增角色申請按鈕權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除角色申請按鈕權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("ButtonReivewDelete")]
        public async Task<IActionResult> ButtonReivewDelete([FromBody] ButtonReviewDto query)
        {
            using var activity = _activitySource.StartActivity("API-ButtonReivewDelete");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-BtnReivewDelete"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteButtonReviewInfo(query);

                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除角色申請按鈕權利失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #endregion
        /// <summary>
        /// 取得角色類型清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色類型清單</returns>
        [HttpGet("roleKinds")]
        public async Task<IActionResult> RoleKindsGet([FromQuery] string systemId)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC2010-RoleKindsGet");
            using (NLogHelper.Log_PushCaseScope("IAMNC2010-GetRoleKindList"))
            {
                try
                {
                    var result = await _service.RoleKindGet(systemId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得角色類型清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #region 取得變更建立角色功能權利定義相關資料
        ///// <summary>
        ///// 取得變更建立角色功能權利定義相關資料
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet("role")]
        //public async Task<IActionResult> loadingRoleDetail([FromQuery] string systemId, [FromQuery] string roleKind, [FromQuery] string roleId)
        //{
        //    using var activity = _activitySource.StartActivity("API-loadingRoleDetail");
        //    using (NLogHelper.Log_PushCaseScope("IAMNC2020-loadingRoleDetail"))
        //    {
        //        try
        //        {
        //            var loginContext = GetLoginContext();
        //            var result = await _service.LoadingRoleDetail(systemId, roleKind, roleId, loginContext);
        //            return result.Success ? Ok(result) : BadRequest(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //            _nLogger.Error(ex, "取得變更建立角色功能權利定義相關資料");
        //            return StatusCode(500, "系統錯誤，請稍後再試");
        //        }
        //    }
        //}

        ///// <summary>
        ///// 讀取權責角色清單資料與申請類別
        ///// </summary>
        ///// <param name="systemId">系統代碼</param>
        ///// <param name="roleKind">種類代碼</param>
        ///// <param name="ouId">組室別</param>
        ///// <param name="applyType">申請類別</param>
        ///// <returns></returns>
        //[HttpGet("authorityRolePhrase")]
        //public async Task<IActionResult> GetAuthorizedRolesnPharse([FromQuery] string systemId, string? roleKind, string ouId, string applyType)
        //{
        //    using var activity = _activitySource.StartActivity("API-AuthorityRolenPharse");
        //    using (NLogHelper.Log_PushCaseScope("AuthorityRolenPharse"))
        //    {
        //        try
        //        {
        //            var result = await _service.GetAuthorizedRolesnPharse(systemId, roleKind, ouId, applyType);
        //            return result.Success ? Ok(result) : BadRequest(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //            _nLogger.Error(ex, "讀取權責角色清單資料與申請類別失敗");
        //            return StatusCode(500, "系統錯誤，請稍後再試");
        //        }
        //    }
        //}

        #endregion
        /// <summary>
        /// 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="roleKind"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet("roleFunctionMapping/current")]
        public async Task<IActionResult> GetCurrentRoleFunctionMapping([FromQuery] string systemId, string? roleKind, string roleId)
        {
            using var activity = _activitySource.StartActivity("API-GetCurrentRoleFunctionMapping");
            using (NLogHelper.Log_PushCaseScope("GetCurrentRoleFunctionMapping"))
            {
                try
                {
                    LoginContext loginContext = GetLoginContext();
                    var result = await _service.GetCurrentRoleFunctionMapping(systemId, roleKind, roleId, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢角色檔及使用者角色關聯檔之角色與已授權角色資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得申請單紀錄資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("application/records/search")]
        public async Task<IActionResult> GetCustomRoleFunPermission([FromBody] CustomRoleFunPermissionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetCustomRoleFunPermission");
            using (NLogHelper.Log_PushCaseScope("GetCustomRoleFunPermission"))
            {
                try
                {
                    LoginContext loginContext = GetLoginContext();
                    var result = await _service.GetCustomRoleApplication(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得申請單紀錄資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


        #region 申請單紀錄資料匯出不使用 保留參考
#if false
        /// <summary>
        /// 匯出申請單紀錄資料
        /// </summary>
        /// <param name="download"></param>
        /// <returns></returns>
        [HttpPost("application/records/download")]
        public async Task<IActionResult> DownloadCustomRoleFunPermission([FromBody] CustomRoleFunPermissionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-DownloadCustomRoleFunPermission");
            using (NLogHelper.Log_PushCaseScope("DownloadCustomRoleFunPermission"))
            {
                try
                {
                    LoginContext loginContext = GetLoginContext();
                    var result = await _service.DownloadCustomRoleApplication(query, loginContext);

                    if (!result.Success)
                    {
                        return BadRequest(result);
                    }

                    if (result.Data == null)
                    {
                        // No data - return 204 No Content
                        return NoContent();
                    }

                    var (content, fileName) = result.Data.Value;
                    return File(content, "text/csv", fileName);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "下載申請單紀錄資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
#endif
        #endregion
        /// <summary>
        /// 匯出申請單號取得申請單明細資料
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        [HttpGet("application/download/{applyNo}")]
        public async Task<IActionResult> DownloadApplicationDetailByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-DownloadApplicationDetailByKey");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-DownloadApplicationDetailByKey"))
            {
                try
                {
                    var result = await _service.DownloadCustomRoleApplicationDetail(applyNo);
                    if (!result.Success)
                    {
                        return BadRequest(result);
                    }

                    if (result.Data == null)
                    {
                        // No data - return 204 No Content
                        return NoContent();
                    }

                    var (content, fileName) = result.Data.Value;
                    return File(content, "text/csv", fileName);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "下載申請單明細資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        /// <summary>
        /// 使用申請單號取得申請單明細資料
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        [HttpGet("application/{applyNo}")]
        public async Task<IActionResult> GetApplicationDetailByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-GetApplicationDetailByKey");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetApplicationDetailByKey"))
            {
                try
                {
                    var result = await _service.GetCustomRoleApplicationDetail(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得申請單明細資料失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #region 送出表單核心功能API 
        /// <summary>  
        /// 提交自訂角色權限申請單  
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("permission/application")]
        public async Task<IActionResult> SummitCustomRolePermissionRequest([FromBody] SubmitCustomRoleApplicationQuery query)
        {
            using var activity = _activitySource.StartActivity("API-SummitRolePermissionReqest");
            using (NLogHelper.Log_PushCaseScope("SummitRolePermissionReqest"))
            {
                if (string.IsNullOrEmpty(query.ApplyType))
                {
                    ModelState.AddModelError("Message", "申請類別不得為空");
                    return BadRequest(ModelState);
                }

                LoginContext loginContext = GetLoginContext();
                CustomRoleApprovalRequestDto dto = new()
                {
                    FormType = "D",
                    ApplyType = query.ApplyType,
                    BranchCode = loginContext.BranchCode,
                    ApplyDesc = query.ApplyDesc,
                    SystemId = query.SystemId,
                    SubmitterId = query.SubmitterId,
                    SubmitBranchCode = query.SubmitBranchCode,
                    SubmitOuId = query.SubmitOuId,
                    SubmitOrgLevelId = query.SubmitOrgLevelId,
                    SelectedRolesId = [query.RoleId],
                    SelectedFunsId = query.Functions,                  
                    AuthOuId = query.AuthOuId,
                    RoleId = query.RoleId,
                    RoleKind = query.RoleKind,
                    RoleName = query.RoleName,
                    RoleDesc = query.RoleDesc,
                    RoleType = query.RoleType
                };

                if(query.JointReviewList.Count > 0 && query.JointReviewList[0].Length > 0)
                {
                  
                       dto.JointReviewOuList = query.JointReviewList;
                       dto.JointReviewMark = true;
                }
                
                try
                {
                    var result = await _service.SummitCustomRolePermissionRequest(dto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "提交自訂角色權限申請單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        #region
        /// <summary>  
        /// 刪除自訂角色權限申請單  
        /// </summary>  
        /// <param name="applyNo"></param>  
        /// <returns></returns>  
        [HttpDelete("permission/application/{applyNo}")]
        public async Task<IActionResult> DeleteCustomRolePermissionByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-DeleteCustomRolePermissionByKey");
            using (NLogHelper.Log_PushCaseScope("DeleteCustomRolePermissionByKey"))
            {
                try
                {
                    var checkResult = await _commonService.CheckApplicationDeletable(applyNo);
                    if (!checkResult.CanDelete)
                    {
                        return BadRequest(checkResult.ErrorMsg);
                    }
                    var result = await _service.DeleteCustomRolePermissionByKey(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除自訂角色權限申請單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion
    }
}
