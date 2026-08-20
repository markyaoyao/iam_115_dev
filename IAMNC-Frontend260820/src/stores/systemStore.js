import { defineStore } from 'pinia';
import { ref } from 'vue';

/**
 * 系統初始化資料 Store
 *
 * 用途：集中管理系統初始化時載入的共用下拉選項資料，避免重複 API 呼叫
 *
 * 包含資料：
 * - systemOptions: 系統清單（用於系統選擇下拉選單）
 * - remoteCallFlags: 遠端呼叫標記（用於功能設定）
 * - targetUserMarks: 使用對象標記（用於功能設定）
 * - ouKindList: 組織類型清單（用於組織類型選擇與顯示轉換）
 *
 * 使用頁面：
 * - IAMNC1020S01: 功能管理主頁面（載入並存入 systemOptions, remoteCallFlags, targetUserMarks）
 * - IAMNC1020S02: 功能管理查詢結果頁面（使用 targetUserMarks 顯示標記文字說明）
 * - IAMNC1020S04: 功能匯入頁面（從 store 取得 systemOptions）
 * - IAMNC1040S01: 組織維護主頁面（載入並存入 ouKindList）
 * - IAMNC1040S02: 組織維護查詢結果頁面（使用 ouKindList 轉換組織類型代碼為名稱）
 * - IAMNC1060S01: 代理人詢結果頁面
 *
 * 資料來源：
 * - systemOptions, remoteCallFlags, targetUserMarks: 由 IAMNC1020S01 初始化時呼叫 initData API 載入
 * - ouKindList: 由 IAMNC1040S01 初始化時呼叫 initData API 載入
 */
export const useSystemStore = defineStore('system', () => {
  // 系統選項清單 - 格式：[{ value: 'MED3', label: 'MED3 - 系統名稱' }, ...]
  const systemOptions = ref([]);

  const departmentOptions = ref([]);

  const allBranchCodeOptions = ref([]);

  // 遠端呼叫標記 - 格式：[{ value: 'IN', label: 'IN - .NET程式(VPN)' }, ...]
  const remoteCallFlags = ref([]);

  // 使用對象標記 - 格式：[{ value: 'B', label: 'B - 僅分區同仁使用' }, ...]
  const targetUserMarks = ref([]);

  // 組織類型清單 - 格式：[{ value: '2', label: '2 - 科室' }, ...]
  const ouKindList = ref([]);

  // 角色種類清單 - 格式：[{ value: '111111', label: '系統管理員' }, ...]（供 IAMNC2010 使用）
  const roleKindOptions = ref([]);

  // 全角色清單 - 格式：[{ code: 'ADMIN', name: '系統管理員' }, ...]（供匯入頁面驗證使用）
  const allRoles = ref([]);

  // 預設角色清單
  const defaultRoles = ref([]);

  // 全功能清單 - 格式：[{ code: 'FUNC001', name: '功能一', targetUserMark: 'H' }, ...]（供匯入頁面驗證使用）
  const allFunctions = ref([]);

  // 全使用者身分別選項 - 格式：[{ value: '1', label: '員工' }, ...]
  const allUserKinds = ref([]);

  // 全組織單位選項 - 格式：[{ value: '', label: '' }, ...]
  const allOrganizations = ref([]);

  // 目前載入的系統 ID（用於判斷是否需要重新載入功能清單）
  const currentSystemId = ref('');

  // 全單位組織清單 - 格式： [{value: "BA00B", label: "經理室"},{value: "BBEOB", label: "承保第五組第十五課"} ...]
  const allOuIds = ref([]);

  const branchOuOptions = ref([
    {
      branchCode: '',
      branchName: '',
      ouOptions: []
    }
  ]);

  const userInfo = ref({});

  // 程式ID - 格式：[{ value: 'IAMNC1010S01', label: '應用系統定義' }, ...]
  const allFunctionIds = ref([]);

  // 審查流程選項 - 格式：[{ value: 'A0', label: '申請人(填表人)' }, ...]
  const exmLevelOptions = ref([]);

  // 設置使用者資訊
  const setUserInfo = (info) => {
    userInfo.value = info;
  };

  // 設置分區別與組織單位選項
  const setBranchOuOptions = (options) => {
    branchOuOptions.value = options;
  };

  // 設置系統選項
  const setSystemOptions = (options) => {
    systemOptions.value = options;
  };

  const setDepartmentOptions = (options) => {
    departmentOptions.value = options;
  };

  // 設置系統選項
  const setBranchCodeOptions = (options) => {
    allBranchCodeOptions.value = options;
  };

  // 設置遠端呼叫標記
  const setRemoteCallFlags = (flags) => {
    remoteCallFlags.value = flags;
  };

  // 設置使用對象標記
  const setTargetUserMarks = (marks) => {
    targetUserMarks.value = marks;
  };

  // 設置組織類型清單
  const setOuKindList = (list) => {
    ouKindList.value = list;
  };

  // 設置角色種類清單
  const setRoleKindOptions = (options) => {
    roleKindOptions.value = options;
  };

  // 設置預設角色
  const setDefaultRoles = (roles) => {
    defaultRoles.value = roles;
  };

  // 設置全角色清單（供匯入頁面使用）
  const setAllRoles = (roles) => {
    allRoles.value = roles;
  };

  // 設置全功能清單（供匯入頁面使用）
  const setAllFunctions = (functions) => {
    allFunctions.value = functions;
  };

  // 設置使用者身分別選項
  const setUserKindOptions = (userKind) => {
    allUserKinds.value = userKind;
  };

  // 設置使用者身分別選項
  const setOrganizationOptions = (org) => {
    allOrganizations.value = org;
  };

  // 設置程式ID選項
  const setFunctionIdOptions= (org) => {
    allFunctionIds.value = org;
  };
  
  // 設置審查流程選項
  const setExmLevelOptions = (options) => {
    exmLevelOptions.value = options;
  };

  // 設置審組織單位選項
  const setAllOuidOptions = (options) => {
    allOuIds.value = options;
  };

  // 清除所有資料
  const clear = () => {
    systemOptions.value = [];
    departmentOptions.value = [];
    allBranchCodeOptions.value = [];
    remoteCallFlags.value = [];
    targetUserMarks.value = [];
    ouKindList.value = [];
    roleKindOptions.value = [];
    allRoles.value = [];
    allFunctions.value = [];
    allUserKinds.value = [];
    allOrganizations.value = [];
    currentSystemId.value = '';
    allFunctionIds.value = [];
    setExmLevelOptions.value = [];
    allOuIds.value = [];
  };

  // 檢查是否已載入
  const hasSystemOptions = () => {
    return systemOptions.value && systemOptions.value.length > 0;
  };

  const hasDepartmentOptions = () => {
    return departmentOptions.value && departmentOptions.value.length > 0;
  };

  // 檢查是否已載入
  const hasRoleKindOptions = () => {
    return allRoles.value && allRoles.value.length > 0;
  };

  // 檢查是否已載入
  const hasBranchCodeOptions = () => {
    return allBranchCodeOptions.value && allBranchCodeOptions.value.length > 0;
  };

  const hasBranchOuOptions = () => {
    return branchOuOptions.value && branchOuOptions.value.length > 0;
  };

  const hasRemoteCallFlags = () => {
    return remoteCallFlags.value && remoteCallFlags.value.length > 0;
  };

  const hasTargetUserMarks = () => {
    return targetUserMarks.value && targetUserMarks.value.length > 0;
  };

  // 檢查匯入參考資料是否已載入
  const hasImportData = () => {
    return allRoles.value.length > 0 && allFunctions.value.length > 0;
  };

  // 檢查是否已載入
  const hasAllOuidOptions = () => {
    return allOuIds.value && allOuIds.value.length > 0;
  };

  return {
    systemOptions,
    departmentOptions,
    branchOuOptions,
    allBranchCodeOptions,
    allUserKinds,
    remoteCallFlags,
    targetUserMarks,
    ouKindList,
    roleKindOptions,
    allRoles,
    allFunctions,
    allOrganizations,
    currentSystemId,
    userInfo,
    defaultRoles,
    allFunctionIds,
    exmLevelOptions,
    allOuIds,

    setUserInfo,
    setDefaultRoles,
    setBranchOuOptions,
    setSystemOptions,
    setDepartmentOptions,
    setBranchCodeOptions,
    setRemoteCallFlags,
    setTargetUserMarks,
    setOuKindList,
    setRoleKindOptions,
    setAllRoles,
    setAllFunctions,
    setUserKindOptions,
    setOrganizationOptions,
    setFunctionIdOptions,
    setExmLevelOptions,
    setAllOuidOptions,
    clear,
    hasSystemOptions,
    hasDepartmentOptions,
    hasRoleKindOptions,
    hasBranchCodeOptions,
    hasImportData,
    hasBranchOuOptions,
    hasRemoteCallFlags,
    hasTargetUserMarks,
    hasAllOuidOptions
  };
});
