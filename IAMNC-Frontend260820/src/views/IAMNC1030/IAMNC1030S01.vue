<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="8">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.apId }"
                  for="inputApId"
                >
                  應用系統
                </label>
                <BaseSelect
                  v-model="formData.apId"
                  :options="systemOptions"
                  :class="{ 'is-invalid': validationErrors.apId }"
                  :disabled="controlDisabled.cboSystemList"
                  @blur="validateField('apId')"
                  @change="onSystemChange"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="roleType">角色類型</label>
                <BFormRadioGroup
                  id="roleType"
                  v-model="formData.roleType"
                  :options="roleTypeOptions"
                  name="roleType"
                  style="display: flex"
                  @change="handleRoleTypeChange"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.roleId }"
                  for="inputRoleId"
                >
                  角色代號
                </label>
                <div class="inline-flex-group gap-2">
                  <BFormInput
                    id="inputRoleId"
                    v-model="formData.roleId"
                    MaxLength="20"
                    :class="{ 'is-invalid': validationErrors.roleId }"
                    :disabled="controlDisabled.txtRolID"
                    required
                    @blur="validateField('roleId')"
                  />
                  <BButton
                    variant="outline-success"
                    :disabled="controlDisabled.cmdUserMapping"
                    @click="onUserRoleMapping"
                  >
                    <BSpinner
                      small
                      variant="light"
                      class="me-1"
                      v-if="buttonLoading.cmdUserMapping"
                    />
                    對應人員...
                  </BButton>
                </div>
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.roleName }"
                  for="inputRoleName"
                >
                  角色名稱
                </label>
                <BFormInput
                  id="inputRoleName"
                  v-model="formData.roleName"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.roleName }"
                  required
                  style="width: 150px"
                  @blur="validateField('roleName')"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.roleType === '2' || formData.roleType === '1'">
            <div class="responsive-form double-column">
              <div v-show="formData.roleType === '2'" class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.branchId }"
                >
                  業務組別
                </label>
                <div class="inline-flex-group gap-2">
                  <BaseSelect
                    v-model="formData.branchId"
                    :options="branchCodeOptions"
                    :class="{ 'is-invalid': validationErrors.branchId }"
                    :disabled="controlDisabled.branchId"
                    @blur="validateField('branchId')"
                    @change="clearValidationErrors"
                  />
                </div>
              </div>
              <div v-show="formData.roleType === '2'" class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.departmentId }"
                >
                  科別
                </label>
                <div class="inline-flex-group gap-2">
                  <BaseSelect
                    v-model="formData.departmentId"
                    :options="departmentOptions"
                    :class="{ 'is-invalid': validationErrors.departmentId }"
                    :disabled="controlDisabled.departmentId"
                    @blur="validateField('departmentId')"
                    @change="clearValidationErrors"
                  />
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="inputRoleDesc"> 角色說明 </label>
                <BFormTextarea
                  id="roleDesc"
                  v-model="formData.roleDesc"
                  rows="1"
                  type="text"
                  class="w-75"
                />
              </div>
            </div>
          </BaseCol>

          <!-- 建立資訊 -->
          <SystemCreatePanel :systemInfo="systemInfo" />
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 頁面底部功能按鈕 -->
    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="controlDisabled"
        :buttonLoading="buttonLoading"
        @submit="onCreate"
        @update="onUpdate"
        @delete="onDelete"
        @query="onQuery"
        @copy="onCopy"
        @clear="onClear"
        @role-import="onRoleImport"
        @back="onBack"
      />
    </div>
  </div>

  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'輸入查詢資料'"
    :fields="fields"
    :query="query"
    url="IAMNC1030S02"
    :on-field-change="handleQueryModalFieldChange"
    :on-modal-init="handleQueryModalInit"
  />

  <!-- 刪除確認對話框 -->
  <BModal
    id="deleteConfirmModal"
    ref="deleteConfirmModal"
    title="確認刪除"
    ok-title="確認"
    cancel-title="取消"
    ok-variant="danger"
    size="lg"
    @ok="confirmDelete"
  >
    <div class="delete-confirmation">
      <p class="text-danger fw-bold">確定要刪除此角色資料嗎？此動作無法復原。</p>

      <!-- 顯示刪除影響資訊 -->
      <!-- <div v-if="deleteInfo" class="mt-3">
        <hr />
        <h6 class="text-muted">刪除影響範圍：</h6>
        <ul class="list-unstyled ms-3">
          <li v-if="deleteInfo.userCount !== undefined">
            <i class="bi bi-person-fill" />
            影響使用者數：<strong>{{ deleteInfo.userCount }}</strong> 人
          </li>
          <li v-if="deleteInfo.message">
            <i class="bi bi-info-circle-fill" />
            {{ deleteInfo.message }}
          </li>
        </ul>
      </div> -->
    </div>
  </BModal>

  <!-- 角色對應人員彈窗 -->
  <RoleUsersModal
    v-model:visible="isUsersModalVisible"
    :system-id="formData.apId"
    :system-name="getSystemName(formData.apId)"
    :role-id="formData.roleId"
    :role-name="formData.roleName"
    @cancel="onUsersModalCancel"
  />
</template>

<script setup>
defineOptions({
  name: 'IAMNC1030S01'
});
import { ref, reactive, onMounted, onActivated, onBeforeUnmount, computed } from 'vue';
import { useRouter } from 'vue-router';

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { authContext } from '@/stores/auth';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';
// Stores
import { useSearchStore } from '@/stores/searchStore';
import { useSystemStore } from '@/stores/systemStore';

// Import fieldMap for query configuration
import { fieldMap } from '../../config/fieldMap.js';
// Import API modules
import { iamnc1030 } from '@/api/modules/request.js';

// Import components
import RoleUsersModal from './RoleUsersModal.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Alert Store for error notifications
const alertStore = useAlertStore();
const searchStore = useSearchStore();
const systemStore = useSystemStore();
const router = useRouter();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1030);
// Button權限控制
const { allowed } = usePageButtonPermission();
// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1030
);

// 其他狀態變數
const systemOptions = ref([]);
const departmentOptions = ref([]);
const branchCodeOptions = ref([]);
const roleTypeOptions = ref([
  { value: '1', text: '系統預設角色' },
  { value: '2', text: '單位自訂角色' },
]);
const deleteConfirmModal = ref(null);
const isModalVisible = ref(false);
const isUsersModalVisible = ref(false); // 角色對應人員彈窗
const deleteInfo = ref(null); // 儲存刪除相關資訊

// 表單預設數據（角色基本資料）
const defaultFormData = {
  apId: 'IAM',
  roleId: '',
  roleName: '',
  roleType: '1',
  roleKind: '',
  roleDesc: '',
  departmentId: '',
  branchId: ''
};

// 系統建立資訊(建立與異動日期&人員)
const defaultSystemInfo = {
  createUserId: '',
  createDate: '',
  modifyUserId: '',
  modifyDate: ''
};

const loginUserInfo = reactive({
  userId: authContext.userId,
  userName: authContext.userName,
  branchCode: authContext.loginBranchCode,
  ouId: '',
  ouName: ''
});

// 表單驗證狀態
const validationErrors = reactive({
  apId: false,
  roleId: false,
  roleName: false,
  roleKind: false,
  departmentId: false,
  branchId: false
});

const formData = reactive({ ...defaultFormData });
const systemInfo = reactive({ ...defaultSystemInfo });

// 使用 fieldMap 配置查詢欄位，生成所有 fieldMap.IAMNC1030S01 中的欄位
const fields = computed(() => {
  const baseFields = fieldMap.IAMNC1030S01 || [];

  return baseFields.map((field) => {
    if (field.key === 'apId') {
      return {
        ...field,
        options: systemOptions.value,
        defaultValue: () => formData.apId || 'IAM'
      };
    }
    if (field.key === 'roleType') {
      return {
        ...field,
        options: roleTypeOptions.value,
        defaultValue: () => {
          // 如果只有一個選項，直接使用該選項的 value
          if (roleTypeOptions.value.length === 1) {
            return roleTypeOptions.value[0].value;
          }
          // 如果有多個選項且第一個是「全部類別」，預設選擇「全部類別」
          // if (roleTypeOptions.value.length > 1 && roleTypeOptions.value[0].label === '全部類別') {
          //   return '';
          // }
          // 其他情況預設為空字串
          return '';
        }
      };
    }
    return field;
  });
});

// 參數建構函式 - 根據不同用途選擇需要的欄位
const createApiParams = (data, type = 'insert', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams // 其他額外參數
  };

  switch (type) {
    case 'query':
      return {
        ...commonParams,
        apId: data.apId || null,
        roleId: data.roleId || null,
        roleName: data.roleName || null,
        roleKind: data.roleKind || null,
        pageIndex: parseInt(data.pageIndex || '1', 10),
        pageSize: parseInt(data.pageSize || '20', 10)
      };

    case 'delete':
      return {
        ...commonParams,
        apId: data.apId,
        roleId: data.roleId
      };

    case 'insert':
    case 'update':
      return {
        ...commonParams,
        apId: data.apId,
        roleId: data.roleId,
        roleType: data.roleType,
        roleName: data.roleName,
        roleKind: data.roleType === '1' ? data.roleKind : '',
        roleDesc: data.roleDesc || null,
        mgrOuId: data.roleType === '2' ? data.departmentId : '',
        branchCode: data.roleType === '2' ? data.branchId : '',
        sortOrder: data.SortOrder || null
      };

    default:
      return {
        ...commonParams,
        apId: data.apId,
        roleId: data.roleId,
        roleName: data.roleName,
        roleKind: data.roleKind,
        roleDesc: data.roleDesc || null
      };
  }
};

// // 載入角色類別選項（根據系統ID）
// const loadRoleKinds = async (systemId) => {
//   try {
//     // 如果沒有系統ID，直接返回失敗
//     if (!systemId) {
//       roleKindOptions.value = [];
//       return false;
//     }

//     const response = await iamnc1030.getRoleKinds(systemId);

//     // 後端回傳 List<string>，直接是字串陣列
//     if (response && response.result && response.data && Array.isArray(response.data)) {
//       const roleKinds = response.data.map((item) => ({
//         value: item,
//         label: item
//       }));

//       // 根據角色類別數量決定是否加入「全部類別」
//       if (roleKinds.length === 0) {
//         // 沒抓到：只顯示「全部類別」
//         roleKindOptions.value = [{ value: '', label: '全部類別' }];
//       } else if (roleKinds.length === 1) {
//         // 只抓到 1 個：直接顯示該值，不加入「全部類別」
//         roleKindOptions.value = roleKinds;
//       } else {
//         // 抓到 1 個以上：加入「全部類別」+ 所有角色類別
//         roleKindOptions.value = [{ value: '', label: '全部類別' }, ...roleKinds];
//       }
//       return true;
//     } else {
//       roleKindOptions.value = [{ value: '', label: '全部類別' }];
//       return false;
//     }
//   } catch {
//     roleKindOptions.value = [];
//     return false;
//   }
// };

// 系統變更時的處理
const onSystemChange = async (newSystemId) => {
  // 清空角色類別相關欄位
  formData.roleKind = '';
  Object.keys(validationErrors).forEach((key) => {
    validationErrors[key] = false;
  });

  // 重新載入該系統的角色類別選項
  //await loadRoleKinds(newSystemId);
};

// 角色類型變更處理
const handleRoleTypeChange = () => {
  formData.branchId = '0';
  formData.departmentId = 'BD00A';
  formData.roleKind = '';
  validationErrors.branchId = false;
  validationErrors.departmentId = false;
  validationErrors.roleKind = false;
};

// 查詢視窗欄位變更處理（用於連動載入角色類別）
const handleQueryModalFieldChange = async (fieldKey, newValue, field, modalForm) => {
  // 當系統欄位變更時，重新載入角色類別選項
  if (fieldKey === 'apId' && newValue) {
    // 清空查詢視窗中的角色類別欄位
    if (modalForm) {
      modalForm.roleKind = '';
    }

    // 重新載入該系統的角色類別選項
    //await loadRoleKinds(newValue);
  }
};

// 查詢視窗初始化處理（視窗開啟時／清除時）
const handleQueryModalInit = async (modalForm) => {
  // 取得預設系統 ID（優先使用 formData.apId，否則使用 MED3）
  const defaultApId = formData.apId || 'IAM';

  // 確保 modalForm 中的 apId 被設定為預設值
  if (modalForm && !modalForm.apId) {
    modalForm.apId = defaultApId;
  }

  // 載入預設系統的角色類別（loadRoleKinds 已經處理所有邏輯）
  //await loadRoleKinds(defaultSystemId);
};

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  // 優先使用 response.message（後端統一格式）
  if (response.message) {
    return response.message;
  }

  // 向下相容：處理舊格式的 data.Message
  if (response.data && response.data.Message) {
    if (Array.isArray(response.data.Message)) {
      return response.data.Message.length > 0 ? response.data.Message[0] : defaultMessage;
    } else if (typeof response.data.Message === 'string') {
      return response.data.Message;
    }
  }

  return defaultMessage;
};

// 查詢角色資料
const query = async (queryParams) => {
  // 確保必填參數存在
  const queryData = {
    ...queryParams,
    // 確保 pageIndex 和 pageSize 有預設值
    pageIndex: queryParams.pageIndex || '1',
    pageSize: queryParams.pageSize || '20'
  };

  const params = createApiParams(queryData, 'query');

  try {
    const response = await iamnc1030.queryRoles(params);
    
    if (response.result && response) {
      // 查詢成功
      if (response.data) {
        // 有找到資料
        return {
          data: response.data || response,
          totalCount: response.data.totalCount || 0,
          params
        };
      } else {
        // 查詢成功但沒有資料
        return {
          data: [],
          totalCount: 0,
          params
        };
      }
    } else {
      // 後端業務邏輯錯誤（success: false）
      const errorMessage = getErrorMessage(response, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return {
        data: [],
        totalCount: 0,
        params
      };
    }
  } catch (error) {
    // 網路錯誤或 HTTP 錯誤（攔截器拋出）
    const errorMessage = getErrorMessage(error, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return {
      data: [],
      totalCount: 0,
      params
    };
  }
};

// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'apId':
      validationErrors.apId = !formData.apId || formData.apId === '';
      break;
    case 'roleId':
      validationErrors.roleId = !formData.roleId || formData.roleId.trim() === '';
      break;
    case 'roleName':
      validationErrors.roleName = !formData.roleName || formData.roleName.trim() === '';
      break;
    case 'roleKind':
      // 當 apId 為 MED3 時，roleKind 必填
      // if (formData.apId === 'MED3') {
      if (formData.roleType === '1') {
        validationErrors.roleKind = !formData.roleKind || formData.roleKind.trim() === '';
      } else {
        validationErrors.roleKind = false;
      }
      break;
    case 'departmentId':
      if (formData.roleType === '2') {
        validationErrors.departmentId =
          !formData.departmentId || formData.departmentId.trim() === '';
      } else {
        validationErrors.departmentId = false;
      }
      break;
    case 'branchId':
      if (formData.roleType === '2') {
        validationErrors.branchId = !formData.branchId || formData.branchId.trim() === '';
      } else {
        validationErrors.branchId = false;
      }
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('apId');
  validateField('roleId');
  validateField('roleName');
  validateField('departmentId');
  validateField('branchId');

  return (
    !validationErrors.apId &&
    !validationErrors.roleId &&
    !validationErrors.roleName &&
    !validationErrors.departmentId &&
    !validationErrors.branchId
  );
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.apId = false;
  validationErrors.roleId = false;
  validationErrors.roleName = false;
  validationErrors.roleKind = false;
  validationErrors.departmentId = false;
};

/**
 * 處理從 Store 取得的選中資料
 * 統一透過 handleQuerySelection 處理所有選中的資料
 * 支援來源：
 * 1. BaseQueryModal 的單筆查詢結果（資料直接是角色物件）
 * 2. S02 列表頁面的項目選擇（資料包在 selectedRoleData 中）
 */
function handleQuerySelection(raw) {
  if (!raw) {
    return;
  }

  let payload = null;

  // --- 1. S02 / S02List 回來 ---
  if (raw.selectedRoleData && raw.isFromListPage) {
    payload = raw.selectedRoleData;
  }
  // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
  }
  // --- 3. QueryModal 單筆資料直接回傳 (兼容性) ---
  else if (raw.apId || raw.roleId) {
    payload = raw;
  }

  if (!payload) {
    alertStore.show('找不到可用的資料', 'danger');
    return;
  }

  try {
    // 填充角色基本資料
    formData.apId = payload.apId || defaultFormData.apId;
    formData.roleId = payload.roleId || '';
    formData.roleName = payload.roleName || '';
    formData.roleType = payload.roleType;
    formData.roleDesc = payload.roleDesc || '';
    formData.departmentId = payload.mgrOuId || '';
    formData.branchId = payload.mgrBranchCode || '';

    // 填充建立者資訊
    systemInfo.createUserId = `${payload.createUserId || ''}-${payload.createUserName || ''}`;
    systemInfo.createDate = payload.createDate ?? '';

    // 填充修改者資訊
    systemInfo.modifyUserId = `${payload.txtUserId || ''}-${payload.txtUserName || ''}`;
    systemInfo.modifyDate = payload.txtDate ?? '';

    queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
    alertStore.show('資料已載入', 'success');
  } catch {
    alertStore.show('資料載入失敗', 'danger');
  }

  clearValidationErrors();
  queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
  alertStore.show('資料已載入', 'success');
}

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1030S01';

  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
}

/* ---------------------------
   S02 / S02List 回填（會跳頁）
--------------------------- */
function consumeListEvent() {
  const ev = searchStore.consumePendingEvent();
  if (ev) {
    handleQuerySelection(ev);
  }
}

// mutex promise，避免重複初始化
let initializationPromise = null;

// 從 systemStore 恢復數據到本地變數
const restoreDataFromStore = () => {
  systemOptions.value = systemStore.systemOptions;
  branchCodeOptions.value = systemStore.allBranchCodeOptions;
  departmentOptions.value = systemStore.departmentOptions;

  // 恢復 loginUserInfo
  if (systemStore.userInfo && Object.keys(systemStore.userInfo).length > 0) {
    loginUserInfo.userId = systemStore.userInfo.userId || authContext.userId;
    loginUserInfo.userName = systemStore.userInfo.userName || authContext.userName;
    loginUserInfo.branchCode = systemStore.userInfo.branchCode || authContext.loginBranchCode;
    loginUserInfo.ouId = systemStore.userInfo.ouId || '';
    loginUserInfo.ouName = systemStore.userInfo.ouName || '';

    // 🔧 恢復建立者資訊到表單顯示區域
    // 只有在 Init 狀態（沒有載入具體資料）時才恢復建立者資訊
    if (queryStatus.value === 'Init') {
      reloadCreatorInfo();
    }
  }
};

// 載入科別清單
const loadDepartmentOptions = (DepartmentList) => {
  if (!DepartmentList) {
    return false;
  }

  departmentOptions.value = DepartmentList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
  return true;
};

// ===========================
// 初始化資料處理函數
// ===========================

/**
 * 載入系統清單並設定預設系統
 * @param {Array} systemList - 系統清單
 * @returns {boolean} 是否載入成功
 */
const loadSystemList = (systemList) => {
  if (!systemList || !Array.isArray(systemList) || systemList.length === 0) {
    return false;
  }

  systemOptions.value = systemList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));

  // 將資料存入 systemStore，供其他頁面使用
  systemStore.setSystemOptions(systemOptions.value);

  // 確保 formData.apId 有值
  // 優先使用預設值 IAM（如果存在），否則使用第一個系統
  const hasIAM = systemOptions.value.some((opt) => opt.value === 'IAM');
  if (hasIAM) {
    formData.apId = 'IAM';
  } else if (systemOptions.value.length > 0) {
    formData.apId = systemOptions.value[0].value;
  }

  return true;
};

/**
 * 載入分區代碼清單
 * @param {Array} branchCodeList - 分區代碼清單
 * @returns {boolean} 是否載入成功
 */
const loadBranchCodeList = (branchCodeList) => {
  if (!branchCodeList || !Array.isArray(branchCodeList) || branchCodeList.length === 0) {
    return false;
  }

  branchCodeOptions.value = branchCodeList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));

  return true;
};

/**
 * 載入使用者資訊並填入表單
 * @param {Object} userInfo - 使用者資訊
 * @returns {boolean} 是否載入成功
 */
const loadUserInfo = (userInfo) => {
  if (queryStatus.value !== 'Init' || !userInfo) {
    return false;
  }

  // 載入 userInfo 到 loginUserInfo
  loginUserInfo.userId = userInfo.userId || '';
  loginUserInfo.userName = userInfo.userName || '';
  loginUserInfo.branchCode = userInfo.branchCode || '';
  loginUserInfo.ouId = userInfo.ouId || '';
  loginUserInfo.ouName = userInfo.ouName || '';

  return true;
};

// 將資料存入 systemStore
const saveDataToStore = () => {
  systemStore.setSystemOptions(systemOptions.value);
  systemStore.setBranchCodeOptions(branchCodeOptions.value);
  systemStore.setUserInfo(loginUserInfo);
  systemStore.setDepartmentOptions(departmentOptions.value);
};

/**
 * 處理 API 返回的初始化資料
 * @param {Object} initData - API 返回的初始化資料
 */
const processInitData = async (initData) => {
  if (!initData?.data) {
    alertStore.show('初始化資料載入失敗', 'danger');
    return;
  }

  let loadedCount = 0;
  const data = initData.data;

  // 1. 載入系統清單
  const systemList = Array.isArray(data) ? data : data.systemList;
  if (loadSystemList(systemList)) {
    loadedCount++;
  }

  // 2. 載入分區代碼清單
  const branchCodeList = Array.isArray(data) ? data : data.branchCodeList;
  if (loadBranchCodeList(branchCodeList)) {
    loadedCount++;
  }

  // 3. 載入使用者資訊
  const userInfo = data.userInfo || {};
  if (loadUserInfo(userInfo)) {
    loadedCount++;
  }

  // 4. 載入預設系統的角色類別（只在有系統ID時載入）
  let roleKindsLoaded = false;
  if (formData.apId) {
    // roleKindsLoaded = await loadRoleKinds(formData.systemId);
    // if (roleKindsLoaded) {
    //   loadedCount++;
    // }
  }

  // 5. 載入科別
  loadDepartmentOptions(data.organizationList);

  // 儲存資料到 store
  saveDataToStore();

  // 在 userInfo 存入 store 後，才載入建立者資料到表單
  if (queryStatus.value === 'Init') {
    reloadCreatorInfo();
  }

  // 顯示成功訊息
  // if (loadedCount === 3 || (loadedCount === 4 && roleKindsLoaded)) {
  //   alertStore.show('初始化完成', 'success');
  // }
};

/**
 * 初始化資料載入（主函數）
 * - 優先從 store 恢復資料
 * - 如無資料則調用 API 初始化
 */
const initializeData = async () => {
  // 優先從 systemStore 讀取已存在的資料（從 S02 返回時使用）
  const hasAllData = systemStore.hasSystemOptions() && systemStore.hasBranchCodeOptions();

  if (hasAllData) {
    restoreDataFromStore();
    return Promise.resolve();
  }

  // 如果 store 中沒有數據，才執行初始化
  if (initializationPromise) {
    return initializationPromise;
  }

  initializationPromise = (async () => {
    loadingStore.show('正在初始化頁面資料...');
    try {
      const initData = await iamnc1030.getRoleInitData();
      await processInitData(initData);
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

// ===========================
// 生命週期管理
// ===========================

onMounted(async () => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1030S01] onMounted - 組件首次掛載');
  try {
    // 1. 初始化表單（載入選項資料等）
    await initializeData();

    // 2. 註冊 modalCallback
    setupModalCallback();

    reloadCreatorInfo();

    // eslint-disable-next-line no-console
    console.log('[IAMNC1030S01] onMounted - 初始化完成');
  } catch {
    alertStore.show('頁面初始化失敗', 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC1030S01] onMounted - 初始化失敗');
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1030S01] onActivated - 組件被激活');

  // 🔧 每次激活時都重新註冊 modalCallback，確保回調函數可用
  setupModalCallback();

  // 檢查是否有待處理的事件（從 S02 回來的資料）
  const hasPendingEvent = searchStore.hasPendingEvent();
  // eslint-disable-next-line no-console
  console.log('[IAMNC1030S01] onActivated - hasPendingEvent:', hasPendingEvent);

  if (hasPendingEvent) {
    // 如果有 pendingEvent，表示是從 S02 回來，消費事件並填充資料
    // eslint-disable-next-line no-console
    console.log('[IAMNC1030S01] onActivated - 從 S02 回來，消費 pendingEvent');
    consumeListEvent();
    // handleQuerySelection 會處理所有資料填充
  }

  // 🔧 優先從 systemStore 恢復資料（如果可用）
  const storeReady =
    systemStore.hasSystemOptions() &&
    systemStore.hasBranchCodeOptions() &&
    systemStore.userInfo &&
    Object.keys(systemStore.userInfo).length > 0;

  if (storeReady) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1030S01] onActivated - 從 systemStore 恢復資料');
    restoreDataFromStore();
    // 若 consumeListEvent 的 payload 覆蓋了建立者欄位，這裡會用 payload 的值，
    // 若 payload 沒帶建立者欄位，restoreDataFromStore 已補回 creatorInfo。
  } else {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1030S01] onActivated - systemStore 不可用，檢查 loginUserInfo');

    // 🔧 如果 systemStore 不可用，檢查 loginUserInfo 是否有完整資料
    // loginUserInfo 在 keep-alive 中會保留，所以可以用來恢復建立者資訊
    const hasCompleteUserInfo = loginUserInfo.ouId && loginUserInfo.ouName;

    if (hasCompleteUserInfo) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1030S01] onActivated - 從 loginUserInfo 恢復建立者資訊');
      reloadCreatorInfo();
    } else {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1030S01] onActivated - loginUserInfo 不完整，需要重新初始化');
      // 這種情況通常發生在第一次進入頁面，會由 onMounted 處理
    }
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * 組件真正銷毀前執行
 * - 清理 modalCallback
 */
onBeforeUnmount(() => {
  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC1030S01') {
    searchStore.clearModalCallback();
  }
});

// 按鈕處理函式 - 統一使用 executeWithLoading
const onCreate = () =>
  executeWithLoading('cmdIns', async () => {
    // 表單驗證
    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'danger', {
        blockInteraction: true,
        timeout: 0
      });
      return;
    }

    // 新增前先載入建立者資訊
    reloadCreatorInfo();

    const insertParams = {
      ...createApiParams(formData, 'insert'),
      ...systemInfo
    };

    try {
      const response = await iamnc1030.createRole(insertParams);
      if (response.result && response && response.data) {
        // 新增成功，更新修改者資訊
        reloadModifierInfo();

        alertStore.show('新增成功', 'success');
        queryStatus.value = 'HasDatum';
        clearValidationErrors();
      } else {
        // 後端業務邏輯錯誤（success: false）
        const errorMessage = getErrorMessage(response, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '新增過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

// 按鈕處理函式 - 統一使用 executeWithLoading
// const onCreate = () =>
//   executeWithLoading('cmdIns', async () => {
//     // 表單驗證
//     if (!validateForm()) {
//       alertStore.show('請填寫必填欄位', 'danger', {
//         blockInteraction: true,
//         timeout: 0
//       });
//       return;
//     }

//     // 新增前先載入建立者資訊
//     reloadCreatorInfo();

//     const insertParams = {
//       ...createApiParams(formData, 'insert'),
//       ...systemInfo
//     };

//     try {
//       const response = await iamnc1030.createRole(insertParams);
//       if (response.result && response && response.data) {
//         // 新增成功，更新修改者資訊
//         reloadModifierInfo();

//         alertStore.show('新增成功', 'success');
//         queryStatus.value = 'HasDatum';
//         clearValidationErrors();
//       } else {
//         // 後端業務邏輯錯誤（success: false）
//         const errorMessage = getErrorMessage(response, '新增失敗');
//         alertStore.show(errorMessage, 'danger');
//       }
//     } catch (error) {
//       // 網路錯誤或 HTTP 錯誤（攔截器拋出）
//       const errorMessage = getErrorMessage(error, '新增過程中發生錯誤');
//       alertStore.show(errorMessage, 'danger');
//     }
//   });

const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'warning');
      return;
    }

    // 更正前先載入修改者資訊
    reloadModifierInfo();

    const updateParams = {
      ...createApiParams(formData, 'update'),
      ...systemInfo
    };

    try {
      const response = await iamnc1030.updateRole(updateParams);
      if (response.result && response) {
        alertStore.show('更正成功', 'success');
        queryStatus.value = 'HasData';
      } else {
        // 後端業務邏輯錯誤（success: false）
        const errorMessage = getErrorMessage(response, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '更正過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

function toRocDate(isoDateStr) {
  // isoDateStr 例如 "2025-11-26"
  const [year, month, day] = isoDateStr.split('-');
  const rocYear = (parseInt(year, 10) - 1911).toString();
  const mm = month.padStart(2, '0');
  const dd = day.padStart(2, '0');
  return `${rocYear}/${mm}/${dd}`;
}

const onDelete = async () => {
  executeWithLoading('cmdDel', async () => {
    // 刪除前的資料驗證
    if (!formData.roleId || !formData.apId) {
      alertStore.show('請先查詢要刪除的角色資料', 'warning');
      return;
    }

    try {
      const response = await iamnc1030.getDeleteInfo(formData.apId, formData.roleId);

      if (response && response.result && response.data) {
        deleteInfo.value = response.data;
      } else {
        deleteInfo.value = null;
      }
    } catch {
      deleteInfo.value = null;
    }

    // 打開確認刪除對話框
    deleteConfirmModal.value.show();
  });
};

// 確認刪除的實際執行函數
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    try {
      const deleteParams = createApiParams(formData, 'delete');

      const response = await iamnc1030.deleteRole(deleteParams);
      if (response.result) {
        alertStore.show('刪除成功', 'success');

        // 刪除成功後清空所有表單資料
        Object.keys(defaultFormData).forEach((key) => {
          formData[key] = defaultFormData[key];
        });
        Object.keys(defaultSystemInfo).forEach((key) => {
          systemInfo[key] = defaultSystemInfo[key];
        });
        // Object.keys(defaultModifierInfo).forEach((key) => {
        //   modifierInfo[key] = defaultModifierInfo[key];
        // });

        // 填入當前登入者作為建立者
        reloadCreatorInfo();

        queryStatus.value = 'Init';
        clearValidationErrors();
        deleteInfo.value = null;
        searchStore.selectedItem = null;
      } else {
        // 後端業務邏輯錯誤（success: false）
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '刪除過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

const onUserRoleMapping = () =>
  executeWithLoading('cmdUserMapping', async () => {
    // 打開角色對應人員彈窗
    isUsersModalVisible.value = true;
  });

// 取得系統名稱的輔助函數
const getSystemName = (systemId) => {
  try {
    const system = systemOptions.value?.find((opt) => opt.value === systemId);
    const result = system ? system.label : systemId || '';
    return result;
  } catch {
    return systemId || '';
  }
};

const getTodayRocDate = () => {
  const today = new Date();
  const rocYear = today.getFullYear() - 1911;
  const month = String(today.getMonth() + 1).padStart(2, '0');
  const day = String(today.getDate()).padStart(2, '0');

  return `${rocYear}/${month}/${day}`;
};

// 角色對應人員彈窗取消處理
const onUsersModalCancel = () => {
  isUsersModalVisible.value = false;
};

const onCopy = () =>
  executeWithLoading('cmdCopy', async () => {
    // 重設建立者和修改者資訊
    Object.keys(defaultSystemInfo).forEach((key) => {
      systemInfo[key] = defaultSystemInfo[key];
    });
    // Object.keys(defaultModifierInfo).forEach((key) => {
    //   modifierInfo[key] = defaultModifierInfo[key];
    // });

    // 填入當前登入者作為建立者
    reloadCreatorInfo();

    queryStatus.value = 'Init';
    clearValidationErrors();
  });

const onRoleImport = () =>
  executeWithLoading('cmdRoleImport', async () => {
    // 防護檢查：確保 formData 存在
    if (!formData) {
      alertStore.warning('表單資料未初始化');
      return;
    }

    if (!formData.apId) {
      alertStore.warning('請先選擇系統');
      return;
    }

    // 跳轉到匯入頁面，並將 systemOptions 透過 state 傳遞
    const systemName =
      systemOptions.value?.find((opt) => opt.value === formData.apId)?.label || '';

    await router.push({
      name: 'IAMNC1030S03',
      query: {
        apId: formData.apId,
        systemName,
        returnTo: 'IAMNC1030S01'
      }
    });
  });

const onClear = () =>
  executeWithLoading('cmdCls', async () => {
    // 重設角色基本資料
    Object.keys(defaultFormData).forEach((key) => {
      formData[key] = defaultFormData[key];
    });

    // 重設建立者資訊為空
    Object.keys(defaultSystemInfo).forEach((key) => {
      systemInfo[key] = defaultSystemInfo[key];
    });

    // 重設修改者資訊為空
    // Object.keys(defaultModifierInfo).forEach((key) => {
    //   modifierInfo[key] = defaultModifierInfo[key];
    // });

    // 填入當前登入者作為建立
    reloadCreatorInfo();

    queryStatus.value = 'Init';
    clearValidationErrors();
    alertStore.show('表單已清除', 'success');
  });

const onBack = () =>
  executeWithLoading('cmdBack', async () => {
    window.history.back();
  });

const onQuery = () =>
  executeWithLoading('cmdQry', async () => {
    // 打開查詢彈窗
    isModalVisible.value = true;
  });

function reloadCreatorInfo() {
  // 🔧 優先使用 loginUserInfo（在 keep-alive 中會保留完整資料）
  // 如果 loginUserInfo 沒有完整資料，才 fallback 到 systemStore.userInfo
  const hasCompleteLoginUserInfo = loginUserInfo.ouId && loginUserInfo.ouName;
  const u = hasCompleteLoginUserInfo ? loginUserInfo : systemStore.userInfo || loginUserInfo || {};

  // eslint-disable-next-line no-console
  console.log(
    '[IAMNC1030S01] reloadCreatorInfo - 使用者資訊來源:',
    hasCompleteLoginUserInfo ? 'loginUserInfo' : 'systemStore.userInfo/fallback',
    u
  );

  // 補充建立者資訊
  systemInfo.createUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.createDate = getTodayRocDate();
}

// 載入修改者資訊
function reloadModifierInfo() {
  const u = systemStore.userInfo || loginUserInfo || {};
  systemInfo.modifyUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.modifyDate = getTodayRocDate();
}
</script>

<style lang="scss" scoped>
@keyframes pulse {
  0%,
  100% {
    opacity: 1;
  }
  50% {
    opacity: 0.7;
  }
}

/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }

  .double-column {
    --form-columns: 1fr !important;
  }
}
</style>
