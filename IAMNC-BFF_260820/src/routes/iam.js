import express from "express";
import multer from "multer";
import iamncController from "../controllers/iam/iamController.js";

const router = express.Router();
const upload = multer({ storage: multer.memoryStorage() });

// 基本服務檢查
router.get("/", (req, res) => {
  res.json({
    ok: true,
    service: "iamnc",
    time: new Date().toISOString(),
    message: "IAMNC BFF Service is running",
  });
});

// ================== IAMNC0001N01 Menu Management ==================
router.get("/iamnc0001n01/menu", iamncController.getMenu);

// ================== IAMNC1010N01 Systems Management ==================
router.get("/iamnc1010n01/systems", iamncController.getSystemInfo);
router.get("/iamnc1010n01/systems/detail", iamncController.getSystemDetail);
router.post("/iamnc1010n01/systems", iamncController.createSystem);
router.put("/iamnc1010n01/systems/:systemId", iamncController.updateSystem);
router.delete("/iamnc1010n01/systems/:systemId", iamncController.deleteSystem);

// ================== iamnc2010n01 Custom Role Function Management ==================
// 取得初始化資料 - GET /iamnc2010n01/customRoleFunction/initData
router.get(
  "/iamnc2010n01/customRoleFunction/initData",
  iamncController.initData
);

// 取得新增申請類別相關資料 - GET /IAMNC2010N01/customRoleFunction/applicationType/add
router.get(
  "/iamnc2010n01/customRoleFunction/applicationType/add",
  iamncController.addApplicationType
);

// 取得變更建立角色功能權利定義相關資料 - GET /IAMNC2010N01/customRoleFunction/applicationType/remove
router.get(
  "/iamnc2010n01/customRoleFunction/applicationType/remove",
  iamncController.removeApplicationType
);

// 取得角色資料 - GET /IAMNC2010N01/customRoleFunction/role
router.get(
  "/IAMNC2010N01/customRoleFunction/role",
  iamncController.getCustomRoleFunctionRole
);

// 取得第一層資料夾功能 - GET /IAMNC2010N01/customRoleFunction/functions/firstFolder
router.get(
  "/IAMNC2010N01/customRoleFunction/functions/firstFolder",
  iamncController.getFirstFolderFunctions
);

// 取得可用功能清單 - POST /IAMNC2010N01/customRoleFunction/availablefunctions
router.post(
  "/IAMNC2010N01/customRoleFunction/availablefunctions",
  iamncController.getAvailableFunctionsForCustomRole
);

// 讀取權責角色清單資料與申請類別 - GET /iamnc2010n01/customRoleFunction/authorityRolePhrase
router.get(
  "/iamnc2010n01/customRoleFunction/authorityRolePhrase",
  iamncController.authorityRolePhrase
);

// 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料 - GET /iamnc2010n01/customRoleFunction/roleFunctionMapping/current
router.get(
  "/iamnc2010n01/customRoleFunction/roleFunctionMapping/current",
  iamncController.currentRoleFunctionMapping
);

// 取得申請單紀錄資料 - POST /iamnc2010n01/customRoleFunction/application/records/search
router.post(
  "/iamnc2010n01/customRoleFunction/application/records/search",
  iamncController.applicationRecordsSearch
);

// 使用申請單號取得申請單明細資料 - GET /iamnc2010n01/customRoleFunction/application/{applyNo}
router.get(
  "/iamnc2010n01/customRoleFunction/application/:applyNo",
  iamncController.customRoleFunPermission
);

// 提交自訂角色權限申請單 - POST /iamnc2010n01/customRoleFunction/permission/application
router.post(
  "/iamnc2010n01/customRoleFunction/permission/application",
  iamncController.customRolePermissionRequest
);

// 刪除自訂角色權限申請單 - DELETE /iamnc2010n01/customRoleFunction/permission/application/{applyNo}
router.delete(
  "/iamnc2010n01/customRoleFunction/permission/application/:applyNo",
  iamncController.deleteCustomRolePermission
);

// 取得角色類型清單 - GET /IAMNC2010N01/customRoleFunction/roleKinds
router.get(
  "/iamnc2010n01/customRoleFunction/roleKinds",
  iamncController.getCustomRoleFunctionRoleKinds
);

// 取得匯出檔案 - GET /IAMNC2010N01/customRoleFunction/application/download
router.get(
  "/iamnc2010n01/customRoleFunction/application/download/:applyNo",
  iamncController.getExportFile
);

// ================== iamnc2020n01 User Role Management ==================
// 取得初始化資料 - GET /iamnc2020n01/userRole/initData
router.get(
  "/iamnc2020n01/userRole/initData",
  iamncController.getIAMNC2020InitData
);

// 取得新增申請類別相關資料 - POST /iamnc2020n01/userRole/applicationType/add
router.post(
  "/iamnc2020n01/userRole/applicationType/add",
  iamncController.radioButtonAddAction
);

// 取得移除申請類別相關資料 - POST /iamnc2020n01/userRole/applicationType/remove
router.post(
  "/iamnc2020n01/userRole/applicationType/remove",
  iamncController.radioButtonRemoveAction
);

// 取得全部片語 - GET /iamnc2020n01/userRole/phrases
router.get("/iamnc2020n01/userRole/phrases", iamncController.phraseList);

// 取得同單位使用者 - GET /iamnc2020n01/userRole/users/byUnit
router.get(
  "/iamnc2020n01/userRole/users/byUnit",
  iamncController.getUsersOfSameUnitByUnit
);

// 讀取使用者已授權角色 - GET /iamnc2020n01/userRole/roles/authorized
router.get(
  "/iamnc2020n01/userRole/roles/authorized",
  iamncController.authorizedRoles
);

// 取得使用者組織單位下拉選單 - GET /iamnc2020n01/userRole/ou/list
router.get("/iamnc2020n01/userRole/ou/list", iamncController.userOuList);

// 提交角色權限申請單 - POST /iamnc2020n01/userRole/permission/application
router.post(
  "/iamnc2020n01/userRole/permission/application",
  iamncController.submitRolePermission
);

// 取得完整審查流程資訊 - GET /iamnc2020n01/userRole/reviewFlow/{applyNo}
router.get(
  "/iamnc2020n01/userRole/reviewFlow/:applyNo",
  iamncController.reviewFlow
);

// 取得角色與權利對照 - POST /iamnc2020n01/userRole/roleFunction/search
router.post(
  "/iamnc2020n01/userRole/roleFunction/search",
  iamncController.roleFunSearch
);

// 取得申請角色之功能權利 - POST /iamnc2020n01/userRole/function/search
router.post(
  "/iamnc2020n01/userRole/function/search",
  iamncController.funSearch
);

// 取得申請單紀錄資料 - POST /iamnc2020n01/userRole/application/records/search
router.post(
  "/iamnc2020n01/userRole/application/records/search",
  iamncController.applicationRecordsSearch2020
);

// 取得申請單明細資料 - GET /iamnc2020n01/userRole/application/{applyNo}
router.get(
  "/iamnc2020n01/userRole/application/:applyNo",
  iamncController.applicationDetailByKey
);

// 取得角色已授權之功能權限與角色 - POST /iamnc2020n01/userRole/authorized/search
router.post(
  "/iamnc2020n01/userRole/authorized/search",
  iamncController.authorizedQuery
);

// 刪除申請單 - DELETE /iamnc2020n01/userRole/permission/application/{applyNo}
router.delete(
  "/iamnc2020n01/userRole/permission/application/:applyNo",
  iamncController.deleteApplication
);

// ================== IAMNC1020N01 Function Management ==================
// 1. 取得初始化資料 - GET /iamncapi/iam/functions/init-data?userId=
router.get(
  "/iamnc1020n01/functions/init-data",
  iamncController.getFunctionInitData
);

// 2. 取得功能權利（查詢列表） - POST /iamncapi/iam/functions/search
router.post("/iamnc1020n01/functions/search", iamncController.searchFunctions);

// 4. 新增功能權利 - POST /iamncapi/iam/functions
router.post("/iamnc1020n01/functions", iamncController.createFunction);

// 8. CSV 檔案匯入 - POST /iamncapi/iam/functions/import-csv
router.post(
  "/iamnc1020n01/functions/import-csv",
  upload.any(),
  iamncController.importCsvFunctions
);

// 9. 驗證父功能代號是否存在 - GET /iamncapi/iam/functions/check-parent/{systemId}/{parentFunctionId}
router.get(
  "/iamnc1020n01/functions/check-parent/:systemId/:parentFunctionId",
  iamncController.checkParentFunction
);

// 10. 取得父功能選擇資料 - GET /iamncapi/iam/functions/parent-functions/{systemId}
router.get(
  "/iamnc1020n01/functions/parent-functions/:systemId",
  iamncController.getParentFunctions
);

// 11. 取得功能樹狀結構資料 - GET /iamncapi/iam/functions/{systemId}/tree-view
router.get(
  "/iamnc1020n01/functions/:systemId/tree-view",
  iamncController.getFunctionTreeView
);

// 12. 取得程式路徑清單 - GET /iamncapi/iam/functions/program-paths/{systemId}
router.get(
  "/iamnc1020n01/functions/program-paths/:systemId",
  iamncController.getProgramPaths
);

// 7. 刪除前確認 - GET /iamncapi/iam/functions/{systemId}/{functionId}/check-before-delete
router.get(
  "/iamnc1020n01/functions/:systemId/:functionId/check-before-delete",
  iamncController.checkBeforeDeleteFunction
);

// 13. 取得功能對應的角色 - GET /iamncapi/iam/functions/{systemId}/{functionId}/roles
router.get(
  "/iamnc1020n01/functions/:systemId/:functionId/roles",
  iamncController.getFunctionRoles
);

// Functions CRUD with specific paths
router.get(
  "/iamnc1020n01/functions/:systemId/:functionId",
  iamncController.getFunctionDetail
);
router.put(
  "/iamnc1020n01/functions/:systemId/:functionId",
  iamncController.updateFunction
);
router.delete(
  "/iamnc1020n01/functions/:systemId/:functionId",
  iamncController.deleteFunction
);

// ================== IAMNC1030N01 Role Management ==================
// 1. 取得初始化資料 - GET /iamncapi/iam/roles/init-data?loginUserId=
router.get("/iamnc1030n01/roles/init-data", iamncController.getRoleInitData);

// 2. 取得角色類別清單 - GET /iamncapi/iam/roles/role-kinds?systemId=
//router.get("/iamnc1030n01/roles/role-kinds", iamncController.getRoleKinds);

// 2.1. 取得頁面權限配置 - GET /iamncapi/iamnc1030n01/roles/permissions
router.get(
  "/iamnc1030n01/roles/permissions",
  iamncController.getRolePermissions
);

// 2.2. 取得角色與使用者對應關係 - GET /iamncapi/iamnc1030n01/roles/users-mapping?systemId=&roleId=
router.get(
  "/iamnc1030n01/roles/users-mapping",
  iamncController.getRoleUsersMapping
);

// 3. 查詢角色清單 - POST /iamncapi/iam/roles/query
router.post("/iamnc1030n01/roles/role-list", iamncController.queryRoles);

// 7. 刪除前查詢確認 - DELETE /iamncapi/iamnc1030n01/roles/{systemId}/{roleId}
router.delete(
  "/iamnc1030n01/roles/:systemId/:roleId",
  iamncController.deleteRole
);

// 7-1. 刪除前查詢確認 - GET /iamncapi/iamnc1030n01/roles/{systemId}/{roleId}/delete-info
router.get(
  "/iamnc1030n01/roles/:systemId/:roleId/delete-info",
  iamncController.getDeleteInfo
);

// 8. 批次匯入角色 - POST /iamncapi/iam/roles/import
router.post(
  "/iamnc1030n01/roles/import",
  upload.any(),
  iamncController.importRoles
);

// 9. 取得角色擁有人初始化資料 - GET /iamncapi/iam/roles/owner/init?systemId=&roleId=
router.get("/iamnc1030n01/owner/init", iamncController.getRoleOwnerInit);

// 10. 更新角色擁有人 - PUT /iamncapi/iam/roles/owner
router.put("/iamnc1030n01/owner", iamncController.updateRoleOwner);

// 11. 批次匯入角色擁有人 - POST /iamncapi/iam/roles/owner/import
router.post(
  "/iamnc1030n01/owner/import",
  upload.any(),
  iamncController.importRoleOwners
);

// 4. 取得角色明細 - GET /iamncapi/iamnc1030n01/roles/{apId}/{roleId}/{ouId}/{roleType}
//    角色識別鍵是 IAMCO_ROLE 的四欄主鍵，四段都要帶
router.get(
  "/iamnc1030n01/roles/:apId/:roleId/:ouId/:roleType",
  iamncController.getRoleDetail
);

// 5. 新增角色 - POST /iamncapi/iam/roles
router.post("/iamnc1030n01/roles", iamncController.createRole);

// 6. 更新角色 - PUT /iamncapi/iam/roles/{systemId}/{roleId}
router.put("/iamnc1030n01/roles", iamncController.updateRole);

// 7. 刪除角色 - DELETE /iamncapi/iam/roles/{systemId}/{roleId}
router.delete(
  "/iamnc1030n01/roles/:systemId/:roleId",
  iamncController.deleteRole
);

// ================== IAMNC1031N01 Role Function Management ==================
// 1. IAMNC1031S01 初始化 - GET /iamncapi/iamnc1031n01/rolefunction/InitData
router.get(
  "/iamnc1031n01/rolefunction/InitData",
  iamncController.getRoleFunctionInitData
);

// 2. 資料功能權限（IAMCO_ROLE_FUN_DATA）
//    與按鈕功能權限是不同的設定方式，畫面上分頁簽處理
router.post(
  "/iamnc1031n01/rolefunction/dataPermissions/query",
  iamncController.getRoleDataPermissions
);
router.post(
  "/iamnc1031n01/rolefunction/dataPermissions/update",
  iamncController.updateFunctionDataPermissions
);
//    系統別清單。依規格書 IAMCO_FUN.DATA_SOURCE 的資料描述「系統別=ICMCO_CODE(PXX,986)」，
//    系統別與功能無關，是一份共用代碼，所以獨立一條路由
// 【停用】見 iamController.getDataSubSystems 的停用說明
// router.post(
//   "/iamnc1031n01/rolefunction/dataPermissions/subSystems",
//   iamncController.getDataSubSystems
// );

// 2b. 匯入角色權限（按鈕功能／資料權限兩種格式，全有全無）
//     檔案上傳，沿用第 8 點那條舊匯入所使用的 multer 中介層
router.post(
  "/iamnc1031n01/rolefunction/permissions/import",
  upload.any(),
  iamncController.importRolePermissions
);

// 3. 取得可選程式功能清單 - POST /iamncapi/iamnc1031n01/rolefunction/availablefunctions
router.post(
  "/iamnc1031n01/rolefunction/availablefunctions",
  iamncController.getAvailableFunctions
);

// 4. 取得已選程式功能清單 - GET /iamncapi/iamnc1031n01/rolefunction/selectedfunctions
router.get(
  "/iamnc1031n01/rolefunction/selectedfunctions",
  iamncController.getSelectedFunctions
);

// 【停用】見 iamController.updateRoleFunction 的停用說明
// // 5. 更新角色程式功能對照 - POST /iamncapi/iamnc1031n01/rolefunction/update
// router.post(
//   "/iamnc1031n01/rolefunction/update",
//   iamncController.updateRoleFunction
// );

// 7. 批次匯入角色功能對照 - 取得匯入初始資料 - GET /iamncapi/iamnc1031n01/rolefunction/import/initdata
router.get(
  "/iamnc1031n01/rolefunction/import/initdata",
  iamncController.getImportInitData
);

// 8. 批次匯入角色功能對照 - POST /iamncapi/iamnc1031n01/rolefunction/import
router.post(
  "/iamnc1031n01/rolefunction/import",
  upload.any(),
  iamncController.importRoleFunction
);

// 10. 驗證功能互斥性 - POST /iamncapi/iamnc1031n01/rolefunction/functions/validateexclusive
router.post(
  "/iamnc1031n01/rolefunction/functions/validateexclusive",
  iamncController.validateFunctionExclusive
);

// 11. - POST /iamncapi/iamnc1031n01/rolefunction/GetFunctionsByPermissions
router.post(
  "/iamnc1031n01/rolefunction/getFunctionsByPermissions",
  iamncController.getFunctionsByPermissions
);

// 11-1. 查詢角色已授權功能的按鈕權限狀態（含勾選狀態） - POST /iamncapi/IAMNC1031N01/rolefunction/queryRoleAuthorizedFunctionsWithButtonState
router.post(
  "/IAMNC1031N01/rolefunction/queryRoleAuthorizedFunctionsWithButtonState",
  iamncController.queryRoleAuthorizedFunctionsWithButtonState
);

// 11. - POST /iamncapi/iamnc1031n01/rolefunction/getSelectedFunctionsByPermissions
router.post(
  "/iamnc1031n01/rolefunction/getSelectedFunctionsByPermissions",
  iamncController.getSelectedFunctionsByPermissions
);

router.post(
  "/iamnc1031n01/rolefunction/updateByPermissions",
  iamncController.updateByPermissions
);

router.get(
  "/iamnc1031n01/rolefunction/getFunctionsBusCode",
  iamncController.getFunctionsBusCode
);

// ================== IAMNC1040N01 Organization Management ==================
// 1. 組織管理初始化資料 - GET /iamncapi/iamnc1040n01/organization/initdata?userId=
router.get(
  "/iamnc1040n01/organization/initdata",
  iamncController.getOrganizationInitData
);

// 2. 查詢組室別 - GET /iamncapi/iamnc1040n01/organization?branchCode=0&pageIndex=1
router.get("/iamnc1040n01/organization", iamncController.getOrganization);

// 3. 新增組室別 - POST /iamncapi/iamnc1040n01/organization
router.post("/iamnc1040n01/organization", iamncController.createOrganization);

// 4. 更新組室別 - PUT /iamncapi/iamnc1040n01/organization/{ouId}
router.put(
  "/iamnc1040n01/organization/:ouId",
  iamncController.updateOrganization
);

// 5. 刪除組室別 - DELETE /iamncapi/iamnc1040n01/organization/{branchCode}/{ouId}
router.delete(
  "/iamnc1040n01/organization/:branchCode/:ouId",
  iamncController.deleteOrganization
);

// ================== IAMNC1050N01 User Management ==================
// 1. 取得初始化資料 - GET /iamncapi/iamnc1050n01/users/initdata?userId=
router.get("/iamnc1050n01/users/initdata", iamncController.getUserInitData);

// 2. 查詢使用者 - POST /iamncapi/iamnc1050n01/users/search
router.post("/iamnc1050n01/users/search", iamncController.searchUsers);

// 3. 取得使用者詳細資料 - GET /iamncapi/iamnc1050n01/users/{branchCode}/{userId}
router.get(
  "/iamnc1050n01/users/:branchCode/:userId",
  iamncController.getUserDetail
);

// 4. 刪除使用者 - DELETE /iamncapi/iamnc1050n01/users/{branchCode}/{userId}
router.delete(
  "/iamnc1050n01/users/:branchCode/:userId",
  iamncController.deleteUser
);

// 5. 新增使用者 - POST /iamncapi/iamnc1050n01/users
router.post("/iamnc1050n01/users", iamncController.createUser);

// 6. 更新使用者 - PUT /iamncapi/iamnc1050n01/users/{userId}
router.put("/iamnc1050n01/users/:userId", iamncController.updateUser);

// 7. 重置使用者密碼 - POST /iamncapi/iamnc1050n01/users/reset-password
router.post(
  "/iamnc1050n01/users/reset-password",
  iamncController.resetUserPassword
);

// 8. 驗證主管 - GET /iamncapi/iamnc1050n01/users/validate-manager
router.get(
  "/iamnc1050n01/users/validate-manager",
  iamncController.validateManager
);

// 9. 匯入使用者 - POST /iamncapi/iamnc1050n01/users/import_users
router.post("/iamnc1050n01/users/import_users", upload.any(), iamncController.importUsers);

// 10. 使用者角色查詢 - POST /iamncapi/iamnccommon/GetRoleId
router.post(
  "/iamnccommon/GetRoleId",
  iamncController.getUserRoleInfo
);

// 11. 主管代碼查詢 - POST /iamncapi/iamnccommon/GetSupervisorList
router.post(
  "/iamnccommon/GetSupervisorList",
  iamncController.getSupervisorList
);

// 12. 印表機群組列表查詢 - GET /iamncapi/iamnc1050n01/users/GetPrinterGroups
router.get(
	"/iamnc1050n01/users/GetPrinterGroups",
	iamncController.getPrinterGroupList
);

// 13. 匯入使用者應用系統 - POST /iamncapi/iamnc1050n01/users/import_apps
router.post("/iamnc1050n01/users/import_apps", upload.any(), iamncController.importApps);

// 14. 使用者隸屬組織清單查詢 - GET /iamncapi/iamnc1050n01/users/GetBranchCode
router.get(
	"/iamnc1050n01/users/GetBranchCode",
	iamncController.getUserOuidList
);

// ================== IAMNC3000N01 待審查申請單 ==================
// 取得初始化資料 - GET /iamncapi/iamnc3000n01/initdata
router.get("/iamnc3000n01/initdata", iamncController.getIAMNC3000InitData);

// 查詢待審查申請單列表 - POST /iamncapi/iamnc3000n01/pendingreviewlist
router.post(
  "/iamnc3000n01/pendingreviewlist",
  iamncController.pendingReviewList
);

// 查詢待審查申請單列表 - POST /iamncapi/iamnc3000n01/batchapprovalsubmit
router.post(
  "/iamnc3000n01/batchapprovalsubmit",
  iamncController.batchApprovalSubmit
);

// 取得批次表單審查狀態 - GET /iamncapi/iamnc3000n01/getbatchprogress
router.get("/iamnc3000n01/getbatchprogress/:batchId", iamncController.getGetBatchProgress);


// ================== IAMNC3001N01 權限申請審查案件查詢作業 ==================
// 取得初始化資料 - POST /iamncapi/iamnc3001n01/initdata
router.post("/iamnc3001n01/initdata", iamncController.getIAMNC3001InitData);
// 取得組織單位 - POST /iamncapi/iamnc3001n01/getmgrouidlist
router.post("/iamnc3001n01/getmgrouidlist", iamncController.getMgrOuIDList);
// 依表單產製批次號欄位選項重新讀取變更s.表單產製日期欄位顯示資料 - GET /iamncapi/iamnc3020n01/getapplynodate/{batchNo}
router.get(
  "/iamnc3001n01/getapplynodate/:batchNo",
  iamncController.getApplyNoDate
);
// 查詢清單 - POST /iamncapi/iamnc3001n01/getpermissionreviewcaseslist
router.post(
  "/iamnc3001n01/getpermissionreviewcaseslist",
  iamncController.getPermissionReviewCasesList
);
// 定期權限確認審查確認(單筆) - POST /iamncapi/iamnc3001n01/getpermissionreviewcasesforone
router.post(
  "/iamnc3001n01/getpermissionreviewcasesforone",
  iamncController.getPermissionReviewCasesForOne
);
// S01確認 - POST /iamncapi/iamnc3001n01/SubmitOK
router.post("/IAMNC3001N01/SubmitOK", iamncController.SubmitOK);
// S02確認- POST /iamncapi/iamnc3001n01/submitDecide
router.post("/IAMNC3001N01/SubmitDecide", iamncController.SubmitDecide);

// ================== IAMNC3010N01 (自訂)角色與功能權利審查作業  ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3010n01/CustomRoleFunPermissionDetail/{applyNo}
router.get(
  "/iamnc3010n01/CustomRoleFunPermissionDetail/:applyNo",
  iamncController.customRoleFunPermissionDetail
);

// 提交審查 - POST /iamncapi/iamnc3010n01/SubmitCustomRoleFunPermissionDecision
router.post(
  "/iamnc3010n01/SubmitCustomRoleFunPermissionDecision",
  iamncController.SubmitCustomRoleFunPermissionDecision
);

// ================== IAMNC3020N01 使用者權限審查 ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3020n01/permissionreviewdetail/{applyNo}
router.get(
  "/iamnc3020n01/userpermission/reviewdetail/:applyNo",
  iamncController.permissionReviewDetail
);

// 提交審查 - POST /iamncapi/iamnc3020n01/submit
router.post(
  "/iamnc3020n01/userpermission/submit",
  iamncController.UserPermissionReviewSubmit
);

// ================== IAMNC3030N01 使用者帳號新增異動審查作業 ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3030n01/useraccountapplyformreviewdetail/{applyNo}
router.get(
  "/iamnc3030n01/useraccountapplyformreviewdetail/:applyNo",
  iamncController.getUserAccountApplyFormReviewDetail
);

// 提交審查 - POST /iamncapi/iamnc3030n01/submitUserAccountReviewDetailDecision
router.post(
  "/iamnc3030n01/submitUserAccountReviewdetaildecision",
  iamncController.submitUserAccountReviewDetailDecision
);

// ================== IAMNC3040N01 人員延長使用期限審查作業 ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3040n01/PersonnelExtensionOfPeriodDetail/{applyNo}
router.get(
  "/iamnc3040n01/personnelextensionofperioddetail/:applyNo",
  iamncController.PersonnelExtensionOfPeriodDetail
);

// 提交審查 - POST /iamncapi/iamnc3040n01/submit
router.post(
  "/iamnc3040n01/submitpersonnelextensionofperioddetaildecision",
  iamncController.SubmitPersonnelExtensionOfPeriodDetailDecision
);

// ================== IAMNC3050N01 複製他人權限申請審查作業 ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3050n01/CopyPermissionDetail/{applyNo}
router.get(
  "/iamnc3050n01/copypermissiondetail/:applyNo",
  iamncController.CopyPermissionDetail
);

// 提交審查 - POST /iamncapi/iamnc3050n01/submitcopypermissionsreviewdetaildecision
router.post(
  "/iamnc3050n01/submitcopypermissionsreviewdetaildecision",
  iamncController.SubmitCopyPermissionsReviewDetailDecision
);

// ================== IAMNC3060N01 使用者帳號申請恢復使用審查作業 ==================
// 取得權限審查明細 - GET /iamncapi/iamnc3060n01/UserAccountRecoveryDetail/{applyNo}
router.get(
  "/iamnc3060n01/useraccountrecoverydetail/:applyNo",
  iamncController.UserAccountRecoveryDetail
);

// 提交審查 - POST /iamncapi/iamnc3060n01/submit
router.post("/iamnc3060n01/submit", iamncController.submit);

// ================== IAMNC4030N01 使用者帳戶原則 ==================
// 1. 取得初始化資料 - GET /iamncapi/iamnc4030n01/InitData?PolicyId=
router.get("/iamnc4030n01/InitData", iamncController.initdata);

// 2. 取得密碼規則資料 - GET ​/iamncapi​/IAMNC4030N01​/RuleLwod
router.get("/iamnc4030n01/RuleLwod", iamncController.getRuleLwod);

// 3. 更新密碼規則資料 - PUT /iamncapi/IAMNC4030N01/RuleLWOD
router.put("/iamnc4030n01/RuleLWOD", iamncController.putRuleLWOD);

// 4. 取得帳號與期限規則資料 - GET ​/iamncapi​/IAMNC4030N01​/RuleAcct
router.get("/iamnc4030n01/RuleAcct", iamncController.getRuleAcct);

// 5. 更新帳號與期限規則資料 - PUT /iamncapi/IAMNC4030N01/RuleAcct
router.put("/iamnc4030n01/RuleAcct", iamncController.putRuleAcct);

// ================== IAMNC2030N01 使用者帳戶原則 ==================
router.post("/iamnc2030n01/InitData", iamncController.iamnc2030initdata);
router.post(
  "/iamnc2030n01/getuseraccountchangeapplication",
  iamncController.getuseraccountchangeapplication
);
router.post(
  "/iamnc2030n01/submitaccountchangeapplicationreqest",
  iamncController.submitaccountchangeapplicationreqest
);
router.get(
  "/iamnc2030n01/checkuseridexist/:userId",
  iamncController.CheckUserIdExist 
);
router.delete(
  "/iamnc2030n01/deleteuseraccountchangeapplication/:applyNo",
  iamncController.deleteuseraccountchangeapplication
);

// ================== IAMNC2040N01 人員延長使用期限申請作業 ==================
router.post("/iamnc2040n01/InitData", iamncController.iamnc2040initdata);
router.post(
  "/iamnc2040n01/getusersofsameunitbyunit",
  iamncController.iamnc2040getSameUnitUserList
);
router.get(
  "/iamnc2040n01/getselecteduserlist",
  iamncController.iamnc2040getSelUserList
);
router.post(
  "/iamnc2040n01/getpersonnelextensionofperiod",
  iamncController.getPersonnelExtensionOfPeriod
);
router.post(
  "/iamnc2040n01/summitpersonnelextensionofperiodyreqest",
  iamncController.summitPersonnelExtensionOfPeriody
);
router.delete(
  "/iamnc2040n01/deletepersonnelextensionofperiodyrequest/:applyNo",
  iamncController.deletePersonnelExtensionOfPeriody
);

// ================== IAMNC2050N01 使用者帳戶原則 ==================
router.post("/iamnc2050n01/initData", iamncController.iamnc2050initdata);
router.post(
  "/iamnc2050n01/getusersofsameunitbyunit",
  iamncController.iamnc2050getSameUnitUserList
);
router.get(
  "/iamnc2050n01/getselecteduserlist",
  iamncController.iamnc2050getSelUserList
);
router.post(
  "/iamnc2050n01/getcopypermissions",
  iamncController.getCopyPermissions
);
router.post(
  "/iamnc2050n01/insercopypermissions",
  iamncController.inserCopyPermissions
);
router.delete(
  "/iamnc2050n01/deletecopypermissions/:applyNo",
  iamncController.deleteCopyPermissions
);
// ================== IAMNC2060S01 使用者帳號申請恢復使用申請作業 ==================
// 1. 初始化 - POST ​/iamncapi​/iamnc2060n01​/initdata
router.post(
  "/iamnc2060n01/initdata",
  iamncController.getAcountReactiveInitData
);

// 2. 取得使用者同單位人員列表 - POST /iamncapi/iamnc2060n01/getusersofsameunitbyunit
router.post(
  "/iamnc2060n01/getusersofsameunitbyunit",
  iamncController.getSameUnitUserList
);

// 3. 取得已選取使用者列表 - GET /iamncapi/iamnc2060n01/getselecteduserlist
router.get("/iamnc2060n01/getselecteduserlist", iamncController.getSelUserList);

// 4. 查詢使用者帳號申請恢復使用申請清單 - POST ​/iamncapi​/iamnc2060n01​/getuseraccountrecoveryapplication
router.post(
  "/iamnc2060n01/getuseraccountrecoveryapplication",
  iamncController.getAcountReactiveApplyList
);

// 5. 新增使用者帳號申請恢復使用申請 - POST /iamncapi/iamnc2060n01/insertuseraccountrecoveryapplication
router.post(
  "/iamnc2060n01/insertuseraccountrecoveryapplication",
  iamncController.insertuseraccountrecoveryapplication
);

// 6. 刪除使用者帳號申請恢復使用申請清單 - DELETE ​/iamncapi​/iamnc2060n01​/deleteuseraccountrecoveryapplication​/{applyNo}
router.delete(
  "/iamnc2060n01/deleteuseraccountrecoveryapplication/:applyNo",
  iamncController.deleteAccountReactiveApplication
);

// ================== IAMNC4010 公告事項管理作業 ==================
// 1. IAMNC4010S01 取得系統列表 - GET /iamncapi/iamnc4010n01/getsystemlist
router.get("/iamnc4010n01/getsystemlist", iamncController.getSystemList);

// 2. IAMNC4010S01 讀取公告清單 - POST /iamncapi/iamnc4010n01/getbulletinslist
router.post("/iamnc4010n01/getbulletinslist", iamncController.getBulletinsList);

// 3. IAMNC4010S01 讀取單筆公告 - GET /iamncapi/iamnc4010n01/getbulletins
router.get("/iamnc4010n01/getbulletins", iamncController.getBulletin);

// 4. IAMNC4010S01 新增公告事項 - POST /iamncapi/iamnc4010n01/insertbulletiinfo
router.post(
  "/iamnc4010n01/insertbulletiinfo",
  upload.any(),
  iamncController.insertBulletiinfo
);

// 5. IAMNC4010S01 更新公告事項 - POST /iamncapi/iamnc4010n01/updatebulletiinfo
router.post(
  "/iamnc4010n01/updatebulletiinfo",
  upload.any(),
  iamncController.updateBulletiinfo
);

// 6. IAMNC2060S01 刪除公告事項 - DELETE /iamncapi/iamnc4010n01/deletebulletiinfo/{msgseq}
router.delete(
  "/iamnc4010n01/deletebulletiinfo/:msgseq",
  iamncController.deleteBulletiinfo
);

// ================== IAMNC4020 作業畫面使用規定說明設定 ==================
// 1. IAMNC4020 取得醫療子系統列表 - GET /iamncapi/iamnc4020n01/getsystemcodelist
router.get("/iamnc4020n01/getsystemcodelist", iamncController.getSysCodeList);

// 2. IAMNC4020 取得作業畫面代碼列表 - GET  /iamncapi/iamnc4020n01/getproccodelist
router.get("/iamnc4020n01/getproccodelist", iamncController.getProcCodeList);

// 3. IAMNC4020 查詢作業畫面使用規定說明設定清單 - GET  /iamncapi/iamnc4020n01/getprocdesclist
router.get("/iamnc4020n01/getprocdesclist", iamncController.getProcDescList);

// 4. IAMNC4020 新增作業畫面使用規定說明設定 - POST  /iamncapi/iamnc4020n01/insertprocdesciinfo
router.post(
  "/iamnc4020n01/insertprocdesciinfo",
  upload.any(),
  iamncController.insertPprocDesc
);

// 5. IAMNC4020 更新作業畫面使用規定說明設定 - POST  /iamncapi/iamnc4020n01/updateprocdesciinfo
router.post(
  "/iamnc4020n01/updateprocdesciinfo",
  upload.any(),
  iamncController.updatePprocDesc
);

// 6. IAMNC4020 刪除作業畫面使用規定說明設定 - DELETE /iamncapi/iamnc4020n01/deleteprocdesciinfo/{systemCode}/{procCode}
router.delete(
  "/iamnc4020n01/deleteprocdesciinfo",
  iamncController.deleteProcdesc
);

// ================== IAMNC0003N01 醫療權限佈告欄 ==================
router.post("/IAMNC0003N01/GetBullientData", iamncController.getBullientData);
router.post(
  "/IAMNC0003N01/DownloadFile",
  iamncController.getBullientDownloadFile
);

// ================== IAMNC0000N01 Login/Logout/Token Management ==================
// 1. 使用者登入 - POST /iamnc0000n01/login
router.post("/iamnc0000n01/login", iamncController.login);

// 2. 透過 KeyId 取得使用者資訊 - POST /iamnc0000n01/userbykeyidget
router.post("/iamnc0000n01/userbykeyidget", iamncController.getUserByKeyId);

// 3. 使用者登出 - POST /iamnc0000n01/logout
router.post("/iamnc0000n01/logout", iamncController.logout);

// 4. 延長 Token 有效期限 - PUT /iamnc0000n01/extendtokenup
router.put("/iamnc0000n01/extendtokenup", iamncController.extendToken);

// ================== IAMNC1060N01 代理人設定 ====================
// 1. 初始化資料 - GET /iamncapi/iamnc1060n01/delegate/initdata
router.get(
  "/iamnc1060n01/delegate/initdata",
  iamncController.getDelegateInitData,
);
// 2. 查詢代理人設定清單 - GET /iamncapi/iamnc1060n01/delegate/search?PageIndex=1&PageSize=10
router.get(
  "/iamnc1060n01/delegate/search",
  iamncController.getDelegateListData,
);
// 3. 查詢單筆代理人設定清單 - GET /iamncapi/iamncapi/IAMNC1060N01/delegate/GetDelegateDetail?DelegateId=
router.get(
  "/iamnc1060n01/delegate/GetDelegateDetail",
  iamncController.getDelegateDetail,
);
// 4. 新增代理人設定 - POST /iamncapi/iamncapi/IAMNC1060N01/delegate/createDelegate
router.post(
  "/iamnc1060n01/delegate/createDelegate",
  iamncController.insertDelegate,
);
// 5. 取得代理人/審核人清單 - POST /iamncapi/iamncapi/IAMNC1060N01/delegate/getUsers
router.get(
  "/iamnc1060n01/delegate/getUsers",
  iamncController.getDelegateUsers,
);
// 6. 更新代理人設定 - PUT /iamncapi/iamncapi/IAMNC1060N01/delegate/UpdateDelegate
router.put(
  "/iamnc1060n01/delegate/UpdateDelegate",
  iamncController.updateDelegate,
);
// 7. 刪除代理人設定 - DELETE /iamncapi/iamnc1060n01/delegate/{delegateId}
router.delete(
  "/iamnc1060n01/delegate/:delegateId",
  iamncController.deleteDelegate
);

// ================== IAMNC1070N01 代理人業務類別 ====================
// 1. 查詢列表 - GET /iamncapi/IAMNC1070N01/AgentType/search
router.get(
  "/IAMNC1070N01/AgentType/search",
  iamncController.getAgentTypeListData,
);
// 2. 取得單筆 - GET /iamncapi/IAMNC1070N01/AgentType/GetDetail
router.get(
  "/IAMNC1070N01/AgentType/GetDetail",
  iamncController.getAgentTypeDetail,
);
// 3. 新增 - POST /iamncapi/IAMNC1070N01/AgentType/Create
router.post(
  "/IAMNC1070N01/AgentType/Create",
  iamncController.postCreateAgentType,
);
// 4. 更新 - PUT /iamncapi/IAMNC1070N01/AgentType/Update
router.put(
  "/IAMNC1070N01/AgentType/Update",
  iamncController.putUpdateAgentType,
);
// 5. 刪除 - DELETE /iamncapi/IAMNC1070N01/AgentType/Delete/{TypeId}
router.delete(
  "/IAMNC1070N01/AgentType/Delete/:typeId",
  iamncController.deleteAgentType,
);

// ================== IAMNC1080N01 人員轉調離職 ====================
// 1. 初始化 - GET /iamncapi/IAMNC1080N01/InitData
router.get(
  "/IAMNC1080N01/InitData",
  iamncController.getLeaveInitData,
);
// 2. 查詢列表 - GET /iamncapi/IAMNC1080N01/search
router.get(
  "/IAMNC1080N01/search",
  iamncController.getLeaveSearchList,
);
// 3. 查詢明細 - GET /iamncapi/IAMNC1080N01
router.get(
  "/IAMNC1080N01",
  iamncController.getLeaveDetail,
);
// 4. 新增 - POST /iamncapi/IAMNC1080N01/Create
router.post(
  "/IAMNC1080N01/Create",
  iamncController.postLeaveCreate,
);
// 5. 更新 - PUT /iamncapi/IAMNC1080N01/Update
router.put(
  "/IAMNC1080N01/Update/:RowId",
  iamncController.putLeaveUpdate,
);
// 6. 刪除 - DELETE /iamncapi/IAMNC1080N01/Delete/{RowId}
router.delete(
  "/IAMNC1080N01/Delete/:RowId",
  iamncController.deleteLeave,
);
// 7. 取得使用者清單 - GET /iamncapi/iamncapi/IAMNC1060N01/delegate/getUsers
router.get(
  "/IAMNC1080N01/getUsers",
  iamncController.getDelegateUsers,
);

export default router;
