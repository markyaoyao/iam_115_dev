<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="inputSystemId"> 系統 </label>
                <BaseSelect
                  v-model="formData.systemId"
                  :options="systemOptions"
                  @blur="validateField('systemId')"
                  @change="handleSystemChange"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair inline-flex-group">
                <label class="pair-label" for="rdoRoleType"> 角色類別 </label>
                <BFormRadioGroup
                  id="roleType"
                  v-model="formData.roleType"
                  class="ms-3"
                  :options="roleTypeOptions"
                  name="roleType"
                  @change="onRadioRoleTypeChange"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="inputRoleId"> 角色 </label>
                <BaseSelect
                  v-model="formData.roleKey"
                  :options="rolesOptions"
                  @change="handleRoleSelect"
                />
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>
    <div class="mt-4">
      <DisplayTable
        :items="displayedRecords"
        :totalCount="totalCount"
        :pageIndex="pageIndex"
        :pageSize="pageSize"
        :onRefresh="refresh"
        :onPageChange="handlePageChange"
        :isLoading="isLoading"
        :defaultButtonGroup="true"
      >
        <!-- 表頭 -->
        <template #table-header>
          <th class="text-center">功能代碼</th>
          <th class="text-center">功能名稱</th>
          <th class="text-center">權限</th>
        </template>

        <!-- 表身 -->
        <template #table-row="{ item }">
          <tr>
            <td class="text-center">{{ item.funId }}</td>
            <td class="text-center">{{ item.funName }}</td>

            <!-- 按鈕權限：唯讀顯示 -->
            <td class="text-start">
              <div class="d-flex flex-wrap gap-3">
                <label
                  v-for="perm in item.permissionsList"
                  :key="perm.permissionsId"
                  class="d-inline-flex align-items-center gap-1"
                >
                  <input
                    type="checkbox"
                    :checked="item.permissionState?.[perm.permissionsId] === true"
                    disabled
                    class="readonly-checkbox"
                  />
                  {{ perm.permissionsName }}
                </label>
              </div>
            </td>
          </tr>
        </template>
      </DisplayTable>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1031S03'
});
import { ref, reactive, onMounted, onActivated } from 'vue';

// 按鈕與區塊狀態控制
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// Auth Context
import { authContext } from '@/stores/auth';

// Import API modules
import { iamnc1031 } from '@/api/modules/request';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Alert Store for error notifications
const alertStore = useAlertStore();

// System Store for shared data
const systemStore = useSystemStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態

// 按鈕載入狀態管理
const { executeWithLoading } = useButtonLoadingState(controlDisableMaps.IAMNC1031);

// 其他狀態變數
const systemOptions = ref([]);
const roleKindOptions = ref([]);
const rolesOptions = ref([]);

// 表格欄位定義
const tableColumns = [
  {
    key: 'applyDate',
    title: '是否為機敏資料',
    style: { width: '12%', textAlign: 'center' }
  },
  {
    key: 'functionId',
    title: '程式代碼',
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'functionName',
    title: '程式名稱',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'functionDesc',
    title: '程式描述',
    style: { width: '20%', textAlign: 'center' }
  }
];

// 儲存完整的角色清單（用於本地篩選）
const allRoleList = ref([]);

// 功能清單資料
const selectedFunctions = ref([]);
const displayedRecords = ref([]); // ✅ 用於顯示的資料

// ========== Pagination and Table Properties ==========
const totalCount = ref(0);
const pageIndex = ref(1);
const pageSize = ref(10);
const isLoading = ref(false);

// ========== Table and Pagination Handlers ==========
/**
 * Refresh table data
 */
const refresh = async () => {
  await handleRoleMapping();
};

/**
 * Handle item selection from the table
 * @param {Object} item - Selected function item
 */
const handleSelectItem = (item) => {
  if (!item) {
    return;
  }

  // You can customize this behavior based on your requirements
  // For example, navigate to detail page or show a modal
  alertStore.show(`已選取功能: ${item.functionName} (${item.functionId})`, 'info', {
    blockInteraction: false
  });
};

/**
 * Handle page change event
 * @param {number} newPage - New page number
 */
const handlePageChange = async (newPage) => {
  pageIndex.value = newPage;
  // 重新查詢當前頁資料
  if (formData.systemId && formData.roleId) {
    try {
      isLoading.value = true;
      await queryRoleAuthorizedFunctions();
    } catch (error) {
      const errorMessage = getErrorMessage(error, '查詢頁面資料失敗');
      alertStore.show(errorMessage, 'danger');
    } finally {
      isLoading.value = false;
    }
  }
};

// 表單預設數據
const defaultFormData = {
  systemId: 'MED3', // 預設為 'MED3'
  roleKindId: '全部類別', // 預設為「全部類別」
  roleId: '',
  roleType: '1', // 角色類別目前只提供系統預設角色，預設值要與 roleTypeOptions 一致，
                 // 否則單選鈕會指向不存在的選項而顯示為未選取
  roleKey: '', // 角色下拉的複合鍵 ROLE_TYPE|OU_ID|ROLE_ID
  ouId: '' // 組織單位，與 roleType 共同構成角色鍵
};

// 查詢角色類別只提供系統預設角色。ROLE_TYPE='2'（自訂角色）的資料模型仍在，
// 相關分支也保留著，日後要開放只需把選項加回來。
const roleTypeOptions = [{ value: '1', text: '系統預設角色' }];

const formData = reactive({ ...defaultFormData });

/**
 * 參數建構函式 - 根據不同 API 用途建構對應的參數
 * @param {Object} data - 表單資料 (formData)
 * @param {string} type - API 類型: 'init' | 'getSelected'
 * @returns {Object} API 參數物件
 */
const createApiParams = (data, type = 'init') => {
  // 通用的身份驗證參數
  const authParams = {
    loginUserId: authContext.userId,
    branchCode: authContext.loginBranchCode
  };

  switch (type) {
    // 初始化資料
    case 'init':
      return {
        ...authParams,
        systemId: data.systemId || ''
      };
    case 'getSelected':
      // 角色的識別鍵是 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
      // 四欄都要帶，否則會跨到其他組室的同名角色
      return {
        SystemId: data.systemId || '',
        BusCode: '', // 不使用業務代碼篩選
        RoleId: data.roleId || '',
        RoleType: data.roleType || '',
        OuId: data.ouId || '',
        PageIndex: pageIndex.value,
        PageSize: pageSize.value
      };
    default:
      return {};
  }
};

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage) => {
  // 優先使用 response.message
  if (response.message) {
    return response.message;
  }

  // 處理 data.Message 的情況
  if (response.data && response.data.Message) {
    if (Array.isArray(response.data.Message)) {
      // 如果 Message 是陣列，取第一個錯誤訊息
      return response.data.Message.length > 0 ? response.data.Message[0] : defaultMessage;
    } else if (typeof response.data.Message === 'string') {
      return response.data.Message;
    }
  }

  return defaultMessage;
};

// ========== 資料處理函數 ==========

/**
 * 處理角色類別清單
 * @param {Array} roleKindList - API 回傳的角色類別字串陣列
 * @returns {Array} 處理後的角色類別選項（含「全部類別」）
 */
const handleRoleKindListData = (roleKindList) => {
  if (!roleKindList || !Array.isArray(roleKindList)) {
    return ['全部類別'];
  }
  return ['全部類別', ...roleKindList];
};

/**
 * 處理角色清單
 * @param {Array} roleList - API 回傳的角色物件陣列
 * @returns {Object} { fullDataList: 完整資料陣列, selectOptions: 下拉選單選項 }
 */
const handleRoleListData = (roleList) => {
  if (!roleList || !Array.isArray(roleList)) {
    return { fullDataList: [], selectOptions: [] };
  }

  // 儲存完整資料（包含 roleKindId 等所有欄位，供本地篩選使用）
  const fullDataList = roleList.map((item) => ({
    value: item.value,
    label: item.label,
    roleKindId: item.roleKind, // 保留 roleKindId 用於篩選
    ...item // 保留所有其他欄位
  }));

  // 格式化為下拉選單選項（僅含 value 和格式化的 label）
  const selectOptions = fullDataList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));

  return {
    fullDataList, // 完整資料（用於篩選邏輯）
    selectOptions: [{ value: '', label: '' }, ...selectOptions] // UI 顯示選項
  };
};

/**
 * 根據角色類別篩選角色
 * @param {string} roleKindId - 角色類別 ID
 * @param {Array} allRoles - 完整的角色清單
 * @returns {Array} 篩選後的角色選項
 */
const filterRolesByKind = (roleKindId, allRoles) => {
  if (!allRoles || allRoles.length === 0) {
    return [];
  }

  // 空白選項
  const emptyOption = { value: '', label: '' };

  // 如果是「全部類別」，返回所有角色
  if (roleKindId === '全部類別') {
    const options = allRoles.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));
    return [emptyOption, ...options];
  }

  // 根據 roleKindId 篩選
  const filtered = allRoles.filter((item) => item.roleKindId === roleKindId);
  const options = filtered.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
  return [emptyOption, ...options];
};

// 事件處理
// 角色的複合鍵（ROLE_TYPE|OU_ID|ROLE_ID），供下拉的 value 使用。
// 自訂角色同一個 ROLE_ID 會存在於多個組室，只用 roleId 當 value 會撞值。
const makeRoleKey = (r) => `${r.roleType}|${r.ouId}|${r.roleId}`;

// 依「角色類別」(ROLE_TYPE) 決定角色下拉內容
const applyRoleTypeToRoleOptions = () => {
  const matched = allRoleList.value.filter((r) => r.roleType === formData.roleType);

  rolesOptions.value = [
    { value: '', label: '' },
    ...matched.map((r) => ({
      value: makeRoleKey(r),
      label: formData.roleType === '2' ? `${r.roleId} - ${r.roleName} (${r.ouId})` : r.label
    }))
  ];

  if (matched.length === 0) {
    alertStore.show(
      formData.roleType === '1' ? '查無系統預設角色' : '該系統無自訂角色，請建立角色後再使用',
      'warning',
      { blockInteraction: false }
    );
  }
};

// 由下拉選取角色：把複合鍵拆回三個欄位後再查詢
const handleRoleSelect = async () => {
  const [roleType, ouId, roleId] = (formData.roleKey || '').split('|');
  formData.roleType = roleType || formData.roleType;
  formData.ouId = ouId || '';
  formData.roleId = roleId || '';
  await handleRoleMapping();
};

const onRadioRoleTypeChange = () =>
  executeWithLoading('cmdRoleType', async () => {
    // 換了角色類別，原本選的角色與查詢結果都不再有效
    selectedFunctions.value = [];
    rolesOptions.value = [];
    formData.roleId = '';
    formData.roleKey = '';
    formData.ouId = '';

    displayedRecords.value = [];
    totalCount.value = 0;
    pageIndex.value = 1;
    queryStatus.value = 'Init';

    applyRoleTypeToRoleOptions();
  });

// ========== 初始化與資料載入 ==========

// mutex promise，避免重複初始化
let initializationPromise = null;

// 追蹤上一次的系統 ID，用於檢測真正的系統變更
let previousSystemId = null;

// 初始化資料載入（主函數）
const initializeData = async () => {
  // 如果已經在初始化中，直接返回現有的 promise
  if (initializationPromise) {
    return initializationPromise;
  }

  initializationPromise = (async () => {
    loadingStore.show('正在初始化頁面資料...');

    try {
      // 恢復表單預設值。這裡曾寫死 '2'，會蓋掉 defaultFormData；
      // 角色類別目前只提供系統預設角色，寫死成不存在的選項會讓單選鈕顯示為未選取，
      // 角色下拉也會篩到空的。改為沿用 defaultFormData，不要在兩個地方各定義一次。
      formData.roleType = defaultFormData.roleType;
      formData.roleKindId = '全部類別';
      formData.roleId = '';

      // 清空本地狀態（保留 systemOptions）
      roleKindOptions.value = [];
      rolesOptions.value = [];
      allRoleList.value = [];
      selectedFunctions.value = [];

      // 清空 systemStore 中的角色相關資料
      systemStore.setRoleKindOptions([]);
      systemStore.setAllRoles([]);
      systemStore.setDefaultRoles([]);

      // 調用初始化 API
      const initParams = createApiParams(formData, 'init');
      const response = await iamnc1031.initData(initParams);

      // 檢查回應格式
      if (!response) {
        alertStore.show('初始化 API 無回應', 'danger');
        return;
      }

      // 處理成功回應
      if (response.result !== false) {
        const data = response.data || response;

        // 處理系統清單
        if (data.systemList && Array.isArray(data.systemList)) {
          systemOptions.value = data.systemList.map((item) => ({
            value: item.value,
            label: `${item.value} - ${item.label}`
          }));

          // 將系統清單存入 systemStore
          systemStore.setSystemOptions(systemOptions.value);
        }

        // 角色清單取自 permissionRoleList（後端讀 IAMCO_ROLE，與 IAMNC1030S01 同一張表）。
        // 每筆都含完整的四段鍵 apId / roleType / ouId / roleId。
        // 舊的 roleList / defaultRoleList / roleKindList 讀的是 IAMNO_ROLE，
        // 該表在此資料模型下已不使用，故不再取用。
        allRoleList.value = (data.permissionRoleList ?? []).map((r) => ({
          ...r,
          value: r.roleId,
          label: `${r.roleId} - ${r.roleName}`
        }));

        systemStore.setAllRoles(
          allRoleList.value.map((r) => ({ code: r.roleId, name: r.roleName }))
        );

        // 依目前的角色類別（ROLE_TYPE）決定角色下拉內容
        applyRoleTypeToRoleOptions();

        queryStatus.value = 'Init';

        // 更新系統追蹤變數
        previousSystemId = formData.systemId;
      } else {
        // 處理 API 回傳的錯誤
        const errorMessage = getErrorMessage(response, '初始化失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '初始化資料載入失敗');
      alertStore.show(errorMessage, 'danger');
    } finally {
      loadingStore.hide();
      initializationPromise = null;
    }
  })();

  return initializationPromise;
};

// ========== 新增：狀態快取 ==========
const stateCache = ref(new Map());

// ========== 查詢角色已授權功能的按鈕權限狀態（含勾選狀態） ==========
const queryRoleAuthorizedFunctions = async () => {
  // 角色的識別鍵是 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
  // 四欄都要帶，否則會跨到其他組室的同名角色
  const payload = {
    SystemId: formData.systemId,
    BusCode: '', // 不使用業務代碼篩選
    RoleId: formData.roleId,
    RoleType: formData.roleType,
    OuId: formData.ouId,
    PageIndex: pageIndex.value,
    PageSize: pageSize.value
  };

  const response = await iamnc1031.queryRoleAuthorizedFunctionsWithButtonState(payload);
  if (!response) {
    throw new Error('查詢角色功能權限 API 無回應');
  }
  if (response.result === false) {
    throw response;
  }

  const data = response.data ?? {};
  totalCount.value = data.totalCount ?? 0;
  pageIndex.value = data.pageIndex ?? pageIndex.value;

  // 清空快取
  stateCache.value.clear();

  displayedRecords.value = (data.items ?? []).map((row) => {
    const functionChecked = row.functionChecked ?? false;

    const permissionState = {};
    (row.permissionsList ?? []).forEach((p) => {
      const pid = p.permissionsId;
      permissionState[pid] = p.isChecked ?? false;
    });

    // 儲存到快取
    stateCache.value.set(row.funId, {
      functionChecked,
      permissionState
    });

    return {
      funId: row.funId,
      funName: row.funName,
      permissionsList: row.permissionsList ?? [],
      functionChecked,
      permissionState
    };
  });
};

// 對應角色功能 - 搜尋角色
const handleRoleMapping = () =>
  executeWithLoading('cmdCorrespondingRole', async () => {
    if (!formData.systemId || !formData.roleId) {
      alertStore.show('請先選擇系統和角色', 'warning', {
        blockInteraction: false
      });
      return;
    }

    try {
      isLoading.value = true;
      pageIndex.value = 1;

      alertStore.show('正在載入角色功能...', 'info', {
        blockInteraction: false,
        timeout: 0
      });

      // 使用統一的 API 查詢角色功能權限
      await queryRoleAuthorizedFunctions();

      alertStore.show(`查詢完成\n共 ${totalCount.value} 筆功能`, 'success', {
        blockInteraction: false
      });
      queryStatus.value = 'HasData';
    } catch (error) {
      const errorMessage = getErrorMessage(error, '查詢角色功能失敗');
      alertStore.show(errorMessage, 'danger');
    } finally {
      isLoading.value = false;
    }
  });

// 系統變更處理
const handleSystemChange = async (value) => {
  // 檢查是否真的發生系統變更
  // 使用 previousSystemId 來判斷，而不是 formData.systemId
  // 因為 v-model 會在 @change 觸發前更新 formData.systemId
  if (previousSystemId === value) {
    return;
  }

  // 更新追蹤變數
  previousSystemId = value;

  // 清空所有相關資料
  selectedFunctions.value = [];
  displayedRecords.value = [];
  totalCount.value = 0;
  formData.roleKindId = '全部類別';
  formData.roleId = '';

  // 清空本地狀態
  roleKindOptions.value = [];
  rolesOptions.value = [];
  allRoleList.value = [];

  // 重置 mutex，允許重新初始化
  initializationPromise = null;

  // 使用新的系統 ID 重新初始化
  await initializeData();
};

// 角色類別變更處理 - 使用本地篩選，不再呼叫 API
const handleRoleKindChange = (value) => {
  // 清空已選取功能
  selectedFunctions.value = [];
  formData.roleKindId = value;
  formData.roleId = '';

  // ✅ 清空顯示的功能清單
  displayedRecords.value = [];
  totalCount.value = 0;
  pageIndex.value = 1;
  queryStatus.value = 'Init';

  // 如果沒有完整的角色清單，提示使用者
  if (!allRoleList.value || allRoleList.value.length === 0) {
    rolesOptions.value = [];
    alertStore.show('請先選擇系統以載入角色清單', 'warning', { blockInteraction: false });
    return;
  }

  // 使用本地篩選函數根據 roleKindId 篩選角色
  rolesOptions.value = filterRolesByKind(value, allRoleList.value);

  // 顯示篩選結果
  if (rolesOptions.value.length > 0) {
    const message =
      value === '全部類別'
        ? `載入所有角色: ${rolesOptions.value.length} 個`
        : `載入角色類別 [${value}]: ${rolesOptions.value.length} 個角色`;
    alertStore.show(message, 'success', { blockInteraction: false });
  } else {
    const message =
      value === '全部類別' ? '該系統內無可用角色' : `角色類別 [${value}] 下無可用角色`;
    alertStore.show(message, 'info', { blockInteraction: false });
  }
};

// ===========================
// 生命週期管理
// ===========================

/**
 * 組件首次掛載時執行
 */
onMounted(async () => {
  try {
    selectedFunctions.value = [];
    await initializeData();
  } catch {
    alertStore.show('頁面初始化失敗', 'danger');
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * keep-alive 恢復時執行
 */
onActivated(() => {
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});
</script>

<style lang="scss" scoped>
/* 機敏資料標記樣式 */
.sensitive-mark {
  color: #dc3545;
  font-size: 1.25rem;
  font-weight: bold;
}
</style>
