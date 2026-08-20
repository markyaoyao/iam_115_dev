<template>
  <div>
    <!-- 區塊二：人員清單 / 複製 Panel -->
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="selected-user-row">
              <div class="required-button-wrap">
                <span class="required-mark">*</span>

                <BButton
                  type="button"
                  :disabled="controlDisabled.cmdbtnArrow"
                  @click="openUserSelectModal"
                >
                  選取人員
                </BButton>
              </div>

              <BFormTextarea
                :model-value="selectedUserText"
                rows="3"
                readonly
                disabled
                placeholder="尚未選取人員"
                class="selected-user-textarea"
              />
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 區塊一：基本資訊 + 申請原因 + 帳號有效期間 -->
    <div class="fieldset-area mt-4">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="responsive-form form-grid triple-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="userKind">應用系統</label>
                <!-- <BaseSelect
                  v-model="formData.userKind"
                  :options="userKindList"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdUserKind"
                  @update:modelValue="onUserKindChange"
                  required
                /> -->
              </div>

              <div class="form-pair">
                <label class="pair-label is-required" for="accountStartDate">帳號有效期間</label>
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
                    required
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

          <!-- <BaseCol :span="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="applyDesc">申請原因說明</label>

                <div class="d-flex align-items-end gap-2">
                  <BFormTextarea
                    id="applyDesc"
                    v-model="formData.applyDesc"
                    rows="2"
                    type="text"
                    :disabled="controlDisabled.cmdApplyDesc"
                    required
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
          </BaseCol> -->
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 🔹 fieldset 1：申請基本資料 -->
    <div class="fieldset-area mt-4">
      <BaseInfoPanel :form-data="formData" />
    </div>

    <!-- 下方功能按鈕 -->
    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="finalControlDisabled"
        :buttonLoading="buttonLoading"
        @submit="submit"
        @delete="deleteApplicationByKey"
        @query="openModal"
        @clear="clear"
        @back="$router.back()"
      />
    </div>

    <!-- <BModal v-model="isUserSelectModalVisible" size="xl" title="選取人員" no-footer>
      <UserCopyPanel
        ref="userCopyPanelRef"
        v-model:role-list="userListOfSameUnit"
        v-model:selected-role-list="formData.selectedList"
        :onRoleKindChange="onRoleKindChange"
        :init-pulse="initPulse"
        :ouList="ouList"
        :formData="formData"
        :controlDisabled="controlDisabled"
      />

      <div class="d-flex justify-content-center gap-2 mt-3">
        <BButton variant="outline-success" @click="confirmUserSelect"> 確認 </BButton>
        <BButton variant="outline-success" @click="cancelUserSelect"> 取消 </BButton>
      </div>
    </BModal> -->

    <!-- 審查流程彈窗 -->
    <BModal v-model="isFlowModalVisible" :size="'xl'" :title="'電子表單流程'" no-footer>
      <ReviewFlowContent :formData="formData" :reviewFlowStep="reviewFlowStep" />
    </BModal>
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
    <!-- 查詢視窗 -->
    <BaseQueryModal
      v-model:visible="isModalVisible"
      title="人員延長使用期限申請"
      url="IAMNC2040S02"
      :fields="fields"
      :query="query"
      @select="handleSelectQuery"
    />
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC2040S01'
});
import { ref, reactive, computed, onMounted, onActivated } from 'vue';
import { authContext } from '@/stores/auth';
import { iamnc2040 } from '../../api/modules/request';
// import UserCopyPanel from '../../components/common/Modal/UserCopyModal.vue/index.js';
import { useReviewFlow } from '@/composables/useReviewFlow.js';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import dayjs from 'dayjs';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

const initPulse = ref(0);

const isUserSelectModalVisible = ref(false);
const selectedListBackup = ref([]);

const openUserSelectModal = () => {
  selectedListBackup.value = JSON.parse(JSON.stringify(formData.selectedList || []));
  isUserSelectModalVisible.value = true;
};

const confirmUserSelect = () => {
  selectedListBackup.value = [];
  isUserSelectModalVisible.value = false;
};

const cancelUserSelect = () => {
  formData.selectedList = JSON.parse(JSON.stringify(selectedListBackup.value || []));
  selectedListBackup.value = [];
  isUserSelectModalVisible.value = false;
};

const selectedUserText = computed(() => {
  if (!formData.selectedList || formData.selectedList.length === 0) {
    return '';
  }

  return formData.selectedList.map((item) => item.label || item.value).join('；');
});

const alertStore = useAlertStore();

// const isLoading = ref(false);
// const loadingText = ref('');

// SearchStore - 用於從 S02 帶資料回來
const searchStore = useSearchStore();

// UserCopyPanel 的 ref
const userCopyPanelRef = ref(null);

// 同單位人員清單
const userListOfSameUnit = ref([]);
const orgRoleList = ref([]);
const ouList = ref([]);
const Pagesize = ref(10);

// 初始表單資料
const defaultData = {
  applyType: null,
  applyDate: null,
  applyNo: null,
  flowStatus: null,
  submitBranchCode: null,
  submitBranchCodeName: '',
  submitterId: null,
  submitterName: '',
  submitOuId: null,
  submitOuName: '',
  applyDesc: '',
  accountStartDate: null,
  accountEndDate: null,
  selectedList: [],
  thisReviewOrder: '',
  thisReviewOrderName: ''
};

const formData = reactive({ ...defaultData });
const branchCodeList = ref([]);

// ====== 查詢彈跳視窗 ======
import BaseQueryModal from '@/components/common/Modal/BaseQueryModal.vue';
import { fieldMap } from '../../config/fieldMap.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';

const dynamicOptions = reactive({});
dynamicOptions.value = { branchCodeList };
const { openModal, fields, isModalVisible } = useQueryModalConfig(
  fieldMap,
  'IAMNC2040S01',
  dynamicOptions
);

// ====== CRUD 按鈕群組 ======
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
// 按鈕控制
// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2040
);

const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2040);

// 按鈕覆蓋系統
const buttonOverrides = reactive({});

// 最終的按鈕禁用狀態（合併基礎狀態和覆蓋狀態）
const finalControlDisabled = computed(() => {
  return {
    ...controlDisabled,
    ...buttonOverrides
  };
});

const isMounted = ref(false);

// ====== 審查流程彈窗 ======
import ReviewFlowContent from '@/components/common/Modal/ReviewFlowModalContent.vue';
// 控制審查流程狀態彈窗
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);

const isFlowModalVisible = ref(false);

const handleQueryFlow = async () => {
  buttonLoading.value.cmdQueryFlow = true;
  try {
    if (formData.applyNo) {
      await queryReviewFlow();
      isFlowModalVisible.value = true;
    } else {
      alertStore.show('申請編號不存在', 'warning');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢審查流程失敗');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdQueryFlow = false;
  }
};

// ======= 片語視窗 =======
import { usePhraseTable } from '../../composables/usePhraseTable.js';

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
    await showApplReasonPhrases(); // ← 原本的片語開窗邏輯
    isPhraseVisible.value = true; // ← 顯示彈窗
  });
};

// ======= 初始化 =======
const initFormData = async () => {
  loadingStore.show('載入初始資料中...');
  try {
    const payload = {
      userId: authContext.userId,
      branchCode: authContext.branchCode
    };

    const res = await iamnc2040.getInitData(payload);
    console.log(res.data);
    // 處理branchCode的label
    branchCodeList.value = res.data.branchCodeList.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });
    // QueryModal 的branchCode 動態下拉
    dynamicOptions.branchCode = branchCodeList.value;
    // 處理ouList 的label
    ouList.value = res.data.organizationList.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });
    ouList.value.unshift({
      value: res.data.userInfo.ouId,
      label: '同填表人組織單位',
      ouName: res.data.userInfo.ouName // 填表人組織單位名稱
    });
    const eDate = getMaxEndDate();
    const eDateTw = formatTaiwanDate(eDate);
    formData.accountStartDate = todayStr();
    formData.accountEndDate = eDateTw;

    formData.branchCode = authContext.branchCode;
    formData.submitBranchCode = res.data.userInfo.branchCode;
    formData.submitBranchName = res.data.branchCodeList.find(
      (e) => e.value === res.data.userInfo.branchCode
    )?.label;
    // 填表人 ID/姓名固定用 authContext（完整名字），避免 API 回傳遮蔽版覆蓋
    formData.submitterId = authContext.userId;
    formData.submitterName = authContext.userName;
    formData.submitOuId = res.data.userInfo.ouId;
    formData.submitOuName = res.data.userInfo.ouName;
    formData.selOuID = res.data.userInfo.ouId;
    formData.orgLevelId = res.data.userInfo.orgLevelId; // 申請人職等

    const today = dayjs().format('YYYY-MM-DD');
    formData.applyDate = formatTaiwanDate(today);

    // 取得組織單位人員列表
    getOuUserList();

    accountValidPickerKey.value++;
  } catch (error) {
    alertStore.show(`初始化資料載入失敗: ${error.message}`, 'danger');
  } finally {
    loadingStore.hide();
  }
};

// 取得組織單位人員列表
const getOuUserList = async () => {
  try {
    const payload = {
      branchCode: authContext.branchCode,
      orgOuID: ouList.value.map((e) => (e.value !== 'ZZZZZZ' ? e.value : formData.submitOuId)),
      submitBranchCode: formData.submitBranchCode,
      userId: ''
    };

    const res = await iamnc2040.getSameUnitUserList(payload);

    if (res.message === 'Success') {
      orgRoleList.value = [...res.data];

      // 處理 Default 同單位人員列表 的label
      userListOfSameUnit.value = res.data
        .filter((item) => item.ouId === formData.submitOuId)
        .map((e) => {
          return { value: e.userId, label: `${e.userId}-${e.userName}` };
        });
    }
  } catch (error) {
    alertStore.show('取得組織單位人員發生問題：', error);
  }
};

// 取得已選取使用者列表
const getSelectedUserList = async () => {
  try {
    const payload = {
      applyNo: formData.applyNo
    };
    const res = await iamnc2040.getSelUserList(payload);

    if (res.result) {
      formData.selectedList = res.data.map((e) => {
        return { value: e.userId, label: `${e.userId}-${e.userName}` };
      });
    }
  } catch (error) {
    console.log('取得已選取使用者列表發生問題：', error);
  }
};

// 切換組織單位選擇下拉選單時，顯示對應單位的人員選單
const onRoleKindChange = async (data) => {
  formData.selOuID = data;
  const roleList = [...orgRoleList.value];

  // 先移除已選擇的人員
  if (formData.selectedList.length > 0) {
    formData.selectedList.forEach((i) => {
      const idx = roleList.findIndex((e) => e.userId === i.value);
      if (idx > -1) {
        roleList.splice(idx, 1);
      }
    });
  }

  userListOfSameUnit.value.length = 0;
  userListOfSameUnit.value = roleList
    .filter((item) => item.ouId === data)
    .map((e) => {
      return { value: e.userId, label: `${e.userId}-${e.userName}` };
    });
};

// // ====== 日期 ======
// 格式化台灣日期
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

const accountValidPickerKey = ref(0);
const onAccountValidStartDateChange = (startDate) => {
  formData.accountStartDate = startDate || '';
  validateField('accountStartDate');
  console.log('accountStartDate', formData.accountStartDate);
};

const onAccountValidEndDateChange = (endDate) => {
  formData.accountEndDate = endDate || '';
  validateField('accountEndDate');
  console.log('accountEndDate', formData.accountEndDate);
};

function todayStr() {
  const today = dayjs().format('YYYY-MM-DD');
  return formatTaiwanDate(today);
}

// 迄日初始值
const getMaxEndDate = () => {
  const today = new Date();
  const currentYear = today.getFullYear();
  const currentMonth = today.getMonth() + 1;

  let maxEndDate;
  if (currentMonth >= 12 || currentMonth <= 5) {
    const targetYear = currentMonth >= 12 ? currentYear + 1 : currentYear;
    maxEndDate = `${targetYear}-06-30`;
  } else {
    maxEndDate = `${currentYear}-12-31`;
  }
  return maxEndDate;
};

const handleSelectQuery = async (raw) => {
  if (!raw) {
    return; // 靜默返回
  }

  console.log('[IAMNC2040S01] handleSelectQuery 收到資料:', raw);

  let payload = null;
  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
    queryStatus.value = 'HasData';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2040S01] 來源: S02 列表頁', payload);
  }
  // --- 2. BaseQueryModal 回來 ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[IAMNC2040S01] 來源: QueryModal', payload);
  }
  // --- 3. 直接傳入單筆資料（兼容性處理）---
  else if (raw.applyNo) {
    payload = raw;
    queryStatus.value = 'HasDatum';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2040S01] 來源: 直接資料', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.warn('[IAMNC2040S01] 無法解析資料結構:', raw);
    return; // 沒有可用資料，靜默返回
  }

  try {
    // 先清空，避免舊資料殘留（重點：防止 form data 汙染）
    Object.assign(formData, { ...defaultData });

    const dropdownData = searchStore.dropdownData;

    // ⭐ 防禦性檢查：確保 dropdownData 和其子屬性存在
    if (!dropdownData || !dropdownData.branchCodeList || !dropdownData.ouList) {
      // eslint-disable-next-line no-console
      console.warn('[IAMNC2040S01] dropdownData 未初始化，無法設置分區和單位名稱');
      // 直接設置基本資料，跳過名稱查找
      formData.submitBranchCode = payload.submitBranchCode || '';
      formData.submitOuId = payload.submitOuId || '';
      formData.submitBranchName = payload.submitBranchName || '';
      formData.submitOuName = payload.submitOuName || '';
    } else {
      // 從 branchCodeList 取得申請人原屬分區別對應的中文名稱
      const usrBranchCodeData = dropdownData.branchCodeList.filter(
        (e) => e.value === payload.submitBranchCode
      );
      if (usrBranchCodeData.length > 0) {
        const branchName = usrBranchCodeData[0].label.split('-')[1];
        formData.submitBranchName = branchName;
      } else {
        formData.submitBranchName = payload.submitBranchName || '';
      }

      // 從 ouList 取得申請人原隸屬單位對應的中文名稱
      const usrOuData = dropdownData.ouList.filter((e) => e.value === payload.submitOuId);
      if (usrOuData.length > 0) {
        formData.submitOuName = usrOuData[0].ouName;
      } else {
        formData.submitOuName = payload.submitOuName || '';
      }
    }
    formData.applyType = payload.applyType;
    formData.applyDate = payload.applyDate;
    formData.applyNo = payload.applyNo;
    formData.approvalDate = payload.decideDate;
    formData.flowStatus = `${payload.reviewStatus} ${payload.reviewStatusName}`;
    formData.accountStartDate = payload.sDate;
    formData.accountEndDate = payload.eDate;
    formData.thisReviewOrder = payload.reviewStatus;
    formData.thisReviewOrderName = payload.reviewStatusName;
    formData.thisFlowOrder = payload.reviewStatus;
    formData.thisFlowOrderName = payload.reviewStatusName;
    formData.submitBranchCode = payload.submitBranchCode;
    formData.submitterId = payload.submitUserId;
    formData.submitterName = payload.submitUserName;
    formData.submitOuId = payload.submitOuId;
    formData.selOuID = payload.submitOuId;
    formData.applyDesc = payload.applyDesc;
    formData.accountEnabled = payload.idEnable;
    formData.selectedList = [];
    // 取得已選取使用者列表
    await getSelectedUserList();

    // 清空按鈕覆蓋狀態
    Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

    // 判斷是否來自列表頁面
    const isFromListPage = raw.selectedApplyData && raw.isFromListPage;

    // 按鈕控制邏輯
    if (isFromListPage) {
      // 1. 從列表頁進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (payload.reviewStatus !== 'A1') {
        // 2. 從列表頁 + flowStatus !== 'A1' - 回前畫面啟用, 刪除禁用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = true;
      } else {
        // 3. 從列表頁 + flowStatus == 'A1' - 兩者都啟用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = false;
      }
    } else {
      // 4. 直接輸入進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (payload.reviewStatus !== 'A1') {
        // 5. 直接輸入 + flowStatus !== 'A1' - 兩者都禁用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = true;
      } else {
        // 6. 直接輸入 + flowStatus == 'A1' - 回前畫面禁用, 刪除啟用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = false;
      }
    }

    accountValidPickerKey.value++;
  } catch (error) {
    console.error('[IAMNC2040S01] handleSelectQuery error:', error);
  }
};

// ======== 表單欄位驗證 ========

const validationErrors = reactive({
  applyDesc: '',
  selectedList: '',
  accountStartDate: '',
  accountEndDate: ''
});

const validateField = (field) => {
  switch (field) {
    case 'applyDesc':
      if (!formData.applyDesc || formData.applyDesc.trim() === '') {
        validationErrors.applyDesc = '申請原因說明不可空白！';
      } else {
        validationErrors.applyDesc = '';
      }
      break;

    case 'selectedList':
      if (!formData.selectedList || formData.selectedList.length === 0) {
        validationErrors.selectedList = '「已選取使用者」無任何申請項目';
      } else {
        validationErrors.selectedList = '';
      }
      break;

    case 'accountStartDate':
      if (!formData.accountStartDate) {
        validationErrors.accountStartDate = '帳號有效日期起日不可空白！';
      } else {
        validationErrors.accountStartDate = '';
      }
      break;

    case 'accountEndDate':
      if (!formData.accountEndDate) {
        validationErrors.accountEndDate = '帳號有效日期迄日不可空白！';
      } else {
        const cmp = compareRocDate(formData.accountStartDate, formData.accountEndDate);
        if (cmp > 0) {
          validationErrors.accountEndDate = '帳號有效日期迄日不得早於起始日!';
        } else {
          validationErrors.accountEndDate = '';
        }
      }
      break;
  }
};

const fieldsToValidate = ['applyDesc', 'selectedList', 'accountStartDate', 'accountEndDate'];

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

// ========= 事件 Handler ========
//  新增
const submit = async () => {
  // 表單欄位驗證
  const existError = validateForm();
  if (existError) {
    return;
  }

  await executeWithLoading('cmdIns', async () => {
    const selRolesList = [];
    formData.selectedList.forEach((e) => {
      selRolesList.push(e.value);
    });
    const payload = {
      isNewFlowCase: true,
      formType: 'E',
      applyType: 'A',
      branchCode: formData.submitBranchCode,
      applyDesc: formData.applyDesc,
      systemId: 'IAM',
      multiUserMark: formData.selectedList.length > 1 ? true : false,
      jointReviewMark: false,
      sDate: formData.accountStartDate,
      eDate: formData.accountEndDate,
      applyerOuId: formData.submitOuId,
      applyerId: formData.submitterId,
      selectedUsersId: selRolesList,
      selectedRolesId: [],
      submitterId: formData.submitterId,
      submitBranchCode: formData.submitBranchCode,
      submitOuId: formData.submitOuId,
      submitOrgLevelId: formData.orgLevelId,
      idEnable: formData.accountEnabled === 'Y' ? true : false
    };

    const res = await iamnc2040.SummitPersonnelExtensionOfPeriody(payload);
    if (res.result) {
      alertStore.show('新增成功!', 'success');
      formData.applyNo = res.data.applyNo;
      formData.flowStatus = `${res.data.thisFlowOrder} ${res.data.thisFlowOrderName}`;
      formData.thisReviewOrder = res.data.thisFlowOrder;
      formData.thisReviewOrderName = res.data.thisFlowOrderName;
      formData.thisFlowOrder = res.data.thisFlowOrder;
      formData.thisFlowOrderName = res.data.thisFlowOrderName;
      queryStatus.value = 'HasData';
    }
  });
};

// 刪除
const deleteApplicationByKey = async () => {
  if (formData.applyNo === '' || formData.applyNo === null) {
    alertStore.show('請先選擇要刪除的申請單', 'warning');
    return;
  }

  // ✅ 確認刪除對話框
  const confirmed = window.confirm(
    `確定要刪除申請單「${formData.applyNo}」嗎？\n\n` +
      `申請日期：${formData.applyDate || '未知'}\n` +
      `申請人：${formData.submitterName || '未知'} (${formData.submitterId || '未知'})\n` +
      `申請類型：人員延長使用期限\n\n` +
      `此操作無法復原，請確認！`
  );

  if (!confirmed) {
    return; // 使用者取消刪除
  }

  await executeWithLoading('cmdDel', async () => {
    const res = await iamnc2040.deletePersonnelExtensionOfPeriody(formData.applyNo);
    if (res.result && res) {
      alertStore.show('刪除成功', 'success');

      // 刪除成功後，清除表單
      clear('delete');
    } else {
      const errorMessage = res.message ? res.message : '刪除失敗';
      alertStore.show(errorMessage, 'danger');
    }
  });
};
// 清除
const clear = async (action) => {
  Object.assign(formData, defaultData);
  queryStatus.value = 'Init';

  // 清空按鈕覆蓋狀態
  Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

  // 清空 UserCopyPanel 組件內的搜尋輸入框
  if (userCopyPanelRef.value) {
    userCopyPanelRef.value.clearSearchInput();
  }

  if (action === 'delete') {
    initFormData();
  } else {
    await initFormData();
    alertStore.show('表單已清除', 'success');
  }
};
// 查詢
const query = async (payload) => {
  try {
    const params = {
      branchCode: payload.branchCode,
      applyNo: payload.applyNo,
      ApplySDate: payload.ApplySDay,
      ApplyEDate: payload.ApplyEDay,
      includeDecided: payload.isApproved ? true : false,
      loginUserId: authContext.userId,
      pageIndex: 1,
      pageSize: Pagesize.value
    };

    const res = await iamnc2040.getPersonnelExtensionOfPeriod(params);

    // 檢查 API 回應是否成功
    if (res.result === true) {
      // 查詢成功
      if (res.data != null) {
        const items = res.data.items || [];
        const totalCount = res.data.totalCount || 0;

        // 檢查是否有資料
        if (totalCount === 0 || items.length === 0) {
          // 查無資料 - 顯示提示訊息
          alertStore.show('查無符合條件的資料', 'info');
          return null; // 返回 null，BaseQueryModal 會關閉
        }

        // 如果只有一筆資料，直接回填
        // if (items.length === 1) {
        //   queryStatus.value = 'HasDatum';
        //   Object.assign(formData, defaultData);
        //   handleSelectQuery(items[0]);
        // }

        //  暫存S01上，各個下拉選單資訊到 searchStore
        const ddlData = {
          branchCodeList: branchCodeList.value,
          ouList: ouList.value
        };
        searchStore.setDropdownDataData(ddlData);

        // 有資料 - 返回給 BaseQueryModal 處理
        return {
          data: res.data,
          totalCount,
          params
        };
      } else {
        // res.data 為 null - 查無資料
        alertStore.show('查無符合條件的資料', 'info');
        return null;
      }
    } else {
      // 查詢失敗 - 顯示錯誤訊息
      const errorMessage = getErrorMessage(res, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return null;
    }
  } catch (error) {
    // 異常錯誤
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢過程中發生錯誤');
    alertStore.show(errorMessage, 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC2040S01] query error:', error);
    return null;
  }
};
const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  if (response?.message) {
    return response.message;
  }
  return defaultMessage;
};

// ======== 生命週期 ========
/**
 * 設置 modal callback
 * QueryModal 回填（不跳頁）
 */
const setupModalCallback = () => {
  const owner = 'IAMNC2040S01';
  searchStore.registerModalCallback((data) => {
    handleSelectQuery(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};

const consumeListEvent = () => {
  const event = searchStore.consumePendingEvent();
  if (event) {
    handleSelectQuery(event);
  }
};

onMounted(async () => {
  await initFormData();
  isMounted.value = true;
  setupModalCallback();
});

/**
 * 組件被激活時（keep-alive 恢復）
 * - 處理從 S02 列表頁面帶回的資料（使用 pendingEvent）
 * - 重新註冊 modalCallback
 * - 從同模組的子頁面（S02）回來時不重新初始化
 * - 當只是打開/關閉模態框時不重新初始化
 * - cacheManager 已經處理了模組切換時的快取清除
 */
onActivated(() => {
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  setupModalCallback();

  // 如果還沒有完成首次掛載，跳過（避免與 onMounted 重複執行）
  if (!isMounted.value) {
    return;
  }

  // 檢查是否有 pendingEvent（從 S02 回來）
  const hasPendingEvent = searchStore.hasPendingEvent();

  if (hasPendingEvent) {
    // 從同模組的 S02 回來，只回填資料，不重新初始化
    consumeListEvent();
    return;
  }

  // cacheManager 會在模組切換時清除 systemStore
  // 檢查 branchCodeList 是否為空，判斷是否需要重新初始化
  if (branchCodeList.value.length === 0) {
    initFormData();
  }
});
</script>
<style scoped>
.modal-footer-btns {
  display: flex;
  justify-content: center;
  gap: 0.75rem;
  margin-top: 1rem;
}

.selected-user-row {
  display: flex;
  align-items: center;
  gap: 1rem;
  width: 100%;
}

.required-button-wrap {
  display: inline-flex;
  align-items: center;
  white-space: nowrap;
}

.required-mark {
  color: #dc3545;
  margin-right: 2px;
  font-weight: bold;
}

.selected-user-textarea {
  width: 1000px;
}
</style>
