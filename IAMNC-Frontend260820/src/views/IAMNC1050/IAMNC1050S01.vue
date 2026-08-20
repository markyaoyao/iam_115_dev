<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="txtUserId"> 使用者代號/名稱 </label>
                <div class="inline-flex-group gap-2">
                  <BFormInput
                    id="txtUserId"
                    v-model="formData.userId"
                    maxlength="15"
                    disabled
                    style="width: 180px"
                  />
                  <BFormInput
                    id="txtUserName"
                    v-model="formData.userName"
                    maxlength="100"
                    autocomplete="name"
                    disabled
                    style="width: 180px"
                  />
                  <BButton v-show="controlDisabled.txtUserId" @click="userRoleQuery"
                    >使用者角色查詢</BButton
                  >
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="cboBranchCode"> 業務組別 </label>
                <BaseSelect
                  id="cboBranchCode"
                  v-model="formData.branchCode"
                  :options="branchCodeOptions"
                  disabled
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="cboOuId"> 使用者隸屬組織單位 </label>
                <BaseSelect id="cboOuId" v-model="formData.ouId" :options="ouOptions" disabled />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="printerGroup"> 印表機群組 </label>
                <BaseSelect
                  id="printerGroup"
                  v-model="formData.printerGroup"
                  :options="printerGroupOptions"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="cboUserKind"> 使用者身分別 </label>
                <BaseSelect
                  id="cboUserKind"
                  v-model="formData.userKind"
                  :options="userKindOptions"
                  disabled
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="txtPassword"> 使用者密碼 </label>
                <BButton
                  variant="outline-success"
                  :disabled="controlDisabled.btnPasswordReset || buttonLoading.btnPasswordReset"
                  @click="onResetPassword"
                >
                  <span
                    v-if="buttonLoading.cmdResetPassword"
                    class="spinner-border spinner-border-sm me-1"
                    role="status"
                    aria-hidden="true"
                  />
                  密碼重設
                </BButton>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="idNumber"> 身份證字號 </label>
                <BInputGroup class="d-flex">
                  <BFormInput
                    id="idNumber"
                    maxlength="10"
                    style="width: 120px"
                    :type="!idFieldVisible ? 'password' : 'text'"
                    :value="displayIdNumber"
                    disabled
                  />
                  <BButton style="background: transparent" @click="switchIDNumber">
                    <i
                      :class="`bi bi-${!idFieldVisible ? 'eye' : 'eye-slash'}`"
                      style="color: black"
                    ></i>
                  </BButton>
                </BInputGroup>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="auditLevel">批核層級</label>
                <BaseSelect
                  id="auditLevel"
                  v-model="formData.auditLevel"
                  :options="auditLevelOptions"
                  disabled
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="mgrId"> 主管代碼 </label>
                <BaseSelect id="mgrId" v-model="formData.mgrId" :options="mgrIdOptions" disabled />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="email">使用者電子郵件</label>
                <BFormInput
                  id="email"
                  v-model="formData.email"
                  style="width: 250px"
                  :class="{ 'is-invalid': validationErrors.email }"
                  @blur="validateField('email')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="resignDate">離職日期</label>
                <BaseDatePickerSingle
                  key="resignDate"
                  v-model="formData.resignDate"
                  date-id="resignDate"
                  :show-picker="true"
                  :emit-a-d="false"
                  isDisabled
                  date-title="離職日期"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="lastPawChangeDate">最後密碼變更日期</label>
                <BaseDatePickerSingle
                  key="lastPawChangeDate"
                  v-model="formData.lastPawChangeDate"
                  date-id="lastPawChangeDate"
                  :show-picker="true"
                  :emit-a-d="false"
                  isDisabled
                  date-title="最後密碼變更日期"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label">填表人</label>
                <label>{{ formData.applyUser }}</label>
              </div>
            </div>
          </BaseCol>

          <BaseCol class="px-3">
            <table class="table table-bordered align-middle">
              <thead>
                <tr>
                  <th v-for="column in supTableColumns" :key="column.key" :style="column.style">
                    {{ column.title }}
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="(item, index) in supportBranchCodeOptions"
                  :key="`branch-${index}-${item.value}`"
                >
                  <td style="text-align: center">
                    <BaseSelect
                      :id="`apId${index}`"
                      v-model="item.apId"
                      :options="filteredSystemOptions[index]"
                      menuWidth="300px"
                      disabled
                    />
                  </td>
                  <td style="text-align: center">
                    <BaseSelect
                      :id="`apId${index}`"
                      v-model="item.idLockState"
                      :options="accountLockedOptions"
                      menuWidth="120px"
                      disabled
                    />
                  </td>
                  <td style="text-align: center">
                    <BaseDatePickerStartToEnd
                      :date-start-id="`validSDate${index}`"
                      :date-end-id="`validEDate${index}`"
                      is-start-disabled
                      is-end-disabled
                      :show-picker="true"
                      :emit-a-d="false"
                      date-title="帳號有效期限"
                      date-start-title="帳號有效期限起日"
                      date-end-title="帳號有效期限迄日"
                      :auto-fill-end="false"
                      :custom-start-date="item.validSDate"
                      :custom-end-date="item.validEDate"
                    />
                  </td>
                  <td style="text-align: center">
                    <div class="inline-flex-group">
                      <BaseDatePickerStartToEnd
                        :date-start-id="`wListSDate${index}`"
                        :date-end-id="`wListEDate${index}`"
                        :show-picker="true"
                        :emit-a-d="false"
                        :custom-start-date="item.wListSDate"
                        :custom-end-date="item.wListEDate"
                        is-start-disabled
                        is-end-disabled
                        date-title="使用密碼登入有效期間"
                        date-start-title="使用密碼登入有效期間起日"
                        date-end-title="使用密碼登入有效期間訖日"
                      />
                    </div>
                  </td>
                  <td style="text-align: center">{{ item.lastSuccLogin }}</td>
                </tr>
              </tbody>
            </table>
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
        @update="onUpdate"
        @query="onQuery"
        @back="onBack"
      />
    </div>
  </div>

  <BaseQueryModal
    v-model:visible="isModalVisible"
    :fields="fields"
    :query="searchUsers"
    url="IAMNC1050S02"
    @select="handleQuerySelection"
  />

  <!-- 使用者角色查詢彈窗 -->
  <UserRoleModal
    v-model:visible="roleModalVisible"
    :userId="formData.userId"
    :branchCode="formData.branchCode"
    :title="'使用者角色權限查詢'"
  />
</template>

<script setup>
defineOptions({
  name: 'IAMNC1050S01'
});
import { ref, reactive, onMounted, onActivated, computed } from 'vue';
import { iamnc1050, iamnc1010 } from '../../api/modules/request';

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';

// Stores
import { useAlertStore } from '@/stores/alertStore';
import { useSearchStore } from '@/stores/searchStore';

// Auth Context
import { authContext } from '@/stores/auth';

// Import system store
import { useSystemStore } from '@/stores/systemStore';

// Import BaseDatePickerSingle component
import BaseDatePickerSingle from '@/components/common/DatePicker/BaseDatePickerSingle.vue';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';

// 查詢彈窗
import { fieldMap } from '../../config/fieldMap.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';
import BaseQueryModal from '../../components/common/Modal/BaseQueryModal.vue';
import UserRoleModal from '@/components/common/Modal/UserRoleModal.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// ✅ 使用 reactive 而非 computed，避免解包問題
// reactive 物件可以直接傳遞給 BaseQueryModal
const dynamicOptions = reactive({
  systemId: [],
  branchCode: [],
  ouId: [],
  userKind: [],
  userKincboPrinterGroupd: []
});

// ✅ 使用 useQueryModalConfig 管理查詢彈窗
const { fields, isModalVisible, openModal } = useQueryModalConfig(
  fieldMap,
  'IAMNC1050S01',
  dynamicOptions
);

const branchCodeOptions = ref([]); // 業務組別
const supportBranchCodeOptions = ref([
  {
    apId: '',
    idEnable: 'N',
    idLockState: 'N',
    validSDate: '',
    validEDate: '',
    wListMark: 'N',
    wListSDate: '',
    wListEDate: '',
    lastSuccLogin: '',
    applyUser: ''
  }
]);

// Table區塊
const userKindOptions = ref([]); // 使用者身份別
const printerGroupOptions = ref([]); // 印表機群組
const ouOptions = ref([]); // 使用者隸屬組織單位
const auditLevelOptions = ref([]); // 批核層級
const mgrIdOptions = ref([]); // 主管代碼
const systemOptions = ref([]); // 應用系統
const accountLockedOptions = [
  {
    value: 'Y',
    label: '已鎖定'
  },
  {
    value: 'N',
    label: '未鎖定'
  }
];

const roleModalVisible = ref(false);
const idFieldVisible = ref(false);
// ✅ 標記變數：是否為首次進入
const isFirstActivation = ref(false);

// Stores
const systemStore = useSystemStore();
const alertStore = useAlertStore();
const searchStore = useSearchStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1050);
// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1050
);

// 表格欄位定義 - 對應支援其他分區別
const supTableColumns = [
  {
    key: 'branchCode',
    title: '應用系統',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'accountLocked',
    title: '帳號鎖定狀態',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'accountPeriod',
    title: '帳號有效期限',
    style: { width: '30%', textAlign: 'center' }
  },
  {
    key: 'pwdLoginPeriod',
    title: '使用密碼登入有效期間',
    style: { width: '30%', textAlign: 'center' }
  },
  {
    key: 'note',
    title: '最近一次登入時間',
    style: { width: '15%', textAlign: 'center' }
  }
];

// 系統參數（從 API 取得）
const systemParameters = ref({
  ID_MIN_LEN: 6 // 使用者代號最小長度，預設值 6，實際值從 API 取得
});

const defaultData = {
  // 基本資料
  branchCode: authContext.branchCode, // cboBranchCode - 業務組別
  userId: '', // txtUserId - 使用者代號
  userName: '', // txtUserName - 使用者名稱
  userKind: '9', // cboUserKind - 使用者身分別 (預設"9")
  txtUser: '',
  applyUser: '',
  ouId: '', // cboOuId - 使用者隸屬組織單位
  mgrId: '', // txtMgrId - 主管代碼
  email: '', // txtEmail - 使用者E-mail
  idNumber: '', // 身分證字號
  auditLevel: '', // 批核層級
  resignDate: '', // 離職日期
  lastPawChangeDate: '',
  printerGroup: '' // 印表機群組
};

const defaultForm = {
  accountValidDate: (() => {
    // 預設今天（ROC 民國年格式）
    const today = new Date();
    const taiwanYear = today.getFullYear() - 1911;
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');
    return `${String(taiwanYear).padStart(3, '0')}/${month}/${day}`;
  })(),
  branchCode: authContext.branchCode,
  isAccountEnabled: '',
  mgrId: '',
  ouId: authContext.ouId,
  userId: authContext.userId,
  userKind: '',
  userName: authContext.userName
};

const formData = reactive({ ...defaultData });

// ✅ 使用 computed 為每個索引建立過濾後的選項
const filteredSystemOptions = computed(() => {
  return supportBranchCodeOptions.value.map((item, currentIndex) => {
    // 取得所有其他行已選取的 apId（排除當前行）
    const selectedApIds = supportBranchCodeOptions.value
      .map((opt, index) => (index !== currentIndex ? opt.apId : null))
      .filter((apId) => apId && apId !== '');

    // 過濾出可用的選項
    return systemOptions.value.filter((option) => {
      return !selectedApIds.includes(option.value) || option.value === item.apId;
    });
  });
});

// ----- 取得印表機群組清單 -----
const getPrinterGroupList = async (branchCode) => {
  try {
    const response = await iamnc1050.getPrinterGroupList(branchCode);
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
const getSupervisorList = async (branchCode, ouId) => {
  const queryParams = {
    branchCode,
    ouId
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

// 載入系統清單
const loadSystemOptions = (systemList) => {
  if (!systemList) {
    return false;
  }

  systemOptions.value = systemList.map((item) => ({
    value: item.systemId,
    label: `${item.systemId} - ${item.systemName}`
  }));
  return true;
};

// 設定按鈕權限
const userRoleQuery = () => {
  // 打開按鈕權限設定彈窗
  roleModalVisible.value = true;
};

const createApiParams = (data, type = 'insert', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams // Auth 等通用參數
  };

  switch (type) {
    case 'query':
      return {
        ...commonParams,
        branchCode: data.branchCode || authContext.branchCode || null,
        apId: null,
        userId: data.userId || null,
        userName: data.userName || null,
        userKind: data.userKind || null,
        ouId: data.ouId || null,
        mgrId: data.mgrId || null,
        idEnable: data.idEnable || null, // Y=啟用, N=停用, 空白=全部
        validEDate: data.validEDate || '', // 帳號有效日期
        pageIndex: data.pageIndex || '1',
        pageSize: data.pageSize || '20'
      };

    case 'insert':
    case 'update': {
      return {
        ...commonParams,
        branchCode: data.branchCode,
        userId: data.userId,
        userName: data.userName,
        userKind: data.userKind,
        ouId: data.ouId,
        mgrId: data.mgrId || null,
        userEmail: data.email || null,
        whiteListMark: data.whiteList,
        printerGroup: data.printerGroup,
        prsnId: data.idNumber || '',
        approLevel: data.auditLevel || '',
        userAppList: supportBranchCodeOptions.value,
        leaveDate: data.resignDate
      };
    }

    default:
      return {
        ...commonParams,
        ...data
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

// 表單驗證狀態
const validationErrors = reactive({
  branchCode: false,
  userId: false,
  userName: false,
  userKind: false,
  ouId: false,
  mgrId: false,
  supportBranchCode: {}, // Table區塊動態資料驗證
  email: false,
  idNumber: false
});

// 系統建立資訊(建立與異動日期&人員)
const defaultSystemInfo = {
  createUserId: '',
  createDate: '',
  modifyUserId: '',
  modifyDate: ''
};

const systemInfo = reactive({ ...defaultSystemInfo });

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

// 驗證函數
const validateField = (fieldName, index = null) => {
  console.log('========================================');
  console.log('🔍 [validateField] 驗證欄位');
  console.log('========================================');
  console.log('fieldName:', fieldName);
  console.log('index:', index);

  if (index === null) {
    switch (fieldName) {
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
            alertStore.show('電子郵件地址格式錯誤', 'warning');
          } else {
            validationErrors.email = false;
          }
        } else {
          validationErrors.email = false;
        }
        break;
      case 'idNumber':
        if (formData.idNumber !== '') {
          // 1. 格式檢查：第一碼為英文，後9碼為數字
          const pattern = /^[A-Z][0-9]{9}$/;
          if (!pattern.test(formData.idNumber)) {
            validationErrors.idNumber = true;
            alertStore.show('身分證格式錯誤', 'warning');
          }

          // 2. 檢查碼驗證
          // 英文字母對應數字（A=10, B=11, ..., Z=33）
          const letterValue = {
            A: 10,
            B: 11,
            C: 12,
            D: 13,
            E: 14,
            F: 15,
            G: 16,
            H: 17,
            I: 34,
            J: 18,
            K: 19,
            L: 20,
            M: 21,
            N: 22,
            O: 35,
            P: 23,
            Q: 24,
            R: 25,
            S: 26,
            T: 27,
            U: 28,
            V: 29,
            W: 32,
            X: 30,
            Y: 31,
            Z: 33
          };

          const firstLetter = formData.idNumber.charAt(0);
          const letterNum = letterValue[firstLetter];

          if (!letterNum) {
            return false;
          }

          // 將英文字母轉換為兩位數字
          const firstDigit = Math.floor(letterNum / 10);
          const secondDigit = letterNum % 10;

          // 計算檢查碼
          const digits = [firstDigit, secondDigit];
          for (let i = 1; i < 10; i++) {
            digits.push(parseInt(formData.idNumber.charAt(i)));
          }

          // 權重：1, 9, 8, 7, 6, 5, 4, 3, 2, 1, 1
          const weights = [1, 9, 8, 7, 6, 5, 4, 3, 2, 1, 1];
          let sum = 0;

          for (let i = 0; i < digits.length; i++) {
            sum += digits[i] * weights[i];
          }

          // 檢查碼：(10 - (sum % 10)) % 10
          if (sum % 10 !== 0) {
            validationErrors.idNumber = true;
            alertStore.show('身分證格式錯誤', 'warning');
          } else {
            validationErrors.idNumber = false;
          }
        } else {
          validationErrors.idNumber = false;
        }
        break;
    }
  }
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  // 清除一般欄位
  Object.keys(validationErrors).forEach((key) => {
    if (key !== 'supportBranchCode') {
      validationErrors[key] = false;
    }
  });

  // 清除動態陣列驗證狀態
  validationErrors.supportBranchCode = {};
};

// 身分證欄位明隱碼切換
const switchIDNumber = () => {
  idFieldVisible.value = !idFieldVisible.value;
};

// 身分證欄位顯示邏輯
const displayIdNumber = computed(() => {
  const visiblePart = formData.idNumber.slice(0, -4); // 前面的部分
  const maskedPart = '****'; // 遮罩後四碼

  if (idFieldVisible.value && formData.idNumber !== '') {
    return visiblePart + maskedPart;
  } else {
    return formData.idNumber;
  }
});

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1050S01';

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

// 監聽從 S02 返回時的選中資料，以及 BaseQueryModal 的單筆查詢結果
const isListenerRegistered = ref(false); // 防止重複註冊監聽器

const registerSelectItemListener = () => {
  // ⚠️ 已棄用：改用 setupModalCallback
  // 為了向後兼容暫時保留，但建議使用 setupModalCallback
  setupModalCallback();
};

// 初始化資料載入
const initializeData = async () => {
  loadingStore.show('正在初始化頁面資料...');
  try {
    // 呼叫 getInitData API 取得所有初始化資料
    const response = await iamnc1050.getInitData();

    if (response.result && response.data) {
      const initData = response.data;
      const loadedItems = [];
      const failedItems = [];

      // 0. 載入系統參數
      if (initData.idMinLen != null) {
        systemParameters.value.ID_MIN_LEN = initData.idMinLen;
      }

      // 1. 載入業務組別下拉選單（排除 value = "A"）
      if (initData.branchCodeList && Array.isArray(initData.branchCodeList)) {
        branchCodeOptions.value = initData.branchCodeList
          .filter((item) => item.value !== 'A') // 排除 value = "A" 的項目
          .map((item) => ({
            value: item.value,
            label: `${item.value}-${item.label}`
          }));

        dynamicOptions.branchCode = branchCodeOptions.value;
        loadedItems.push(`業務組別選項 (${branchCodeOptions.value.length} 筆)`);
      } else {
        branchCodeOptions.value = [];
      }

      // 2. 載入使用者身分別下拉選單
      if (initData.userKindList && Array.isArray(initData.userKindList)) {
        userKindOptions.value = initData.userKindList.map((item) => ({
          value: item.value,
          label: `${item.value}-${item.label}`
        }));

        dynamicOptions.userKind = userKindOptions.value;
        loadedItems.push(`使用者身分別選項 (${userKindOptions.value.length} 筆)`);
      } else {
        userKindOptions.value = [];
      }

      // 3.載入組織單位下拉選單
      // 格式化並在前面加入空白選項
      if (initData.organizationList && Array.isArray(initData.organizationList)) {
        const formattedFlags = initData.organizationList.map((item) => ({
          value: item.value,
          label: `${item.value}-${item.label}`
        }));
        ouOptions.value = [{ value: '', label: '' }, ...formattedFlags];

        dynamicOptions.ouId = ouOptions.value;
      } else {
        ouOptions.value = [];
      }

      auditLevelOptions.value = [
        { value: '70', label: '70 - 承辦' },
        { value: '60', label: '60 - 承辦' },
        { value: '61', label: '61 - 視察' },
        { value: '51', label: '51 - 科長' },
        { value: '41', label: '41 - 專委,高分,副組長' },
        { value: '31', label: '31 - 組長' }
      ];

      // 顯示載入結果訊息
      if (failedItems.length === 0) {
        // 將資料存入 system store，供其他頁面使用
        systemStore.setBranchCodeOptions(branchCodeOptions.value);
        systemStore.setUserKindOptions(userKindOptions.value);
        systemStore.setOrganizationOptions(ouOptions.value);
      }
    } else {
      // 如果 API 失敗，顯示錯誤訊息
      const errorMessage = response.message || '載入初始化資料失敗';
      alertStore.show(errorMessage, 'danger');

      // 設定預設值
      branchCodeOptions.value = [];
      userKindOptions.value = [];
      ouOptions.value = [];
    }
  } catch (error) {
    // 錯誤處理
    alertStore.show(`初始化資料載入失敗: ${error.message || '未知錯誤'}`, 'danger');

    // 設定預設值
    systemParameters.value.ID_MIN_LEN = 6;

    branchCodeOptions.value = [];
    userKindOptions.value = [];
    ouOptions.value = [];
  } finally {
    loadingStore.hide();
  }
};

// ========== CRUD 函式實作 ==========

// 密碼重設
const onResetPassword = () =>
  executeWithLoading('cmdResetPassword', async () => {
    // 檢查是否已查詢資料
    if (!formData.userId || !formData.branchCode) {
      alertStore.show('請先查詢要重設密碼的使用者資料', 'warning');
      return;
    }

    try {
      const query = {
        branchCode: formData.branchCode,
        userId: formData.userId,
        userKind: formData.userKind,
        isIdEnabled: formData.idEnabled || true
      };

      const response = await iamnc1050.resetPassword(query);
      if (response.result) {
        alertStore.show('密碼重設成功', 'success');
        // 重設成功後，設定下次登入需變更密碼
        formData.changePassword = true;
        // 重新取得使用者資料
        await searchUsers(formData, true);
      } else {
        const errorMessage = getErrorMessage(response, '密碼重設失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '密碼重設過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '密碼重設過程中發生錯誤', 'danger');
      }
    }
  });

// 更正使用者
const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    const updateParams = createApiParams(formData, 'update', {
      txtUser: formData.txtUser
    });

    try {
      const response = await iamnc1050.updateUser(formData.userId, updateParams);
      if (response.result) {
        alertStore.show('更正成功', 'success');
        queryStatus.value = 'HasDatum';
        reloadModifierInfo();
      } else {
        const errorMessage = getErrorMessage(response, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '更正過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '更正過程中發生錯誤', 'danger');
      }
    }
  });

// 處理查詢結果（單筆或列表點選）
/**
 * 處理從 Store 取得的選中資料
 * 統一透過 handleQuerySelection 處理所有選中的資料
 * 支援來源：
 * 1. BaseQueryModal 的單筆查詢結果（資料直接是使用者物件）
 * 2. S02 列表頁面的項目選擇（資料包在 selectedUserData 中）
 */
const handleQuerySelection = async (raw) => {
  try {
    // eslint-disable-next-line no-console
    console.debug('[IAMNC1050S01] handleQuerySelection - 開始處理', raw);

    if (!raw) {
      return;
    }

    let payload = null;

    // --- 1. S02 / S02List 回來 ---
    if (raw.selectedUserData && raw.isFromListPage) {
      payload = raw.selectedUserData;
    }
    // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
    else if (raw.data?.items?.length > 0) {
      payload = raw.data.items[0];
    }
    // --- 3. QueryModal 單筆資料直接回傳 (兼容性) ---
    else if (raw.userId || raw.branchCode) {
      payload = raw;
    }

    if (!payload) {
      alertStore.show('找不到可用的資料格式', 'danger');
      return;
    }

    // 取得主管代碼清單
    getSupervisorList(payload.branchCode, '');

    // 取得印表機群組清單
    await getPrinterGroupList(authContext.branchCode);

    // 將資料填入表單
    Object.assign(formData, {
      systemId: payload.systemId || '',
      email: payload.userEmail || '',
      branchCode: payload.branchCode || '',
      userKind: payload.userKind || '',
      ouId: payload.ouId || '',
      mgrId: payload.mgrId || '',
      userId: payload.userId || '',
      userName: payload.userName || '',
      txtUser: payload.txtUser || '',
      printerGroup: payload.printerGroup || '',
      idNumber: payload.prsnId || '',
      auditLevel: payload.approLevel || '',
      resignDate: payload.leaveDate || '',
      lastPawChangeDate: payload.lastChanPswd || '',
      applyUser: payload.applyUser || ''
    });

    systemInfo.createUserId = payload.createUser ?? '';
    systemInfo.createDate = payload.createDate ?? '';

    systemInfo.modifyUserId = payload.txtUser ?? '';
    systemInfo.modifyDate = payload.txtDate ?? '';

    supportBranchCodeOptions.value = payload.userAppList || [];

    // 印表機群組新增空白選項
    printerGroupOptions.value.unshift({ value: '', label: '' });

    clearValidationErrors();
    queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
    alertStore.show('資料已載入', 'success');
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1050S01] handleQuerySelection error', error);
    alertStore.show('處理查詢結果時發生錯誤', 'danger');
  }
};

const onQuery = () =>
  executeWithLoading(
    'cmdQry',
    async () => {
      // 1. 強制重置監聽器註冊狀態
      isListenerRegistered.value = false;
      // 2. 清空 store 的 selectedItem，避免 callback 立即觸發
      searchStore.selectedItem = null;
      // 3. 註冊監聽器
      registerSelectItemListener();
      // 打開查詢彈窗
      await new Promise((resolve) => setTimeout(resolve, 100));
      openModal();
    },
    50
  );

// 查詢使用者申請單
const searchUsers = async (form, autoFill = false) => {
  console.log('========================================');
  console.log('🔍 [searchUsers] 查詢使用者');
  console.log('========================================');
  console.log('查詢條件:', form);
  console.log('是否自動回填:', autoFill);
  loadingStore.show('使用者資料載入中...');
  try {
    const params = createApiParams(
      {
        ...form,
        userName: autoFill ? '' : form.userName,
        validEDate: form.accountValidDate,
        pageIndex: form.pageIndex || '1',
        pageSize: form.pageSize || '20',
        idEnable: form.isAccountEnabled
      },
      'query'
    );

    console.log('API 參數:', params);

    const response = await iamnc1050.searchUsers(params);
    console.log('response', response);

    if (response.result && response.data) {
      // ✅ 如果開啟自動回填且只有一筆資料，自動回填到表單
      if (autoFill && response.data.items && response.data.items.length === 1) {
        console.log('✅ 單筆資料，自動回填到表單');

        handleQuerySelection({
          data: {
            items: response.data.items
          },
          isFromListPage: false
        });
      }

      return { data: response.data, params };
    } else if (response.data == null) {
      alertStore.show(response.message || '查無資料', 'warning');
      return null;
    } else {
      const errorMessage = getErrorMessage(response, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return null;
    }
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');

    alertStore.show(errorMessage, 'danger');
    return null;
  } finally {
    loadingStore.hide();
  }
};

// 回前畫面
const onBack = () =>
  executeWithLoading('cmdBack', async () => {
    window.history.back();
  });

// 查詢應用系統清單
const systemListQuery = async () => {
  const params = {
    pageIndex: 1,
    pageSize: 200
  };

  try {
    const response = await iamnc1010.query(params);
    loadSystemOptions(response.data.items);
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return null;
  }
};

// 組件掛載時初始化資料
onMounted(async () => {
  try {
    // 1. 初始化表單（載入選項資料等）
    await initializeData();

    // 2. 註冊 modalCallback
    setupModalCallback();

    // 3. 取得應用系統下拉清單
    systemListQuery();

    reloadCreatorInfo();

    // 4. 查詢使用者(含取得主管代碼清單&印表機群組清單)
    await searchUsers(defaultForm, true);
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1050S01] onMounted - 初始化失敗', error);
    alertStore.show('頁面初始化失敗', 'danger');
  }
});

// keep-alive 恢復時執行
onActivated(() => {
  // ✅ 如果是首次載入，跳過（因為 onMounted 已經執行過初始化）
  if (!isFirstActivation.value) {
    console.log('✅ 首次激活，跳過初始化邏輯');
    isFirstActivation.value = true; // 標記為已激活過
    return;
  }

  const historyState = window.history.state;

  // 判斷回填時是透過router.push或者是window.history.back進入
  if (historyState && historyState.isRouterPush) {
    console.log('透過router.push');

    // ✅ 每次激活時都重新註冊 modalCallback，確保回調函數可用
    setupModalCallback();

    // 檢查是否有待處理的事件（從 S02 回來的資料）
    const hasPendingEvent = searchStore.hasPendingEvent();

    if (hasPendingEvent) {
      // 如果有 pendingEvent，表示是從 S02 回來，消費事件並填充資料
      consumeListEvent();
    }
  } else {
    console.log('透過window.history');

    // 取得預設使用者資料
    searchUsers(defaultForm, true);
  }
});
</script>

<style lang="scss" scoped>
:deep(.btn_input_select_dropdown) {
  min-width: 100px !important;
}
</style>
