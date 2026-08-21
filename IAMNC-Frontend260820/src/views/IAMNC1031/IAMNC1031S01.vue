<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemId }"
                  for="inputSystemId"
                >
                  系統
                </label>
                <BaseSelect
                  v-model="formData.systemId"
                  :options="systemOptions"
                  :class="{ 'is-invalid': validationErrors.systemId }"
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
                  @change="handleRoleTypeChange"
                />
                <label class="pair-label" for="inputRoleKindId"> 角色種類 </label>
                <BaseSelect
                  v-model="formData.roleKindId"
                  :disabled="formData.roleType == '1'"
                  :options="roleKindOptions"
                  :class="{ 'is-invalid': validationErrors.roleKindId }"
                  @change="handleRoleKindChange"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.roleId }"
                  for="inputRoleId"
                >
                  角色
                </label>
                <div class="inline-flex-group gap-2">
                  <BaseSelect
                    v-model="formData.roleId"
                    :options="rolesOptions"
                    @change="handleRoleChange"
                  />
                  <BFormInput id="inputRoleId" v-model="formData.roleId" />
                  <BButton variant="outline-success" @click="handleRoleChange"> 尋找 </BButton>
                </div>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <div class="mt-4">
      <!-- <RoleFunctionPanel
        ref="roleFunctionPanelRef"
        v-model:function-list="availableFunctions"
        v-model:selected-function-list="selectedFunctions"
        :init-pulse="initPulse"
        :form-data="formData"
        :first-folder-options="firstFolderOptions"
        @update:first-folder="handleFirstFolderChange"
        @update="handleUpdate"
      /> -->
      <div class="form-pair">
        <label class="pair-label is-required">子系統代號</label>
        <BaseSelect
          v-model="formData.busCode"
          :options="busCodeOptions"
          :disabled="!formData.roleId || busCodeOptions.length === 0"
          @change="handleBusCodeChange"
        />
      </div>
      <DisplayTable
        :items="displayedRecords"
        :totalCount="totalCount"
        :pageIndex="pageIndex"
        :pageSize="pageSize"
        :onRefresh="refreshAll"
        :onPageChange="handlePageChange"
        :isLoading="isLoading"
        :defaultButtonGroup="false"
      >
        <!-- 表頭：不要「全選」checkbox -->
        <template #table-header>
          <th class="text-center">
            <!--  v-model="selectAll"
                :indeterminate.prop="isIndeterminate"
                @change="toggleSelectAll" -->
            <input type="checkbox" />
            全選
          </th>
          <th class="text-center">功能代碼</th>
          <th class="text-center">功能名稱</th>
          <th class="text-center">使用對象註記</th>
          <th class="text-center">顯示與否</th>
          <th class="text-center">操作</th>
        </template>

        <!-- 表身 -->
        <template #table-row="{ item }">
          <tr>
            <!-- 功能層級 checkbox：只影響該列（不做全選整頁） -->
            <td class="text-center">
              <input
                type="checkbox"
                v-model="item.functionChecked"
                @change="onFunctionCheckChange(item)"
              />
            </td>

            <td class="text-center">{{ item.funId }}</td>
            <td class="text-center">{{ item.funName }}</td>

            <!-- 按鈕權限：每列只顯示自己的 permissionsList -->
            <td class="text-start">
              <div class="d-flex flex-wrap gap-3">
                <label
                  v-for="perm in item.permissionsList"
                  :key="perm.permissionsId"
                  class="d-inline-flex align-items-center gap-1"
                >
                  <input
                    type="checkbox"
                    v-model="item.permissionState[perm.permissionsId]"
                    @change="onPermissionToggle(item, perm.permissionsId)"
                  />
                  {{ perm.permissionsName }}
                </label>
              </div>
            </td>
            <td></td>
            <td>
              <div class="d-flex flex-column justify-content-center align-items-center gap-2">
                <BButton>設定按鈕</BButton>
                <BButton>資料權限</BButton>
              </div>
            </td>
          </tr>
        </template>
      </DisplayTable>
    </div>
    <div class="inline-flex-group d-flex justify-content-center my-4">
      <!-- <BButton variant="outline-success" @click="handleUpdate">
        <span
          v-if="buttonLoading.cmdUpdate"
          class="spinner-border spinner-border-sm me-1"
          role="status"
          aria-hidden="true"
        /> -->
      <BButton
        v-show="allowed('Update')"
        variant="outline-success"
        @click="updateRoleFunctionByPermissions"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdUpdate" />
        更正
      </BButton>
      <BButton variant="outline-success" @click="handleQuery" v-show="allowed('Query')">
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdQuery" />
        查詢
      </BButton>
      <BButton variant="outline-success" @click="handleClear" v-show="allowed('Clear')">
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdCls" />
        清除
      </BButton>
      <BButton variant="outline-success" @click="handleImport" v-show="allowed('Import')">
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdImport" />
        匯入
      </BButton>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1031S01'
});
import { ref, reactive, onMounted, onActivated, computed } from 'vue';
import { useRouter } from 'vue-router';

import RoleFunctionPanel from './RoleFunctionPanel.vue';

// 按鈕與區塊狀態控制
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// Auth Context
import { authContext } from '@/stores/auth';

// Import API modules
import { iamnc1031 } from '@/api/modules/request';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Router
const router = useRouter();

// Alert Store for error notifications
const alertStore = useAlertStore();

// System Store for shared data
const systemStore = useSystemStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
// Button權限控制
const { allowed } = usePageButtonPermission();

// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1031
);

// ✅ 新增：表格載入狀態
const isLoading = ref(false);

// 其他狀態變數
const systemOptions = ref([]);
const roleKindOptions = ref([]);
const rolesOptions = ref([]);
const firstFolderOptions = ref([]);
const busCodeOptions = ref([]); // ✅ 新增

// 儲存完整的角色清單（用於本地篩選）
const allRoleList = ref([]);

// RoleFunctionPanel 的 ref
const roleFunctionPanelRef = ref(null);

// 功能清單資料
const availableFunctions = ref([]);
const selectedFunctions = ref([]);
const initPulse = ref(0); // 用於觸發子組件初始化

// 表單預設數據
const defaultFormData = {
  systemId: 'MED3', // 預設為 'MED3'
  roleType: '1', // 角色類別：1=系統預設角色、2=自訂角色（對應 ROLE_TYPE）
  roleKindId: '全部類別', // 角色種類：對應 ROLE_KIND，預設為「全部類別」
  roleId: '',
  busCode: '', // 子系統代號，選完角色後才帶入
  firstFolderId: '' // 首層目錄預設為空
};

// 角色類別（ROLE_TYPE）。值與文字比照 IAMNC1031S03，
// 規格書 doc/IAMCO_ROLE.xlsx 的定義為 1-系統預設角色、2-自訂單位角色
const roleTypeOptions = [
  { value: '1', text: '系統預設角色' },
  { value: '2', text: '自訂角色' }
];

// 表單驗證狀態
const validationErrors = reactive({
  systemId: false,
  roleKindId: false,
  roleId: false
});

const formData = reactive({ ...defaultFormData });

/**
 * 參數建構函式 - 根據不同 API 用途建構對應的參數
 * @param {Object} data - 表單資料 (formData)
 * @param {string} type - API 類型: 'init' | 'validate' | 'update' | 'getSelected' | 'getAvailable'
 * @param {Object} additionalParams - 額外參數（如 firstFolderId）
 * @returns {Object} API 參數物件
 */
const createApiParams = (data, type = 'update', additionalParams = {}) => {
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

    // 驗證功能互斥性 - 直接返回字符串數組 List<string>
    case 'validate': {
      return selectedFunctions.value.map((item) => item.value);
    }

    // 更新角色功能
    case 'update': {
      const selectedFunctionIds = selectedFunctions.value.map((item) => item.value);
      return {
        ...authParams,
        SystemId: data.systemId,
        RoleKindId: data.roleKindId === '全部類別' ? '' : data.roleKindId,
        RoleId: data.roleId,
        SelectedFunctions: selectedFunctionIds
      };
    }

    // 取得已選取的功能清單
    case 'getSelected':
      return {
        systemId: data.systemId,
        roleId: data.roleId
      };

    // 取得可選取的功能清單
    case 'getAvailable': {
      const selectedFunctionIds = selectedFunctions.value.map((item) => item.value);
      return {
        ...authParams,
        SystemId: data.systemId,
        FirstFolderId: additionalParams.firstFolderId || '',
        RoleId: data.roleId || '',
        SelectedFunctions: selectedFunctionIds,
        BranchCode: authContext.loginBranchCode,
        LoginUserId: authContext.userId
      };
    }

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

// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'systemId':
      validationErrors.systemId = !formData.systemId || formData.systemId.trim() === '';
      break;
    case 'roleKindId':
      validationErrors.roleKindId = !formData.roleKindId || formData.roleKindId.trim() === '';
      break;
    case 'roleId':
      validationErrors.roleId = !formData.roleId || formData.roleId.trim() === '';
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('systemId');
  validateField('roleKindId');
  validateField('roleId');

  return !validationErrors.systemId && !validationErrors.roleKindId && !validationErrors.roleId;
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.systemId = false;
  validationErrors.roleKindId = false;
  validationErrors.roleId = false;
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

/**
 * 處理第一層目錄清單
 * @param {Array} firstFolderList - API 回傳的第一層目錄陣列
 * @returns {Array} 格式化後的目錄選項
 */
const handleFirstFolderListData = (firstFolderList) => {
  if (!firstFolderList || !Array.isArray(firstFolderList)) {
    return [];
  }

  return firstFolderList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
};

// ========== 初始化與資料載入 ==========

// mutex promise，避免重複初始化
let initializationPromise = null;

// 初始化資料載入（主函數）
const initializeData = async () => {
  // 如果已經在初始化中，直接返回現有的 promise
  if (initializationPromise) {
    return initializationPromise;
  }

  initializationPromise = (async () => {
    loadingStore.show('正在初始化頁面資料...');
    try {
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
        const loadResults = [];

        // 處理系統清單
        if (data.systemList && Array.isArray(data.systemList)) {
          systemOptions.value = data.systemList.map((item) => ({
            value: item.value,
            label: `${item.value} - ${item.label}`
          }));
          loadResults.push(`系統清單: ${systemOptions.value.length} 筆`);

          // 將系統清單存入 systemStore 供其他頁面使用（如 IAMNC1031S02 匯入頁面）
          systemStore.setSystemOptions(systemOptions.value);
        }

        // 處理角色種類清單（ROLE_KIND）- 使用獨立函數
        roleKindOptions.value = handleRoleKindListData(data.roleKindList);
        systemStore.setRoleKindOptions(roleKindOptions.value);
        if (data.roleKindList && Array.isArray(data.roleKindList)) {
          loadResults.push(`角色種類: ${data.roleKindList.length} 筆 (含全部類別)`);
        }

        // 處理角色清單 - 使用獨立函數，儲存完整資料並生成選項
        const roleResult = handleRoleListData(data.roleList);
        allRoleList.value = roleResult.fullDataList; // 儲存完整資料供本地篩選
        rolesOptions.value = roleResult.selectOptions; // 綁定到下拉選單
        if (roleResult.fullDataList.length > 0) {
          loadResults.push(`角色清單: ${roleResult.fullDataList.length} 筆`);

          // 將全角色清單存入 systemStore 供匯入頁面使用
          const allRoles = roleResult.fullDataList.map((item) => ({
            code: item.value,
            name: item.label
          }));
          systemStore.setAllRoles(allRoles);
        }

        // 預設角色（ROLE_TYPE=1）存入 store，供角色類別切換與其他頁面使用
        if (data.defaultRoleList) {
          systemStore.setDefaultRoles(
            data.defaultRoleList.map((item) => ({
              value: item.value,
              label: `${item.value} - ${item.label}`
            }))
          );
        }

        // 依目前的角色類別決定角色下拉要吃哪一份清單
        applyRoleTypeToRoleOptions();

        // 處理第一層目錄清單 - 使用獨立函數
        firstFolderOptions.value = handleFirstFolderListData(data.firstFolderList);
        if (data.firstFolderList && Array.isArray(data.firstFolderList)) {
          loadResults.push(`第一層目錄: ${data.firstFolderList.length} 筆`);
        }

        queryStatus.value = 'Init'; // 設定初始狀態
        // 子系統代號改到「選完角色」才帶入（handleRoleChange），
        // 原本在這裡呼叫 getFunctionsBusCode() 並倚賴它觸發 @change="handleBusCodeChange"，
        // 但 busCode 是程式指派的、不會觸發 @change，因此首次載入時下方表格永遠是空的。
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

// ========================================
// 輔助函式：驗證功能互斥性
// ========================================
/**
 * 步驟 1: 驗證功能互斥性
 * 檢查已選取的功能中，H 和 B 是否互斥
 * @returns {boolean} true: 驗證通過，false: 驗證失敗
 */
const validateFunctionExclusive = async () => {
  try {
    // 準備驗證參數
    const validationParams = createApiParams(formData, 'validate');

    // 呼叫驗證 API
    const response = await iamnc1031.validateFunctionExclusive(validationParams);

    // 檢查驗證結果
    if (response.result === false) {
      // 驗證失敗，顯示錯誤訊息
      const errorMessage = getErrorMessage(response, '功能互斥驗證失敗');
      alertStore.show(errorMessage, 'danger');
      return false;
    }

    // 檢查是否有互斥錯誤
    if (response.data && response.data.hasConflict) {
      // 有互斥衝突
      const conflictMessage =
        response.data.message || '已選取的功能中存在互斥項目（H 和 B 不可同時選取）';
      alertStore.show(conflictMessage, 'warning', { blockInteraction: false });
      return false;
    }

    // 驗證通過
    return true;
  } catch (error) {
    alertStore.show(`驗證功能互斥性時發生錯誤: ${error.message}`, 'danger');
    return false;
  }
};

// ========================================
// 輔助函式：執行角色功能更新
// ========================================
/**
 * 步驟 2: 執行角色功能更新
 * 驗證通過後，真正執行更新作業
 */
const updateRoleFunctions = async () => {
  const updateParams = createApiParams(formData, 'update');

  try {
    const response = await iamnc1031.updateRoleFunction(updateParams);
    if (response.result) {
      // 更新成功
      if (response.data) {
        alertStore.show('更正成功', 'success', { blockInteraction: false });

        // 清空時機 4：更正成功後
        // 清空原因：首層目錄被重設為空值，需清空可選取功能清單
        availableFunctions.value = [];
        selectedFunctions.value = []; // 同時清空已選取功能
        formData.firstFolderId = ''; // 重設首層目錄

        // 觸發子組件更新
        initPulse.value += 1;

        // 更新成功後保持有資料狀態
        queryStatus.value = 'HasData';
      }
    } else {
      // 更新失敗
      const errorMessage = getErrorMessage(response, '更正失敗');
      alertStore.show(errorMessage, 'danger');
    }
  } catch (error) {
    alertStore.show(`更新角色功能時發生錯誤: ${error.message}`, 'danger');
  }
};

// ========================================
// 按鈕處理函式：更正
// ========================================
const handleUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    try {
      // ========== 步驟 0: 前端基本驗證 ==========
      if (!validateForm()) {
        alertStore.show('請填寫必填欄位', 'warning', { blockInteraction: false });
        return;
      }

      // ========== 步驟 1: 呼叫 ValidateFunctionExclusive ==========
      // 🎯 驗證 H 和 B 是否互斥
      const isExclusiveValid = await validateFunctionExclusive();
      if (!isExclusiveValid) {
        return; // 驗證失敗，阻止更新
      }

      // ========== 步驟 2: 呼叫 UpdateRoleFunctions ==========
      // ✅ 驗證通過，執行更新
      await updateRoleFunctions();
    } catch (error) {
      alertStore.show(`更正過程中發生錯誤: ${error.message}`, 'danger');
    }
  });

const handleClear = () =>
  executeWithLoading('cmdCls', async () => {
    Object.assign(formData, defaultFormData);

    // 清空時機 3（可選取功能）& 清空時機 4（已選取功能）：清除
    // 清空原因：使用者點擊清除按鈕，重置所有表單與清單
    availableFunctions.value = [];
    selectedFunctions.value = [];

    queryStatus.value = 'Init';
    clearValidationErrors();

    // 觸發子組件清除
    initPulse.value += 1;

    alertStore.show('表單已清除', 'success', { blockInteraction: false });
  });

// 對應角色功能 - 搜尋角色
const handleRoleMapping = () =>
  executeWithLoading('cmdCorrespondingRole', async () => {
    // 防護檢查：確保 formData 存在且有必要資料
    if (!formData) {
      alertStore.show('表單資料未初始化', 'warning', { blockInteraction: false });
      return;
    }

    if (!formData.systemId) {
      return;
    }

    if (!formData.roleKindId) {
      return;
    }

    // 角色選擇為空時的清空處理
    // 清空原因：使用者選擇了空白選項，應清空所有角色相關的資料
    if (!formData.roleId) {
      availableFunctions.value = [];
      selectedFunctions.value = [];
      formData.firstFolderId = '';
      initPulse.value += 1; // 觸發子組件更新
      return;
    }

    // 檢查 roleId 是否存在於 roleList 中
    // const roleExists = allRoleList.value.some((role) => role.value === formData.roleId);

    // if (!roleExists) {
    //   alertStore.show(`角色 ID [${formData.roleId}] 不存在於角色清單中，請重新選擇`, 'warning', {
    //     blockInteraction: false
    //   });
    //   return;
    // }

    // 清空時機 1（可選取功能）& 清空時機 3（已選取功能）：角色變更
    // 清空原因：
    //   1. 角色變更時，首層目錄會被重設為空值，因此清空可選取功能清單
    //   2. 需要重新從 API 載入該角色的已選取程式功能
    availableFunctions.value = [];
    formData.firstFolderId = ''; // 重設首層目錄

    try {
      // 顯示載入提示（不阻止背景互動）
      alertStore.show('正在載入角色功能...', 'info', {
        blockInteraction: false,
        timeout: 0 // 不自動關閉，等 API 完成後手動關閉
      });

      // 準備查詢參數
      const searchParams = createApiParams(formData, 'getSelected');

      // 只呼叫取得已選程式功能清單
      const response = await iamnc1031.getSelectedFunctions(searchParams);
      if (response.result !== false) {
        // 更新已選功能清單資料
        const selectedFunctionData = response.data || [];
        if (Array.isArray(selectedFunctionData)) {
          // 將 API 回傳的格式轉換成 { value, label } 格式
          selectedFunctions.value = selectedFunctionData.map((item) => ({
            value: item.functionId,
            label: `${item.functionId}-${item.functionName}`
          }));
          systemStore.setDefaultRoles(selectedFunctions.value);
        } else {
          selectedFunctions.value = [];
        }

        // 觸發子組件更新
        initPulse.value += 1;

        alertStore.show(
          `角色功能載入完成\n已授權功能: ${selectedFunctions.value.length} 個`,
          'success',
          { blockInteraction: false }
        );
        // 更新狀態為有資料，啟用更正按鈕
        queryStatus.value = 'HasData';
      } else {
        const errorMessage = getErrorMessage(response, '載入角色功能失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      alertStore.show(`載入角色功能對照過程中發生錯誤: ${error.message}`, 'danger');
    }
  });

// 系統變更處理
const handleSystemChange = async (value) => {
  // 清空時機 1（已選取功能和可選取功能）：系統變更
  // 清空原因：系統變更時，所有相關資料（角色類別、角色、首層目錄、已選功能、可選取功能）都需要重新載入
  selectedFunctions.value = [];
  availableFunctions.value = [];
  formData.systemId = value;
  formData.roleType = '1'; // 重置角色類別（ROLE_TYPE）
  formData.roleKindId = '全部類別'; // 重置角色種類（ROLE_KIND）
  formData.roleId = ''; // 清空角色選擇
  formData.firstFolderId = ''; // 清空首層目錄選擇
  // 系統換了，子系統代號與下方維護清單都不再有效
  formData.busCode = '';
  busCodeOptions.value = [];
  displayedRecords.value = [];
  totalCount.value = 0;

  // 重新載入系統數據（initializeData 會自動覆蓋 roleKindOptions, rolesOptions, firstFolderOptions）
  await initializeData();
};

// 首層目錄變更處理
const handleFirstFolderChange = async (value) => {
  formData.firstFolderId = value;

  // 清空時機 2（可選取功能）：首層目錄變更
  // 清空原因：首層目錄變更時，需要重新載入該目錄下的可選取程式功能
  // 注意：不清空 selectedFunctions，已選取功能保持不變
  availableFunctions.value = [];

  // 若首層目錄為空或必要參數不完整，不呼叫 API
  if (!value || !formData.systemId) {
    return;
  }

  try {
    // 顯示載入提示
    alertStore.show('正在載入可用功能...', 'info');

    // 組合 API 參數（使用統一的參數建構函式）
    const queryParams = createApiParams(formData, 'getAvailable', {
      firstFolderId: value
    });

    // 呼叫 getAvailableFunctions API
    const response = await iamnc1031.getAvailableFunctions(queryParams);

    // 更新可用功能清單
    if (response && Array.isArray(response)) {
      availableFunctions.value = response;
      alertStore.show(`載入完成\n可用功能: ${availableFunctions.value.length} 個`, 'success', {
        blockInteraction: false
      });
    } else if (response && response.data && Array.isArray(response.data)) {
      availableFunctions.value = response.data;
      alertStore.show(`載入完成\n可用功能: ${availableFunctions.value.length} 個`, 'success', {
        blockInteraction: false
      });
    } else {
      availableFunctions.value = [];
      alertStore.show('未找到可用功能', 'info', { blockInteraction: false });
    }
  } catch (error) {
    // 網路錯誤或 HTTP 錯誤
    const errorMessage = getErrorMessage(error, '載入可用功能清單失敗');
    alertStore.show(errorMessage, 'danger');
    availableFunctions.value = [];
  }
};

// 匯入功能
const handleImport = () =>
  executeWithLoading('cmdImport', async () => {
    // 防護檢查：確保 formData 存在
    if (!formData) {
      alertStore.show('表單資料未初始化', 'warning', { blockInteraction: false });
      return;
    }

    if (!formData.systemId) {
      alertStore.show('請先選擇系統', 'warning', { blockInteraction: false });
      return;
    }

    // 跳轉到匯入頁面
    await router.push({
      name: 'IAMNC1031S02',
      query: {
        systemId: formData.systemId
      }
    });
  });

// 查詢功能 - 跳轉到 S03 查詢頁面
const handleQuery = () =>
  executeWithLoading('cmdQuery', async () => {
    // 跳轉到查詢頁面
    await router.push({
      name: 'IAMNC1031S03'
    });
  });

// ===========================
// 生命週期管理
// ===========================

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 */
onMounted(async () => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1031S01] onMounted - 組件首次掛載');
  try {
    // 1. 清空功能清單
    availableFunctions.value = [];
    selectedFunctions.value = [];

    // 2. 初始化表單（載入選項資料等）
    await initializeData();

    // eslint-disable-next-line no-console
    console.log('[IAMNC1031S01] onMounted - 初始化完成');
  } catch {
    alertStore.show('頁面初始化失敗', 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC1031S01] onMounted - 初始化失敗');
  }
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * keep-alive 恢復時執行
 * - 處理從 S02 匯入頁面返回的情況
 * - 處理從其他頁面帶回的資料（如有需要）
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1031S01] onActivated - 組件被激活');

  // ✅ 移除 query 檢查，避免破壞 keep-alive 緩存
  // keep-alive 會自動保持組件狀態，不需要特殊處理

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

// ========================================
/* ================== 狀態：分頁/表格 ================== */
const displayedRecords = ref([]);

const totalCount = ref(0);
const pageIndex = ref(1);
const pageSize = ref(10);

/* ================== DB 已選資料（同時含 Function + Button）
   funId -> { functionChecked: boolean, buttons: Set<btnId> }
================== */
const dbSelectedMap = ref(new Map());

/* ================== 跨分頁快取：funId -> { functionChecked, permissionState } ================== */
const stateCache = ref(new Map());

/* ================== 同步單列到 cache（分頁切換還原關鍵） ================== */
const syncRowToCache = (item) => {
  const allowed = new Set((item.permissionsList ?? []).map((p) => p.permissionsId));
  const sanitizedPermState = {};

  // ⭐ 用 allowed 產生完整狀態（不存在的視為 false）
  for (const pid of allowed) {
    sanitizedPermState[pid] = !!item.permissionState?.[pid];
  }

  item.permissionState = sanitizedPermState;

  stateCache.value.set(item.funId, {
    functionChecked: !!item.functionChecked,
    permissionState: { ...sanitizedPermState }
  });
};

/* ================== 功能 checkbox（Function 層級）
   規則：
   - 勾選：只表示功能層級被選（不自動全勾按鈕，避免「全選」行為）
   - 取消：該功能底下按鈕全部清空（常見規則）
================== */
const onFunctionCheckChange = (item) => {
  if (!item.functionChecked) {
    Object.keys(item.permissionState ?? {}).forEach((pid) => {
      item.permissionState[pid] = false;
    });
  }
  syncRowToCache(item);
};

/* ================== 單一按鈕勾選/取消
   規則：
   - 只影響該按鈕
   - 只要有任一按鈕為 true -> functionChecked 自動 true（因為功能已經被使用）
   - 若全部按鈕 false -> functionChecked 不強制 false（你若想強制 false，可打開下面註解）
================== */
const onPermissionToggle = (item) => {
  const anyTrue = Object.values(item.permissionState ?? {}).some((v) => v === true);

  // ⭐ permissionState 也一樣：全部取消就視為未選
  item.functionChecked = anyTrue;

  if (!anyTrue) {
    // 保險：全部取消時，確保每個 key 都是 false（避免殘留）
    Object.keys(item.permissionState ?? {}).forEach((pid) => {
      item.permissionState[pid] = false;
    });
  }

  syncRowToCache(item);
};

/* ================== 取得 DB 已選（funId + btnId，btnId=="" 代表 function 被選） ================== */
const selectPermissionsQuery = async () => {
  const payload = {
    SystemId: formData.systemId,
    BusCode: formData.busCode,
    RoleId: formData.roleId,
    PageIndex: pageIndex.value,
    PageSize: pageSize.value
  };

  const response = await iamnc1031.getSelectedFunctionsByPermissions(payload);
  if (!response) throw new Error('初始化 API 無回應');
  if (response.result === false) throw response;

  const rows = Array.isArray(response.data) ? response.data : (response.data?.items ?? []);

  // ⭐ 重查/換角色要先清掉，避免殘留
  stateCache.value.clear();

  rows.forEach((r) => {
    const funId = r.funId;
    const btnId = r.btnId; // "" 或 "Add"...

    if (!funId) return;

    if (!stateCache.value.has(funId)) {
      stateCache.value.set(funId, {
        functionChecked: true,
        permissionState: {}
      });
    } else {
      // 只要 DB 有資料，functionChecked 就應維持 true
      stateCache.value.get(funId).functionChecked = true;
    }

    // ⭐ btnId 有值：一開始就 push true（你要的）
    if (btnId) {
      stateCache.value.get(funId).permissionState[btnId] = true;
    }
  });
};

/* ================== 取得功能清單（含 permissionsList），並套用 DB 已選 + cache（跨分頁） ================== */

const functionsQuery = async () => {
  const payload = {
    SystemId: formData.systemId,
    BusCode: formData.busCode,
    RoleId: formData.roleId,
    PageIndex: pageIndex.value,
    PageSize: pageSize.value
  };

  const response = await iamnc1031.getFunctionsByPermissions(payload);
  if (!response) throw new Error('初始化 API 無回應');
  if (response.result === false) throw response;

  const data = response.data ?? {};
  totalCount.value = data.totalCount ?? 0;
  pageIndex.value = data.pageIndex ?? pageIndex.value;

  displayedRecords.value = (data.items ?? []).map((row) => {
    const cached = stateCache.value.get(row.funId);

    const functionChecked = cached?.functionChecked ?? false;

    const permissionState = {};
    (row.permissionsList ?? []).forEach((p) => {
      const pid = p.permissionsId;
      permissionState[pid] = cached?.permissionState?.[pid] ?? false;
    });

    // ⭐ 關鍵修正：不要覆寫整個 stateCache
    if (!stateCache.value.has(row.funId)) {
      stateCache.value.set(row.funId, {
        functionChecked,
        permissionState: { ...permissionState }
      });
    } else {
      const s = stateCache.value.get(row.funId);
      // 補齊缺的 permission key
      Object.keys(permissionState).forEach((pid) => {
        if (!(pid in s.permissionState)) {
          s.permissionState[pid] = permissionState[pid];
        }
      });
    }

    return {
      ...row,
      functionChecked,
      permissionState
    };
  });
};

let isRefreshing = false; // ✅ 防止重複呼叫

const refreshAll = async () => {
  // ✅ 防止重複執行
  if (isRefreshing) {
    return;
  }

  isRefreshing = true;

  try {
    pageIndex.value = 1;
    await selectPermissionsQuery();
    await functionsQuery();
  } catch (error) {
    alertStore.show(getErrorMessage(error, '初始化資料載入失敗'), 'danger');
    loadingStore.hide();
  } finally {
    isRefreshing = false;
  }
};

/* ================== 分頁 ================== */
const handlePageChange = async (page) => {
  pageIndex.value = page;
  // ⚠️ 分頁切換只需要重新 functionsQuery（顯示當頁）
  // selectPermissionsQuery 只有在「換角色/重整」才需要全量重抓
  try {
    loadingStore.show();
    await functionsQuery();
  } catch (e) {
    alertStore.show(getErrorMessage(e, '分頁載入失敗'), 'danger');
  } finally {
    loadingStore.hide();
  }
};

const buildUpdatePayload = () => {
  const selectedFunctionByPermissions = [];

  stateCache.value.forEach((state, funId) => {
    if (!state.functionChecked) return;

    const selectedPermissions = Object.entries(state.permissionState ?? {})
      .filter(([_, checked]) => checked === true)
      .map(([btnId]) => btnId);

    selectedFunctionByPermissions.push({
      funId,
      selectedPermissions
    });
  });

  return {
    systemId: formData.systemId,
    roleId: formData.roleId,
    selectedFunctionByPermissions,
    clientIpAddr: ''
  };
};

const updateRoleFunctionByPermissions = async () => {
  try {
    loadingStore.show();

    const payload = buildUpdatePayload();

    console.log(payload);
    const resp = await iamnc1031.updateByPermissions(payload);

    if (!resp || resp.success === false) {
      alertStore.show(getErrorMessage(resp, '更新失敗'), 'danger');
      return;
    }

    // 建議成功後重刷 DB+清單，讓畫面與 DB 同步
    await refreshAll();
    alertStore.show('更新成功', 'success');
  } catch (e) {
    alertStore.show(getErrorMessage(e, '更新失敗'), 'danger');
  } finally {
    loadingStore.hide();
  }
};

const getFunctionsBusCode = async () => {
  const response = await iamnc1031.getFunctionsBusCode({ systemCode: formData.systemId });

  const busList = response.data ?? [];

  if (Array.isArray(busList)) {
    busCodeOptions.value = busList
      .map((x) => {
        // 支援字串或物件
        if (typeof x === 'string') {
          return { value: x, label: x };
        }
        return {
          value: x.value ?? x.code ?? x.busCode ?? '',
          label: x.label ?? x.name ?? x.busCode ?? x.value ?? ''
        };
      })
      .filter((o) => o.value);

    // ✅ 若目前 busCode 不在清單，預設塞第一個
    if (!busCodeOptions.value.some((o) => o.value === formData.busCode)) {
      formData.busCode = busCodeOptions.value[0]?.value ?? '';
    }
  }
};

let isHandlingBusCodeChange = false; // ✅ 防止重複呼叫

const handleBusCodeChange = async () => {
  // ✅ 防止重複執行
  if (isHandlingBusCodeChange) {
    return;
  }

  isHandlingBusCodeChange = true;

  try {
    loadingStore.show();
    await refreshAll();
  } catch (error) {
    alertStore.show(`載入角色過程中發生錯誤: ${error.message}`, 'danger');
    loadingStore.hide();
  } finally {
    loadingStore.hide();
    isHandlingBusCodeChange = false;
  }
};

// 依「角色類別」(ROLE_TYPE) 決定角色下拉的來源：
//   1 = 系統預設角色 → defaultRoles，此時「角色種類」停用
//   2 = 自訂角色     → allRoles，可再用「角色種類」(ROLE_KIND) 細分
// 行為比照 IAMNC1031S03 的 onRadioRoleTypeChange
const applyRoleTypeToRoleOptions = () => {
  if (formData.roleType === '1') {
    rolesOptions.value = [{ value: '', label: '' }, ...(systemStore.defaultRoles ?? [])];
    formData.roleKindId = '全部類別';
    if (!systemStore.defaultRoles || systemStore.defaultRoles.length === 0) {
      alertStore.show('查無系統預設角色', 'warning', { blockInteraction: false });
    }
  } else {
    // 自訂角色：交給 handleRoleKindChange 依角色種類篩 allRoleList
    handleRoleKindChange();
    if (allRoleList.value.length === 0) {
      alertStore.show('該系統無自訂角色，請建立角色後再使用', 'warning', {
        blockInteraction: false
      });
    }
  }
};

// 角色類別（ROLE_TYPE）變更
const handleRoleTypeChange = () => {
  // 換了類別，原本選的角色與下方維護區都不再有效
  formData.roleId = '';
  formData.busCode = '';
  busCodeOptions.value = [];
  displayedRecords.value = [];
  totalCount.value = 0;
  queryStatus.value = 'Init';

  applyRoleTypeToRoleOptions();
};

// 角色種類（ROLE_KIND）變更：以 allRoleList 在本地篩選角色下拉，不重打 API
const handleRoleKindChange = () => {
  const kind = formData.roleKindId;
  const source =
    !kind || kind === '全部類別'
      ? allRoleList.value
      : allRoleList.value.filter((r) => r.roleKindId === kind);

  rolesOptions.value = [
    { value: '', label: '' },
    ...source.map((r) => ({ value: r.value, label: `${r.value} - ${r.label}` }))
  ];

  // 原本選的角色若不在新清單內，一併清空並收掉下方維護區
  if (formData.roleId && !source.some((r) => r.value === formData.roleId)) {
    formData.roleId = '';
    formData.busCode = '';
    busCodeOptions.value = [];
    displayedRecords.value = [];
    totalCount.value = 0;
    queryStatus.value = 'Init';
  }
};

let isHandlingRoleChange = false; // ✅ 防止重複呼叫

const handleRoleChange = async () => {
  // ✅ 防止重複執行
  if (isHandlingRoleChange) {
    return;
  }

  isHandlingRoleChange = true;

  try {
    loadingStore.show();

    // 未選角色就把下方清單清掉，避免殘留上一個角色的資料
    if (!formData.roleId) {
      formData.busCode = '';
      busCodeOptions.value = [];
      displayedRecords.value = [];
      totalCount.value = 0;
      queryStatus.value = 'Init';
      return;
    }

    // 流程：選完角色 → 帶入子系統代號（預設第一個）→ 載入下方維護清單
    // 子系統代號的清單只跟系統有關（SELECT DISTINCT BUS_CODE FROM IAMNO_FUNCTION
    // WHERE SYSTEM_CODE = :systemcode），這裡是流程順序的安排，不是依角色過濾。
    await getFunctionsBusCode();
    await refreshAll();

    // 更新狀態為有資料，啟用更正按鈕
    queryStatus.value = 'HasData';
  } catch (error) {
    alertStore.show(`載入角色過程中發生錯誤: ${error.message}`, 'danger');
    loadingStore.hide();
  } finally {
    loadingStore.hide();
    isHandlingRoleChange = false;
  }
};
</script>

<style lang="scss" scoped>
.table tr td .btn {
  margin: 0;
  width: fit-content;
  height: fit-content;
}
</style>
