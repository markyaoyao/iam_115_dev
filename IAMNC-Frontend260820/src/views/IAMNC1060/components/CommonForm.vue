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
                  :class="{ 'form-grid__label--error': validationErrors.user }"
                  for="systemId"
                >
                  使用者代號/名稱
                </label>
                <div class="d-flex gap-1">
                  <slot
                    name="userInput"
                    :userId="formData.reviewUserId ?? currentUserId"
                    :userName="formData.reviewUserName ?? currentUserName"
                    :invalid="validationErrors.user"
                  />
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.agent }"
                  for="systemId"
                >
                  代理人代號/名稱
                </label>
                <div class="d-flex gap-1">
                  <BFormInput
                    v-model="formData.agentUserId"
                    :disabled="queryStatus === 'HasData'"
                    :class="{ 'is-invalid': validationErrors.agent }"
                    required
                    readonly
                  />
                  <BFormInput
                    v-model="formData.agentUserName"
                    :disabled="queryStatus === 'HasData'"
                    :class="{ 'is-invalid': validationErrors.agent }"
                    required
                    readonly
                  />
                  <span>
                    <BButton :disabled="queryStatus === 'HasData'" @click="showAgentSelect = true">
                      <span
                        v-if="buttonLoading.cmdSearchUser"
                        class="spinner-border spinner-border-sm me-1"
                        role="status"
                        aria-hidden="true"
                      />
                      代理人
                    </BButton>
                  </span>
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{
                    'form-grid__label--error': validationErrors.period
                  }"
                >
                  代理人期間
                </label>
                <BaseDatePickerStartToEnd
                  ref="datePicker"
                  date-start-id="activeSDate"
                  date-end-id="activeEDate"
                  :is-start-disabled="false"
                  :is-end-disabled="false"
                  :show-picker="true"
                  :emit-a-d="true"
                  :validate-end-date-not-before-today="true"
                  date-title="代理日期"
                  date-start-title="代理起日"
                  date-end-title="代理訖日"
                  :auto-fill-end="false"
                  :custom-start-date="formData.StartDate"
                  :custom-end-date="formData.EndDate"
                  @datepicker-start-date="onStartDateChange"
                  @datepicker-end-date="onEndDateChange"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="d-flex">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.agentTypes }"
                >
                  代理人業務類別
                </label>
                <div style="flex: 1" class="px-3">
                  <MultiSelectTable
                    v-model:selected-agent-types="formData.selectedAgentTypes"
                    :options="initData.functionIdList"
                    @update:selected-agent-types="validateField('agentTypes')"
                  />
                </div>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 底部功能按鈕 -->
    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="controlDisabled"
        :buttonLoading="buttonLoading"
        @submit="onSubmit"
        @update="onUpdate"
        @delete="onDelete"
        @query="onQuery"
        @clear="onClear"
        @back="onBack"
      />
    </div>
  </div>

  <UserSelectModal
    v-if="props.page === '1061'"
    v-model:show="showUserSelect"
    :ou-options="initData.ouIdList"
    :ou-id="currentOuId ?? ''"
    @select-user="selectUser"
  />
  <AgentSelectModal
    v-model:show="showAgentSelect"
    :page="props.page"
    :selected-ou-id="selectedOuId"
    :selected-ou-name="selectedOuName"
    @select-user="selectAgent"
  />
</template>

<script setup>
/** @typedef {import('../types').UserOption} UserOption */
/** @typedef {import('../types').ButtonLoadingState} ButtonLoadingState */
/** @typedef {import('../types').CreateDelegateParams} CreateDelegateParams */
/** @typedef {import('../types').DelegateDetail} DelegateDetail */
/** @typedef {import('../types').UpdateDelegateParams} UpdateDelegateParams */
/** @typedef {import('../types').FunIdItem} FunIdItem */
/** @typedef {import('../types').SelectedAgentTypes} SelectedAgentTypes */
/** @typedef {import('../types').CreateDelegateResponse} CreateDelegateResponse */

import MultiSelectTable from './MultiSelectTable.vue';
import AgentSelectModal from './AgentSelectModal.vue';
import UserSelectModal from './UserSelectModal.vue';
import { getErrorMessage } from '@/utils/apiResponse';

import { ref, reactive, onMounted, onActivated, useTemplateRef, computed } from 'vue';
import { useRouter } from 'vue-router';

import { iamnc1060 } from '@/api/modules/request.js';
import { useLoadingStore } from '@/stores/loadingStore';
import { useAlertStore } from '@/stores/alertStore';
import { useAuthStore } from '@/stores/auth';
import { useSearchStore } from '@/stores/searchStore';
import { useControlState } from '@/composables/useControlState.js';
import { useButtonLoadingState } from '@/composables/useButtonLoadingState.js';
import { controlDisableMaps } from '@/config/controlDisableMaps.js';
import { useFormData } from '../composables/useFormData.js';

const router = useRouter();
const loadingStore = useLoadingStore();
const alertStore = useAlertStore();
const authStore = useAuthStore();
const searchStore = useSearchStore();

const props = defineProps({
  page: {
    type: String,
    default: '1060'
  }
});

const {
  userId: currentUserId,
  userName: currentUserName,
  orgId: currentOuId
} = /** @type {AuthStoreUserInfo} */ (/** @type {unknown} */ (authStore.getUserInfo));

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1060);
// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = /** @type {ButtonLoadingState} */ (
  useButtonLoadingState(controlDisableMaps.IAMNC1060)
);

const datePicker = useTemplateRef('datePicker');

const initData = reactive(
  /** @type {import('../types').InitData} */ ({
    // branchCodeList: [],
    functionIdList: [],
    // exmLevelList: [],
    ouIdList: []
  })
);

const showAgentSelect = ref(false);
const showUserSelect = defineModel('showUserSelect', { type: Boolean, default: false });

/** @type {string | null} */
let delegateId = null;

// S02 refresh
let needRefresh = false;

const {
  formData,
  validationErrors,
  isAllValid,
  validateField,
  validateForm,
  // setData,
  // resetData,
  resetValidation
} = useFormData();

const selectedOuId = ref(currentOuId ?? '');
const selectedOuName = computed(
  () => initData.ouIdList.find((o) => o.value === selectedOuId.value)?.label ?? ''
);

/** @type {(dateStr: string) => void} */
function onStartDateChange(date) {
  formData.StartDate = date;
  validateField('period');
}
/** @type {(dateStr: string) => void} */
function onEndDateChange(date) {
  formData.EndDate = date;
  validateField('period');
}

function onQuery() {
  router.push({
    name: `IAMNC${props.page}S02`,
    ...(needRefresh ? { query: { refresh: 'true' } } : {})
  });
}

/** @type {(user: UserOption) => void} */
function selectAgent(user) {
  formData.agentUserId = user.userId;
  formData.agentUserName = user.userName;

  validateField('agent');
}

/** @type {(user: UserOption) => void} */
function selectUser(user) {
  formData.reviewUserId = user.userId;
  formData.reviewUserName = user.userName;

  selectedOuId.value = user.ouId ?? '';

  validateField('user');
}

async function getInitData() {
  loadingStore.show('正在初始化頁面資料...');

  try {
    const { result, data } = await iamnc1060.initData();
    const apiData = /** @type {import('../types').InitData} */ (data);
    if (result) {
      initData.functionIdList = apiData.functionIdList;
      initData.ouIdList = apiData.ouIdList;
    }
  } catch (error) {
    if (error instanceof Error) {
      const errorMessage = getErrorMessage(error, '初始化資料載入失敗');
      alertStore.show(errorMessage, 'danger');
    }
  } finally {
    loadingStore.hide();
  }
}

// 後端 /iamncapi/IAMNC1060N01/delegate/UpdateDelegate 要求已選的業務類別附上 row_Id 如果原本該項已選
// 將後端生成的 row_Id 合併至 functionIdList
/** @type {(selectedFunIdList: Required<FunIdItem>[]) => void} */
function mergeSelectedTypesRowId(selectedFunIdList) {
  initData.functionIdList = initData.functionIdList.map((i) => {
    const matched = selectedFunIdList.find((selected) => selected.funId === i.value);
    return matched != null ? { ...i, rowId: matched.row_Id } : { value: i.value, label: i.label };
  });
}
// 將後端生成的 row_Id 寫入 formData.selectedAgentTypes
/** @type {(selectedFunIdList: Required<FunIdItem>[]) => void} */
function setSelectedTypesRowId(selectedFunIdList) {
  formData.selectedAgentTypes.forEach((t) => {
    const funIdFromApi = selectedFunIdList.find((f) => f.funId === t.value);
    const rowIdFromApi = funIdFromApi?.row_Id;
    if (rowIdFromApi != null && t.rowId !== rowIdFromApi) {
      t.rowId = rowIdFromApi;
    }
  });
}

// 移除 functionIdList 的 rowId
function removeFunctionIdListRowId() {
  initData.functionIdList = initData.functionIdList.map((i) => ({
    value: i.value,
    label: i.label
  }));
}

function onSubmit() {
  validateForm();
  if (!isAllValid()) {
    return;
  }

  executeWithLoading('cmdIns', async () => {
    /** @type {CreateDelegateParams} */
    const params = {
      funId: formData.selectedAgentTypes.map((t) => ({
        funId: t.value,
        funName: t.label
      })),
      reviewUserId: formData.reviewUserId ?? currentUserId,
      reviewUserName: formData.reviewUserName ?? currentUserName,
      agentUserId: formData.agentUserId,
      agentUserName: formData.agentUserName,
      validSDate: formData.StartDate,
      validEDate: formData.EndDate
    };

    try {
      const response = await iamnc1060.create(params);
      if (response.result) {
        if (response.data) {
          alertStore.show('新增成功', 'success');
          needRefresh = true;

          const { row_Id: rowId, funIds } = /** @type {CreateDelegateResponse} */ (response.data);
          delegateId = rowId;
          mergeSelectedTypesRowId(funIds);
          setSelectedTypesRowId(funIds);

          queryStatus.value = 'HasData';
        }
      } else {
        const errorMessage = getErrorMessage(response, '新增失敗');
        if (errorMessage === '程式功能不可為空') {
          alertStore.show('代理人業務類別至少選擇一項', 'danger');
        } else {
          throw new Error(errorMessage);
        }
      }
    } catch (error) {
      if (error instanceof Error) {
        alertStore.show(`新增過程中發生錯誤: ${error.message}`, 'danger');
      }
    }
  });
}

function onUpdate() {
  validateForm();
  if (!isAllValid()) {
    return;
  }

  const confirmed = window.confirm(`確定要更新嗎？\n\n`);
  if (!confirmed) {
    return;
  }

  executeWithLoading('cmdUpdate', async () => {
    if (delegateId == null) {
      alertStore.show('缺少必要參數', 'warning');
      return;
    }

    /** @type {UpdateDelegateParams} */
    const params = {
      funId: formData.selectedAgentTypes.map((t) => ({
        funId: t.value,
        funName: t.label,
        /* eslint-disable camelcase */
        ...(t.rowId != null ? { row_Id: t.rowId } : {})
      })),
      reviewUserId: formData.reviewUserId ?? currentUserId,
      reviewUserName: formData.reviewUserName ?? currentUserName,
      agentUserId: formData.agentUserId,
      agentUserName: formData.agentUserName,
      validSDate: formData.StartDate,
      validEDate: formData.EndDate,
      /* eslint-disable camelcase */
      row_Id: delegateId
    };

    try {
      const response = await iamnc1060.updateDelegate(params);
      if (response.result) {
        const funIds = /** @type {Required<FunIdItem>[] | undefined} */ (response.data?.funIds);
        if (funIds != null) {
          alertStore.show('更新成功', 'success');
          needRefresh = true;

          mergeSelectedTypesRowId(funIds);
          setSelectedTypesRowId(funIds);
        }
      } else {
        const errorMessage = getErrorMessage(response, '更新失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error instanceof Error) {
        alertStore.show(`更新過程中發生錯誤: ${error.message}`, 'danger');
      }
    }
  });
}

function cleanFormData() {
  delegateId = null;

  formData.StartDate = '';
  formData.EndDate = '';
  formData.agentUserId = null;
  formData.agentUserName = null;
  formData.selectedAgentTypes = [];
  removeFunctionIdListRowId();
  datePicker.value.clearDates();
  resetValidation();
}

function onDelete() {
  executeWithLoading('cmdDel', async () => {
    if (delegateId == null) {
      alertStore.show('缺少必要參數', 'warning');
      return;
    }

    const confirmed = window.confirm(`確定要刪除嗎？\n\n`);
    if (!confirmed) {
      return;
    }

    try {
      const response = await iamnc1060.deleteDelegate(delegateId);
      if (response.result) {
        if (response.data) {
          cleanFormData();

          queryStatus.value = 'Init';
          alertStore.show('刪除成功', 'success');

          needRefresh = true;
        }
      } else {
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error instanceof Error) {
        alertStore.show(`刪除過程中發生錯誤: ${error.message}`, 'danger');
      }
    }
  });
}

function onClear() {
  executeWithLoading(
    'cmdCls',
    () => {
      cleanFormData();

      queryStatus.value = 'Init';
      alertStore.show('表單已清除', 'success');
    },
    100
  );
}

function onBack() {
  executeWithLoading('cmdBack', () => {
    window.history.back();
  });
}

// 從 S02 選取代理人導航回來
function consumeSelectedAgentFromQuery() {
  const { selectedDetailData } = /** @type {DetailPayload<DelegateDetail>} */ (
    /** @type {unknown} */ (searchStore.consumePendingEvent())
  );

  if (selectedDetailData == null) {
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  delegateId = selectedDetailData.row_Id;
  formData.reviewUserId = selectedDetailData.reviewUserId ?? currentUserId;
  formData.reviewUserName = selectedDetailData.reviewUserName ?? currentUserName;
  formData.agentUserId = selectedDetailData.agentUserId ?? '';
  formData.agentUserName = selectedDetailData.agentUserName ?? '';
  formData.StartDate = selectedDetailData.validSDate ?? '';
  formData.EndDate = selectedDetailData.validEDate ?? '';
  formData.selectedAgentTypes = selectedDetailData.funId.map((i) => ({
    value: i.funId ?? '',
    label: i.funName ?? '',
    rowId: i.row_Id ?? ''
  }));

  mergeSelectedTypesRowId(selectedDetailData.funId);
  setSelectedTypesRowId(selectedDetailData.funId);

  resetValidation();

  queryStatus.value = 'HasData';
  alertStore.show('資料已載入', 'success');
}

onMounted(async () => {
  await getInitData();
});

onActivated(() => {
  const hasPendingEvent = searchStore.hasPendingEvent();
  if (hasPendingEvent) {
    consumeSelectedAgentFromQuery();
  }

  needRefresh = false;
});
</script>
