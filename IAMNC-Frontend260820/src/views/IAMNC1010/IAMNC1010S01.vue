<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemId }"
                  for="systemId"
                >
                  系統代號
                </label>
                <BFormInput
                  v-model="formData.systemId"
                  :disabled="controlDisabled.cmdSystemId"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  required
                  maxlength="10"
                  @blur="validateField('systemId')"
                />
                <div v-if="validationErrors.systemId" class="field-error-msg">此欄位為必填</div>
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemName }"
                  for="systemName"
                >
                  系統名稱
                </label>
                <BFormInput
                  v-model="formData.systemName"
                  :class="{ 'is-invalid': validationErrors.systemName }"
                  required
                  maxlength="50"
                  @blur="validateField('systemName')"
                />
                <div v-if="validationErrors.systemName" class="field-error-msg">此欄位為必填</div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="systemVersion">版本號碼</label>
                <BFormInput v-model="formData.systemVersion" maxlength="20" />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{
                    'form-grid__label--error': validationErrors.sDate || validationErrors.eDate
                  }"
                >
                  啟用日期
                </label>
                <BaseDatePickerStartToEnd
                  date-start-id="activeSDate"
                  date-end-id="activeEDate"
                  :is-start-disabled="false"
                  :is-end-disabled="false"
                  :show-picker="true"
                  :emit-a-d="false"
                  date-title="啟用日期"
                  date-start-title="啟用起日"
                  date-end-title="啟用訖日"
                  :auto-fill-end="false"
                  :custom-start-date="activeStartDate"
                  :custom-end-date="activeEndDate"
                  @datepicker-start-date="onActiveStartDateChange"
                  @datepicker-end-date="onActiveEndDateChange"
                />
                <div v-if="dateErrorMsg" class="field-error-msg">{{ dateErrorMsg }}</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemPrgPath }"
                  for="systemPrgPath"
                >
                  啟動位址
                </label>
                <BFormInput
                  v-model="formData.systemPrgPath"
                  :class="{ 'is-invalid': validationErrors.systemPrgPath }"
                  required
                  class="w-75"
                  maxlength="255"
                  @blur="validateField('systemPrgPath')"
                />
                <div v-if="validationErrors.systemPrgPath" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="systemIconPath">系統圖示位址</label>
                <BFormInput v-model="formData.systemIconPath" class="w-75" maxlength="255" />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="systemDesc">系統說明</label>
                <BFormTextarea
                  id="systemDesc"
                  v-model="formData.systemDesc"
                  rows="3"
                  type="text"
                  class="w-75"
                  maxlength="255"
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
        @submit="onInsert"
        @update="onUpdate"
        @delete="onDelete"
        @query="onQuery"
        @copy="onCopy"
        @clear="onClear"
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
    url="IAMNC1010S02"
    @select.once="handleQuerySelection"
  />

  <!-- 刪除確認對話框 -->
  <BModal
    id="deleteConfirmModal"
    ref="deleteConfirmModal"
    title="確認刪除"
    ok-title="確認"
    cancel-title="取消"
    ok-variant="danger"
    @ok="confirmDelete"
  >
    <p>確定要刪除此系統資料嗎？此動作無法復原。</p>
  </BModal>
</template>
<script setup>
defineOptions({
  name: 'IAMNC1010S01'
});

import { ref, reactive, onMounted, onActivated, onBeforeUnmount, computed } from 'vue';
import { useRoute } from 'vue-router';
const route = useRoute();
console.log('current route meta >>>', route.meta.permissionsInfo);

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// Button權限控制
const { allowed } = usePageButtonPermission();

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// Auth Context
import { authContext } from '@/stores/auth';
import { useSearchStore } from '@/stores/searchStore';

// Import BaseDatePickerSingle component
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';

// Alert Store for error notifications
const alertStore = useAlertStore();
const searchStore = useSearchStore();

// 刪除確認對話框 ref
const deleteConfirmModal = ref(null);

// 查詢彈窗
import { fieldMap } from '../../config/fieldMap.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';
import { iamnc1010 } from '@/api/modules/request.js';

// 系統建立資訊共用區塊
import SystemCreatePanel from '@/components/common/Panel/SystemCreatePanel.vue';

// ===========================
// 日期工具函式
// ===========================

/**
 * 取得今日的民國年日期
 * @returns {string} 格式：YYY/MM/DD
 */
const getTodayRocDate = () => {
  const today = new Date();
  const rocYear = today.getFullYear() - 1911;
  const month = String(today.getMonth() + 1).padStart(2, '0');
  const day = String(today.getDate()).padStart(2, '0');

  return `${rocYear}/${month}/${day}`;
};

/* ---------------------------
  計算日期
*--------------------------- */
const activeStartDate = computed(() => {
  if (formData?.sDate) {
    return formData.sDate;
  }

  const today = new Date();
  const taiwanYear = today.getFullYear() - 1911;
  const month = String(today.getMonth() + 1).padStart(2, '0');
  const date = String(today.getDate()).padStart(2, '0');

  return `${String(taiwanYear).padStart(3, '0')}/${month}/${date}`;
});

const activeEndDate = computed(() => {
  if (formData?.eDate) {
    return formData.eDate;
  }
  return '999/12/31';
});

/* ---------------------------
  表單狀態與資料
*--------------------------- */
const queryStatus = ref('Init'); // 初始狀態

const defaultFormData = {
  systemId: '', // 系統代號
  systemName: '', // 系統名稱
  systemVersion: '', // 版本號碼
  systemPrgPath: '', // 啟動位址
  systemIconPath: '', // 系統圖示位址
  systemDesc: '', // 系統說明
  sDate: getTodayRocDate(),
  eDate: '999/12/31' // 預設迄日：民國999年12月31日（ROC格式）
};

const formData = reactive({ ...defaultFormData });

/* ---------------------------
  表單驗證
*--------------------------- */

// 表單驗證狀態
const validationErrors = reactive({
  systemId: false,
  systemName: false,
  systemPrgPath: false, // 啟動位址（IAMCO_APP.AP_PATH 為 NOT NULL，必填）
  sDate: false,
  eDate: false
});

// 系統建立資訊(建立與異動日期&人員)
const defaultSystemInfo = {
  createUserId: '',
  createDate: '',
  modifyUserId: '',
  modifyDate: ''
};

const systemInfo = reactive({ ...defaultSystemInfo });

const reloadCreatorInfo = () => {
  systemInfo.createUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.createDate = getTodayRocDate();
};

const reloadModifierInfo = () => {
  systemInfo.modifyUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.modifyDate = getTodayRocDate();
};

// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'systemId':
      validationErrors.systemId = !formData.systemId || formData.systemId.trim() === '';
      break;
    case 'systemName':
      validationErrors.systemName = !formData.systemName || formData.systemName.trim() === '';
      break;
    case 'systemPrgPath':
      validationErrors.systemPrgPath =
        !formData.systemPrgPath || formData.systemPrgPath.trim() === '';
      break;
    case 'sDate':
      // 必填：有效時間起
      validationErrors.sDate = !formData.sDate || formData.sDate === '';
      // 驗證起日 <= 迄日
      if (formData.sDate && formData.eDate && formData.sDate > formData.eDate) {
        validationErrors.sDate = true;
      }
      break;
    case 'eDate':
      // 必填：有效時間迄
      validationErrors.eDate = !formData.eDate || formData.eDate === '';
      // 驗證起日 <= 迄日
      if (formData.sDate && formData.eDate && formData.sDate > formData.eDate) {
        validationErrors.eDate = true;
      }
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('systemId');
  validateField('systemName');
  validateField('systemPrgPath');
  validateField('sDate');
  validateField('eDate');
  return (
    !validationErrors.systemId &&
    !validationErrors.systemName &&
    !validationErrors.systemPrgPath &&
    !validationErrors.sDate &&
    !validationErrors.eDate
  );
};

// 啟用日期的錯誤文字（必填 / 起訖順序）
const dateErrorMsg = computed(() => {
  if (!validationErrors.sDate && !validationErrors.eDate) return '';
  if (formData.sDate && formData.eDate && formData.sDate > formData.eDate) {
    return '起日不可大於訖日';
  }
  return '此欄位為必填';
});

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.systemId = false;
  validationErrors.systemName = false;
  validationErrors.systemPrgPath = false;
  validationErrors.sDate = false;
  validationErrors.eDate = false;
};

// 日期字串統一轉民國年（YYY/MM/DD），若已是民國年則原樣
const toRocDate = (dateStr) => {
  if (!dateStr) return '';
  const adPattern = /^(\d{4})[\/\-](\d{1,2})[\/\-](\d{1,2})$/;
  const match = dateStr.match(adPattern);
  if (match) {
    const roc = (parseInt(match[1]) - 1911).toString().padStart(3, '0');
    return `${roc}/${match[2].padStart(2, '0')}/${match[3].padStart(2, '0')}`;
  }
  return dateStr;
};

const onActiveStartDateChange = (startDate) => {
  formData.sDate = toRocDate(startDate || '');
  validateField('sDate');
};

const onActiveEndDateChange = (endDate) => {
  formData.eDate = toRocDate(endDate || '');
  validateField('eDate');
};

/* -------------------------------------------------
 統一回填函數：modal / S02 / S02List 都走這裡
------------------------------------------------- */

/**
 * 處理從 Store 取得的選中資料
 * 統一透過 searchStore.selectedItem 處理所有選中的資料
 * 支援來源：
 * 1. BaseQueryModal 的單筆查詢結果（資料直接是系統物件）
 * 2. S02 列表頁面的項目選擇（資料包在 selectedSystemData 中）
 */
const handleQuerySelection = (raw) => {
  // eslint-disable-next-line no-console
  console.log('[handleQuerySelection] 收到資料:', raw);

  if (!raw) {
    return;
  }
  let payload = null;

  // --- 1. S02 / S02List 回來 ---
  if (raw.selectedSystemData && raw.isFromListPage) {
    payload = raw.selectedSystemData;
    // eslint-disable-next-line no-console
    console.log('[handleQuerySelection] 來源: S02/S02List');
  }
  // --- 2. QueryModal 單筆查詢 - 直接是系統物件（最常見）---
  else if (raw.systemId) {
    payload = raw;
    // eslint-disable-next-line no-console
    console.log('[handleQuerySelection] 來源: QueryModal 單筆（直接物件）');
  }
  // --- 3. QueryModal 單筆查詢 (response.data 是物件) ---
  else if (raw.data && typeof raw.data === 'object' && raw.data.systemId) {
    payload = raw.data;
    // eslint-disable-next-line no-console
    console.log('[handleQuerySelection] 來源: QueryModal 單筆（response.data）');
  }
  // --- 4. QueryModal 單筆查詢 (data.items[0]) - 舊格式 ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[handleQuerySelection] 來源: QueryModal 單筆（items[0]）');
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.warn('[handleQuerySelection] 無法解析資料格式:', raw);
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  // eslint-disable-next-line no-console
  console.log('[handleQuerySelection] 最終 payload:', payload);

  formData.systemId = payload.systemId ?? '';
  formData.systemName = payload.systemName ?? '';
  formData.systemVersion = payload.systemVersion ?? '';
  formData.systemPrgPath = payload.systemPrgPath ?? '';
  formData.systemIconPath = payload.systemIconPath ?? payload.systemLogo ?? '';
  formData.systemDesc = payload.systemDesc ?? '';
  formData.sDate = payload.activateStartDate ?? '';
  formData.eDate = payload.activateEndDate ?? '';

  systemInfo.createUserId = payload.createUserId ?? '';
  systemInfo.createDate = payload.createDate ?? '';

  systemInfo.modifyUserId = payload.txtUserId ?? '';
  systemInfo.modifyDate = payload.txtDate ?? '';

  clearValidationErrors();

  // 判斷狀態（HasData / HasDatum）
  queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';

  alertStore.show('資料已載入', 'success');
};

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */

const setupModalCallback = () => {
  const owner = 'IAMNC1010S01';

  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
};

/* ---------------------------
   S02 / S02List 回填（會跳頁）
--------------------------- */

const consumeListEvent = () => {
  console.log('[consumeListEvent] 開始消費 pendingEvent');

  const ev = searchStore.consumePendingEvent();

  console.log('[consumeListEvent] 取得的 event:', ev);

  if (ev) {
    console.log('[consumeListEvent] 呼叫 handleQuerySelection');
    handleQuerySelection(ev);
  } else {
    console.log('[consumeListEvent] 沒有 pendingEvent');
  }
};

/* ---------------------------
   QueryModal 設定
--------------------------- */

const { fields, isModalVisible, openModal } = useQueryModalConfig(fieldMap, 'IAMNC1010S01');

/* ---------------------------
   API 參數建構
--------------------------- */

const createApiParams = (formData, type, extra = {}) => {
  const common = {
    ...extra // Auth 等通用參數 (userId, branchCode 等)
  };
  switch (type) {
    case 'query':
      return {
        ...common,
        systemId: formData.systemId || null,
        systemName: formData.systemName || null,
        pageIndex: formData.pageIndex || 1,
        pageSize: formData.pageSize || 20
      };

    case 'delete':
      return {
        ...common,
        systemId: formData.systemId
      };

    case 'insert':
    case 'update':
      return {
        ...common,
        systemId: formData.systemId,
        systemName: formData.systemName,
        systemVersion: formData.systemVersion,
        systemPrgPath: formData.systemPrgPath,
        systemIconPath: formData.systemIconPath,
        systemDesc: formData.systemDesc,
        activateStartDate: formData.sDate,
        activateEndDate: formData.eDate
      };

    default:
      return {
        ...common,
        systemId: formData.systemId,
        systemName: formData.systemName,
        systemVersion: formData.systemVersion,
        systemPrgPath: formData.systemPrgPath,
        systemIconPath: formData.systemIconPath,
        systemDesc: formData.systemDesc,
        activateStartDate: formData.sDate,
        activateEndDate: formData.eDate
      };
  }
};

/* ------------------------------
   查詢 API（QueryModal 會用到）
------------------------------ */

const query = async (queryParams) => {
  try {
    const params = createApiParams(
      {
        ...queryParams,
        pageIndex: parseInt(queryParams.pageIndex, 10) || 1,
        pageSize: parseInt(queryParams.pageSize, 10) || 10
      },
      'query'
    );

    const response = await iamnc1010.query(params);

    if (response.result && response) {
      if (response.data == null) {
        alertStore.show(response.message, 'warning');
        return null;
      }

      return {
        data: response.data,
        params
      };
    }

    const errorMessage = getErrorMessage(response, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return null;
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return null;
  }
};

/* -------------------------------------------------
    UI 控制（按鈕、loading）
------------------------------------------------- */

const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1010);

const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1010
);

/* -------------------------------------------------
  CRUD 操作
------------------------------------------------- */

const onInsert = () =>
  executeWithLoading('cmdIns', async () => {
    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'warning');
      return;
    }

    const insertParams = createApiParams(formData, 'insert', {
      loginUserId: authContext.userId,
      branchCode: authContext.loginBranchCode
    });

    try {
      const response = await iamnc1010.insert(insertParams);

      if (response.result) {
        alertStore.show('新增成功', 'success');
        queryStatus.value = 'HasData';
        clearValidationErrors();
        reloadCreatorInfo();
        reloadModifierInfo();
      } else {
        // 使用通用錯誤訊息處理函數
        const errorMessage = getErrorMessage(response, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '新增過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '新增過程中發生錯誤', 'danger');
      }
    }
  });

const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    // 更新前的資料驗證
    if (!formData.systemId) {
      alertStore.show('請先查詢要更新的系統資料', 'warning');
      return;
    }

    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'warning');
      return;
    }

    const updateParams = createApiParams(formData, 'update', {
      loginUserId: authContext.userId
    });

    try {
      const response = await iamnc1010.update(updateParams);
      if (response.result) {
        alertStore.show('更正成功', 'success');
        queryStatus.value = 'HasData';
        reloadModifierInfo();
      } else {
        const errorMessage = getErrorMessage(response, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 如果錯誤來自後端 API，嘗試提取錯誤訊息
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '更正過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '更正過程中發生錯誤', 'danger');
      }
    }
  });

const onDelete = () => {
  // 刪除前的資料驗證
  if (!formData.systemId) {
    alertStore.show('請先查詢要刪除的系統資料', 'warning');
    return;
  }

  deleteConfirmModal.value.show();
};

// 確認刪除的實際執行函數
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    const deleteParams = createApiParams(formData, 'delete', {
      userId: authContext.userId,
      branchCode: authContext.loginBranchCode
    });

    try {
      const response = await iamnc1010.delete(deleteParams);
      if (response.result) {
        alertStore.show('刪除成功', 'success');

        Object.assign(formData, defaultFormData);
        Object.assign(systemInfo, defaultSystemInfo);
        reloadCreatorInfo();

        queryStatus.value = 'Init';
        clearValidationErrors();
      } else {
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 如果錯誤來自後端 API，嘗試提取錯誤訊息
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '刪除過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '刪除過程中發生錯誤', 'danger');
      }
    }
  });

const onCopy = () =>
  executeWithLoading('cmdCopy', async () => {
    Object.assign(systemInfo, defaultSystemInfo);

    reloadCreatorInfo();

    queryStatus.value = 'Init';
    clearValidationErrors();
  });

const onClear = () =>
  executeWithLoading('cmdCls', async () => {
    Object.assign(formData, defaultFormData);
    queryStatus.value = 'Init';
    clearValidationErrors(); // 清除驗證錯誤

    alertStore.show('表單已清除', 'success');

    Object.assign(systemInfo, defaultSystemInfo);
    reloadCreatorInfo();
  }); // 較短的最小延遲時間

const onBack = () =>
  executeWithLoading('cmdBack', async () => {
    window.history.back();
  });

const onQuery = () =>
  executeWithLoading('cmdQry', async () => {
    openModal();
  });

// 參數建構函式 - 根據不同用途選擇需要的欄位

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

// ===========================
// 生命週期管理
// ===========================

onMounted(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1010S01] onMounted - 組件首次掛載');

  try {
    // 註冊 modalCallback
    setupModalCallback();
    reloadCreatorInfo();

    // ⭐ 關鍵修正：onMounted 也要檢查並消費 pendingEvent
    // 因為即使有 keep-alive，第一次進入頁面時也是走 onMounted
    const hasPendingEvent = searchStore.hasPendingEvent();
    // eslint-disable-next-line no-console
    console.log('[IAMNC1010S01] onMounted - hasPendingEvent:', hasPendingEvent);

    if (hasPendingEvent) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1010S01] onMounted - 發現 pendingEvent，開始消費');
      consumeListEvent();
    }

    // eslint-disable-next-line no-console
    console.log('[IAMNC1010S01] onMounted - 初始化完成');
  } catch (error) {
    alertStore.show('頁面初始化失敗', 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC1010S01] onMounted - 初始化失敗', error);
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1010S01] onActivated - 組件被激活');

  // 🔧 每次激活時都重新註冊 modalCallback，確保回調函數可用
  setupModalCallback();

  // 檢查是否有待處理的事件（從 S02 回來的資料）
  const hasPendingEvent = searchStore.hasPendingEvent();
  // eslint-disable-next-line no-console
  console.log('[IAMNC1010S01] onActivated - hasPendingEvent:', hasPendingEvent);

  if (hasPendingEvent) {
    // 如果有 pendingEvent，表示是從 S02 回來，消費事件並填充資料
    // eslint-disable-next-line no-console
    console.log('[IAMNC1010S01] onActivated - 從 S02 回來，消費 pendingEvent');
    consumeListEvent();
    // handleQuerySelection 會處理所有資料填充
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * 組件真正銷毀前執行
 * - 清理 modalCallback
 */
onBeforeUnmount(() => {
  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC1010S01') {
    searchStore.clearModalCallback();
  }
  // eslint-disable-next-line no-console
  console.log('[IAMNC1010S01] onBeforeUnmount - 組件銷毀，清理完成');
});
</script>
<style lang="scss" scoped>
.inline-flex-group {
  gap: 8px !important;
}

/* 必填錯誤文字：占 form-pair 第二欄，顯示在輸入框正下方 */
.field-error-msg {
  grid-column: 2;
  margin-top: -0.75rem;
  font-size: 0.875rem;
  color: #dc3545;
}
</style>
