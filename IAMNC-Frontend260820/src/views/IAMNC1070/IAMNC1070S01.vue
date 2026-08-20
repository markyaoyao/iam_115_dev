<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.typeId }"
                  for="inputOuName"
                >
                  業務類別代號
                </label>
                <!-- @vue-ignore -->
                <BFormInput
                  id="inputOuName"
                  v-model="formData.typeId"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.typeId }"
                  :disabled="controlDisabled.typeId"
                  required
                  @blur="validateField('typeId')"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.typeName }"
                  for="inputOuName"
                >
                  業務名稱
                </label>
                <BFormInput
                  id="inputOuName"
                  v-model="formData.typeName"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.typeName }"
                  :disabled="false"
                  required
                  @blur="validateField('typeName')"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.typeCode }"
                  for="inputOuName"
                >
                  程式代號
                </label>
                <BFormInput
                  id="inputOuName"
                  v-model="formData.typeCode"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.typeCode }"
                  :disabled="false"
                  required
                  @blur="validateField('typeCode')"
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
        @submit="handleSubmit"
        @update="handleUpdate"
        @query="handleQuery"
        @delete="handleConfirmDelete"
        @clear="handleClear"
      />
    </div>
  </div>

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
      <p class="text-danger fw-bold">確定要刪除此代理人業務類別嗎？此動作無法復原。</p>
    </div>
  </BModal>

  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'輸入查詢資料'"
    :fields="fields"
    :query="queryForModal"
    url="IAMNC1070S02"
  />
</template>

<script setup>
/** @typedef {import('./types').PropsSystemInfo} PropsSystemInfo */
/** @typedef {import('./types').AgentTypeItem} AgentTypeItem */
/** @typedef {import('./types').AgentTypeSearchParams} AgentTypeSearchParams */
/** @typedef {import('./types').AgentTypeDetail} AgentTypeDetail */

/**
 * @typedef {Object} QueryParams
 * @property {string} typeId
 * @property {string} typeName
 */

defineOptions({
  name: 'IAMNC1070S01'
});

import { ref, onActivated, useTemplateRef, computed } from 'vue';

import { useAlertStore } from '@/stores/alertStore';
import { useSearchStore } from '@/stores/searchStore';

// 查詢彈窗
import { fieldMap } from '@/config/fieldMap.js';
import { useQueryModalConfig } from '@/composables/useQueryModal.js';

import { useControlState } from '@/composables/useControlState.js';
import { useButtonLoadingState } from '@/composables/useButtonLoadingState.js';
import { controlDisableMaps } from '@/config/controlDisableMaps.js';

import { useRequest1070 } from './composables/useRequest1070';
import { useFormData } from './composables/useFormData';
import { useAgentTypeDetail } from './composables/useAgentTypeDetail';

const { fields, isModalVisible, openModal } = useQueryModalConfig(fieldMap, 'IAMNC1070S01');

const alertStore = useAlertStore();
const searchStore = useSearchStore();

// 按鈕狀態控制
const queryStatus = ref('Init');
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1070);

// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = /** @type {any} */ (
  useButtonLoadingState(controlDisableMaps.IAMNC1070)
);

const deleteConfirmModal = useTemplateRef('deleteConfirmModal');

const { getList, create, update, deleteAgentType } = useRequest1070();

const {
  formData,
  validationErrors,
  isAllValid,
  validateField,
  validateForm,
  resetFormData,
  resetValidation
} = useFormData();
const { agentTypeDetail, resetDetailData } = useAgentTypeDetail();

/** @type {import('vue').Ref<PropsSystemInfo['systemInfo']>} */
const systemInfo = computed(() => ({
  createDate: agentTypeDetail.createDate,
  createUserId: agentTypeDetail.createUserId
    ? `${agentTypeDetail.createUserId} - ${agentTypeDetail.createUserName}`
    : '',
  modifyDate: agentTypeDetail.txtDate,
  modifyUserId: agentTypeDetail.txtUserId
    ? `${agentTypeDetail.txtUserId} - ${agentTypeDetail.txtUserName}`
    : ''
}));

/** @type {(detailData: AgentTypeDetail) => void} */
function setAgentTypeDetail(detailData) {
  agentTypeDetail.createDate = detailData?.createDate ?? '';
  agentTypeDetail.createUserId = detailData?.createUserId ?? '';
  agentTypeDetail.createUserName = detailData?.createUserName ?? '';
  agentTypeDetail.txtDate = detailData?.txtDate ?? '';
  agentTypeDetail.txtUserId = detailData?.txtUserId ?? '';
  agentTypeDetail.txtUserName = detailData?.txtUserName ?? '';
}

function handleSubmit() {
  validateForm();
  if (!isAllValid()) {
    return;
  }

  executeWithLoading('cmdIns', async () => {
    const res = await create(formData);
    if (res != null) {
      setAgentTypeDetail(res);
    }
  });
}

function handleUpdate() {
  validateForm();
  if (!isAllValid()) {
    return;
  }

  executeWithLoading('cmdUpdate', async () => {
    await update(formData);
  });
}

function handleClear() {
  resetValidation();
  resetFormData();
  resetDetailData();
  queryStatus.value = 'Init';
}

function handleConfirmDelete() {
  if (!formData.typeId) {
    alertStore.show('請先查詢要刪除的業務代碼', 'warning');
    return;
  }

  deleteConfirmModal.value?.show();
}

async function confirmDelete() {
  executeWithLoading('cmdDel', async () => {
    const res = await deleteAgentType(formData.typeId);

    if (res != null) {
      handleClear();
    }
  });
}

function handleQuery() {
  openModal();
}

/**
 * @param {QueryParams} queryParams
 */
async function queryForModal(queryParams) {
  /** @type {AgentTypeSearchParams} */
  const params = {
    ...queryParams,
    PageIndex: 1,
    PageSize: 10
  };

  const response = await getList(params);

  return response == null ? null : { data: response, params };
}

/** @type {(selectedData: DetailPayload<AgentTypeItem>['selectedDetailData']) => void} */
function handleQuerySelection(selectedData) {
  if (selectedData == null) {
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  resetValidation();

  formData.typeId = selectedData?.typeId ?? '';
  formData.typeName = selectedData?.typeName ?? '';
  formData.typeCode = selectedData?.typeCode ?? '';
  setAgentTypeDetail(selectedData);

  queryStatus.value = 'HasData';
  alertStore.show('資料已載入', 'success');
}

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1070S01';

  // @ts-ignore
  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
}

// 從 S02 選取代理人導航回來
function consumeQuerySelection() {
  const { selectedDetailData: selectedData } = /** @type {DetailPayload<AgentTypeItem>} */ (
    /** @type {unknown} */ (searchStore.consumePendingEvent())
  );

  handleQuerySelection(selectedData);
}

onActivated(() => {
  // 🔧 每次激活時都重新註冊 modalCallback，確保回調函數可用
  setupModalCallback();

  // 檢查是否有待處理的事件（從 S02 回來的資料）
  const hasPendingEvent = searchStore.hasPendingEvent();
  if (hasPendingEvent) {
    consumeQuerySelection();
  }
});
</script>
