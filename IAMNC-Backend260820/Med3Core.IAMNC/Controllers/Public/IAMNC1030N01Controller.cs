using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1030;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC1030N01 角色管理API控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理角色資料管理的相關API請求，包含：
    /// 1. 角色資料查詢（分頁）
    /// 2. 角色資料明細查詢
    /// 3. 角色資料的新增、修改、刪除
    /// 4. 角色功能權限管理
    /// 5. 角色使用者關聯管理
    /// </remarks>
    [ApiController]
    [Route("iamncapi/[controller]/roles")]
    public class IAMNC1030N01Controller : BaseApiController
    {
        private readonly IIAMNC1030Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC1030N01Controller");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="service">IAMNC1030服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        public IAMNC1030N01Controller(IIAMCommonService commonService, IIAMNC1030Service service, ILogger<BaseApiController> logger)
            : base(logger, commonService)
        {
            _service = service;
        }

        #region 初始化與基礎資料
        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        /// <returns>系統清單</returns>
        /// <remarks>
        /// 使用 GetLoginContext() 取得登入者上下文資訊 (使用者代碼與分區代碼)
        /// </remarks>
        [HttpGet("init-data")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1030-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC1030-InitData"))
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

        #region 角色查詢

        /// <summary>
        /// 查詢角色清單 (含分頁)
        /// 對應 VB: IAMI1030S01.aspx cmdOKQuery_Click
        /// SQL-015: 查詢角色清單
        /// </summary>
        /// <param name="query">查詢條件 (系統、角色類型、角色代號、角色名稱、分頁資訊)</param>
        /// <returns>角色清單、總筆數、總頁數</returns>
        [HttpPost("role-list")]
        public async Task<IActionResult> QueryRoles([FromBody] RoleSearchQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-QueryRoles");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-QueryRoles"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.QueryRoles(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢角色清單失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 取得單筆角色資料
        /// 對應 VB: IAMI1030S01.aspx GridView 選取 或 查詢結果為1筆時
        /// SQL-016: 單筆查詢角色
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="ouId">組室別</param>
        /// <returns>角色資料</returns>
        [HttpGet("{apId}/{roleId}/{ouId}/{roleType}")]
        public async Task<IActionResult> GetRoleDetail([FromRoute] string apId, [FromRoute] string roleId, [FromRoute] string ouId, [FromRoute] string roleType)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-GetRoleDetail");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-GetRoleDetail"))
            {
                try
                {
                    var result = await _service.GetRoleDetail(apId, roleId, ouId, roleType);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "取得角色明細失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #endregion

        #region 角色新增/更正/刪除
        /// <summary>
        /// 新增角色
        /// 對應 VB: IAMI1030S01.aspx cmdIns_Click
        /// SQL-002: 檢查角色是否存在
        /// SQL-003: 新增角色
        /// </summary>
        /// <param name="dto">角色資料</param>
        /// <returns>操作結果</returns>
        [HttpPost]
        public async Task<IActionResult> InsertRole([FromBody] IAMNC1030AddDto dto)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-InsertRole");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-InsertRole"))
            {
                try
                {
                    var loginContext = GetLoginContext();                    
                    var result = await _service.InsertRole(dto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "新增角色失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 更正角色
        /// 對應 VB: IAMI1030S01.aspx cmdUpd_Click
        /// SQL-006: 更正角色
        /// </summary>
        /// <param name="dto">角色資料</param>
        /// <returns>操作結果</returns>
        [HttpPut]
        public async Task<IActionResult> UpdateRole([FromBody] IAMNC1030AddDto dto)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-UpdateRole");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-UpdateRole"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.UpdateRole(dto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "更新角色失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        /// <summary>
        /// 刪除角色 (含關聯資料)
        /// 對應 VB: IAMI1030S01.aspx cmdDel_Click → cmdDummyDel_Click
        /// SQL-007: 查詢角色功能對照數量
        /// SQL-008: 查詢使用者角色對照數量
        /// SQL-011: 刪除角色功能對照
        /// SQL-012: 刪除使用者角色對照
        /// SQL-013: 刪除角色
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteRole([FromBody] IAMNC1030AddDto deleteDto)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-DeleteRole");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-DeleteRole"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.DeleteRole(deleteDto, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "刪除角色失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }

        #endregion

        #region 批次匯入角色

        /// <summary>
        /// 批次匯入角色，只有 1.系統角色才能匯入
        /// CSV 格式: 系統,角色代號,角色名稱,角色類別,角色說明
        /// </summary>
        /// <param name="query">匯入查詢物件（包含系統代碼、檔案名稱、檔案內容）</param>
        /// <returns>匯入結果（驗證狀態、匯入狀態、資料統計）</returns>
        [HttpPost("import")]
        public async Task<IActionResult> ImportRoles([FromForm] ImportRoleQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMNC1030-ImportRoles");
            using (NLogHelper.Log_PushCaseScope("IAMNC1030-ImportRoles"))
            {
                try
                {
                    if (query.File == null || query.File.Length == 0)
                    {
                        return BadRequest("請上傳檔案");
                    }

                    var loginContext = GetLoginContext();
                    var result = await _service.ImportRoles(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "匯入角色失敗");
                    return StatusCode(500, ex.Message);
                }
            }
        }
        #endregion

        /// <summary>
        /// 匯出範本 CSV 檔案
        /// </summary>
        [HttpPost("export-csv")]
        public async Task<IActionResult> ExportRolesCsv()
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-ExportRolesCsv");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-ExportRolesCsv"))
            {
                try
                {
                    var result = await _service.ExportRolesCsv();
                    return File(result.FileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.FileName);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "匯出CSV失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }


        #region 對應人員查詢
        /// <summary>
        /// 查詢角色對應人員清單
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="ouId">科別</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>對應人員清單 (組室別、使用者代號、使用者名稱)</returns>
        /// <remarks>
        /// 對應 VB.NET 程式: IAM\IAMUserControl\IAMUserControl002.ascx.vb
        /// </remarks>
        [HttpPost("users-Mapping")]
        public async Task<IActionResult> GetRoleUsersMapping([FromBody] RoleSearchQuery query)
        {
            using var activity = _activitySource.StartActivity("API-IAMI1030-GetRoleUsersMapping");
            using (NLogHelper.Log_PushCaseScope("IAMI1030-GetRoleUsersMapping"))
            {
                try
                {
                    var loginContext = GetLoginContext();
                    var result = await _service.GetRoleUsersMapping(query, loginContext);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "查詢角色對應人員失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        #region 根據業務組別，取得不同的科別列表
        /// <summary>
        /// 科別列表 API
        /// </summary>
        /// <param name="branchCode">分區別</param>
        [HttpGet("GetBranchCode/{branchCode}")]
        public async Task<IActionResult> GetOrganization([FromRoute] string branchCode)
        {
            using var activity = _activitySource.StartActivity("API-1030-GetOrganization");
            using (NLogHelper.Log_PushCaseScope("1030-GetOrganization"))
            {
                try
                {
                    var result = await _service.GetOrganization(branchCode);
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "1030 讀取科別列表失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion
    }
}
