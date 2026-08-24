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
                  <!-- 下拉停用：選角色一律走下方「查詢」開啟的挑選視窗，
                       那裡可以用關鍵字找。留著下拉是為了顯示目前選到誰。 -->
                  <BaseSelect
                    v-model="formData.roleKey"
                    :options="rolesOptions"
                    disabled
                  />
                  <BFormInput id="inputRoleId" v-model="formData.roleId" readonly />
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
      <!-- 兩種權限的設定方式不同，分頁簽處理：
           按鈕功能設定 對所有已授權功能逐一勾選按鈕，選項來自 IAMCO_FUN_BTN（固定）
           資料權限設定 只針對 MGR_DATA='Y' 的功能，選 (系統別, 資料類別) 組合，
                        選項來自外部資料來源、欄位名稱還是動態的（RENAME_SYS/RENAME_DATA） -->
      <BTabs v-model="activeTabIndex" class="mt-2">
        <BTab title="按鈕功能設定">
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
        <!-- 表頭
             這是「更新修改」模式，一次只維護一個角色的權限，
             原本的「全選」是沒有任何綁定的死元件（v-model/@change 都被註解），已移除。 -->
        <template #table-header>
          <th class="text-center">功能授權</th>
          <th class="text-center">功能代碼</th>
          <th class="text-center">功能名稱</th>
          <th class="text-center">按鈕權限</th>
        </template>

        <!-- 表身 -->
        <template #table-row="{ item }">
          <tr>
            <!-- 功能授權（IAMCO_ROLE_FUN）：兩個層級的上層，取消時一併清空並停用按鈕 -->
            <td class="text-center">
              <input
                type="checkbox"
                v-model="item.functionChecked"
                @change="onFunctionCheckChange(item)"
              />
            </td>

            <td class="text-center">{{ item.funId }}</td>
            <td class="text-center">{{ item.funName }}</td>

            <!-- 按鈕權限（IAMCO_ROLE_FUN_BTN）：功能未授權時停用，
                 從屬關係才在畫面上看得出來 -->
            <td class="text-start">
              <div class="d-flex flex-wrap gap-3">
                <label
                  v-for="perm in item.permissionsList"
                  :key="perm.permissionsId"
                  class="d-inline-flex align-items-center gap-1"
                  :class="{ 'text-muted': !item.functionChecked }"
                >
                  <input
                    type="checkbox"
                    v-model="item.permissionState[perm.permissionsId]"
                    :disabled="!item.functionChecked"
                    @change="onPermissionToggle(item)"
                  />
                  {{ perm.permissionsName }}
                </label>
                <span v-if="!item.permissionsList || item.permissionsList.length === 0"
                      class="text-muted">（此功能未定義按鈕）</span>
              </div>
            </td>
          </tr>
        </template>
      </DisplayTable>
        </BTab>

        <BTab title="資料權限設定">
          <!-- 導覽軸是功能代號，不是系統別。
               依匯入範本：一個角色會有多支需要資料控管的功能
               （ICMNC0130S01 代碼資料作業、ICMNC0601S01 檔案下載範本定義作業），
               但系統別是固定的——兩支都是 IAM。用固定值當導覽沒有意義，
               所以上方切功能，系統別退成表格裡的一欄。
               資料來源是 IAMCO_ROLE_FUN_DATA，內容由匯入建立。 -->
          <div class="form-pair">
            <label class="pair-label is-required">功能代號</label>
            <BaseSelect
              v-model="formData.dataFunId"
              :options="dataPermFunOptions"
              :disabled="!formData.roleId || dataPermFunOptions.length === 0"
            />
          </div>

          <div v-if="!formData.roleId" class="text-muted">請先選擇角色。</div>

          <div v-else-if="dataPermFunOptions.length === 0" class="text-muted">
            此角色目前沒有可設定的資料權限。
          </div>

          <template v-else-if="selectedDataPermFunction">
            <div
              v-if="!selectedDataPermFunction.options || selectedDataPermFunction.options.length === 0"
              class="text-muted"
            >
              此功能沒有可設定的{{ selectedDataPermFunction.renameData }}。
            </div>

            <template v-else>
              <!-- 一個角色只能對應一種系統別。這裡直接把其他系統別的勾選框鎖住，
                   而不是讓使用者勾完、按了更正才被後端擋下來。 -->
              <div v-if="lockedSubSys" class="text-muted small mb-2">
                此角色的系統別為
                <strong>{{ lockedSubSys }}</strong>，其他系統別的資料類別無法選取
                （一個角色只能對應一種系統別）。
              </div>

              <!-- 切換功能只是換掉顯示的表，勾選狀態留在 dataPermFunctions 裡，
                   所以改了 A 功能再切到 B 功能按更正，A 的修改仍會一起送出 -->
              <table class="table table-sm table-bordered mb-0">
              <thead>
                <tr>
                  <th class="text-center" style="width: 6rem">授權</th>
                  <th class="text-center">{{ selectedDataPermFunction.renameSys }}</th>
                  <th class="text-center">{{ selectedDataPermFunction.renameData }}</th>
                  <th class="text-center">名稱</th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="opt in selectedDataPermFunction.options"
                  :key="opt.subSys + '|' + opt.dataType"
                >
                  <td class="text-center">
                    <input
                      type="checkbox"
                      v-model="opt.isChecked"
                      :disabled="isSubSysLocked(opt.subSys)"
                    />
                  </td>
                  <td class="text-center" :class="{ 'text-muted': isSubSysLocked(opt.subSys) }">
                    {{ opt.subSys }}
                  </td>
                  <td class="text-center">{{ opt.dataType }}</td>
                  <td>{{ opt.dataTypeName }}</td>
                  </tr>
                </tbody>
              </table>
            </template>
          </template>
        </BTab>
      </BTabs>
    </div>
    <RolePickerModal
      v-model="showRolePicker"
      :roles="pickableRoles"
      @select="handleRolePicked"
    />

    <div class="inline-flex-group d-flex justify-content-center my-4">
      <!-- <BButton variant="outline-success" @click="handleUpdate">
        <span
          v-if="buttonLoading.cmdUpdate"
          class="spinner-border spinner-border-sm me-1"
          role="status"
          aria-hidden="true"
        /> -->
      <!-- queryStatus 在 handleRoleChange 載完資料後才會變成 'HasData'，
           清除、換角色類別、未選角色時都會回到 'Init'。
           這個旗標本來就存在且維護正確，只是先前沒有接到畫面上。 -->
      <BButton
        v-show="allowed('Update')"
        variant="outline-success"
        :disabled="queryStatus !== 'HasData'"
        @click="updateRoleFunctionByPermissions"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdUpdate" />
        更正
      </BButton>
      <BButton variant="outline-success" @click="openRolePicker" v-show="allowed('Query')">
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
import RolePickerModal from './RolePickerModal.vue';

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
  roleId: '',
  roleKey: '', // 角色下拉的複合鍵 ROLE_TYPE|OU_ID|ROLE_ID
  ouId: '', // 組織單位，與 roleType 共同構成角色鍵
  busCode: '', // 子系統代號，選完角色後才帶入
  dataFunId: '', // 資料權限設定目前檢視的功能代號，選完角色後才帶入
  firstFolderId: '' // 首層目錄預設為空
};

// 角色類別（ROLE_TYPE）。值與文字比照 IAMNC1031S03，
// 規格書 doc/IAMCO_ROLE.xlsx 的定義為 1-系統預設角色、2-自訂單位角色
// 查詢角色類別只提供系統預設角色。ROLE_TYPE='2'（自訂角色）的資料模型仍在，
// 相關分支也保留著，日後要開放只需把選項加回來。
const roleTypeOptions = [{ value: '1', text: '系統預設角色' }];

// 表單驗證狀態
const validationErrors = reactive({
  systemId: false,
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
    case 'roleId':
      validationErrors.roleId = !formData.roleId || formData.roleId.trim() === '';
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('systemId');
  validateField('roleId');

  return !validationErrors.systemId && !validationErrors.roleId;
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.systemId = false;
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

        // 角色清單取自 permissionRoleList（後端讀 IAMCO_ROLE，與 IAMNC1030S01 同一張表）。
        // 每筆都含完整的四段鍵 apId / roleType / ouId / roleId。
        // 舊的 roleList / defaultRoleList / roleKindList 讀的是 IAMNO_ROLE，
        // 該表在此資料模型下已不使用，故不再取用。
        allRoleList.value = (data.permissionRoleList ?? []).map((r) => ({
          ...r,
          value: r.roleId,
          label: `${r.roleId} - ${r.roleName}`
        }));
        loadResults.push(`角色清單: ${allRoleList.value.length} 筆`);

        systemStore.setAllRoles(
          allRoleList.value.map((r) => ({ code: r.roleId, name: r.roleName }))
        );

        // 依目前的角色類別（ROLE_TYPE）決定角色下拉內容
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

// 【停用】舊更新路徑的前端側。唯一綁到 handleUpdate 的
// <RoleFunctionPanel> 元件本身就是註解掉的，畫面上的「更正」
// 走的是 updateRoleFunctionByPermissions。
// 詳見後端 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明。
// // ========================================
// // 輔助函式：執行角色功能更新
// // ========================================
// /**
//  * 步驟 2: 執行角色功能更新
//  * 驗證通過後，真正執行更新作業
//  */
// const updateRoleFunctions = async () => {
//   const updateParams = createApiParams(formData, 'update');

//   try {
//     const response = await iamnc1031.updateRoleFunction(updateParams);
//     if (response.result) {
//       // 更新成功
//       if (response.data) {
//         alertStore.show('更正成功', 'success', { blockInteraction: false });

//         // 清空時機 4：更正成功後
//         // 清空原因：首層目錄被重設為空值，需清空可選取功能清單
//         availableFunctions.value = [];
//         selectedFunctions.value = []; // 同時清空已選取功能
//         formData.firstFolderId = ''; // 重設首層目錄

//         // 觸發子組件更新
//         initPulse.value += 1;

//         // 更新成功後保持有資料狀態
//         queryStatus.value = 'HasData';
//       }
//     } else {
//       // 更新失敗
//       const errorMessage = getErrorMessage(response, '更正失敗');
//       alertStore.show(errorMessage, 'danger');
//     }
//   } catch (error) {
//     alertStore.show(`更新角色功能時發生錯誤: ${error.message}`, 'danger');
//   }
// };

// 【停用】同上，唯一的綁定在註解掉的 <RoleFunctionPanel> 上
// // ========================================
// // 按鈕處理函式：更正
// // ========================================
// const handleUpdate = () =>
//   executeWithLoading('cmdUpdate', async () => {
//     try {
//       // ========== 步驟 0: 前端基本驗證 ==========
//       if (!validateForm()) {
//         alertStore.show('請填寫必填欄位', 'warning', { blockInteraction: false });
//         return;
//       }

//       // ========== 步驟 1: 呼叫 ValidateFunctionExclusive ==========
//       // 🎯 驗證 H 和 B 是否互斥
//       const isExclusiveValid = await validateFunctionExclusive();
//       if (!isExclusiveValid) {
//         return; // 驗證失敗，阻止更新
//       }

//       // ========== 步驟 2: 呼叫 UpdateRoleFunctions ==========
//       // ✅ 驗證通過，執行更新
//       await updateRoleFunctions();
//     } catch (error) {
//       alertStore.show(`更正過程中發生錯誤: ${error.message}`, 'danger');
//     }
//   });

const handleClear = () =>
  executeWithLoading('cmdCls', async () => {
    Object.assign(formData, defaultFormData);

    // 表單與下方兩個頁簽的資料一起清，否則會留著上一個角色的清單
    resetQueryResults();
    applyRoleTypeToRoleOptions();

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

// 【停用】原本「查詢」是導向 IAMNC1031S03 查詢頁。
// 依討論改為開啟角色挑選視窗（openRolePicker），此函式不再有呼叫者。
// IAMNC1031S03 本身未做任何更動，仍可由網址直接進入。
// // 查詢功能 - 跳轉到 S03 查詢頁面
// const handleQuery = () =>
//   executeWithLoading('cmdQuery', async () => {
//     // 跳轉到查詢頁面
//     await router.push({
//       name: 'IAMNC1031S03'
//     });
//   });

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
// 頁簽狀態。注意：更正是「兩個頁簽一起存」，不依賴這個值決定存什麼
const activeTabIndex = ref(0);

// 資料權限設定：僅 MGR_DATA='Y' 的功能
const dataPermFunctions = ref([]);

// 畫面只列出資料來源解析得出來的功能。
// 「標記了要控管、但來源不支援」的功能（目前是 ICMNC0601，來源
// ICMCO_DLTEMPLATE_DEF 還沒有欄位定義）在畫面上不顯示——顯示了使用者也處理不了。
// 這件事不會就此消失：後端在解析不出來源時會寫一筆 Warning，帶結構化欄位，
// 日後要補白名單時可從日誌查詢平台撈出是哪些功能、哪些角色碰到。
// 仍保留在 dataPermFunctions 裡（沒有濾掉），因為儲存時要據此略過，不能誤刪既有資料。
const displayedDataPermFunctions = computed(() =>
  dataPermFunctions.value.filter((fn) => fn.dataSourceResolved)
);

// 功能代號下拉。標籤沿用「代號　名稱」寫法，方便與上方的功能清單對照。
const dataPermFunOptions = computed(() =>
  displayedDataPermFunctions.value.map((fn) => ({
    value: fn.funId,
    label: `${fn.funId}　${fn.funName}`
  }))
);

const selectedDataPermFunction = computed(() =>
  dataPermFunctions.value.find((fn) => fn.funId === formData.dataFunId)
);

// 一個角色只能對應一種系統別。只要這個角色在任何一支功能上已經勾了某個系統別，
// 其餘系統別就鎖住——包含這次剛勾的，所以是即時的，不必等按下更正才知道。
// 全部取消勾選時解除鎖定，使用者才有辦法換系統別。
const lockedSubSys = computed(() => {
  for (const fn of dataPermFunctions.value) {
    const hit = (fn.options ?? []).find((o) => o.isChecked);
    if (hit) return hit.subSys;
  }
  return '';
});

const isSubSysLocked = (subSys) => !!lockedSubSys.value && subSys !== lockedSubSys.value;

const stateCache = ref(new Map());

/**
 * 清掉所有「跟目前角色綁在一起」的查詢結果。
 *
 * 先前清除與換角色各自清一半而且清得不一樣：
 *   handleClear 清的是 availableFunctions / selectedFunctions，
 *     但那兩個屬於已註解掉的 <RoleFunctionPanel>，畫面上根本沒有在用，
 *     於是按了清除、表單重置了，兩個頁簽的表格卻還留著上一個角色的資料。
 *   handleRoleChange 的「未選角色」分支清了表格，卻沒清資料權限與兩個快取。
 * 兩處共用同一個函式，才不會再出現「這裡清了、那裡沒清」。
 *
 * 不清 rolesOptions：由 applyRoleTypeToRoleOptions 重算。
 */
const resetQueryResults = () => {
  displayedRecords.value = [];
  totalCount.value = 0;
  pageIndex.value = 1;

  busCodeOptions.value = [];
  formData.busCode = '';

  dataPermFunctions.value = [];
  formData.dataFunId = '';

  stateCache.value = new Map();
  dbSelectedMap.value = new Map();

  availableFunctions.value = [];
  selectedFunctions.value = [];

  queryStatus.value = 'Init';
};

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
// 功能授權（上層）變更：取消時一併清空該列所有按鈕權限，
// 避免留下「功能未授權、卻仍有按鈕權限」的孤兒資料
const onFunctionCheckChange = (item) => {
  if (!item.functionChecked) {
    Object.keys(item.permissionState ?? {}).forEach((pid) => {
      item.permissionState[pid] = false;
    });
  }
  syncRowToCache(item);
};

/* ================== 單一按鈕勾選/取消
   規則：只影響該按鈕，不回頭改動「功能授權」。

   原本這裡是雙向連動（勾任一按鈕 -> functionChecked 自動 true；
   全部取消 -> 自動 false），會讓「授權此功能但不給任何按鈕權限」這個狀態
   一動到按鈕就被清掉，狀態不穩定。
   但 IAMCO_ROLE_FUN 與 IAMCO_ROLE_FUN_BTN 是兩張獨立的表、獨立的主鍵，
   功能層授權本來就不依賴按鈕層，該狀態是合法的。

   改為單向：功能授權是上層開關（未授權時按鈕在畫面上就是 disabled，
   根本不會走到這裡），按鈕只管自己。
================== */
const onPermissionToggle = (item) => {
  syncRowToCache(item);
};

/* ================== 取得 DB 已選（funId + btnId，btnId=="" 代表 function 被選） ================== */
const selectPermissionsQuery = async () => {
  // 角色的識別鍵是 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
  // 四欄都要帶，否則會跨到其他組室的同名角色
  const payload = {
    SystemId: formData.systemId,
    BusCode: formData.busCode,
    RoleId: formData.roleId,
    RoleType: formData.roleType,
    OuId: formData.ouId,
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
  // 角色的識別鍵是 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
  // 四欄都要帶，否則會跨到其他組室的同名角色
  const payload = {
    SystemId: formData.systemId,
    BusCode: formData.busCode,
    RoleId: formData.roleId,
    RoleType: formData.roleType,
    OuId: formData.ouId,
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

// 載入資料權限設定。一次取回整個角色：後端用 IAMCO_ROLE_FUN JOIN IAMCO_FUN
// 直接篩出 MGR_DATA='Y' 的功能，不需要控管的在 SQL 就排除，
// 前端不必逐支功能各問一次。是否需要控管由後端判斷，前端不自行預判。
const loadDataPermissions = async () => {
  dataPermFunctions.value = [];

  if (!formData.roleId || !formData.roleType || !formData.ouId) {
    formData.dataFunId = '';
    return;
  }

  const resp = await iamnc1031.getRoleDataPermissions({
    systemId: formData.systemId,
    roleType: formData.roleType,
    ouId: formData.ouId,
    roleId: formData.roleId
  });

  dataPermFunctions.value = resp?.data?.functions ?? [];

  // 目前選的功能若不在清單裡（換角色、清除過），退回第一個可顯示的功能
  if (!dataPermFunOptions.value.some((o) => o.value === formData.dataFunId)) {
    formData.dataFunId = dataPermFunOptions.value[0]?.value ?? '';
  }
};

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
    await loadDataPermissions();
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

  // 角色鍵四欄缺一不可：後端 UpdateRoleFunctionsButton 是先 DELETE 該角色全部權限
  // 再 INSERT 勾選的，roleType/ouId 若沒帶，會刪錯或寫入不完整的鍵
  return {
    systemId: formData.systemId,
    roleId: formData.roleId,
    roleType: formData.roleType,
    ouId: formData.ouId,
    selectedFunctionByPermissions,
    clientIpAddr: ''
  };
};

// 儲存資料權限：逐一功能送出。後端是「先刪後增」的全量覆蓋，
// 與按鈕權限相同語意，但範圍限縮在單一功能。
const saveDataPermissions = async () => {
  for (const fn of dataPermFunctions.value) {
    if (!fn.dataSourceResolved) continue;

    await iamnc1031.updateFunctionDataPermissions({
      systemId: formData.systemId,
      roleType: formData.roleType,
      ouId: formData.ouId,
      roleId: formData.roleId,
      funId: fn.funId,
      selectedDataPermissions: (fn.options || [])
        .filter((o) => o.isChecked)
        .map((o) => ({ subSys: o.subSys, dataType: o.dataType }))
    });
  }
};

const updateRoleFunctionByPermissions = async () => {
  try {
    loadingStore.show();

    // 兩個頁簽的內容一起存。
    // 刻意不用「目前在哪個頁簽」來決定存什麼——那樣使用者改了按鈕權限、
    // 切到資料權限頁簽再按更正，按鈕的修改就會靜默丟失。
    const payload = buildUpdatePayload();

    const resp = await iamnc1031.updateByPermissions(payload);

    if (!resp || resp.success === false) {
      alertStore.show(getErrorMessage(resp, '更新失敗'), 'danger');
      return;
    }

    // 資料功能權限（IAMCO_ROLE_FUN_DATA）與按鈕權限是不同的表，分開送
    await saveDataPermissions();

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
// 角色的複合鍵（ROLE_TYPE|OU_ID|ROLE_ID），供下拉的 value 使用
const makeRoleKey = (r) => `${r.roleType}|${r.ouId}|${r.roleId}`;

/* ================== 角色挑選視窗 ================== */
// 角色改由「查詢」開視窗挑選：清單筆數多的時候，下拉找不到人。
const showRolePicker = ref(false);

// 視窗裡可挑的角色，與下拉的來源一致（依目前的角色類別過濾），
// 避免視窗挑得到、下拉卻顯示不出來。
const pickableRoles = computed(() =>
  allRoleList.value.filter((r) => r.roleType === formData.roleType)
);

const openRolePicker = () => {
  if (pickableRoles.value.length === 0) {
    alertStore.show('目前沒有可選的角色', 'warning', { blockInteraction: false });
    return;
  }
  showRolePicker.value = true;
};

// 挑完角色後走的路徑與原本下拉選取完全一樣（handleRoleChange），
// 只是入口換成視窗，下方資料的載入邏輯沒有第二套。
const handleRolePicked = async (role) => {
  formData.roleKey = makeRoleKey(role);
  formData.roleType = role.roleType;
  formData.ouId = role.ouId;
  formData.roleId = role.roleId;
  await handleRoleChange();
};

// 【停用】原本由角色下拉的 @change 觸發。下拉已改為 disabled，
// 選角色一律走挑選視窗的 handleRolePicked，該函式最後同樣呼叫
// handleRoleChange，載入邏輯沒有第二套。
// // 由下拉選取角色：把複合鍵拆回三個欄位後，再走既有的 handleRoleChange
// const handleRoleSelect = async () => {
//   const [roleType, ouId, roleId] = (formData.roleKey || '').split('|');
//   formData.roleType = roleType || formData.roleType;
//   formData.ouId = ouId || '';
//   formData.roleId = roleId || '';
//   await handleRoleChange();
// };

const applyRoleTypeToRoleOptions = () => {
  const matched = allRoleList.value.filter((r) => r.roleType === formData.roleType);

  // 選項的 value 必須是完整的角色鍵：自訂角色同一個 ROLE_ID 會存在於多個組室，
  // 只用 roleId 當 value 會讓兩個選項撞值、選了也分不出是哪一個組室的角色。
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

// 角色類別（ROLE_TYPE）變更
const handleRoleTypeChange = () => {
  // 換了類別，原本選的角色與下方維護區都不再有效
  formData.roleId = '';
  formData.roleKey = '';
  formData.ouId = '';
  formData.busCode = '';
  busCodeOptions.value = [];
  displayedRecords.value = [];
  totalCount.value = 0;
  queryStatus.value = 'Init';

  applyRoleTypeToRoleOptions();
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
      formData.roleKey = '';
      formData.ouId = '';
      resetQueryResults();
      return;
    }

    // 帶出該角色的 OU_ID：角色鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
    // 自訂角色同一個 ROLE_ID 可能存在於多個組室，OU_ID 不能漏
    const picked = allRoleList.value.find(
      (r) => r.roleId === formData.roleId && r.roleType === formData.roleType
    );
    formData.ouId = picked?.ouId ?? '';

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
// 頁簽內容與頁簽列之間留白。兩個頁簽的起始元素不同
// （按鈕頁簽是 form-pair，資料頁簽是提示或功能區塊），
// 掛在個別元素上會漏，直接對 tab-pane 設定比較不會有遺漏。
:deep(.tab-pane) {
  padding-top: 1.5rem;

  // 上方選單與下方表格之間留白。兩個頁簽下方的東西不一樣
  // （按鈕頁簽是 DisplayTable，資料頁簽是原生 table 或提示訊息），
  // 所以間距掛在雙方共有的 form-pair 上，兩邊才會一致。
  > .form-pair {
    margin-bottom: 1.5rem;
  }
}

.table tr td .btn {
  margin: 0;
  width: fit-content;
  height: fit-content;
}
</style>
