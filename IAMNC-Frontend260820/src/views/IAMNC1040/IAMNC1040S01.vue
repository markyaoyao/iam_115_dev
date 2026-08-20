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
                  :class="{ 'form-grid__label--error': validationErrors.branchCode }"
                  for="inputBranchCode"
                >
                  業務組別 
                </label>
                <!-- :disabled="controlDisabled.cmdBranchCode" -->
                <BaseSelect
                  v-model="formData.branchCode"
                  :options="branchCodeOptions"
                  :class="{ 'is-invalid': validationErrors.branchCode }"
                  :disabled="controlDisabled.cmdBranchCode"
                  @blur="validateField('branchCode')"
                />
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.ouId }"
                  for="inputOuId"
                >
                  組織代號
                </label>
                <BFormInput
                  id="inputOuId"
                  :value="formData.ouId"
                  maxlength="5"
                  :class="{ 'is-invalid': validationErrors.ouId }"
                  :disabled="controlDisabled.cmdOuId"
                  required
                  @input="formData.ouId = $event.target.value.toUpperCase()"
                  @blur="validateField('ouId')"
                />
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.ouKind }"
                  for="inputOuKind"
                >
                  組織類型
                </label>
                <BaseSelect
                  v-model="formData.ouKind"
                  :options="ouKindList"
                  :class="{ 'is-invalid': validationErrors.ouKind }"
                  :disabled="controlDisabled.cmdOuKind"
                  @blur="validateField('ouKind')"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.ouName }"
                  for="inputOuName"
                >
                  組織名稱
                </label>
                <BFormInput
                  id="inputOuName"
                  v-model="formData.ouName"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.ouName }"
                  :disabled="controlDisabled.cmdOuName"
                  required
                  @blur="validateField('ouName')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="activeStatus">啟用狀況</label>
                <BFormRadioGroup
                  id="activeStatus"
                  v-model="formData.activeStatus"
                  :options="activeStatusOptions"
                  name="activeStatus"
                  style="display: flex"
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
    url="IAMNC1040S02"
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
      <p class="text-danger fw-bold">確定要刪除此組織資料嗎？此動作無法復原。</p>
    </div>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1040S01'
});

import { ref, reactive, onMounted, onActivated, onBeforeUnmount, computed } from 'vue';

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// Auth Context
import { authContext } from '@/stores/auth';
import { useSearchStore } from '@/stores/searchStore';
// Import system store
import { useSystemStore } from '@/stores/systemStore';

// Import fieldMap for query configuration
import { fieldMap } from '../../config/fieldMap.js';

// Import API modules
import { iamnc1040 } from '@/api/modules/request.js';

// 系統建立資訊共用區塊
import SystemCreatePanel from '@/components/common/Panel/SystemCreatePanel.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Alert Store for error notifications
const alertStore = useAlertStore();
const searchStore = useSearchStore();
const systemStore = useSystemStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1040);
// Button權限控制
const { allowed } = usePageButtonPermission();
// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1040
);

// 其他狀態變數
const branchCodeOptions = ref([]);
const ouKindList = ref([]);
const deleteConfirmModal = ref(null);
const isModalVisible = ref(false);

const activeStatusOptions = ref([
  { value: '1', text: '啟用' },
  { value: '0', text: '停用' }
]);

// 表單預設數據
const defaultFormData = {
  branchCode: authContext.loginBranchCode || '0',
  ouId: '',
  ouName: '',
  ouKind: '1',
  activeStatus: '1'
};

// 系統建立資訊(建立與異動日期&人員)
const defaultSystemInfo = {
  createUserId: '',
  createDate: '',
  modifyUserId: '',
  modifyDate: ''
};

// 表單驗證狀態
const validationErrors = reactive({
  branchCode: false,
  ouId: false,
  ouName: false,
  ouKind: false
});

const systemInfo = reactive({ ...defaultSystemInfo });
const formData = reactive({ ...defaultFormData });

const getTodayRocDate = () => {
  const today = new Date();
  const rocYear = today.getFullYear() - 1911;
  const month = String(today.getMonth() + 1).padStart(2, '0');
  const day = String(today.getDate()).padStart(2, '0');

  return `${rocYear}/${month}/${day}`;
};

const reloadCreatorInfo = () => {
  systemInfo.createUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.createDate = getTodayRocDate();
};

const reloadModifierInfo = () => {
  systemInfo.modifyUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.modifyDate = getTodayRocDate();
};

// 使用 fieldMap 配置查詢欄位，生成所有 fieldMap.IAMNC1040S01 中的欄位
const fields = computed(() => {
  const baseFields = fieldMap.IAMNC1040S01 || [];

  return baseFields.map((field) => {
    if (field.key === 'branchCode') {
      return {
        ...field,
        options: Array.isArray(branchCodeOptions.value) ? branchCodeOptions.value : [],
        defaultValue: () => authContext.loginBranchCode || '0'
      };
    }
    return field;
  });
});

// 參數建構函式
const createApiParams = (data, type = 'insert', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams // Auth 等通用參數 (userId, branchCode 等)
  };

  switch (type) {
    case 'query':
      return {
        ...commonParams,
        BranchCode: data.branchCode || authContext.loginBranchCode || '0',
        OuId: data.ouId || null,
        OuName: data.ouName || null,
        OuKind: data.ouKind || null,
        PageIndex: parseInt(data.pageIndex || '1', 10),
        PageSize: parseInt(data.pageSize || '20', 10)
      };

    case 'delete':
      return {
        ...commonParams,
        BranchCode: data.branchCode,
        OuId: data.ouId
      };

    case 'insert':
    case 'update':
      return {
        ...commonParams,
        BranchCode: data.branchCode,
        OuId: data.ouId,
        OuName: data.ouName,
        OuKind: data.ouKind,
        MgrUserID: systemInfo.createUserId.split('-')[0],
        FStart: data.activeStatus
      };

    default:
      return {
        ...commonParams,
        BranchCode: data.branchCode,
        OuId: data.ouId,
        OuName: data.ouName,
        OuKind: data.ouKind
      };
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

// 查詢組織資料
const query = async (queryParams) => {
  // 確保必填參數存在
  const queryData = {
    ...queryParams,
    pageIndex: queryParams.pageIndex || '1',
    pageSize: queryParams.pageSize || '20',
    branchCode: queryParams.branchCode || authContext.loginBranchCode || '0'
  };
  const params = createApiParams(queryData, 'query', {
    UserId: authContext.userId
  });

  try {
    const response = await iamnc1040.query(params);
    if (response.result === true) {
      // 查詢成功
      if (response.data != null) {
        const totalCount = response.data.totalCount || 0;
        const items = response.data.items || [];
        console.log(items);

        // 單筆資料特殊處理：直接回填，關閉 Modal
        if (totalCount === 1 && items.length === 1) {
          // 直接透過 searchStore 回填資料
          const item = items[0];
          console.log(item);

          searchStore.emitSelection(item, 'modal');

          // 關閉 Modal
          isModalVisible.value = false;

          // 回傳 null，讓 BaseQueryModal 停止處理
          return null;
        }

        // 多筆或無資料：照常回傳給 BaseQueryModal 處理（跳轉到 S02）
        return {
          data: response.data,
          totalCount,
          params
        };
      } else {
        // 查詢成功但沒有資料（response.data 為 null），跳轉到 S02 顯示空列表
        return {
          data: {
            items: [],
            totalCount: 0
          },
          totalCount: 0,
          params
        };
      }
    } else {
      // 查詢失敗
      const errorMessage = getErrorMessage(response, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return {
        data: {
          items: [],
          totalCount: 0
        },
        totalCount: 0,
        params
      };
    }
  } catch (error) {
    alertStore.show(`查詢失敗: ${error.message}`, 'danger');
    return {
      data: {
        items: [],
        totalCount: 0
      },
      totalCount: 0,
      params
    };
  }
};

// 驗證單個欄位
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'branchCode':
      validationErrors.branchCode = !formData.branchCode || formData.branchCode === '';
      break;
    case 'ouId':
      validationErrors.ouId = !formData.ouId || formData.ouId.trim() === '';
      break;
    case 'ouName':
      validationErrors.ouName = !formData.ouName || formData.ouName.trim() === '';
      break;
    case 'ouKind':
      validationErrors.ouKind = !formData.ouKind || formData.ouKind === '';
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('branchCode');
  validateField('ouId');
  validateField('ouName');
  validateField('ouKind');

  return (
    !validationErrors.branchCode &&
    !validationErrors.ouId &&
    !validationErrors.ouName &&
    !validationErrors.ouKind
  );
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.branchCode = false;
  validationErrors.ouId = false;
  validationErrors.ouName = false;
  validationErrors.ouKind = false;
};

/**
 * 處理從 Store 取得的選中資料
 * 統一透過 handleQuerySelection 處理所有選中的資料
 * 支援來源：
 * 1. BaseQueryModal 的單筆查詢結果（資料直接是組織物件）
 * 2. S02 列表頁面的項目選擇（資料包在 selectedOrgData 中）
 */
const handleQuerySelection = (raw) => {
  // eslint-disable-next-line no-console
  console.debug('[IAMNC1040S01] handleQuerySelection - 開始處理', raw);

  if (!raw) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1040S01] handleQuerySelection - raw 為空');
    return;
  }

  let payload = null;

  // --- 1. S02 / S02List 回來 ---
  if (raw.selectedOrgData && raw.isFromListPage) {
    payload = raw.selectedOrgData;
    // eslint-disable-next-line no-console
    console.log('[IAMNC1040S01] handleQuerySelection - 來源: S02 列表頁', payload);
  }
  // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[IAMNC1040S01] handleQuerySelection - 來源: QueryModal (items)', payload);
  }
  // --- 3. QueryModal 單筆資料直接回傳 (兼容性) ---
  else if (raw.branchCode || raw.ouId) {
    payload = raw;
    // eslint-disable-next-line no-console
    console.log('[IAMNC1040S01] handleQuerySelection - 來源: QueryModal (直接)', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1040S01] handleQuerySelection - payload 為空');
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  // 將資料填入表單
  formData.branchCode = payload.branchCode || '';
  formData.ouId = payload.ouId || '';
  formData.ouName = payload.ouName || '';
  formData.ouKind = payload.ouKind || '';
  formData.activeStatus = payload.fStart || '1';

  systemInfo.createUserId = payload.createUserId ?? '';
  systemInfo.createDate = payload.createDate ?? '';

  systemInfo.modifyUserId = payload.txtUserId ?? '';
  systemInfo.modifyDate = payload.txtDate ?? '';

  clearValidationErrors();
  queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
  alertStore.show('資料已載入', 'success');
};

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1040S01';

  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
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
  branchCodeOptions.value = systemStore.allBranchCodeOptions;
  ouKindList.value = systemStore.ouKindList;
};

/**
 * 初始化資料載入（主函數）
 * - 優先從 store 恢復資料
 * - 如無資料則調用 API 初始化
 */
const initializeData = async () => {
  const hasAllData = systemStore.hasRoleKindOptions() && systemStore.hasBranchCodeOptions();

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
      const initData = await iamnc1040.initData();
      if (initData && initData.data) {
        // 載入分區別選項
        if (initData.data.branchCodeList) {
          branchCodeOptions.value = initData.data.branchCodeList.map((item) => ({
            value: item.value,
            label: `${item.value} - ${item.label}`
          }));
        }

        // 載入組織類型選項
        if (initData.data.ouKindList) {
          ouKindList.value = initData.data.ouKindList.map((item) => ({
            value: item.value,
            label: `${item.value} - ${item.label}`,
            disabled: item.value === '2' ? true : false
          }));
        }

        // 將資料存入 systemStore，供 S02 列表頁使用
        systemStore.setOuKindList(ouKindList.value);
        systemStore.setBranchCodeOptions(branchCodeOptions.value);
      } else {
        alertStore.show('初始化資料格式錯誤', 'danger');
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

// 按鈕處理函式 - 統一使用 executeWithLoading
const onInsert = () =>
  executeWithLoading('cmdIns', async () => {
    // 先進行表單驗證
    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'warning');
      return;
    }

    const insertParams = createApiParams(formData, 'insert', {});

    try {
      const response = await iamnc1040.create(insertParams);
      if (response.result) {
        // 新增成功
        if (response.data) {
          alertStore.show('新增成功', 'success');
          queryStatus.value = 'HasData';
          clearValidationErrors();
          reloadModifierInfo();
        }
      } else {
        // 新增失敗
        const errorMessage = getErrorMessage(response, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      alertStore.show(`新增過程中發生錯誤: ${error.message}`, 'danger');
    }
  });

const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    if (!validateForm()) {
      alertStore.show('請填寫必填欄位', 'warning');
      return;
    }

    const updateParams = createApiParams(formData, 'update');

    updateParams.MgrUserID = authContext.userId;

    try {
      const response = await iamnc1040.update(formData.ouId, updateParams);
      if (response.result) {
        // 更新成功
        if (response.data) {
          alertStore.show('更正成功', 'success');
          queryStatus.value = 'HasData';
          reloadModifierInfo();
        }
      } else {
        // 更新失敗
        const errorMessage = getErrorMessage(response, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      alertStore.show(`更正過程中發生錯誤: ${error.message}`, 'danger');
    }
  });

const onDelete = () => {
  // 刪除前的資料驗證
  if (!formData.ouId) {
    alertStore.show('請先查詢要刪除的組織資料', 'warning');
    return;
  }

  // 打開確認刪除對話框
  deleteConfirmModal.value.show();
};

// 確認刪除的實際執行函數
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    try {
      const response = await iamnc1040.delete(formData.branchCode, formData.ouId);
      if (response.result) {
        // 刪除成功
        if (response.data) {
          alertStore.show('刪除成功', 'success');
        } else {
          alertStore.show(response.message, 'warning');
        }
        // 刪除成功後清空表單
        Object.assign(formData, defaultFormData);
        Object.assign(systemInfo, defaultSystemInfo);
        reloadCreatorInfo();
        queryStatus.value = 'Init';
        clearValidationErrors();

        searchStore.selectedItem = null;
      } else {
        // 刪除失敗
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      alertStore.show(`刪除過程中發生錯誤: ${error.message}`, 'danger');
    }
  });

const onCopy = () =>
  executeWithLoading('cmdCopy', async () => {
    Object.assign(systemInfo, defaultSystemInfo);
    reloadCreatorInfo();
    queryStatus.value = 'Init';
  });

const onClear = () =>
  executeWithLoading(
    'cmdCls',
    async () => {
      Object.assign(formData, defaultFormData);
      queryStatus.value = 'Init';
      clearValidationErrors();
      alertStore.show('表單已清除', 'success');

      Object.assign(systemInfo, defaultSystemInfo);
      reloadCreatorInfo();
    },
    100
  );

const onBack = () =>
  executeWithLoading(
    'cmdBack',
    async () => {
      window.history.back();
    },
    100
  );

const onQuery = () =>
  executeWithLoading(
    'cmdQry',
    async () => {
      // ✅ 在打開查詢彈窗前重新註冊 callback
      // 確保查詢結果能正確回填到表單
      setupModalCallback();
      // eslint-disable-next-line no-console
      console.debug('[onQuery] 查詢彈窗打開前已重新註冊 modalCallback');

      // 打開查詢彈窗
      await new Promise((resolve) => setTimeout(resolve, 100));
      isModalVisible.value = true;
    },
    50
  );

// ✅ 追蹤是否為首次掛載（用於 onActivated 判斷）
let isMounted = false;

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 * - 註冊 modalCallback
 */
onMounted(async () => {
  try {
    // eslint-disable-next-line no-console
    console.debug('[IAMNC1040S01] onMounted - 組件首次掛載');

    // 1. 初始化表單（載入選項資料等）
    await initializeData();

    // 2. 註冊 modalCallback
    setupModalCallback();
    reloadCreatorInfo();

    // 3. 檢查是否有待處理的事件（從 S02 回來）
    const hasPendingEvent = searchStore.hasPendingEvent();
    if (hasPendingEvent) {
      // eslint-disable-next-line no-console
      console.debug('[IAMNC1040S01] onMounted - 從 S02 回來，消費 pendingEvent');
      consumeListEvent();
    }

    // 4. 標記為已掛載
    isMounted = true;

    // eslint-disable-next-line no-console
    console.debug('[IAMNC1040S01] onMounted - 初始化完成');
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1040S01] onMounted - 執行失敗', error);
    alertStore.show('頁面初始化失敗', 'danger');
  }
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 * - 重新註冊 modalCallback
 */
onActivated(() => {
  try {
    // 🚫 若尚未完成首次掛載，跳過（避免與 onMounted 重複執行）
    if (!isMounted) {
      // eslint-disable-next-line no-console
      console.debug('[IAMNC1040S01] onActivated - 尚未完成首次掛載，跳過');
      return;
    }

    // eslint-disable-next-line no-console
    console.debug('[IAMNC1040S01] onActivated - 組件被激活（keep-alive 恢復）');

    // ✅ 每次激活時都重新註冊 modalCallback，確保回調函數可用
    setupModalCallback();
    // eslint-disable-next-line no-console
    console.debug('[IAMNC1040S01] onActivated - modalCallback 已重新註冊');

    // 🔧 檢查是否有待處理的事件（從 S02 回來的資料）
    const hasPendingEvent = searchStore.hasPendingEvent();
    if (hasPendingEvent) {
      // eslint-disable-next-line no-console
      console.debug('[IAMNC1040S01] onActivated - 從 S02 回來，消費 pendingEvent');
      consumeListEvent();
    }

    // 🔧 從 systemStore 恢復資料（如果可用）
    const storeReady =
      systemStore.hasBranchCodeOptions() &&
      systemStore.ouKindList &&
      systemStore.ouKindList.length > 0;

    if (storeReady) {
      // eslint-disable-next-line no-console
      console.debug('[IAMNC1040S01] onActivated - 從 systemStore 恢復資料');
      restoreDataFromStore();
    }
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1040S01] onActivated - 執行失敗', error);
  }
});

/**
 * 組件真正銷毀前執行
 * - 清理 modalCallback
 * - 重置掛載狀態
 */
onBeforeUnmount(() => {
  // eslint-disable-next-line no-console
  console.debug('[IAMNC1040S01] onBeforeUnmount - 組件銷毀');

  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC1040S01') {
    searchStore.clearModalCallback();
  }

  isMounted = false;
});
</script>
