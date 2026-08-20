using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC2020;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC2020N01 使用者角色授權申請ApiController
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理使用者角色授權申請的相關API請求，包含：
    /// 1. 使用者與主管資訊驗證
    /// 2. 角色與權限查詢
    /// 3. 申請單的新增、修改、查詢與刪除
    /// </remarks>
    //[Authorize]
    [ApiController]
    [Route("iamncapi/[controller]/userRole")]
    public partial class IAMNC2020N01Controller : BaseApiController
    {
        private readonly IIAMNC2020Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC2020N01Controller");

        public IAMNC2020N01Controller(IIAMCommonService commonService, IIAMNC2020Service service, ILogger<BaseApiController> logger) : base(logger, commonService)
        {
            _service = service;
        }


        #region 2020S01-Init
        /// <summary>
        /// 取得初始化資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("initData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC2020-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-InitData"))
            {
                // 確認登入者與其審查者是否在BPM表中
                var permissionCheck = await CheckUserAndManager();
                if (permissionCheck != null) return permissionCheck;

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
        [HttpPost("applicationType/add")]
        public async Task<IActionResult> RadioButtonAddAction([FromBody] ButtonActionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-RadioButtonAddAction");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-RadioButtonAddAction"))
            {
                try
                {
                    var result = await _service.RadioButtonActionTypeA(query);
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
        /// 取得移除申請類別相關資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("applicationType/remove")]
        public async Task<IActionResult> RadioButtonRemoveAction([FromBody] ButtonActionQuery query)
        {
            using var activity = _activitySource.StartActivity("API-RadioButtonRemoveAction");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-RadioButtonRemoveAction"))
            {
                try
                {
                    var result = await _service.RadioButtonActionTypeD(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得移除申請類別相關資料");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得全部片語
        /// </summary>
        /// <returns></returns>
        [HttpGet("phrases")]
        public async Task<IActionResult> GetPhrases([FromQuery] string applyType)
        {
            using var activity = _activitySource.StartActivity("API-GetPhrases");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetPhrases"))
            {
                try
                {
                    var result = await _service.GetPhraseList(applyType);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得片語失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //[HttpPost("UserRoleMapping/search")]
        //public async Task<IActionResult> GetUserRoleMapping([FromBody] UserRoleMappingQuery query)
        //{
        //    using (var activity = _activitySource.StartActivity("API-GetUserRoleMapping"))
        //    {
        //        using (NLogHelper.Log_PushCaseScope("RoleKindList"))
        //        {
        //            var result = await _service.GetUserRoleMapping(query);
        //            if (!result.Success)
        //            {
        //                ModelState.AddModelError("Error", result.Message);
        //                return BadRequest(ModelState);
        //            }

        //            return Ok(result);
        //        }
        //    }
        //}

        /// 取得同單位使用者
        [HttpGet("users/byUnit")]
        public async Task<IActionResult> GetUsersOfSameUnitByUnit(UsersOfSameUnitQuery query)
        {
            using var activity = _activitySource.StartActivity("API-UsersOfSameUnitByUnit");
            using (NLogHelper.Log_PushCaseScope("UsersOfSameUnitByUnit"))
            {
                try
                {
                    var result = await _service.GetUsersOfSameUnitByUnit(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得同單位使用者失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 讀取使用者已授權角色
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="branchCode">分區代碼</param>
        /// <param name="userId">使用者代碼</param>
        /// <ret(urns></returns>
        [HttpGet("roles/authorized")]
        public async Task<IActionResult> GetAuthorizedRoles([FromQuery] string systemId, [FromQuery] string branchCode, [FromQuery] string userId)
        {
            using var activity = _activitySource.StartActivity("API-GetAuthorizedRoles");
            using (NLogHelper.Log_PushCaseScope("GetAuthorizedRoles"))
            {
                try
                {
                    var result = await _service.GetAuthorizedRoles(systemId, branchCode, userId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得同單位使用者失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得使用者組織單位下拉選單
        /// </summary>
        /// <param name="ouId">組室別代碼</param>
        /// <returns></returns>
        [HttpGet("ou/list")]
        public async Task<IActionResult> GetUserOuList([FromQuery] string ouId)
        {
            using var activity = _activitySource.StartActivity("API-GetUserOuList");
            using (NLogHelper.Log_PushCaseScope("API-GetUserOuList"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetSelectOuList(loginContext, ouId);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得使用者組織單位下拉選失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>  
        /// 提交使用者角色權限申請單  
        /// </summary>  
        /// <param name="query"></param>  
        /// <returns></returns>  
        [HttpPost("permission/application")]
        public async Task<IActionResult> SummitRolePermissionReqest([FromBody] SubmitQuery query)
        {
            using var activity = _activitySource.StartActivity("API-SummitRolePermissionReqest");
            using (NLogHelper.Log_PushCaseScope("SummitRolePermissionReqest"))
            {
                if (query.MultiUserMark == true && (query.SelectedUserList == null || query.SelectedUserList.Count == 0))
                {
                    ModelState.AddModelError("Message", "多人申請內選取其他使用者");
                    return BadRequest(ModelState);
                }

                if (query.SelectedRoleList == null || query.SelectedRoleList.Count == 0)
                {
                    ModelState.AddModelError("Message", "未選擇角色");
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrEmpty(query.ApplyType))
                {
                    ModelState.AddModelError("Message", "申請類別不得為空");
                    return BadRequest(ModelState);
                }

                if (query.ApplyType != "A" && query.ApplyType != "U" && query.ApplyType != "D" && query.ApplyType != "I")
                {
                    ModelState.AddModelError("Message", "申請類型不為 AUDI");
                    return BadRequest(ModelState);
                }


                if (string.IsNullOrEmpty(query.UserRoleBranchCode))
                {
                    ModelState.AddModelError("Message", "申請申請分區別不得為空");
                    return BadRequest(ModelState);
                }

                ApprovalRequestDto dto = new ApprovalRequestDto()
                {
                    ApplyType = query.ApplyType,
                    BranchCode = query.BranchCode,
                    ApplyDesc = query.ApplyDesc,
                    SystemId = query.SystemId,
                    MultiUserMark = query.MultiUserMark,
                    ApplyerOuId = query.ApplyerOuId,
                    ApplyerId = query.ApplyerId,
                    UserRoleBranchCode = query.UserRoleBranchCode,
                    SelectedUsersId = query.SelectedUserList == null ? [] : query.SelectedUserList,
                    SelectedRolesId = query.SelectedRoleList,
                    SubmitterId = query.SubmitterId,
                    SubmitBranchCode = query.SubmitBranchCode,
                    SubmitOuId = query.SubmitOuId,
                    SubmitOrgLevelId = query.SubmitOrgLevelId
                };


                if (dto.FormType.Length != 1)
                {
                    throw new ArgumentException("申請表單類別字元長度不為1");
                }

                try
                {
                    var result = await _service.SummitRolePermissionReqest(dto);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "提交使用者角色權限申請單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得完整審查流程資訊
        /// </summary>
        /// <param name="applyNo">申請單編號</param>
        /// <returns></returns>
        [HttpGet("reviewFlow/{applyNo}")]
        public async Task<IActionResult> GetReviewFlowByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-GetReviewFlowByKey");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetReviewFlowByKey"))
            {
                try
                {
                    var result = await _service.GetFullReviewFlowByKey(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得完整審查流程資訊失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得角色與權利對照
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("roleFunction/search")]
        public async Task<IActionResult> GetRoleFunctionMapping([FromBody] RoleFunMappingQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetRoleFunctionMapping");
            using (NLogHelper.Log_PushCaseScope("GetRoleFunctionMapping"))
            {
                try
                {
                    var result = await _service.GetRoleFunctionMapping(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得角色與權利對照失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得申請角色之功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("function/search")]
        public async Task<IActionResult> GetFunctionPermission([FromBody] RoleFunMappingQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetFunctionPermission");
            using (NLogHelper.Log_PushCaseScope("GetFunctionPermission"))
            {
                try
                {
                    if (query.RoleIds == null || query.RoleIds.Count == 0)
                    {
                        return BadRequest("「已選取角色」無任何申請項目");
                    }

                    var result = await _service.GetFunctionPermission(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得申請角色之功能權利失敗");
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
        public async Task<IActionResult> GetApplicationRecords([FromBody] ApplicationRecordQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetApplicationRecords");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetApplicationRecords"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetApplicationRecords(query, loginContext);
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
                    var result = await _service.GetApplicationDetail(applyNo);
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

        /// <summary>
        /// 取得角色已授權之功能權限與角色
        /// </summary>
        /// <param name="query">申請單號</param>
        /// <returns></returns>
        [HttpPost("authorized/search")]
        public async Task<IActionResult> GetAuthorizedRoleFunUser([FromBody] AuthorizedRoleFunQuery query)
        {
            using var activity = _activitySource.StartActivity("API-GetAuthorizedRoleFunUser");
            using (NLogHelper.Log_PushCaseScope("IAMNC2020-GetAuthorizedRoleFunUser"))
            {
                try
                {
                    var result = await _service.GetAuthorizedRoleFunUser(query);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得角色已授權之功能權限與角色失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除使用者申請角色權限申請單
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        [HttpDelete("permission/application/{applyNo}")]
        public async Task<IActionResult> DeleteApplicationByKey([FromRoute] string applyNo)
        {
            using var activity = _activitySource.StartActivity("API-DeleteApplicationByKey");
            using (NLogHelper.Log_PushCaseScope("DeleteApplicationByKey"))
            {
                try
                {
                    var checkResult = await _service.CheckApplicationDeletable(applyNo);
                    if (!checkResult.CanDelete)
                    {
                        return BadRequest(checkResult.ErrorMsg);
                    }
                    var result = await _service.DeleteApplicationByKey(applyNo);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除使用者申請角色權限申請單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
    }
}