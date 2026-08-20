<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair">
                <label class="pair-label is-required" for="branchCode">分區別</label>
                <BaseSelect
                  v-model="formData.branchCode"
                  class="ms-3"
                  :options="branchCodeOptions"
                  :clearable="false"
                  :searchable="false"
                  disabled
                />
              </div> -->
              <div class="form-pair">
                <label class="pair-label is-required" for="applyDateRange">申請日期區間</label
                ><BaseDatePickerStartToEnd
                  class="ms-3"
                  date-start-id="applySDate"
                  date-end-id="applyEDate"
                  :show-picker="true"
                  :emit-a-d="false"
                  date-title="申請日期區間"
                  date-start-title="申請起日"
                  date-end-title="申請訖日"
                  :auto-fill-end="false"
                  :custom-start-date="formData.applySDate"
                  :custom-end-date="formData.applyEDate"
                  @datepicker-start-date="onAccountValidStartDateChange"
                  @datepicker-end-date="onAccountValidEndDateChange"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="formType">申請表單類別</label>
                <BaseSelect
                  v-model="formData.formType"
                  class="ms-3"
                  :options="formTypeOptions"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
            </div>
          </BaseCol>
          <!-- <BaseCol :span="12" class="inline-flex-group">
            <label
              class="pair-label is-required"
              style="width: 12rem; min-width: 12rem"
              for="branchCode"
              >分區別</label
            >
            <BaseSelect
              v-model="formData.branchCode"
              class="ms-3"
              :options="branchCodeOptions"
              :clearable="false"
              :searchable="false"
            />
          </BaseCol> -->
          <!-- <BaseCol :span="12" class="inline-flex-group">
            <label class="pair-label" style="width: 8rem; min-width: 8rem" for="formType"
              >申請表單類別</label
            >
            <BaseSelect
              v-model="formData.formType"
              class="ms-3"
              :options="formTypeOptions"
              :clearable="false"
              :searchable="false"
            />
          </BaseCol> -->
          <!-- <BaseCol :span="8" class="inline-flex-group py-3">
            <label class="pair-label p-0 m-0" for="exmLevel">審查層級別</label>
            <BaseSelect
              v-model="formData.exmLevel"
              class="ms-3 w-auto"
              :options="exmLevelOptions"
              :clearable="false"
              :searchable="false"
            />
          </BaseCol> -->
          <!-- <BaseCol :span="12" class="inline-flex-group py-3">
            <label
              class="pair-label is-required"
              style="width: 12rem; min-width: 12rem"
              for="applyDateRange"
              >申請日期區間</label
            ><BaseDatePickerStartToEnd
              class="ms-3"
              date-start-id="applySDate"
              date-end-id="applyEDate"
              :show-picker="true"
              :emit-a-d="false"
              date-title="申請日期區間"
              date-start-title="申請起日"
              date-end-title="申請訖日"
              :auto-fill-end="false"
              :custom-start-date="formData.applySDate"
              :custom-end-date="formData.applyEDate"
              @datepicker-start-date="onAccountValidStartDateChange"
              @datepicker-end-date="onAccountValidEndDateChange"
            />
          </BaseCol> -->
        </BaseRow>
      </BaseForm>
      <div class="d-flex justify-content-center mt-2">
        <BButton variant="outline-success" @click="query(false)" v-show="allowed('Query')">
          查詢
        </BButton>
        <BButton variant="outline-success" @click="resetForm" v-show="allowed('Clear')">
          清除
        </BButton>
      </div>
    </div>
    <br />
    <BButton variant="outline-success" :disabled="isBatchBtnDisabled" @click="handleBatchReview"
      >批次審查</BButton
    >
    <!-- 使用 DisplayTable 組件實現分頁 -->
    <DisplayTable
      :items="displayedRecords"
      :totalCount="totalCount"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onRefresh="query"
      :onPageChange="handlePageChange"
      :isLoading="isLoading"
      :defaultButtonGroup="false"
    >
      <template #table-header>
        <th v-for="field in tableFields" :key="field.key">
          <input
            type="checkbox"
            :checked="
              (field.label === '同意' ? isAllAgreeChecked : isAllDisAgreeChecked) &&
              pendingReviewRecords.length > 0
            "
            :indeterminate="field.label === '同意' ? isAgreeIndeterminate : isDisAgreeIndeterminate"
            :disabled="pendingReviewRecords.length === 0"
            v-show="field.key === 'checkbox'"
            @change="
              field.label === '同意' ? handleSelectAllAgreeApps() : handleSelectAllDisAgreeApps()
            "
          />
          {{ field.label }}
        </th>
      </template>
      <template #table-row="{ item }">
        <tr>
          <td v-show="tableFields[0].key === 'checkbox'">
            <input
              type="checkbox"
              :checked="item.isAgreeChecked"
              @change="handleAgreeSelect(item.applyNo)"
            />
          </td>
          <td v-show="tableFields[1].key === 'checkbox'">
            <input
              type="checkbox"
              :checked="item.isDisAgreeChecked"
              @change="handleDisAgreeSelect(item.applyNo)"
            />
          </td>
          <td>{{ getRowNumber(item) }}</td>
          <td>{{ formTypeMap[item.formType] || item.formType }}</td>
          <td>{{ item.submitter }}</td>
          <td>{{ item.applyDate }}</td>
          <td>
            <a href="#" @click.prevent="goToReviewPage(item)">{{ item.applyNo }}</a>
          </td>
          <!-- <td>{{ item.multiUserMark ? 'Y' : '' }}</td> -->
          <td></td>
        </tr>
      </template>
    </DisplayTable>
  </div>

  <!-- 是否決行對話框 -->
  <BModal
    id="isApprovedModal"
    ref="isApprovedModal"
    ok-title="決行"
    cancel-title="不決行"
    ok-variant="success"
    cancel-variant="danger"
    size="lg"
    @ok="handleBatchSubmit(filteredCheckedList.value, 'Y')"
    @cancel="handleBatchSubmit(filteredCheckedList.value, 'N')"
  >
    <div class="delete-confirmation">
      <p class="text-muted">是否決行所有同意的表單？</p>
    </div>
  </BModal>

  <!-- 是否離開此頁面 -->
  <BModal
    id="isLeaveModal"
    ref="isLeaveModal"
    ok-title="離開"
    cancel-title="不離開"
    ok-variant="success"
    cancel-variant="danger"
    size="lg"
    @ok="handlePageLeave('ok')"
    @cancel="handlePageLeave('cancel')"
  >
    <template #modal-title>
      <span class="text-warning">⚠️ 批次審查進行中</span>
    </template>

    <div class="leave-confirmation">
      <!-- 批次作業資訊 -->
      <div class="alert alert-warning mb-3">
        <div class="d-flex align-items-center mb-2">
          <div class="spinner-border spinner-border-sm text-warning me-2" role="status">
            <span class="visually-hidden">處理中...</span>
          </div>
          <strong>批次審查作業進行中</strong>
        </div>
        <div class="ms-4">
          <!-- <p class="mb-1">批次單號：{{ batchNoDisplay }}</p> -->
          <p class="mb-1">處理進度：{{ formData.progressPercentage }}%</p>
          <!-- <p class="mb-0 text-muted small">預計剩餘時間：約 {{ estimatedTime }} 秒</p> -->
        </div>
      </div>

      <!-- 警告訊息 -->
      <div class="alert alert-danger mb-3">
        <i class="bi bi-exclamation-triangle-fill me-2"></i>
        <strong>注意事項：</strong>
        <ul class="mb-0 mt-2">
          <li>若現在離開，批次作業將在背景繼續執行</li>
          <li>您將無法即時查看處理結果</li>
          <li>建議等待作業完成後再離開</li>
        </ul>
      </div>

      <!-- 確認訊息 -->
      <p class="text-center mb-0">
        <strong>確定要現在離開此頁面嗎？</strong>
      </p>
    </div>
    <!-- <div class="delete-confirmation">
      <p class="text-muted">您尚有表單在進行批次審理中，請問是否確定離開此頁面</p>
    </div> -->
  </BModal>
</template>
<script setup>
defineOptions({
  name: 'IAMNC3000S01'
});
import { ref, reactive, onMounted, computed, nextTick, onBeforeUnmount } from 'vue';
import { useRouter, onBeforeRouteLeave } from 'vue-router';
import { iamnc3000 } from '../../api/modules/request';
import { useLoadingStore } from '@/stores/loadingStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
import { authContext } from '@/stores/auth';
import { useAlertStore } from '@/stores/alertStore';

const loadingStore = useLoadingStore();
const alertStore = useAlertStore();

// Button權限控制
const { allowed } = usePageButtonPermission();

const tableFields = [
  { key: 'checkbox', label: '同意' },
  { key: 'checkbox', label: '不同意' },
  { key: 'index', label: '項次' },
  { key: 'formType', label: '表單類別' },
  { key: 'submitter', label: '填表人' },
  { key: 'applyDate', label: '申請日期' },
  { key: 'applyNo', label: '申請表單編號' },
  // { key: 'multiUserMark', label: '多人申請' },
  { key: 'countersign', label: '會審註記' }
];

const isIsoLike = (s) => typeof s === 'string' && /^\d{4}[\/-]\d{1,2}[\/-]\d{1,2}$/.test(s);
const isRocLike = (s) => typeof s === 'string' && /^\d{2,3}\/\d{1,2}\/\d{1,2}$/.test(s);

const isoToRoc = (iso) => {
  if (!iso) return '';
  const normalized = iso.replace(/\//g, '-'); // 支援 2025/11/26 或 2025-11-26
  const [y, m, d] = normalized.split('-');
  if (!y || !m || !d) return iso;
  const roc = (parseInt(y, 10) - 1911).toString();
  return `${roc}/${m.padStart(2, '0')}/${d.padStart(2, '0')}`;
};

// 帳號有效期限日期變更事件處理
const onAccountValidStartDateChange = (startDate) => {
  let value = startDate || '';
  if (isIsoLike(value)) {
    value = isoToRoc(value);
  } else if (isRocLike(value)) {
    // 已經是民國年，保留原樣
  } else {
    // 其他格式（例如 yyyyMMdd），視需要處理或保留原樣
  }
  formData.applySDate = value;
  validateField('applySDate');
};

const onAccountValidEndDateChange = (endDate) => {
  let value = endDate || '';
  if (isIsoLike(value)) {
    value = isoToRoc(value);
  } else if (isRocLike(value)) {
    // 已經是民國年，保留原樣
  } else {
    // 其他格式（例如 yyyyMMdd），視需要處理或保留原樣
  }
  formData.applyEDate = value; // ✅ 修正：寫到正確欄位 applyEDate
  validateField('applyEDate');
};

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  // 優先使用 response.message（後端統一格式）
  if (response.message) {
    return response.message;
  }
  return defaultMessage;
};

// 處理單一選取(同意)
const handleAgreeSelect = (applyNo) => {
  // 找到對應的 record 並切換 isChecked
  const record = pendingReviewRecords.value.find((r) => r.applyNo === applyNo);
  if (!record) return;

  record.isDisAgreeChecked = false;
  record.isAgreeChecked = !record.isAgreeChecked;
};

// 處理單一選取(不同意)
const handleDisAgreeSelect = (applyNo) => {
  // 找到對應的 record 並切換 isChecked
  const record = pendingReviewRecords.value.find((r) => r.applyNo === applyNo);
  if (!record) return;

  record.isAgreeChecked = false;
  record.isDisAgreeChecked = !record.isDisAgreeChecked;
};

// 同意全選狀態
const isAllAgreeChecked = computed(() => {
  return pendingReviewRecords.value.every((record) => record.isAgreeChecked === true);
});

// 不同意全選狀態
const isAllDisAgreeChecked = computed(() => {
  return pendingReviewRecords.value.every((record) => record.isDisAgreeChecked === true);
});

// 同意半選狀態(至少有選一個但非全選)
const isAgreeIndeterminate = computed(() => {
  return (
    pendingReviewRecords.value.some((record) => record.isAgreeChecked === true) &&
    !isAllAgreeChecked.value
  );
});

// 不同意半選狀態(至少有選一個但非全選)
const isDisAgreeIndeterminate = computed(() => {
  return (
    pendingReviewRecords.value.some((record) => record.isDisAgreeChecked === true) &&
    !isAllDisAgreeChecked.value
  );
});

// 批次審查按鈕disable狀態
const isBatchBtnDisabled = computed(() => {
  return (
    !isAgreeIndeterminate.value &&
    !isDisAgreeIndeterminate.value &&
    !isAllAgreeChecked.value &&
    !isAllDisAgreeChecked.value
  );
});

// 同意全選 & 取消全選
const handleSelectAllAgreeApps = () => {
  if (isAllAgreeChecked.value) {
    // ✅ 取消全選
    pendingReviewRecords.value.forEach((record) => {
      record.isAgreeChecked = false;
    });
  } else {
    pendingReviewRecords.value.forEach((record) => {
      record.isDisAgreeChecked = false;
    });

    // ✅ 全選
    pendingReviewRecords.value.forEach((record) => {
      record.isAgreeChecked = true;
    });
  }
};

// 不同意全選 & 取消全選
const handleSelectAllDisAgreeApps = () => {
  if (isAllDisAgreeChecked.value) {
    // ✅ 取消全選
    pendingReviewRecords.value.forEach((record) => {
      record.isDisAgreeChecked = false;
    });
  } else {
    pendingReviewRecords.value.forEach((record) => {
      record.isAgreeChecked = false;
    });

    // ✅ 全選
    pendingReviewRecords.value.forEach((record) => {
      record.isDisAgreeChecked = true;
    });
  }
};

// 批次審查
const handleBatchReview = () => {
  // 過濾出同意跟不同意至少有一個為true的清單
  filteredCheckedList.value = pendingReviewRecords.value.filter(
    (item) => item.isAgreeChecked || item.isDisAgreeChecked
  );
  console.log(filteredCheckedList.value);

  // 判斷使用者目前已勾選項目是否都選擇同意
  const isSelectedAreChecked = filteredCheckedList.value.every((item) => item.isAgreeChecked);
  console.log('isSelectedAreChecked', isSelectedAreChecked);

  // 判斷使用者的批核層級是否>51，若為true則僅能做同意跟不同意的操作
  if (formData.approLevel > 51) {
    handleBatchSubmit(filteredCheckedList.value);
  }
  // 若使用者批核層級<=51
  else {
    // 且符合以下條件才顯示決行/不決行跳窗
    if (isSelectedAreChecked || (isAgreeIndeterminate.value && isDisAgreeIndeterminate.value)) {
      isApprovedModal.value.show();
    }
    handleBatchSubmit(filteredCheckedList.value);
  }
};

// 處理批次表單提交
const handleBatchSubmit = async (batchList, execureMark = '') => {
  const params = batchList.map((item) => ({
    applyNo: item.applyNo,
    isApproved: item.isAgreeChecked ? '1' : item.isDisAgreeChecked ? '2' : '',
    execureMark,
    comment: ''
  }));

  console.log('params', params);

  const items = {
    items: params
  };

  try {
    const response = await iamnc3000.submitBatchReviewList(items);
    // 取得批次單號
    const batchNo = response.data.batchId;
    localStorage.setItem('batchNo', batchNo);
    handleBatchListProcess();
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alertStore.show(errorMessage, 'danger');
  }
};

// ✅ 儲存路由守衛的 next 函數
let routeLeaveNext = null;

// 處理是否離開此頁面跳窗事件
const handlePageLeave = (str) => {
  if (str === 'cancel') {
    // ❌ 取消離開
    isLeaveModal.value.hide();

    if (routeLeaveNext) {
      routeLeaveNext(false); // ✅ 阻止路由跳轉
      routeLeaveNext = null;
    }
  } else if (str === 'ok') {
    // ✅ 確認離開
    isLeaveModal.value.hide();

    // ✅ 清除批次作業
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }
    localStorage.removeItem('batchNo');

    if (routeLeaveNext) {
      clearCheckedboxes();
      routeLeaveNext(); // ✅ 允許路由跳轉
      routeLeaveNext = null;
    }
  }
};

// 處理批次call api的timer
let timer = null;

// 處理批次審查結果問詢
const pollingBatchAudit = () => {
  timer = setTimeout(() => handleBatchListProcess(), 3000);
};

// 處理批次表單處理進度查詢
const handleBatchListProcess = async () => {
  const batchNo = localStorage.getItem('batchNo');
  // formData.progressPercentage = 0;

  try {
    const response = await iamnc3000.getBatchReviewListProcessStatus(batchNo);

    if (response.data.progressPercentage === 100) {
      formData.progressPercentage = response.data.progressPercentage;
      const msg = `${response.message}, 成功${response.data.successCount}筆, 失敗${response.data.failedCount}筆`;
      isLeaveModal.value.hide();
      clearTimeout(timer);
      timer = null;
      localStorage.removeItem('batchNo');
      alertStore.show(msg, 'success');
    } else {
      pollingBatchAudit();
      formData.progressPercentage = response.data.progressPercentage;
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '取得進度時發生錯誤');
    alertStore.show(errorMessage, 'danger');
  }
};

// 表單驗證狀態
const validationErrors = reactive({
  branchCode: false,
  userId: false,
  userName: false,
  userKind: false,
  password: false,
  empId: false,
  ouId: false,
  mgrId: false,
  mgrName: false,
  sDate: false,
  eDate: false,
  userDesc: false,
  wListSDate: false,
  wListEDate: false
});

// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    // case 'branchCode':
    //   // 必填：分區別
    //   validationErrors.branchCode = !formData.branchCode || formData.branchCode.trim() === '';
    //   break;
    case 'applySDate':
      // 必填：有效時間起
      validationErrors.applySDate = !formData.applySDate || formData.applySDate === '';
      // 驗證起日 <= 迄日
      if (formData.applySDate && formData.applyEDate && formData.applySDate > formData.applyEDate) {
        validationErrors.applySDate = true;
      }
      break;
    case 'applyEDate':
      // 必填：有效時間迄
      validationErrors.applyEDate = !formData.applyEDate || formData.applyEDate === '';
      // 驗證起日 <= 迄日（迄日 < 起日 才是錯誤）
      if (formData.applySDate && formData.applyEDate && formData.applyEDate < formData.applySDate) {
        validationErrors.applyEDate = true;
      }
      break;
    default:
  }
};

const router = useRouter();

// 根據申請表單編號的第一碼導航到對應的審查頁面
function goToReviewPage(item) {
  const { applyNo } = item;

  if (!applyNo) {
    return;
  }

  // 取申請表單編號的第一個字元
  const firstChar = applyNo.charAt(0);

  // 根據申請表單類別決定要導航的頁面
  // A - (自訂)角色與功能權利對照申請 -> IAMNC3010S01
  // B - 權限申請 -> IAMNC3020S01
  // C - 帳號申請 -> IAMNC3030S01
  // D - 管理組織單位 -> IAMNC3060S01
  // E - 人員延長使用期限 -> IAMNC3050S01
  // F - 複製他人權限 -> IAMNC3060S01

  let routeName = '';

  switch (firstChar) {
    case 'A': // (自訂)角色與功能權利對照申請
      routeName = 'IAMNC3010S01';
      break;
    case 'B': // 權限申請
      routeName = 'IAMNC3020S01';
      break;
    case 'C': // 帳號申請
      routeName = 'IAMNC3030S01';
      break;
    case 'E': // 人員延長使用期限
      routeName = 'IAMNC3050S01';
      break;
    case 'D': // 管理組織單位
    case 'F': // 複製他人權限 帳號申請
      routeName = 'IAMNC3060S01';
      break;
    default:
      routeName = 'IAMNC3020S01'; // 預設導向 3020
  }

  router.push({ name: routeName, query: { applyNo } });
}

const defaultData = {
  branchCode: authContext.branchCode,
  formType: '',
  // exmLevel: '',
  approLevel: '',
  progressPercentage: 0,
  // ⭐ 直接計算申請起日（60天前）
  applySDate: (() => {
    const startDate = new Date();
    startDate.setDate(startDate.getDate() - 60);
    const year = startDate.getFullYear() - 1911;
    const month = String(startDate.getMonth() + 1).padStart(2, '0');
    const day = String(startDate.getDate()).padStart(2, '0');
    return `${String(year).padStart(3, '0')}/${month}/${day}`;
  })(),
  // ⭐ 直接計算申請迄日（今天）
  applyEDate: (() => {
    const today = new Date();
    const year = today.getFullYear() - 1911;
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');
    return `${String(year).padStart(3, '0')}/${month}/${day}`;
  })()
};

const formData = reactive({
  ...defaultData
});

// const branchCodeOptions = ref([]);
const formTypeOptions = ref([]);
// const exmLevelOptions = ref([]);
const isApprovedModal = ref(null);
const isLeaveModal = ref(null);
const filteredCheckedList = ref([]);

// 計算並設定預設日期區間（今天 ~ 60天前，民國年格式）
const setDefaultDateRange = () => {
  const today = new Date();
  const [defaultEndDateIso] = today.toISOString().split('T');
  const startDateObj = new Date(today);
  startDateObj.setDate(today.getDate() - 60);
  const [defaultStartDateIso] = startDateObj.toISOString().split('T');

  const toRoc = (isoDateStr) => {
    const [y, m, d] = isoDateStr.split('-');
    const roc = (parseInt(y, 10) - 1911).toString();
    return `${roc}/${m.padStart(2, '0')}/${d.padStart(2, '0')}`;
  };

  formData.applySDate = toRoc(defaultStartDateIso);
  formData.applyEDate = toRoc(defaultEndDateIso);
};

// 清空已勾選項目
const clearCheckedboxes = () => {
  pendingReviewRecords.value.forEach((record) => {
    record.isAgreeChecked = false;
    record.isDisAgreeChecked = false;
  });
};

onMounted(() => {
  init();
  nextTick(() => {
    query();
  });
});

// 組件實例卸載前觸發
onBeforeUnmount(() => {
  if (timer) {
    clearTimeout(timer);
    timer = null;
  }
});

// 離開當前路由時觸發
onBeforeRouteLeave((to, from, next) => {
  // 批次表單編號
  const batchNo = localStorage.getItem('batchNo');

  // 判斷有無批次表單號碼
  if (batchNo) {
    // ✅ 儲存 next 函數，稍後在 handlePageLeave 中呼叫
    routeLeaveNext = next;

    // ✅ 顯示確認視窗
    isLeaveModal.value.show();
  } else {
    // ✅ 沒有批次作業，直接允許離開
    next();
  }
});

const init = async () => {
  // setDefaultDateRange();
  await getInitData();
};

const getInitData = async () => {
  try {
    const initData = await iamnc3000.getInitData();
    if (initData.result && initData.data && initData) {
      // const exmLevelListData = Array.isArray(initData.data)
      //   ? initData.data
      //   : initData.data.exmLevelList;
      // const branchCodeListData = Array.isArray(initData.data)
      //   ? initData.data
      //   : initData.data.branchCodeList;
      const formTypeListData = Array.isArray(initData.data)
        ? initData.data
        : initData.data.formTypeList;

      // if (
      //   branchCodeListData &&
      //   Array.isArray(branchCodeListData) &&
      //   branchCodeListData.length > 0
      // ) {
      //   // branchCodeOptions.value = branchCodeListData.map((item) => ({
      //   //   value: item.value,
      //   //   label: `${item.value} - ${item.label}`
      //   // }));
      //   branchCodeOptions.value = handleBranchCodeListData(branchCodeListData);
      // }

      // if (exmLevelListData && Array.isArray(exmLevelListData) && exmLevelListData.length > 0) {
      //   exmLevelOptions.value = exmLevelListData.map((item) => ({
      //     value: item.value,
      //     label: `${item.value} - ${item.label}`
      //   }));
      // }

      if (formTypeListData && Array.isArray(formTypeListData) && formTypeListData.length > 0) {
        formTypeOptions.value = formTypeListData
          .filter((item) => item.value !== 'B')
          .map((item) => ({
            value: item.value,
            label: `${item.value} - ${item.label}`
          }));
      }
    }
  } catch {
    // 獲取初始化資料失敗
  }
};

// const handleBranchCodeListData = (branchCodeList) => {
//   if (!branchCodeList || !Array.isArray(branchCodeList)) {
//     return [];
//   }

//   // 使用 Map 處理重複的 value（Map 會自動覆蓋，保留最後一個）
//   const branchMap = new Map();

//   branchCodeList.forEach((item) => {
//     // 排除不需要的項目：局本部、全局
//     if (item.label.includes('局本部') || item.label.includes('全局')) {
//       return;
//     }

//     // 將項目加入 Map（如果 value 重複，會覆蓋前一個）
//     branchMap.set(item.value, {
//       value: item.value,
//       label: `${item.value} - ${item.label}`
//     });
//   });

//   // 轉換 Map 為陣列並返回
//   return Array.from(branchMap.values());
// };

// 建立 code → label 的對照表（表格顯示用）
const formTypeMap = computed(() =>
  formTypeOptions.value.reduce((m, i) => {
    m[i.value] = i.label;
    return m;
  }, {})
);

// const exmLevelMap = computed(() =>
//   exmLevelOptions.value.reduce((m, i) => {
//     m[i.value] = i.label;
//     return m;
//   }, {})
// );

// const branchCodeMap = computed(() =>
//   branchCodeOptions.value.reduce((m, i) => {
//     m[i.value] = i.label;
//     return m;
//   }, {})
// );

const hasQueried = ref(false);
const pendingReviewRecords = ref([]);

// ========================================
// 分頁相關狀態
// ========================================
const pageIndex = ref(1); // 當前頁碼
const pageSize = ref(20); // 每頁顯示筆數（固定 20 筆）
const totalCount = ref(0); // 總筆數
const isLoading = ref(false); // 載入狀態

// 計算當前頁面應顯示的資料
// ⭐ 改用後端分頁：直接顯示 API 回傳的資料，不需要前端切割
const displayedRecords = computed(() => {
  return pendingReviewRecords.value;
});

// 計算項次（考慮分頁）
const getRowNumber = (item) => {
  const indexInCurrentPage = pendingReviewRecords.value.findIndex(
    (r) => r.applyNo === item.applyNo
  );
  // ⭐ 後端分頁：項次 = (當前頁碼 - 1) * 每頁筆數 + 當前頁內的索引 + 1
  return (pageIndex.value - 1) * pageSize.value + indexInCurrentPage + 1;
};

// 處理分頁變更
const handlePageChange = async (page) => {
  pageIndex.value = page;
  await query(true);
};

const query = async (isPageChange = false) => {
  isLoading.value = true;
  loadingStore.show('載入資料中...');

  try {
    // ⭐ 如果不是換頁操作，重置到第一頁
    if (!isPageChange) {
      pageIndex.value = 1;
    }

    // ⭐ 查詢參數包含 pageIndex 和 pageSize
    const params = {
      formType: formData.formType,
      applySDate: formData.applySDate,
      applyEDate: formData.applyEDate,
      branchCode: formData.branchCode,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value
    };
    const response = await iamnc3000.getPendingReviewList(params);

    if (response.result && response.data) {
      // ⭐ 後端分頁：API 回傳格式為 { pageIndex, totalCount, item }
      const { item, totalCount: apiTotalCount } = response.data;

      // 塞isAgreeChecked & isDisAgreeChecked
      const updatedItem = item.map((i) => ({
        ...i,
        isAgreeChecked: false,
        isDisAgreeChecked: false
      }));

      // 設定資料列表
      pendingReviewRecords.value = Array.isArray(updatedItem) ? updatedItem : [];

      // 設定使用者的approLevel
      formData.approLevel = response.data.approLevel;

      // ⭐ 使用後端回傳的總筆數
      totalCount.value = apiTotalCount || 0;

      hasQueried.value = true;
    } else {
      pendingReviewRecords.value = [];
      totalCount.value = 0;
    }
  } catch {
    pendingReviewRecords.value = [];
    totalCount.value = 0;
  } finally {
    isLoading.value = false;
    loadingStore.hide();
  }
};

// 重設按鈕：清除查詢結果，並把 formData 恢復到預設狀態（含日期區間）
const resetForm = async () => {
  formData.branchCode = authContext.branchCode;
  formData.formType = '';
  // formData.exmLevel = '';
  setDefaultDateRange();
  pendingReviewRecords.value = [];
  totalCount.value = 0;
  pageIndex.value = 1;
};
</script>
<style lang="scss" scoped>
/*=============================*
 * Responsive Override
 *=============================*/

@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }

  .form-grid__row {
    grid-template-columns: 1fr;
    text-align: left;
  }

  .form-grid__label {
    text-align: left;
    width: auto;
    min-width: auto;
  }
}
</style>
