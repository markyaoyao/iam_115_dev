<template>
  <div>
    <!-- 使用者基本資料（單欄，多組欄位疊起來） -->
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <!-- 使用者代號/名稱 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="applyId">使用者代號/名稱</label>
                <div class="inline-flex-group gap-2">
                  <BFormInput
                    :value="formData.applyId"
                    type="text"
                    class="form-input"
                    :class="{ 'is-invalid': validationErrors.applyId }"
                    :disabled="controlDisabled.cmdApplyId"
                    required
                    maxlength="15"
                    @input="formData.applyId = $event.target.value.toUpperCase()"
                    @blur="onUserChange()"
                  />
                  <BFormInput
                    v-model="formData.applyName"
                    type="text"
                    class="form-input"
                    :class="{ 'is-invalid': validationErrors.applyName }"
                    :disabled="controlDisabled.cmdApplyName"
                    required
                    maxlength="100"
                    @blur="validateField('applyName')"
                  />
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="userKind">使用者身分別</label>
                <BaseSelect
                  v-model="formData.userKind"
                  :options="userKindList"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdUserKind"
                  required
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="ouId">隸屬組織單位</label>
                {{ `${formData.submitOuId} -${formData.submitOuName} ` }}
              </div>
            </div>
          </BaseCol>

          <!-- 隸屬組織單位 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair">
                <label class="pair-label is-required">帳號有效期間</label>
                <BaseDatePickerStartToEnd
                  :key="accountValidPickerKey"
                  date-start-id="accountStartDate"
                  date-end-id="accountEndDate"
                  :is-start-disabled="controlDisabled.cmdSDate"
                  :is-end-disabled="controlDisabled.cmdEDate"
                  :show-picker="true"
                  :emit-a-d="true"
                  :custom-start-date="formData.accountStartDate"
                  :custom-end-date="formData.accountEndDate"
                  @datepicker-start-date="onAccountValidStartDateChange"
                  @datepicker-end-date="onAccountValidEndDateChange"
                />
              </div> -->
              <div class="form-pair">
                <label class="pair-label" for="printerGroup">印表機群組</label>
                <BaseSelect
                  id="printerGroup"
                  v-model="formData.printerGroup"
                  :options="printerGroupOptions"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="email">使用者電子郵件</label>
                <BFormInput
                  id="email"
                  v-model="formData.email"
                  style="width: 250px"
                  :class="{ 'is-invalid': validationErrors.email }"
                  :disabled="controlDisabled.email"
                  @blur="validateField('email')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="auditLevel">批核層級</label>
                <BaseSelect
                  id="auditLevel"
                  v-model="formData.auditLevel"
                  :options="auditLevelOptions"
                />
              </div>
            </div>
          </BaseCol>

          <!-- 密碼重設 -->
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="mgrId"> 主管代碼 </label>
                <BaseSelect id="mgrId" v-model="formData.mgrId" :options="mgrIdOptions" disabled />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="applyDesc">申請原因說明</label>
                <div class="d-flex align-items-end gap-2">
                  <BFormTextarea
                    id="applyDesc"
                    v-model="formData.applyDesc"
                    rows="2"
                    type="text"
                    :disabled="controlDisabled.cmdApplyDesc"
                    :class="{ 'is-invalid': validationErrors.applyDesc }"
                    required
                    @blur="validateField('applyDesc')"
                  />
                  <BButton
                    id="showApplReasonPhrases"
                    :disabled="controlDisabled.cmdbtnPhrase || buttonLoading.cmdbtnPhrase"
                    @click="openPhraseModal"
                  >
                    <span
                      v-if="buttonLoading.cmdbtnPhrase"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    片語
                  </BButton>
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- 白名單 -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="whiteFlagMark">使用密碼登入有效期間</label>
                <div class="inline-flex-group gap-2">
                  <BFormCheckbox
                    id="whiteFlagMark"
                    v-model="formData.whiteFlagMark"
                    :disabled="controlDisabled.cmdWhiteFlagMark || formData.userKind === '0'"
                    @update:modelValue="onWhiteListChange"
                  >
                    <span>白名單註記</span>
                  </BFormCheckbox>

                  <BaseDatePickerStartToEnd
                    :key="whiteFlagPickerKey"
                    date-start-id="whiteFlagStartDate"
                    date-end-id="whiteFlagEndDate"
                    :is-start-disabled="!formData.whiteFlagMark || controlDisabled.cmdWhiteFlagMark"
                    :is-end-disabled="!formData.whiteFlagMark || controlDisabled.cmdWhiteFlagMark"
                    :show-picker="true"
                    :emit-a-d="true"
                    :custom-start-date="formData.whiteFlagStartDate"
                    :custom-end-date="formData.whiteFlagEndDate"
                    style="width: 250px"
                    @datepicker-start-date="handleWhiteListStartDateChange"
                    @datepicker-end-date="handleWhiteListEndDateChange"
                  />
                </div>
              </div>
            </div>
          </BaseCol> -->

          <!-- 基本資訊 Panel（沿用 BaseInfoPanel，但用 fieldset-area 包起來） -->
          <BaseInfoPanel :form-data="formData" />
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 下方功能按鈕（與上方一致） -->
    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="finalControlDisabled"
        :buttonLoading="buttonLoading"
        :submit-title="'送出'"
        @submit="submit"
        @clear="clear"
      />
    </div>

    <!-- 審查流程彈窗 -->
    <!-- <BModal v-model="isFlowModalVisible" :size="'xl'" title="電子表單流程" no-footer>
      <ReviewFlowContent
        :formData="formData"
        :reviewFlowStep="reviewFlowStep"
        :systemOptions="[]"
      />
    </BModal> -->

    <!-- 查詢條件彈窗 -->
    <!-- <BaseQueryModal
      v-model:visible="isModalVisible"
      :title="'使用者帳號申請查詢'"
      url="IAMNC2030S02"
      :fields="fields"
      :query="query"
      @select="handleSelectQuery"
    /> -->

    <!-- 片語彈窗 -->
    <BModal v-model="isPhraseVisible" size="lg" no-footer @hidden="handlePhrasesModalCancel">
      <BTable
        :items="applReasonPhrases"
        :fields="tableColumns"
        hover
        responsive
        @row-clicked="handlePhrasesModalSelect"
      />
      <div class="text-center">
        <BButton variant="secondary" @click="handlePhrasesModalCancel"> 取消 </BButton>
      </div>
    </BModal>
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC2030S01'
});
import { ref, reactive, onMounted, onActivated, computed } from 'vue';
import dayjs from 'dayjs';

// ========================================
// Composables
// ========================================
import { authContext } from '@/stores/auth';
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
// import { useQueryModalConfig } from '../../composables/useQueryModal.js';
// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// ========================================
// API 模組
// ========================================
import { iamnc2030, iamnc1050 } from '../../api/modules/request';

// ========================================
// Stores
// ========================================
// import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '../../stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// ========================================
// 工具函數
// ========================================
import { getErrorMessage } from '@/utils/apiResponse';

// ========================================
// 元件導入
// ========================================
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
// import BaseQueryModal from '@/components/common/Modal/BaseQueryModal.vue';
// import ReviewFlowContent from '../../components/common/Modal/ReviewFlowModalContent.vue';

// ========================================
// 配置導入
// ========================================
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
// import { fieldMap } from '../../config/fieldMap.js';

// ========================================
// Composables - 業務邏輯
// ========================================
// import { useReviewFlow } from '@/composables/useReviewFlow.js';
import { usePhraseTable } from '../../composables/usePhraseTable.js';

// ========================================
// 初始化 Stores
// ========================================
// const searchStore = useSearchStore();
const alertStore = useAlertStore();
const systemStore = useSystemStore();

// ========================================
// 狀態與按鈕控制
// ========================================
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2030
);

// const accountValidPickerKey = ref(0);
// const whiteFlagPickerKey = ref(0);
// const Pagesize = ref(10);

// const isLoading = ref(false);
// const loadingText = ref('');

// ===== 基本狀態 ======
const defaultData = {
  formType: 'C',
  applyType: 'A',
  applyId: '',
  applyName: '',
  userKind: '',
  // accountStartDate: null,
  // accountEndDate: null,
  // whiteFlagMark: false,
  // whiteFlagStartDate: null,
  // whiteFlagEndDate: null,
  applyDesc: null,
  printerGroup: null,
  auditLevel: '',
  ouId: '',
  mgrId: '',
  applyDate: null,
  email: ''

  // branchCode: authContext.branchCode,
  // applyNo: null,
  // applyOuId: null,
  // mgrUserId: null,
  // mgrUserName: null,
  // userDesc: null,
  // resetPwdMark: false,
  // flowStatus: null,
  // flowStatusName: null,
  // thisFlowOrder: null,
  // thisFlowOrderName: '',
  // approvalDate: null,
  // formData.
};

// 登入者資訊
const loginUserInfo = reactive({
  userId: authContext.userId,
  userName: authContext.userName,
  branchCode: authContext.loginBranchCode,
  branchName: '',
  ouId: authContext.ouId,
  ouName: authContext.ouName,
  orgLevelId: ''
});

// 送件者資訊預設數據 (預設為登入者，直接取 authContext 確保初始值正確)
const defaultSubmitterInfo = {
  submitterId: authContext.userId,
  submitterName: authContext.userName,
  submitOuId: authContext.ouId,
  submitOuName: authContext.ouName,
  submitOrgLevelId: null,
  submitBranchCode: authContext.branchCode,
  submitBranchName: null
};

// 主表單資料（合併所有預設值）
const formData = reactive({
  ...defaultData,
  ...defaultSubmitterInfo
});

const branchCodeList = ref([]);
const OuIdList = ref([]);
const printerGroupList = ref([]);
const userKindList = ref([]);
const auditLevelOptions = ref([]); // 批核層級
const mgrIdOptions = ref([]); // 主管代碼
const printerGroupOptions = ref([]); // 印表機群組

// ====== QueryModal 動態欄位 ======
const dynamicOptions = reactive({});

dynamicOptions.value = { branchCodeList };

// const { openModal, fields, isModalVisible } = useQueryModalConfig(
//   fieldMap,
//   'IAMNC2030S01',
//   dynamicOptions
// );

// ====== 按鈕狀態控制 ======
const queryStatus = ref('Init');
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2030);

// ====== 簡化的控制覆蓋系統 ======
const buttonOverrides = reactive({});

// 最終的控制狀態
const finalControlDisabled = computed(() => {
  return { ...controlDisabled, ...buttonOverrides };
});

/**
 * 追蹤組件是否已經完成首次掛載
 * - 用於避免 onMounted 和 onActivated 同時執行導致重複初始化
 */
const isMounted = ref(false);

// ====== 審查流程 ======
// const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);

// const isFlowModalVisible = ref(false);

// const handleQueryFlow = async () => {
//   await executeWithLoading('cmdQueryFlow', async () => {
//     if (formData.applyNo) {
//       await queryReviewFlow();
//       isFlowModalVisible.value = true;
//     } else {
//       alertStore.show('申請編號不存在', 'warning');
//     }
//   });
// };

// ====== 片語 ======
const {
  isPhraseVisible,
  applReasonPhrases,
  tableColumns,
  handlePhrasesModalSelect,
  handlePhrasesModalCancel,
  showApplReasonPhrases
} = usePhraseTable(formData);

const openPhraseModal = async () => {
  await executeWithLoading('cmdbtnPhrase', async () => {
    await showApplReasonPhrases();
    isPhraseVisible.value = true;
  });
};

// ========================================
// Modal Callback 設定
// BaseQueryModal 查詢單筆資料回填（不跳頁）
// ========================================
// const setupModalCallback = () => {
//   const owner = 'IAMNC2030S01';
//   searchStore.registerModalCallback((data) => {
//     handleSelectQuery(data);
//   }, owner);
//   scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
// };

// 將資料存入 systemStore
function saveDataToStore() {
  systemStore.setBranchCodeOptions(branchCodeList.value);
  systemStore.setOrganizationOptions(OuIdList.value);
  systemStore.setUserInfo(loginUserInfo);
}

// 從 systemStore 恢復資料
const restoreDataFromStore = () => {
  formData.applyDate = formatTaiwanDate(dayjs().format('YYYY-MM-DD'));

  // 恢復選項清單
  if (systemStore.allBranchCodeOptions?.length > 0) {
    branchCodeList.value = systemStore.allBranchCodeOptions;
    dynamicOptions.branchCode = branchCodeList.value;
  }

  if (systemStore.allOrganizations?.length > 0) {
    OuIdList.value = systemStore.allOrganizations;
  }

  // 恢復登入使用者資訊
  if (systemStore.userInfo && Object.keys(systemStore.userInfo).length > 0) {
    Object.assign(loginUserInfo, {
      userId: systemStore.userInfo.userId || authContext.userId,
      userName: systemStore.userInfo.userName,
      branchCode: systemStore.userInfo.branchCode || authContext.branchCode,
      ouId: systemStore.userInfo.ouId,
      ouName: systemStore.userInfo.ouName,
      orgLevelId: systemStore.userInfo.orgLevelId
    });

    // 只有在 Init 狀態時才恢復建立者資訊
    if (queryStatus.value === 'Init') {
      formData.submitBranchCode = loginUserInfo.branchCode;
      formData.submitterId = loginUserInfo.userId;
      formData.submitterName = loginUserInfo.userName;
      formData.submitOuId = loginUserInfo.ouId;
      formData.submitOuName = loginUserInfo.ouName;
      formData.submitOrgLevelId = loginUserInfo.orgLevelId;

      // 查找分區名稱
      if (loginUserInfo.branchCode && branchCodeList.value.length > 0) {
        const branch = branchCodeList.value.find((b) => b.value === loginUserInfo.branchCode);
        if (branch) {
          formData.submitBranchName = branch.label.split('-').slice(1).join('-');
        }
      }
      // formData.branchCode = loginUserInfo.branchCode;
    }
  }
};

// ====== 初始化資料 ======
const initForm = async (forceReload = false) => {
  loadingStore.show('載入初始資料中...');

  try {
    if (!authContext.userId) {
      alertStore.show('使用者資訊未初始化', 'warning');
      return;
    }

    // 檢查是否可從 store 恢復（加速二次載入）- 只有在非強制重新載入時才使用
    const hasStoreData = systemStore.allBranchCodeOptions?.length > 0;
    if (hasStoreData && queryStatus.value === 'Init' && !forceReload) {
      restoreDataFromStore();
      return;
    }

    queryStatus.value = 'Init';
    Object.assign(formData, defaultData);
    const payload = {
      userId: authContext.userId,
      branchCode: authContext.branchCode
    };

    const res = await iamnc2030.getInitData(payload);

    if (!res) {
      alertStore.show('初始化 API 無回應', 'danger');
      return;
    }

    branchCodeList.value = res.data.branchCodeList.map((e) => ({
      value: e.value,
      label: `${e.value}-${e.label}`
    }));

    // 給 QueryModal 用
    dynamicOptions.branchCode = branchCodeList.value;

    // 隸屬組織單位
    OuIdList.value = res.data.organizationList.map((e) => ({
      value: e.value,
      label: `${e.value}-${e.label}`
    }));
    console.log('res.data >>>>>', res.data);

    // 印表機群組單位
    printerGroupList.value = res.data.printerGroupList.map((e) => ({
      value: e.value,
      label: `${e.value}-${e.label}`
    }));

    // 重設 formData，避免舊資料污染
    Object.assign(formData, { ...defaultData });

    formData.applyType = 'A';
    formData.applyId = '';
    formData.applyName = '';
    // formData.accountStartDate = todayStr();
    // formData.accountEndDate = '999/12/31';
    formData.applyDate = todayStr();
    // formData.mgrUserId = '';
    // formData.mgrUserName = '';
    // formData.whiteFlagStartDate = '';
    // formData.whiteFlagEndDate = '';

    // formData.branchCode = res.data.userInfo.branchCode;
    // formData.applyOuId = res.data.userInfo.ouId;

    // 填表人 ID/姓名固定用 authContext（完整名字），避免 API 回傳遮蔽版覆蓋
    formData.submitterId = authContext.userId;
    formData.submitterName = authContext.userName;
    formData.submitBranchCode = res.data.userInfo.branchCode;

    const submitBranch = res.data.branchCodeList.find(
      (x) => x.value === res.data.userInfo.branchCode
    );
    formData.submitBranchName = submitBranch ? submitBranch.label : '';

    formData.submitOuId = res.data.userInfo.ouId;
    formData.submitOuName = res.data.userInfo.ouName;
    formData.submitOrgLevelId = res.data.userInfo.orgLevelId;
    formData.ouId = res.data.userInfo.ouId;

    formData.auditLevel = '70';
    formData.mgrId = res.data.mgrInfo[0].useR_ID;

    // 載入使用者身分別下拉選單
    if (res.data.userKindList && Array.isArray(res.data.userKindList)) {
      userKindList.value = res.data.userKindList.map((item) => ({
        value: item.value,
        label: `${item.value}-${item.label}`
      }));
    } else {
      userKindList.value = [];
    }

    const today = dayjs().format('YYYY-MM-DD');
    formData.applyDate = formatTaiwanDate(today);
    // 設置登入者資訊
    const tempUserInfo = res.data.userInfo;

    if (tempUserInfo) {
      loginUserInfo.userId = authContext.userId;
      loginUserInfo.userName = authContext.userName; // 用 authContext 確保完整名字，不被 API 遮蔽版覆蓋
      loginUserInfo.ouId = tempUserInfo.ouId;
      loginUserInfo.ouName = tempUserInfo.ouName;
      loginUserInfo.branchCode = tempUserInfo.branchCode || authContext.branchCode;
      loginUserInfo.orgLevelId = tempUserInfo.orgLevelId;
      // formData.branchCode = tempUserInfo.branchCode || authContext.branchCode;

      // 查找並設置分區名稱
      const branch = branchCodeList.value.find((b) => b.value === loginUserInfo.branchCode);
      loginUserInfo.branchName = branch ? branch.label.split('-').slice(1).join('-') : '';
    }

    saveDataToStore();
    // accountValidPickerKey.value++;
    // whiteFlagPickerKey.value++;
  } catch (error) {
    alertStore.show(`初始化資料載入失敗: ${error.message}`, 'danger');
  } finally {
    // isLoading.value = false;
    loadingStore.hide();
  }
};

// 台灣日期 (yyy/MM/DD)
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

// ====== 事件 ======

// 日期事件
// const onAccountValidStartDateChange = (startDate) => {
//   formData.accountStartDate = startDate || '';
//   validateField('accountStartDate');
// };

// const onAccountValidEndDateChange = (endDate) => {
//   formData.accountEndDate = endDate || '';
//   validateField('accountEndDate');
// };

// const handleWhiteListStartDateChange = (startDate) => {
//   formData.whiteFlagStartDate = startDate || '';
//   validateField('whiteFlagStartDate');
// };

// const handleWhiteListEndDateChange = (endDate) => {
//   formData.whiteFlagEndDate = endDate || '';
//   validateField('whiteFlagEndDate');
// };

// 白名單最大迄日
// const getMaxWhiteListEndDate = () => {
//   const today = new Date();
//   const currentYear = today.getFullYear();
//   const currentMonth = today.getMonth() + 1;

//   let maxEndDate;
//   if (currentMonth >= 12 || currentMonth <= 5) {
//     const targetYear = currentMonth >= 12 ? currentYear + 1 : currentYear;
//     maxEndDate = `${targetYear}-06-30`;
//   } else {
//     maxEndDate = `${currentYear}-12-31`;
//   }
//   return maxEndDate;
// };

// 白名單勾選事件（改成看 whiteFlagMark）
// const onWhiteListChange = () => {
//   if (formData.whiteFlagMark) {
//     const today = dayjs().format('YYYY-MM-DD');
//     const todayTw = formatTaiwanDate(today);

//     const eDate = getMaxWhiteListEDate();
//     const eDateTw = formatTaiwanDate(eDate);

//     formData.whiteFlagStartDate = todayTw;
//     formData.whiteFlagEndDate = eDateTw;

//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] onWhiteListChange:', formData);

//     validationErrors.whiteFlagStartDate = false;
//     validationErrors.whiteFlagEndDate = false;
//   } else {
//     formData.whiteFlagStartDate = '';
//     formData.whiteFlagEndDate = '';
//     validationErrors.whiteFlagStartDate = false;
//     validationErrors.whiteFlagEndDate = false;
//   }

//   whiteFlagPickerKey.value++;
// };

// const getMaxWhiteListEDate = () => {
//   const today = new Date();
//   const currentYear = today.getFullYear();
//   const currentMonth = today.getMonth() + 1;

//   let endDate;

//   if (currentMonth >= 12 || currentMonth <= 5) {
//     const targetYear = currentMonth >= 12 ? currentYear + 1 : currentYear;
//     endDate = `${targetYear}-06-30`;
//   } else {
//     endDate = `${currentYear}-12-31`;
//   }
//   return endDate;
// };

function todayStr() {
  const today = dayjs().format('YYYY-MM-DD');
  return formatTaiwanDate(today);
}

// const applyTypeOptions = [
//   { value: 'A', text: 'A-新增', id: 'applyTypeA' },
//   { value: 'U', text: 'U-更新', id: 'applyTypeU' }
// ];

const ClearUserInfo = () => {
  formData.applyId = '';
  formData.applyName = '';
  formData.ouId = '';
  formData.userKind = '';
  // formData.whiteFlagMark = false;
  // formData.whiteFlagStartDate = '';
  // formData.whiteFlagEndDate = '';
  formData.printerGroup = '';
  // formData.mgrUserId = '';
  // formData.mgrUserName = '';
  // onUserKindChange();
  // formData.userDesc = '';
  // formData.resetPwdMark = false;

  queryStatus.value = 'Init';
  // 清除按鈕覆蓋設定
  Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);
};

const onUserChange = async () => {
  const params = {
    userId: formData.applyId
  };

  if (params.userId !== '') {
    try {
      // isLoading.value = true;
      // loadingText.value = type === 'user' ? '查詢使用者資訊中...' : '查詢主管資訊中...';
      loadingStore.show();
      const res = await iamnc2030.getApplyerUserInfo(params);

      if (res.data !== null) {
        ClearUserInfo();
        queryStatus.value = 'Init';
        alertStore.show('申請之使用者帳號已存在使用者檔案中', 'danger');
      }

      validationErrors.applyId = false;

      // switch (formData.applyType) {
      //   case 'A':
      //     if (res.data !== null) {
      //       ClearUserInfo();
      //       queryStatus.value = 'Init';
      //       alertStore.show('申請之使用者帳號已存在使用者檔案中', 'danger');
      //     }
      //     break;
      //   case 'U':
      //     if (res.data === null) {
      //       ClearUserInfo();
      //       queryStatus.value = 'Init';
      //       alertStore.show('申請更新之使用者帳號不存，請檢查後重新輸入', 'danger');
      //     } else {
      //       formData.applyName = res.data.userName;
      //       formData.ouId = res.data.ouId;
      //       formData.mgrUserId = res.data.mgrUserId;
      //       formData.mgrUserName = res.data.mgrUserName;
      //       formData.userKind = res.data.userKind;
      //       formData.accountStartDate = res.data.validSDate;
      //       formData.accountEndDate = res.data.validEDate;
      //       formData.userDesc = res.data.userDesc;
      //       formData.resetPwdMark = false;
      //       formData.whiteFlagMark = res.data.whiteFlagMark === 'Y' ? true : false;
      //       formData.whiteFlagStartDate = res.data.wlistSDate;
      //       formData.whiteFlagEndDate = res.data.wlistSDate;
      //       formData.printerGroup = res.data.printerGroup;
      //       // queryStatus.value = 'InitApplyTypeForU';
      //     }
      //     break;
      // }

      // if (type === 'mgr') {
      //   if (res.data !== null) {
      //     formData.mgrUserName = res.data.userName;
      //   } else {
      //     formData.mgrUserId = '';
      //     alertStore.show('主管帳號不存，請檢查後重新輸入', 'danger');
      //   }
      // }
    } catch (error) {
      alertStore.show(`查詢失敗: ${error.message}`, 'danger');
    } finally {
      // isLoading.value = false;
      loadingStore.hide();
    }
  } else {
    validationErrors.applyId = true;
    alertStore.show('使用者代號不可空白！', 'warning');
  }
};

// const onApplyTypeChange = async () => {
//   ClearUserInfo();
//   formData.applyDesc = '';
//   queryStatus.value = 'Init';
// };

// const onUserKindChange = async () => {
//   switch (formData.userKind) {
//     case '0':
//       // formData.resetPwdMark = false;
//       formData.accountStartDate = todayStr();
//       formData.accountEndDate = '999/12/31';
//       accountValidPickerKey.value++;
//       break;
//     default:
//       // formData.resetPwdMark = true;
//       formData.accountStartDate = formatTaiwanDate(dayjs().format('YYYY-MM-DD'));
//       formData.accountEndDate = formatTaiwanDate(getMaxWhiteListEDate());
//       accountValidPickerKey.value++;
//       break;
//   }
//   if (formData.applyType === 'A') {
//     switch (formData.userKind) {
//       case '0':
//         formData.resetPwdMark = false;
//         formData.accountStartDate = todayStr();
//         formData.accountEndDate = '999/12/31';
//         accountValidPickerKey.value++;
//         break;
//       default:
//         formData.resetPwdMark = true;
//         formData.accountStartDate = formatTaiwanDate(dayjs().format('YYYY-MM-DD'));
//         formData.accountEndDate = formatTaiwanDate(getMaxWhiteListEDate());
//         accountValidPickerKey.value++;
//         break;
//     }
//   }
// };

// ----- 取得印表機群組清單 -----
const getPrinterGroupList = async () => {
  try {
    const response = await iamnc1050.getPrinterGroupList(authContext.branchCode);
    loadPrinterGroupOptions(response.data);
  } catch (err) {
    console.warn('取得印表機群組清單失敗', err);
  }
};

const loadPrinterGroupOptions = (printerGroupList) => {
  if (!printerGroupList) {
    return false;
  }

  printerGroupOptions.value = printerGroupList.map((item) => ({
    value: item.code,
    label: `${item.code} - ${item.codeCname}`
  }));
  return true;
};

// ----- 取得主管代碼 -----
const getSupervisorList = async () => {
  const queryParams = {
    branchCode: authContext.branchCode,
    ouId: '',
    approLevel: formData.auditLevel
  };

  try {
    const response = await iamnc1050.getSupervisorList(queryParams);
    loadSupervisorOptions(response.data);
  } catch (err) {
    console.warn('取得主管代碼資料失敗', err);
  }
};

const loadSupervisorOptions = (supervisorList) => {
  if (!supervisorList) {
    return false;
  }

  mgrIdOptions.value = supervisorList.map((item) => ({
    value: item.useR_ID,
    label: `${item.useR_ID} - ${item.useR_NAME}`
  }));
  return true;
};

// ======== 表單欄位驗證 ========
const validationErrors = reactive({
  applyDesc: '',
  applyId: '',
  applyName: '',
  // ouId: '',
  userKind: '',
  // accountStartDate: '',
  // accountEndDate: '',
  // whiteFlagStartDate: '',
  // whiteFlagEndDate: '',
  email: ''
});

const validateField = (fieldName) => {
  switch (fieldName) {
    // case 'accountStartDate':
    //   if (!formData.accountStartDate || formData.accountStartDate === '') {
    //     validationErrors.accountStartDate = true;
    //     alertStore.show('帳號有效日期起日不可空白！', 'warning');
    //   } else {
    //     validationErrors.accountStartDate = false;
    //   }
    //   break;

    // case 'accountEndDate':
    //   if (!formData.accountEndDate || formData.accountEndDate === '') {
    //     validationErrors.accountEndDate = true;
    //     alertStore.show('帳號有效日期迄日不可空白！', 'warning');
    //   } else {
    //     const cmp = compareRocDate(formData.accountStartDate, formData.accountEndDate);

    //     if (cmp > 0) {
    //       validationErrors.accountEndDate = true;
    //       alertStore.show('帳號有效日期迄日不得早於起始日!', 'warning');
    //     } else {
    //       validationErrors.accountEndDate = false;
    //     }
    //   }
    //   break;

    // case 'whiteFlagStartDate':
    //   if (formData.whiteFlagMark) {
    //     if (!formData.whiteFlagStartDate || formData.whiteFlagStartDate === '') {
    //       validationErrors.whiteFlagStartDate = true;
    //       alertStore.show('白名單有效日期起日不可空白！', 'warning');
    //     } else {
    //       validationErrors.whiteFlagStartDate = false;
    //     }
    //   } else {
    //     validationErrors.whiteFlagStartDate = false;
    //   }
    //   break;

    // case 'whiteFlagEndDate':
    //   if (formData.whiteFlagEndDate) {
    //     if (!formData.whiteFlagEndDate || formData.whiteFlagEndDate === '') {
    //       validationErrors.whiteFlagEndDate = true;
    //       alertStore.show('白名單有效日期迄日不可空白！', 'warning');
    //     } else {
    //       const maxEndDate = getMaxWhiteListEndDate();
    //       if (formData.whiteFlagEndDate > maxEndDate) {
    //         validationErrors.whiteFlagEndDate = true;
    //         alertStore.show('白名單有效迄日不可大於預設有效迄日！', 'warning');
    //       } else {
    //         const cmp = compareRocDate(formData.whiteFlagStartDate, formData.whiteFlagEndDate);
    //         if (cmp > 0) {
    //           validationErrors.whiteFlagEndDate = true;
    //           alertStore.show('白名單有效日期迄日不得早於起始日!', 'warning');
    //         } else {
    //           validationErrors.whiteFlagEndDate = false;
    //         }
    //       }
    //     }
    //   } else {
    //     validationErrors.whiteFlagEndDate = false;
    //   }
    //   break;

    case 'applyDesc':
      if (!formData.applyDesc || formData.applyDesc.trim() === '') {
        validationErrors.applyDesc = true;
        alertStore.show('申請原因說明不可空白！', 'warning');
      } else {
        validationErrors.applyDesc = false;
      }
      break;

    case 'applyId':
      if (!formData.applyId || formData.applyId.trim() === '') {
        validationErrors.applyId = true;
        alertStore.show('使用者代號不可空白！', 'warning');
      } else {
        validationErrors.applyId = false;
      }
      break;

    case 'applyName':
      if (!formData.applyName || formData.applyName.trim() === '') {
        validationErrors.applyName = true;
        alertStore.show('使用者名稱不可空白！', 'warning');
      } else {
        validationErrors.applyName = false;
      }
      break;

    // case 'ouId':
    //   if (!formData.ouId || formData.ouId.trim() === '') {
    //     validationErrors.ouId = '隸屬組織單位不可空白!';
    //   } else {
    //     validationErrors.ouId = '';
    //   }
    //   break;

    case 'userKind':
      if (!formData.userKind || formData.userKind.trim() === '') {
        validationErrors.userKind = true;
        alertStore.show('使用者身分別不可空白！', 'warning');
      } else {
        validationErrors.userKind = false;
      }
      break;

    case 'email':
      // 選填：電子郵件地址
      if (formData.email !== '') {
        // Email 正則表達式
        // 允許：字母、數字、._-+
        // 必須包含 @ 和 .
        // 網域名稱至少2個字元
        const pattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

        if (!pattern.test(formData.email)) {
          validationErrors.email = true;
          alertStore.show('電子郵件格式錯誤', 'warning');
        } else {
          validationErrors.email = false;
        }
      } else {
        validationErrors.email = false;
      }
      break;
  }
};

const fieldsToValidate = [
  'applyDesc',
  'applyId',
  'applyName',
  // 'ouId',
  'userKind'
  // 'accountStartDate',
  // 'accountEndDate',
  // 'whiteFlagStartDate',
  // 'whiteFlagEndDate'
];

const validateForm = () => {
  fieldsToValidate.forEach((field) => validateField(field));

  // 只要有任何一個欄位有錯誤訊息就算有錯
  const firstErrorMsg = Object.values(validationErrors).find((msg) => msg);

  if (firstErrorMsg) {
    // 這裡可以用「第一個錯誤」當 alert 訊息
    alertStore.show(firstErrorMsg, 'warning');
    return true; // 有錯
  }

  return false; // 沒錯
};

function compareRocDate(date1, date2) {
  if (!date1 || !date2) {
    return null;
  } // 無法比較

  const [y1, m1, d1] = date1.split('/').map(Number);
  const [y2, m2, d2] = date2.split('/').map(Number);

  if (y1 !== y2) {
    return y1 - y2;
  }
  if (m1 !== m2) {
    return m1 - m2;
  }
  return d1 - d2;
}

// --------- 送出 / 清除 / 刪除 ---------
const submit = async () => {
  // 表單欄位驗證
  const existError = validateForm();
  if (existError) {
    return;
  }

  await executeWithLoading('cmdIns', async () => {
    const payload = {
      isNewFlowCase: true,
      formType: formData.formType,
      applyType: formData.applyType,
      applyDate: formData.applyDate,
      applyDesc: formData.applyDesc,
      agentBranchCode: authContext.branchCode,
      agentUserId: authContext.userId,
      agentOuId: authContext.ouId,
      branchCode: formData.submitBranchCode,
      multiUserMark: 'N',
      jointTrailMark: 'N',
      approLevel: formData.auditLevel,
      flowStatus: '0',
      reviewMark: '',
      reviewDesc: '',
      reviewOuId: formData.submitOuId,
      reviewBranchCode: '',
      execureMark: '',
      nextReviewId: '',
      nextApproLevel: '',
      nextOuId: '',
      nextBranchCode: '',
      proxyId: '',
      createUser: formData.submitterId,
      userDetailList: [
        {
          userId: formData.applyId,
          userName: formData.applyName,
          branchCode: authContext.branchCode,
          ouId: formData.ouId,
          approLevel: formData.auditLevel,
          mgrId: formData.mgrId,
          userEmail: formData.email,
          userKind: formData.userKind,
          printerGroup: formData.printerGroup,
          validSDate: formData.accountStartDate || '',
          validEDate: formData.accountEndDate || '',
          wListMark: '',
          wListSDate: formData.whiteFlagStartDate || '',
          wListEDate: formData.whiteFlagEndDate || ''
        }
      ]
    };

    console.log('submit payload:', payload);

    const response = await iamnc2030.submitInfo(payload);

    if (response.result) {
      alertStore.show('新增成功', 'success');
      queryStatus.value = 'HasData';

      // formData.applyNo = response.data.applyNo;
      // formData.flowStatus = response.data.thisFlowOrder + response.data.thisFlowOrderName;
      // formData.flowStatusName = response.data.thisFlowOrderName;
      // formData.thisFlowOrder = response.data.thisFlowOrder;
      // formData.thisFlowOrderName = response.data.thisFlowOrderName;
    } else {
      const msg = getErrorMessage(response.message, '新增失敗');
      alertStore.show(msg, 'danger');
    }
  });
};

const clear = async (status) => {
  if (status === 'confirmDelete') {
    initForm();
  } else {
    await initForm(true);
    alertStore.show('表單已清除', 'success');
  }
};

// const deleteApplicationByKey = async () => {
//   // ✅ 先檢查是否有申請單號
//   if (!formData.applyNo) {
//     alertStore.show('請先選擇要刪除的申請單', 'warning');
//     return;
//   }

//   // ✅ 確認刪除對話框
//   const confirmed = window.confirm(
//     `確定要刪除申請單「${formData.applyNo}」嗎？\n\n` +
//       `申請日期：${formData.applyDate || '未知'}\n` +
//       `申請人：${formData.submitterName || '未知'} (${formData.submitterId || '未知'})\n` +
//       `申請類型：${formData.applyType === 'A' ? '新增' : '更新'}\n\n` +
//       `此操作無法復原，請確認！`
//   );

//   if (!confirmed) {
//     return;
//   }

//   await executeWithLoading('cmdDel', async () => {
//     // const params = createApiParams(formData, 'delete');
//     // const response = await iamnc2030.delete(formData.applyNo);
//     const response = await iamnc2030.delete(formData.applyNo);
//     if (response.result && response) {
//       alertStore.show('刪除成功', 'success');

//       // 刪除成功後，清除表單
//       clear('confirmDelete');
//     } else {
//       const errorMessage = getErrorMessage(response.message, '刪除失敗');
//       alertStore.show(errorMessage, 'danger');
//     }
//   });
// };

// -------- 查詢回填 --------
// const handleSelectQuery = (raw) => {
//   if (!raw) {
//     return; // 靜默返回
//   }

//   let payload = null;
//   let isFromListPage = false;

//   // --- 1. S02 列表回來（使用 pendingEvent）---
//   if (raw.selectedApplyData && raw.isFromListPage) {
//     payload = raw.selectedApplyData;
//     queryStatus.value = 'HasData';
//     isFromListPage = true;
//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] 來源: S02 列表頁', payload);
//   }
//   // --- 2. BaseQueryModal 回來 ---
//   else if (raw.data?.items?.length > 0) {
//     payload = raw.data.items[0];
//     isFromListPage = true; // BaseQueryModal 也算是從查詢來的，有列表頁可回
//   }
//   // --- 3. 直接傳入單筆資料（兼容性處理）---
//   else if (raw.applyNo) {
//     payload = raw;
//     isFromListPage = false; // 直接傳入，沒有列表頁可回
//   }

//   if (!payload) {
//     return; // 沒有可用資料，靜默返回
//   }

//   try {
//     // 先清空，避免舊資料殘留（重點：防止 form data 汙染）
//     Object.assign(formData, { ...defaultData });
//     formData.formType = payload.formType;
//     formData.applyType = payload.applyType;
//     formData.applyDate = payload.applyDate;
//     formData.applyNo = payload.applyNo;
//     formData.applyId = payload.applyUserId;
//     formData.applyName = payload.applyUserName;
//     formData.applyOuId = payload.applyOuId;
//     formData.userKind = payload.userKind;
//     formData.mgrUserId = payload.mgrUserId;
//     formData.mgrUserName = payload.mgrUserName;
//     formData.accountStartDate = payload.sDate;
//     formData.accountEndDate = payload.eDate;
//     formData.userDesc = payload.userDesc;
//     formData.resetPwdMark = payload.resetPwdMark === 'Y';
//     formData.whiteFlagMark = payload.wListMark === 'Y';
//     formData.whiteFlagStartDate = payload.wListSDate;
//     formData.whiteFlagEndDate = payload.wListEDate;
//     formData.approvalDate = payload.decideDate;
//     formData.branchCode = payload.submitterBranchCode;
//     formData.ouId = payload.submitterOuId;
//     formData.flowStatus = payload.flowStatus + payload.flowStatusName;
//     formData.flowStatusName = payload.flowStatusName;
//     formData.thisFlowOrder = payload.flowStatus;
//     formData.thisFlowOrderName = payload.flowStatusName;
//     formData.applyDesc = payload.applyDesc;
//     formData.approvalDate = payload.applyDate;
//     formData.submitBranchCode = payload.submitterBranchCode;
//     formData.submitterId = payload.submitterId;
//     formData.submitterName = payload.submitterName;
//     formData.submitOuId = payload.submitterOuId;
//     formData.submitOrgLevelId = payload.submitterOrgLevelId;
//     formData.printerGroup = payload.printerGroup;

//     // 根據流程狀態和資料來源設置按鈕控制
//     if (isFromListPage) {
//       // 從列表頁來
//       if (payload.flowStatus !== 'A1') {
//         // 從列表頁來且flowStatus !== 'A1': 回前畫面啟用，刪除禁用
//         buttonOverrides.cmdBack = false; // 啟用回前畫面
//         buttonOverrides.cmdDel = true; // 禁用刪除
//       } else {
//         // 從列表頁來且flowStatus == 'A1': 回前畫面和刪除都啟用
//         buttonOverrides.cmdBack = false; // 啟用回前畫面
//         buttonOverrides.cmdDel = false; // 啟用刪除
//       }
//       queryStatus.value = 'HasData';
//     } else {
//       // 直接傳入
//       if (payload.flowStatus !== 'A1') {
//         // 從直接傳入且flowStatus !== 'A1': 回前畫面和刪除都禁用
//         buttonOverrides.cmdBack = true; // 禁用回前畫面
//         buttonOverrides.cmdDel = true; // 禁用刪除
//       } else {
//         // 從直接傳入且flowStatus == 'A1': 回前畫面禁用，刪除啟用
//         buttonOverrides.cmdBack = true; // 禁用回前畫面
//         buttonOverrides.cmdDel = false; // 啟用刪除
//       }
//       queryStatus.value = 'HasDatum';
//     }

//     // ✅ 先查找分區別名稱（在回填前準備好）
//     let submitBranchName = '';
//     if (payload.submitBranchCode || payload.submitterBranchCode || payload.applyBranchCode) {
//       const branchCode =
//         payload.submitBranchCode || payload.submitterBranchCode || payload.applyBranchCode;
//       if (branchCodeList.value.length > 0) {
//         const branch = branchCodeList.value.find((b) => b.value === branchCode);
//         if (branch) {
//           // label 格式為 "1-臺北業務組"，只取名稱部分
//           submitBranchName = branch.label.split('-').slice(1).join('-');
//         }
//       }
//     }

//     // ✅ 先查找組織單位名稱（在回填前準備好）
//     let submitOuName = payload.submitOuName || '';
//     if (!submitOuName && (payload.submitOuId || payload.submitterOuId)) {
//       const ouId = payload.submitOuId || payload.submitterOuId;
//       if (OuIdList.value.length > 0) {
//         const ou = OuIdList.value.find((o) => o.value === ouId);
//         if (ou) {
//           // label 格式為 "BSL0D-臺北業務組醫療費用一科"，只取名稱部分
//           submitOuName = ou.label.split('-').slice(1).join('-');
//         }
//       }
//     }

//     // 批量更新 formData - 根據實際 API 回應結構修正
//     Object.assign(formData, {
//       // 申請基本資訊
//       applyNo: payload.applyNo || '',
//       applyDate: payload.applyDate || '',
//       applyType: payload.applyType || '',
//       formType: payload.formType || '',
//       applyDesc: payload.applyDesc || '',

//       // 申請人資訊
//       applyId: payload.applyId || payload.applyUserId || payload.applyerId || '',
//       applyName: payload.applyName || payload.applyUserName || payload.applyerName || '',
//       applyOuId: payload.applyOuId || payload.applyerOuId || '',

//       // 使用者資訊
//       ouId: payload.ouId || payload.applyOuId || '',
//       userKind: payload.userKind || '',
//       mgrUserId: payload.mgrUserId || '',
//       mgrUserName: payload.mgrUserName || '',
//       userDesc: payload.userDesc || '',

//       // 帳號有效期間
//       accountStartDate: payload.accountStartDate || payload.sDate || '',
//       accountEndDate: payload.accountEndDate || payload.eDate || '',

//       // 密碼重設 - 處理字串 "Y"/"N" 或布林值
//       resetPwdMark: payload.resetPwdMark === 'Y' || payload.resetPwdMark === true,

//       // 白名單
//       whiteFlagMark:
//         payload.whiteFlagMark === 'Y' ||
//         payload.whiteFlagMark === true ||
//         payload.wListMark === 'Y',
//       whiteFlagStartDate: payload.whiteFlagStartDate || payload.wListSDate || '',
//       whiteFlagEndDate: payload.whiteFlagEndDate || payload.wListEDate || '',

//       // 流程狀態 - 先賦值原始欄位
//       thisFlowOrder: payload.thisFlowOrder || payload.flowStatus || '',
//       thisFlowOrderName: payload.thisFlowOrderName || payload.flowStatusName || '',
//       flowStatusName: payload.thisFlowOrderName || payload.flowStatusName || '',

//       // 核定資訊
//       decideMark: payload.decideMark || '',
//       approvalDate: payload.approvalDate || payload.decideDate || '',

//       // ✅ 修正：分支機構欄位名稱
//       branchCode: payload.branchCode || payload.applyBranchCode || payload.submitBranchCode || '',

//       // ✅ 修正：送件者資訊欄位名稱
//       submitterId: payload.submitterId || '',
//       submitterName: payload.submitterName || '',
//       submitBranchCode:
//         payload.submitBranchCode || payload.submitterBranchCode || payload.applyBranchCode || '',
//       submitBranchName: submitBranchName || payload.submitBranchName || '',
//       submitOuId: payload.submitOuId || payload.submitterOuId || '',
//       submitOuName: submitOuName || payload.submitOuName || '',
//       submitOrgLevelId: payload.submitOrgLevelId || payload.submitterOrgLevelId || ''
//     });

//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] 回填完成，formData:', JSON.parse(JSON.stringify(formData)));

//     // ✅ 計算並設置 flowStatus（顯示用）
//     const flowCode = formData.thisFlowOrder || '';
//     const flowName = formData.thisFlowOrderName || formData.flowStatusName || '';
//     formData.flowStatus =
//       flowCode && flowName ? `${flowCode}${flowName}` : flowCode || flowName || '';

//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] flowStatus 計算結果:', {
//       flowCode,
//       flowName,
//       result: formData.flowStatus
//     });

//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] formData 完整內容（用於 BaseInfoPanel）:', {
//       flowStatus: formData.flowStatus,
//       thisFlowOrder: formData.thisFlowOrder,
//       thisFlowOrderName: formData.thisFlowOrderName,
//       flowStatusName: formData.flowStatusName
//     });

//     // ✅ 查找並填入分區別名稱
//     if (formData.submitBranchCode && branchCodeList.value.length > 0) {
//       const branch = branchCodeList.value.find((b) => b.value === formData.submitBranchCode);
//       if (branch) {
//         // label 格式為 "1-臺北業務組"，只取名稱部分
//         formData.submitBranchName = branch.label.split('-').slice(1).join('-');
//       }
//     }

//     // ✅ 查找並填入組織單位名稱（如果 API 沒有提供）
//     if (formData.submitOuId && !formData.submitOuName && OuIdList.value.length > 0) {
//       const ou = OuIdList.value.find((o) => o.value === formData.submitOuId);
//       if (ou) {
//         // label 格式為 "BSL0D-臺北業務組醫療費用一科"，只取名稱部分
//         formData.submitOuName = ou.label.split('-').slice(1).join('-');
//       }
//     }

//     // eslint-disable-next-line no-console
//     console.log('[IAMNC2030S01] 關鍵欄位檢查:', {
//       branchCode: formData.branchCode,
//       flowStatus: formData.flowStatus,
//       submitBranchCode: formData.submitBranchCode,
//       submitBranchName: formData.submitBranchName,
//       submitOuId: formData.submitOuId,
//       submitOuName: formData.submitOuName
//     });

//     // 根據流程狀態設定 queryStatus
//     // if (payload.thisFlowOrder && payload.thisFlowOrder !== 'A1') {
//     //   queryStatus.value = 'HasDatum';
//     // } else if (payload.flowStatus && payload.flowStatus !== 'A1') {
//     //   queryStatus.value = 'HasDatum';
//     // } else {
//     //   queryStatus.value = 'HasData';
//     // }

//     // 觸發日期選擇器重新渲染
//     accountValidPickerKey.value++;
//     whiteFlagPickerKey.value++;
//   } catch (error) {
//     // eslint-disable-next-line no-console
//     console.error('[IAMNC2030S01] handleSelectQuery error:', error);
//   }
// };

// 查詢 API（給 BaseQueryModal 用）
// const query = async (payload) => {
//   try {
//     const params = {
//       branchCode: payload.branchCode,
//       applStartDate: payload.ApplySDay,
//       applEndDate: payload.ApplyEDay,
//       applNo: payload.applyNo,
//       includeDecided: !!payload.isApproved,
//       loginUserId: authContext.userId,
//       pageIndex: 1,
//       pageSize: Pagesize.value
//     };

//     const response = await iamnc2030.query(params);

//     // 檢查 API 回應是否成功
//     if (response.result === true) {
//       // 查詢成功
//       if (response.data != null) {
//         const items = response.data.items || [];
//         const totalCount = response.data.totalCount || 0;

//         // 檢查是否有資料
//         if (totalCount === 0 || items.length === 0) {
//           // 查無資料 - 顯示提示訊息
//           alertStore.show('查無符合條件的資料', 'info');
//           return null; // 返回 null，BaseQueryModal 會關閉
//         }

//         // 有資料 - 返回給 BaseQueryModal 處理
//         return {
//           data: response.data,
//           totalCount,
//           params
//         };
//       } else {
//         // response.data 為 null - 查無資料
//         alertStore.show('查無符合條件的資料', 'info');
//         return null;
//       }
//     } else {
//       // 查詢失敗 - 顯示錯誤訊息
//       const errorMessage = getErrorMessage(response, '查詢失敗');
//       alertStore.show(errorMessage, 'danger');
//       return null;
//     }
//   } catch (error) {
//     // 異常錯誤
//     const errorMessage = getErrorMessage(error.response?.data || error, '查詢過程中發生錯誤');
//     alertStore.show(errorMessage, 'danger');
//     // eslint-disable-next-line no-console
//     console.error('[IAMNC2030S01] query error:', error);
//     return null;
//   }
// };

// const consumeListEvent = () => {
//   const event = searchStore.consumePendingEvent();
//   if (event) {
//     handleSelectQuery(event);
//   }
// };

// ========================================
// 生命週期
// ========================================
onMounted(async () => {
  auditLevelOptions.value = [
    { value: '70', label: '70 - 承辦' },
    { value: '60', label: '60 - 承辦' }
    // { value: '61', label: '61 - 視察' },
    // { value: '51', label: '51 - 科長' },
    // { value: '41', label: '41 - 專委,高分,副組長' },
    // { value: '31', label: '31 - 組長' }
  ];

  // 取得主管代碼清單
  getSupervisorList();

  await initForm();

  // 取得印表機群組清單
  await getPrinterGroupList(authContext.branchCode);

  isMounted.value = true;
  // setupModalCallback();
});

// ========================================
// 組件被激活時（keep-alive 恢復）
// - 處理從 S02 列表頁面帶回的資料（使用 pendingEvent）
// - 重新註冊 modalCallback
// - 從同模組的子頁面（S02）回來時不重新初始化
// - 當只是打開/關閉模態框時不重新初始化
// - cacheManager 處理了模組切換時的快取清除，所以這裡只需要重新初始化
// ========================================
onActivated(() => {
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  // setupModalCallback();

  // 如果還沒有完成首次掛載，跳過（避免與 onMounted 重複執行）
  if (!isMounted.value) {
    return;
  }

  // 檢查是否有 pendingEvent（從 S02 回來）
  // const hasPendingEvent = searchStore.hasPendingEvent();

  // if (hasPendingEvent) {
  //   // 從同模組的 S02 回來，只回填資料，不重新初始化
  //   consumeListEvent();
  //   return;
  // }

  // cacheManager 會在模組切換時清除 systemStore
  // 檢查 branchCodeList 是否為空，判斷是否需要重新初始化
  if (branchCodeList.value.length === 0) {
    initForm();
  }
});
</script>

<style lang="scss" scoped>
/* Loading 遮罩層樣式 */
.loading-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9999;
}

.loading-spinner {
  background-color: white;
  padding: 2rem 3rem;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  display: flex;
  flex-direction: column;
  align-items: center;
}

.loading-text {
  color: #00848c;
  font-size: 1rem;
  font-weight: 500;
  margin: 0;
}
</style>
