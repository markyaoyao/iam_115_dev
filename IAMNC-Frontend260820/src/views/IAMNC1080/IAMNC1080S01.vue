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
                  :class="{ 'form-grid__label--error': validationErrors.userId }"
                  for="inputOuName"
                >
                  使用者代號
                </label>
                <div class="d-flex gap-1">
                  <BFormInput
                    :model-value="formData.userId"
                    :class="{ 'is-invalid': validationErrors.userId }"
                    required
                    readonly
                  />
                  <BFormInput
                    :model-value="metaData.userName"
                    :class="{ 'is-invalid': validationErrors.userId }"
                    required
                    readonly
                  />
                  <span>
                    <BButton @click="showUserSelect = true"> 查詢 </BButton>
                  </span>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.leaveDate }"
                  for="leaveDate"
                >
                  離職/轉調日期
                </label>
                <BaseDatePickerSingle
                  ref="datePicker"
                  key="leaveDate"
                  date-id="leaveDate"
                  :model-value="formData.leaveDate"
                  :custom-default-date="formData.leaveDate"
                  :show-picker="true"
                  :emit-a-d="true"
                  date-title="離職日期"
                  @datepicker-date="onPickDate"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.leaveKind }"
                  for="inputOuName"
                >
                  離職/轉調類別
                </label>
                <BaseSelect
                  v-model="formData.leaveKind"
                  :options="leaveKindOptions"
                  @update:model-value="handleLeaveKindUpdated"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.ouId }"
                  for="inputOuName"
                >
                  組織單位
                </label>
                <BaseSelect
                  v-model="formData.ouId"
                  :options="ouIdOptions"
                  :disabled="formData.leaveKind === '2'"
                  @update:model-value="validateField('ouId')"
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

  <UserSelectModal
    v-model:show="showUserSelect"
    :ou-options="ouIdOptions"
    @select-user="handleSelectUser"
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
      <p class="text-danger fw-bold">確定要刪除此代理人業務類別嗎？此動作無法復原。</p>
    </div>
  </BModal>

  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'輸入查詢資料'"
    :fields="fields"
    :query="queryForModal"
    :set-ou-id-on-field-change="false"
    url="IAMNC1080S02"
  />
</template>

<script setup>
/** @typedef {import('./types').PropsSystemInfo} PropsSystemInfo */
/** @typedef {import('./types').LeaveDetail} LeaveDetail */
/** @typedef {import('./types').QueryModalForm} QueryModalForm */
/** @typedef {import('./types').UserOption} UserOption */
/** @typedef {import('./types').HandleQuerySelectionFunction} HandleQuerySelectionFunction */
/** @typedef {import('./types').ControlDisabled} ControlDisabled */

defineOptions({
  name: 'IAMNC1080S01'
});

import { ref, useTemplateRef, computed } from 'vue';

import { useAlertStore } from '@/stores/alertStore';

const showUserSelect = ref(false);

// 查詢彈窗
import { fieldMap } from '@/config/fieldMap.js';
import { useQueryModalConfig } from '@/composables/useQueryModal.js';

import { useControlState } from '@/composables/useControlState.js';
import { useButtonLoadingState } from '@/composables/useButtonLoadingState.js';
import { controlDisableMaps } from '@/config/controlDisableMaps.js';

import { useRequest1080 } from './composables/useRequest';
import { useFormData } from './composables/useFormData';
import { useLeaveDetail } from './composables/useLeaveDetail';
import { useOptionsList } from './composables/useOptionsList';
import { useSelectedItemConsumption } from './composables/useSelectedItemConsumption';

import UserSelectModal from './components/UserSelectModal.vue';

const { fields, isModalVisible, openModal } = useQueryModalConfig(fieldMap, 'IAMNC1080S01');

const alertStore = useAlertStore();

// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = /** @type {any} */ (
  useButtonLoadingState(controlDisableMaps.IAMNC1080)
);

const deleteConfirmModal = useTemplateRef('deleteConfirmModal');

const { getInitData, search, create, update, deleteLeaveDetail } = useRequest1080();

const { leaveKindOptions, ouIdOptions } = useOptionsList(getInitData);

const {
  formData,
  metaData,
  validationErrors,
  isAllValid,
  validateField,
  validateForm,
  setData,
  resetData,
  resetValidation
} = useFormData();
const { leaveDetail, setLeaveDetail, resetDetailData } = useLeaveDetail();

/** @type {import('vue').Ref<PropsSystemInfo['systemInfo']>} */
const systemInfo = computed(() => ({
  createDate: leaveDetail.createDate,
  createUserId: leaveDetail.createUserId
    ? `${leaveDetail.createUserId} - ${leaveDetail.createUserName}`
    : '',
  modifyDate: leaveDetail.txtDate,
  modifyUserId: leaveDetail.txtUserId ? `${leaveDetail.txtUserId} - ${leaveDetail.txtUserName}` : ''
}));

// 按鈕狀態控制
const queryStatus = ref('Init');
const { controlDisabled: _controlDisabled } = /** @type {{controlDisabled: ControlDisabled}} */ (
  /** @type {unknown} */
  (useControlState(queryStatus, controlDisableMaps.IAMNC1080))
);
const controlDisabled = computed(() => {
  const procMark = metaData.procMark === 'Y';
  return {
    ..._controlDisabled,
    cmdIns: procMark || _controlDisabled.cmdIns,
    cmdUpdate: procMark || _controlDisabled.cmdUpdate,
    cmdDel: procMark || _controlDisabled.cmdDel
  };
});

/** @type {(leaveKind: Required<LeaveDetail['leaveKind']>) => void} */
function setOuId(leaveKind) {
  if (leaveKind === '2') {
    formData.ouId = metaData.selectedUserOuId ?? '';
  }
  validateField('ouId');
}

/** @type {(leaveKind: Required<LeaveDetail['leaveKind']>) => void} */
function handleLeaveKindUpdated(leaveKind) {
  setOuId(leaveKind);
  validateField('leaveKind');
}

/** @type {(date: string) => void} */
function onPickDate(date) {
  formData.leaveDate = date;
  validateField('leaveDate');
}

/** @type {(user: UserOption) => void} */
function handleSelectUser(user) {
  formData.userId = user.userId ?? '';
  metaData.userName = user.userName ?? '';
  metaData.selectedUserOuId = user.ouId;

  if (formData.leaveKind !== '') {
    setOuId(formData.leaveKind);
  }

  validateField('userId');
}

function handleSubmit() {
  validateForm();
  if (!isAllValid()) {
    return;
  }

  executeWithLoading('cmdIns', async () => {
    const res = await create(formData);
    if (res != null) {
      setLeaveDetail(res);
      metaData.rowId = res.row_Id;
      metaData.procMark = res.procMark;
      queryStatus.value = 'HasData';
    }
  });
}

function handleUpdate() {
  validateForm();
  if (!isAllValid()) {
    return;
  }
  if (metaData.rowId == null) {
    alertStore.show('缺少 RowId', 'warning');
    return;
  }

  executeWithLoading('cmdUpdate', async () => {
    const res = await update(metaData.rowId ?? '', formData);
    if (res != null) {
      setLeaveDetail(res);
    }
  });
}

function handleClear() {
  resetValidation();
  resetData();
  resetDetailData();
  queryStatus.value = 'Init';
}

function handleConfirmDelete() {
  if (!metaData.rowId) {
    alertStore.show('缺少 RowId', 'warning');
    return;
  }

  deleteConfirmModal.value?.show();
}

async function confirmDelete() {
  executeWithLoading('cmdDel', async () => {
    const res = await deleteLeaveDetail(metaData.rowId ?? '');

    if (res != null) {
      handleClear();
    }
  });
}

function handleQuery() {
  openModal();
}

/**
 * @param {QueryModalForm} queryParams
 */
async function queryForModal(queryParams) {
  const params = {
    ...(queryParams.userId !== '' ? { UserId: queryParams.userId } : {}),
    ...(queryParams.leaveKind !== '' ? { LEAVE_KIND: queryParams.leaveKind } : {}),
    ...(queryParams.ouId !== '' ? { OU_ID: queryParams.ouId } : {}),
    PageIndex: 1,
    PageSize: 10
  };
  const response = await search(params);
  return response == null ? null : { data: response, params };
}

/** @type {HandleQuerySelectionFunction} */
function handleQuerySelection(selectedData) {
  if (selectedData == null) {
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  resetValidation();

  setData(selectedData);
  setLeaveDetail(selectedData);

  queryStatus.value = 'HasData';
  alertStore.show('資料已載入', 'success');
}

useSelectedItemConsumption(handleQuerySelection);
</script>
