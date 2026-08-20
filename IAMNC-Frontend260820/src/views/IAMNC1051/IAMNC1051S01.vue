<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{
                    'form-grid__label--error': validationErrors.userId || validationErrors.userName
                  }"
                  for="txtUserId"
                >
                  使用者代號/名稱
                </label>
                <div class="inline-flex-group gap-2">
                  <!-- :disabled="controlDisabled.txtUserId" -->
                  <BFormInput
                    id="txtUserId"
                    :value="formData.userId"
                    maxlength="15"
                    :class="{ 'is-invalid': validationErrors.userId }"
                    required
                    disabled
                    style="width: 180px"
                    @input="formData.userId = $event.target.value.toUpperCase()"
                    @blur="onUserIdBlur"
                  />
                  <BFormInput
                    id="txtUserName"
                    v-model="formData.userName"
                    maxlength="100"
                    autocomplete="name"
                    :class="{ 'is-invalid': validationErrors.userName }"
                    required
                    disabled
                    style="width: 180px"
                    @blur="validateField('userName')"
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
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.branchCode }"
                  for="cboBranchCode"
                >
                  業務組別
                </label>
                <BaseSelect
                  id="cboBranchCode"
                  v-model="formData.branchCode"
                  disabled
                  :options="branchCodeOptions"
                  :class="{ 'is-invalid': validationErrors.branchCode }"
                  @blur="validateField('branchCode')"
                />
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.ouId }"
                  for="cboOuId"
                >
                  使用者隸屬組織單位
                </label>
                <BaseSelect
                  id="cboOuId"
                  v-model="formData.ouId"
                  disabled
                  :options="ouOptions"
                  :class="{ 'is-invalid': validationErrors.ouId }"
                  @blur="validateField('ouId')"
                />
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
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.userKind }"
                  for="cboUserKind"
                >
                  使用者身分別
                </label>
                <!-- :disabled="controlDisabled.txtUserId && isUserKindDisable" -->
                <BaseSelect
                  id="cboUserKind"
                  v-model="formData.userKind"
                  disabled
                  :options="userKindOptions"
                  :class="{ 'is-invalid': validationErrors.userKind }"
                  @blur="validateField('userKind')"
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
                    disabled
                    maxlength="10"
                    style="width: 120px"
                    :type="!idFieldVisible ? 'password' : 'text'"
                    :class="{ 'is-invalid': validationErrors.idNumber }"
                    :value="displayIdNumber"
                    @input="idInputChange($event)"
                    @blur="validateField('idNumber')"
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
                  disabled
                  :options="auditLevelOptions"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="mgrId"> 主管代碼 </label>
                <BaseSelect id="mgrId" v-model="formData.mgrId" disabled :options="mgrIdOptions" />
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
                  :disabled="controlDisabled.email"
                  @blur="validateField('email')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="resignDate">離職日期</label>
                <BaseDatePickerSingle
                  ref="datePickerRef"
                  key="resignDate"
                  date-id="resignDate"
                  isDisabled
                  :model-value="formData.resignDate"
                  :custom-default-date="formData.resignDate"
                  :show-picker="true"
                  :emit-a-d="false"
                  date-title="離職日期"
                  @datepicker-date="onResignDateChange"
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
            <!-- <BButton class="mb-2" variant="outline-success" @click="addApplication">
              新增應用系統
            </BButton> -->
            <table class="table table-bordered align-middle">
              <thead>
                <tr>
                  <th v-for="column in supTableColumns" :key="column.key" :style="column.style">
                    <span v-show="column.required" style="color: red">*</span>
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
                      menuWidth="280px"
                      disabled
                    />
                  </td>
                  <td style="text-align: center">
                    <BaseSelect
                      :id="`apId${index}`"
                      v-model="item.idLockState"
                      :options="accountLockedOptions"
                      menuWidth="120px"
                    />
                  </td>
                  <td style="text-align: center">
                    <BaseDatePickerStartToEnd
                      :date-start-id="`validSDate${index}`"
                      :date-end-id="`validEDate${index}`"
                      :is-start-disabled="controlDisabled.txtSDate"
                      :is-end-disabled="controlDisabled.txtEDate"
                      :show-picker="true"
                      :emit-a-d="false"
                      date-title="帳號有效期限"
                      date-start-title="帳號有效期限起日"
                      date-end-title="帳號有效期限迄日"
                      :auto-fill-end="false"
                      :custom-start-date="item.validSDate"
                      :custom-end-date="item.validEDate"
                      :validate-end-date-not-before-today="true"
                      @datepicker-start-date="
                        (startDate) => onAccountValidStartDateChange(startDate, index)
                      "
                      @datepicker-end-date="
                        (endDate) => onAccountValidEndDateChange(endDate, index)
                      "
                    />
                  </td>
                  <td style="text-align: center">
                    <div class="inline-flex-group">
                      <BFormCheckbox
                        :id="`whiteList${index}`"
                        :modelValue="item.wListMark === 'Y'"
                        @update:modelValue="onPasswordLoginStatusChange(index)"
                      />
                      <BaseDatePickerStartToEnd
                        :date-start-id="`wListSDate${index}`"
                        :date-end-id="`wListEDate${index}`"
                        :show-picker="true"
                        :emit-a-d="false"
                        :custom-start-date="item.wListSDate"
                        :custom-end-date="item.wListEDate"
                        :is-start-disabled="item.wListMark === 'N'"
                        :is-end-disabled="item.wListMark === 'N'"
                        date-title="使用密碼登入有效期間"
                        date-start-title="使用密碼登入有效期間起日"
                        date-end-title="使用密碼登入有效期間訖日"
                        @datepicker-start-date="
                          (startDate) => handlePasswordLoginStartDateChange(startDate, index)
                        "
                        @datepicker-end-date="
                          (endDate) => handlePasswordLoginEndDateChange(endDate, index)
                        "
                      />
                    </div>
                  </td>
                  <td style="text-align: center">{{ item.lastSuccLogin }}</td>
                  <td style="text-align: center">
                    <BButton
                      variant="outline-success"
                      :disabled="supportBranchCodeOptions.length === 1"
                      @click="deleteApplication(index)"
                    >
                      刪除
                    </BButton>
                  </td>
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
        @submit="onCreate"
        @update="onUpdate"
        @delete="onDelete"
        @query="onQuery"
        @copy="onCopy"
        @clear="onClear"
        @import="onUserImport"
        @back="onBack"
      />
    </div>
  </div>

  <BaseQueryModal
    v-model:visible="isModalVisible"
    :fields="fields"
    :query="searchUsers"
    url="IAMNC1051S02"
    @select="handleQuerySelection"
    @field-change="handleQueryModalFieldChange"
  />

  <!-- 使用者角色查詢彈窗 -->
  <UserRoleModal
    v-model:visible="roleModalVisible"
    :userId="formData.userId"
    :branchCode="formData.branchCode"
    :title="'使用者角色權限查詢'"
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
    <div class="delete-confirmation">
      <p class="text-danger fw-bold">確定要刪除此使用者資料嗎？此動作無法復原。</p>
      <div class="mt-3">
        <p><strong>使用者代號：</strong>{{ formData.userId }}</p>
        <p><strong>使用者名稱：</strong>{{ formData.userName }}</p>
      </div>
    </div>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1051S01'
});
import { ref, reactive, onMounted, onActivated, computed, watch, nextTick } from 'vue';
import { useRouter } from 'vue-router';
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

const datePickerRef = ref(null);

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
  'IAMNC1051S01',
  dynamicOptions
);

const branchCodeOptions = ref([]); // 業務組別
const supportBranchCodeOptions = ref([
  {
    apId: 'IAM',
    idLockState: 'N',
    idEnable: 'N',
    validSDate: '',
    validEDate: '',
    wListMark: 'N',
    wListSDate: '',
    wListEDate: '',
    lastSuccLogin: '',
    userId: '',
    branchCode: ''
  }
]);

// Table區塊
const userKindOptions = ref([]); // 使用者身份別
const printerGroupOptions = ref([]); // 印表機群組
const ouOptions = ref([]); // 使用者隸屬組織單位
const auditLevelOptions = ref([]); // 批核層級
const mgrIdOptions = ref([]); // 主管代碼
const systemOptions = ref([]); // 應用系統
const deletedApIds = ref([]); // 被刪除的應用系統

const accountLockedOptions = computed(() => {
  // 查詢後（HasData 或 HasDatum）：「已鎖定」選項可選
  const isAfterQuery = queryStatus.value === 'HasData' || queryStatus.value === 'HasDatum';

  return [
    {
      value: 'Y',
      label: '已鎖定',
      disabled: !isAfterQuery // ✅ 查詢後可選（false），否則不可選（true）
    },
    {
      value: 'N',
      label: '未鎖定'
    }
  ];
});

const roleModalVisible = ref(false);
const idFieldVisible = ref(false);

// Router
const router = useRouter();

// Stores
const systemStore = useSystemStore();
const alertStore = useAlertStore();
const searchStore = useSearchStore();

const deleteConfirmModal = ref(null);

// 使用者身分別欄位Disable狀態控制
const isUserKindDisable = ref(false);

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1051);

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
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'accountPeriod',
    title: '帳號有效期限',
    style: { width: '30%', textAlign: 'center' },
    required: true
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
  },
  {
    key: 'action',
    title: '操作',
    style: { width: '5%', textAlign: 'center' }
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
  ouId: authContext.ouId, // cboOuId - 使用者隸屬組織單位
  mgrId: '', // txtMgrId - 主管代碼
  email: '', // txtEmail - 使用者E-mail
  lastPawChangeDate: '',
  idNumber: '', // 身分證字號
  auditLevel: '', // 批核層級
  resignDate: '', // 離職日期
  printerGroup: '', // 印表機群組
  applyUser: ''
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

  printerGroupOptions.value.unshift({ value: '', label: '' });
  return true;
};

// ========================================
// ✅ 1. 監聽 BaseQueryModal 的欄位變更
// ========================================
const handleQueryModalFieldChange = async ({ fieldKey, newValue }) => {
  if (fieldKey === 'branchCode') {
    await getUserOrganizationForModal(newValue);
  }
};

// ========================================
// ✅ 2. 取得組織單位清單（for Modal）
// ========================================
const getUserOrganizationForModal = async (branchCode) => {
  if (!branchCode) {
    // const ouIdField = fields.value.find((f) => f.key === 'ouId');
    // if (ouIdField) ouIdField.options = [];
    console.log('⚠️ branchCode 為空，清空組織單位選項');

    // ✅ 直接更新 dynamicOptions.ouId
    dynamicOptions.ouId = [];

    console.log('========================================');
    return;
  }
  loadingStore.show('載入使用者隸屬組織單位清單中，請稍候');
  try {
    const response = await iamnc1050.getUserOuidList(branchCode);

    console.log('API 回應:', response);
    console.log('items:', response.data);

    // ✅ 直接更新 dynamicOptions.ouId
    dynamicOptions.ouId = (response.data || []).map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));

    dynamicOptions.ouId.unshift({ value: '', label: '' });

    console.log('✅ 成功更新 dynamicOptions.ouId:', dynamicOptions.ouId.length, '筆');
    console.log('dynamicOptions.ouId:', dynamicOptions.ouId);
    console.log('========================================');
  } catch (err) {
    console.error('取得組織單位清單失敗', err);
  } finally {
    loadingStore.hide();
  }
};

// ----- 取得使用者隸屬單位清單 -----
const getUserOrganization = async (branchCode) => {
  console.log('========================================');
  console.log('🔍 [getUserOrganization] 取得使用者隸屬單位清單');
  console.log('========================================');
  console.log('branchCode:', branchCode);
  console.log('觸發時間:', new Date().toISOString());

  loadingStore.show('載入使用者隸屬組織單位清單中，請稍候');
  try {
    const response = await iamnc1050.getUserOuidList(branchCode);
    loadUserOrganizations(response.data);
    console.log(response);
    console.log('✅ 成功取得', response.data?.length || 0, '筆組織單位資料');
    console.log('========================================');
  } catch (err) {
    console.error('❌ 取得使用者隸屬單位資料失敗', err);
    console.log('========================================');
  } finally {
    loadingStore.hide();
  }
};

const loadUserOrganizations = (organizationList) => {
  if (!organizationList) {
    return false;
  }

  ouOptions.value = organizationList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));

  ouOptions.value.unshift({ value: '', label: '' });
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

  // 在每一個應用系統內塞入userId/branchCode
  const updatedTableData = supportBranchCodeOptions.value.map((opt) => ({
    ...opt,
    branchCode: formData.branchCode,
    userId: formData.userId
  }));

  switch (type) {
    case 'query':
      return {
        ...commonParams,
        userKind: data.userKind || null,
        branchCode: data.branchCode || authContext.branchCode || null,
        apId: null,
        userId: data.userId || null,
        userName: data.userName || null,
        ouId: data.ouId || null,
        mgrId: data.mgrId || null,
        idEnable: data.idEnable || null, // Y=啟用, N=停用, 空白=全部
        validEDate: data.validEDate || '', // 帳號有效日期
        pageIndex: data.pageIndex || '1',
        pageSize: data.pageSize || '20'
      };

    case 'delete':
      return {
        ...commonParams,
        branchCode: data.branchCode,
        userId: data.userId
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
        userAppList: updatedTableData,
        leaveDate: data.resignDate,
        password: '',
        chgPswd: '',
        pswdSalt: '',
        pinCode: ''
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

// Table區塊輸入欄位驗證初始化(單一索引)
const initTableInputFieldValidation = (index) => {
  if (!validationErrors.supportBranchCode[index]) {
    validationErrors.supportBranchCode[index] = {
      validSDate: false,
      validEDate: false,
      wListSDate: false,
      wListEDate: false
    };
  }
};

// 計算使用密碼登入有效期間預設最大迄日（民國年格式 YYY/MM/DD）
const getMaxEndDate = () => {
  const today = new Date();
  const taiwanYear = today.getFullYear() - 1911;
  const currentMonth = today.getMonth() + 1;

  if (currentMonth >= 12 || currentMonth <= 5) {
    // 12月~5月：次年（或當年）的6月30日
    const targetYear = currentMonth >= 12 ? taiwanYear + 1 : taiwanYear;
    return `${String(targetYear).padStart(3, '0')}/06/30`;
  } else {
    // 6月~11月：當年12月31日
    return `${String(taiwanYear).padStart(3, '0')}/12/31`;
  }
};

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
      case 'branchCode':
        // 必填：業務組別
        validationErrors.branchCode = !formData.branchCode || formData.branchCode === '';
        break;
      case 'userId': {
        // 必填：使用者代號
        if (!formData.userId || formData.userId.trim() === '') {
          validationErrors.userId = true;
          alertStore.show('使用者代號不可為空白', 'warning');
          break;
        }

        // 長度檢查：使用者代號長度必須大於等於系統設定的最小長度（ID_MIN_LEN）
        const minLength = systemParameters.value.ID_MIN_LEN || 6;

        if (formData.userId.length < minLength) {
          validationErrors.userId = true;
          alertStore.show(`使用者代號長度至少需要 ${minLength} 個字元`, 'warning');
          break;
        }
        validationErrors.userId = false;
        break;
      }

      case 'userName':
        // 必填：使用者名稱
        if (!formData.userName || formData.userName.trim() === '') {
          validationErrors.userName = true;
          alertStore.show('使用者名稱不可為空白', 'warning');
          break;
        }
        validationErrors.userName = false;
        break;

      case 'userKind':
        // 必填：使用者身分別
        validationErrors.userKind = !formData.userKind || formData.userKind === '';
        break;

      case 'ouId':
        // 必填：隸屬組織單位
        validationErrors.ouId = !formData.ouId || formData.ouId === '';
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
  } else {
    // ===== 動態陣列欄位驗證（需要 index） =====

    // 確保驗證狀態已初始化
    initTableInputFieldValidation(index);

    const targetItem = supportBranchCodeOptions.value[index];
    if (!targetItem) {
      console.warn(`[validateField] 找不到索引 ${index} 的資料`);
      return;
    }

    switch (fieldName) {
      case 'validSDate': {
        const sDate = targetItem.validSDate;

        // 檢查是否為空
        if (!sDate || sDate === '') {
          validationErrors.supportBranchCode[index][fieldName] = true;
          return;
        }

        validationErrors.supportBranchCode[index][fieldName] = false;
        break;
      }
      case 'validEDate': {
        const eDate = targetItem.validEDate;

        // 檢查是否為空
        if (!eDate || eDate === '') {
          validationErrors.supportBranchCode[index][fieldName] = true;
          return;
        }

        validationErrors.supportBranchCode[index][fieldName] = false;
        break;
      }
      case 'wListSDate': {
        const sDate = targetItem.wListSDate;
        const eDate = targetItem.wListEDate;

        // 使用密碼登入有效期間起日（勾選時驗證&必填）
        if (supportBranchCodeOptions.value[index].wListMark === 'Y') {
          // 檢查是否為空
          if (!sDate || sDate === '') {
            validationErrors.supportBranchCode[index][fieldName] = true;
            return;
          }

          // 檢查起日>=迄日
          if (sDate && eDate && sDate.padStart(10, '0') > eDate.padStart(10, '0')) {
            validationErrors.supportBranchCode[index][fieldName] = true;
            return;
          }
          validationErrors.supportBranchCode[index][fieldName] = false;
        }
        validationErrors.supportBranchCode[index][fieldName] = false;
        break;
      }

      case 'wListEDate': {
        const sDate = targetItem.wListSDate;
        const eDate = targetItem.wListEDate;

        // 使用密碼登入有效期間起日（勾選時驗證&必填）
        if (supportBranchCodeOptions.value[index].wListMark === 'Y') {
          // 檢查是否為空
          if (!eDate || eDate === '') {
            validationErrors.supportBranchCode[index][fieldName] = true;
            return;
          }

          // 檢查起日<=迄日
          if (sDate && eDate && sDate.padStart(10, '0') > eDate.padStart(10, '0')) {
            validationErrors.supportBranchCode[index][fieldName] = true;
            return;
          }

          // 最大預設迄日
          const maxEndDate = getMaxEndDate();

          // 迄日不可大於預設迄日
          if (eDate.padStart(10, '0') > maxEndDate.padStart(10, '0')) {
            validationErrors.supportBranchCode[index][fieldName] = true;
            alertStore.show(
              `使用密碼登入有效期間迄日不可大於預設有效迄日（${maxEndDate}），已自動重設為預設值`,
              'warning'
            );
            supportBranchCodeOptions.value[index].wListEDate = maxEndDate;
          }
        }
        validationErrors.supportBranchCode[index][fieldName] = false;
        break;
      }
    }
  }
};

// 驗證table區塊所有輸入欄位
const validateAllTableInputFields = () => {
  let isAllValid = true;

  const fieldsToValidate = ['validSDate', 'validEDate'];

  supportBranchCodeOptions.value.forEach((_, index) => {
    fieldsToValidate.forEach((fieldName) => {
      validateField(fieldName, index);

      if (validationErrors.supportBranchCode[index]?.[fieldName]) {
        isAllValid = false;
        alertStore.show(`帳號有效期限欄位為必填`, 'warning');
      }
    });
  });

  return isAllValid;
};

// 驗證所有必填欄位
const validateAllRequired = () => {
  let isValid = true;

  // 1. 驗證一般必填欄位
  const requiredFields = ['branchCode', 'userId', 'userName', 'userKind', 'ouId'];

  requiredFields.forEach((field) => {
    validateField(field);
    if (validationErrors[field]) {
      isValid = false;
    }
  });

  // 2. 驗證Table輸入欄位
  const tableSectionInputFieldsValid = validateAllTableInputFields();
  if (!tableSectionInputFieldsValid) {
    isValid = false;
  }

  // 3. 驗證一般選填欄位
  const optionFields = ['idNumber', 'email'];
  optionFields.forEach((field) => {
    if (formData[field] && formData[field] !== '') {
      validateField(field);
      if (validationErrors[field]) {
        isValid = false;
      }
    }
  });

  return isValid;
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

// 使用者代號 blur 事件處理 - 自動轉大寫
const onUserIdBlur = () => {
  if (formData.userId) {
    formData.userId = formData.userId.toUpperCase();
  }
  validateField('userId');
};

// 新增應用系統
const addApplication = () => {
  supportBranchCodeOptions.value.push({
    apId: '',
    idLockState: 'N',
    validSDate: '',
    validEDate: '',
    wListMark: 'N',
    wListSDate: '',
    wListEDate: '',
    lastSuccLogin: '',
    userId: '',
    branchCode: ''
  });
};

// 刪除應用系統
const deleteApplication = (index) => {
  console.log('========================================');
  console.log('🗑️ [deleteApplication] 刪除應用系統');
  console.log('========================================');
  console.log('刪除索引:', index);

  // 取得要刪除的項目
  const itemToDelete = supportBranchCodeOptions.value[index];

  console.log('要刪除的項目:', itemToDelete);
  console.log('apId:', itemToDelete.apId);

  // 如果 apId 不為空，則推入deletedApIds
  if (
    itemToDelete.apId &&
    itemToDelete.apId !== '' &&
    !deletedApIds.value.includes(itemToDelete.apId)
  ) {
    deletedApIds.value.push(itemToDelete.apId);
    console.log('✅ 已將 apId 推入 deletedApIds:', itemToDelete.apId);
    console.log('目前 deletedApIds:', deletedApIds.value);
  } else {
    console.log('⚠️ apId 為空，不推入 deletedApIds（可能是新增後未儲存就刪除）');
  }

  // 使用 splice 從陣列中移除該項目（直接修改原陣列）
  supportBranchCodeOptions.value.splice(index, 1);

  console.log('刪除後數量:', supportBranchCodeOptions.value.length);
  console.log('========================================');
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

// 身分證欄位明隱碼切換
const switchIDNumber = () => {
  idFieldVisible.value = !idFieldVisible.value;
};

// 身分證欄位變更事件
const idInputChange = (e) => {
  formData.idNumber = e.target.value;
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

// 帳號有效期限日期變更事件
const onAccountValidStartDateChange = (startDate, index) => {
  console.log('========================================');
  console.log('📅 帳號有效起日變更');
  console.log('========================================');
  console.log('startDate:', startDate);
  console.log('index:', index);

  // 1. 更新資料
  supportBranchCodeOptions.value[index].validSDate = toRocDate(startDate || '');

  // 2. 驗證
  validateField('validSDate', index);

  console.log('更新後:', supportBranchCodeOptions.value[index].validSDate);
  console.log('驗證結果:', validationErrors.supportBranchCode[index]?.validSDate);
  console.log('========================================');
};

const onAccountValidEndDateChange = (endDate, index) => {
  console.log('========================================');
  console.log('📅 帳號有效迄日變更');
  console.log('========================================');
  console.log('endDate:', endDate);
  console.log('index:', index);

  // 1. 更新資料
  supportBranchCodeOptions.value[index].validEDate = toRocDate(endDate || '');

  // 2. 驗證
  validateField('validEDate', index);

  console.log('更新後:', supportBranchCodeOptions.value[index].validEDate);
  console.log('驗證結果:', validationErrors.supportBranchCode[index]?.validEDate);
  console.log('========================================');
};

// 離職日期變更事件
const onResignDateChange = (date) => {
  formData.resignDate = toRocDate(date);
};

// 使用密碼登入有效期間開始日期變更事件
const handlePasswordLoginStartDateChange = (startDate, index) => {
  console.log('========================================');
  console.log('📅 使用密碼登入有效期間起日變更');
  console.log('========================================');
  console.log('startDate:', startDate);
  console.log('index:', index);

  // 1. 更新資料
  supportBranchCodeOptions.value[index].wListSDate = toRocDate(startDate || '');

  // 2. 驗證
  validateField('wListSDate', index);

  console.log('更新後:', supportBranchCodeOptions.value[index].wListSDate);
  console.log('驗證結果:', validationErrors.supportBranchCode[index]?.wListSDate);
  console.log('========================================');
};

// 使用密碼登入有效期間結束日期變更事件
const handlePasswordLoginEndDateChange = (endDate, index) => {
  console.log('========================================');
  console.log('📅 使用密碼登入有效期間迄日變更');
  console.log('========================================');
  console.log('endDate:', endDate);
  console.log('index:', index);

  // 1. 更新資料
  supportBranchCodeOptions.value[index].wListEDate = toRocDate(endDate || '');

  // 2. 驗證
  validateField('wListEDate', index);

  console.log('更新後:', supportBranchCodeOptions.value[index].wListEDate);
  console.log('驗證結果:', validationErrors.supportBranchCode[index]?.wListEDate);
  console.log('========================================');
};

/**
 * 取得使用密碼登入有效期間預設起訖日（民國年格式）
 * - 起日：系統日期
 * - 迄日：12月~5月 → 次年/當年 06/30；6月~11月 → 當年 12/31
 */
const getDefaultDates = () => {
  const today = new Date();
  const taiwanYear = today.getFullYear() - 1911;
  const month = String(today.getMonth() + 1).padStart(2, '0');
  const day = String(today.getDate()).padStart(2, '0');
  const sDate = `${String(taiwanYear).padStart(3, '0')}/${month}/${day}`;

  const currentMonth = today.getMonth() + 1;
  let eDate;
  if (currentMonth >= 12 || currentMonth <= 5) {
    const targetYear = currentMonth >= 12 ? taiwanYear + 1 : taiwanYear;
    eDate = `${String(targetYear).padStart(3, '0')}/06/30`;
  } else {
    eDate = `${String(taiwanYear).padStart(3, '0')}/12/31`;
  }
  return { sDate, eDate };
};

/**
 * 使用密碼登入有效期間勾選事件
 * 規則：
 * 1. 勾選時：
 *    - 起日設為系統日期
 *    - 迄日根據月份設定：
 *      * 12月~5月：設為次年或當年的6月30日
 *      * 6月~11月：設為當年的12月31日
 * 2. 取消勾選時：清空起迄日
 */
const onPasswordLoginStatusChange = (index) => {
  console.log('========================================');
  console.log('📋 [onPasswordLoginStatusChange] 密碼登入狀態變更');
  console.log('========================================');
  console.log('index:', index);
  console.log('wListMark:', supportBranchCodeOptions.value[index]?.wListMark);

  // ⚡ 1. 確保驗證狀態已初始化
  initTableInputFieldValidation(index);
  //                           ↑
  //                    這會創建或確認 validationErrors.supportBranchCode[index] 存在

  // ⚡ 2. 根據 wListMark 狀態處理
  if (
    supportBranchCodeOptions.value[index].wListMark !== 'Y' // wListMark 可能是空字串
  ) {
    const def = getDefaultDates();
    supportBranchCodeOptions.value[index].wListMark = 'Y';
    supportBranchCodeOptions.value[index].wListSDate = def.sDate;
    supportBranchCodeOptions.value[index].wListEDate = def.eDate;
    validationErrors.supportBranchCode[index].wListSDate = false;
    validationErrors.supportBranchCode[index].wListEDate = false;
  } else {
    supportBranchCodeOptions.value[index].wListMark = 'N';
    supportBranchCodeOptions.value[index].wListSDate = '';
    supportBranchCodeOptions.value[index].wListEDate = '';
    validationErrors.supportBranchCode[index].wListSDate = false;
    validationErrors.supportBranchCode[index].wListEDate = false;
  }
};

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1051S01';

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

      // 4.設定稽核層級下拉選單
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

      formData.branchCode = authContext.branchCode;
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

// 新增使用者
const onCreate = () =>
  executeWithLoading('cmdIns', async () => {
    // 1. 驗證所有必填欄位（包含 userId 長度檢查）
    const validationResult = validateAllRequired();

    if (!validationResult) {
      return;
    }

    const createParams = createApiParams(formData, 'insert');

    try {
      const response = await iamnc1050.createUser(createParams);
      if (response.result) {
        reloadModifierInfo();
        alertStore.show('新增成功', 'success');
        queryStatus.value = 'HasDatum';
      } else {
        const errorMessage = getErrorMessage(response, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      console.error(error);
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '新增過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '新增過程中發生錯誤', 'danger');
      }
    }
  });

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
    // 1. 檢查是否已查詢資料
    if (!formData.userId || !formData.branchCode) {
      alertStore.show('請先查詢要更正的使用者資料', 'warning');
      return;
    }

    // 2. 驗證所有必填欄位（密碼可為空）
    const requiredFields = ['branchCode', 'userId', 'userName', 'userKind', 'ouId'];
    let isValid = true;

    requiredFields.forEach((field) => {
      validateField(field);
      if (validationErrors[field]) {
        isValid = false;
      }
    });

    if (!isValid) {
      alertStore.show('請填寫所有必填欄位', 'warning');
      return;
    }

    const updateParams = createApiParams(formData, 'update');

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

// 刪除使用者（開啟確認對話框）
const onDelete = () => {
  // 刪除前的資料驗證
  if (!formData.userId || !formData.branchCode) {
    alertStore.show('請先查詢要刪除的使用者資料', 'warning');
    return;
  }

  // 打開確認刪除對話框
  deleteConfirmModal.value.show();
};

// 確認刪除的實際執行函數
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    try {
      const response = await iamnc1050.deleteUser(formData.branchCode, formData.userId);
      if (response.result && response) {
        // 刪除成功後清空表單
        onClear();
        searchStore.selectedItem = null;
        alertStore.show('刪除成功', 'success');

        Object.assign(systemInfo, defaultSystemInfo);
        reloadCreatorInfo();
      } else {
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        const errorMessage = getErrorMessage(error.response.data, '刪除過程中發生錯誤');
        alertStore.show(errorMessage, 'danger');
      } else {
        alertStore.show(error.message || '刪除過程中發生錯誤', 'danger');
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
    console.debug('[IAMNC1051S01] handleQuerySelection - 開始處理', raw);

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

    // ✅ 設定回填標記，防止 watch 觸發
    isFillingData.value = true;

    try {
      // ✅ 先載入選項
      await Promise.all([
        getUserOrganization(payload.branchCode),
        getSupervisorList(payload.branchCode, ''),
        getPrinterGroupList(payload.branchCode)
      ]);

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
        applyUser: payload.applyUser || '',
        lastPawChangeDate: payload.lastChanPswd || ''
      });

      // 若使用者身分別為0或8就Disable該欄位
      if (payload.userKind === '0' || payload.userKind === '8') {
        isUserKindDisable.value = true;
      } else {
        isUserKindDisable.value = false;
      }

      systemInfo.createUserId = payload.createUser ?? '';
      systemInfo.createDate = payload.createDate ?? '';
      systemInfo.modifyUserId = payload.txtUser ?? '';
      systemInfo.modifyDate = payload.txtDate ?? '';

      supportBranchCodeOptions.value = payload.userAppList || [];

      clearValidationErrors();
      queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
      alertStore.show('資料已載入', 'success');

      console.log('✅ 資料回填完成');
      console.log('========================================');
    } finally {
      // ✅ 回填完成後，重置標記
      // 使用 nextTick 確保所有響應式更新都已完成
      await nextTick();
      isFillingData.value = false;
    }
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1051S01] handleQuerySelection error', error);
    alertStore.show('處理查詢結果時發生錯誤', 'danger');
    // 重置回填標記
    isFillingData.value = false;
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
const searchUsers = async (form) => {
  try {
    const params = createApiParams(
      {
        ...form,
        validEDate: form.accountValidDate,
        pageIndex: form.pageIndex || '1',
        pageSize: form.pageSize || '20',
        idEnable: form.isAccountEnabled
      },
      'query'
    );

    const response = await iamnc1050.searchUsers(params);
    if (response.result && response) {
      if (response.data == null) {
        alertStore.show(response.message, 'warning');
        return null;
      }
      return { data: response.data, params };
    } else {
      const errorMessage = getErrorMessage(response, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return null;
    }
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');

    alertStore.show(errorMessage, 'danger');
    return null;
  }
};

// 資料複製
const onCopy = () =>
  executeWithLoading('cmdCopy', async () => {
    Object.assign(systemInfo, defaultSystemInfo);
    formData.userId = '';
    formData.userName = '';
    formData.idNumber = '';
    formData.email = '';
    // 遍歷 supportBranchCodeOptions，將所有 apId 改為 'IAM'
    supportBranchCodeOptions.value.forEach((item) => {
      item.apId = 'IAM';
    });
    reloadCreatorInfo();

    queryStatus.value = 'Init';
    formData.txtUser = systemInfo.createUserId;

    clearValidationErrors();
  });

// // 清除表單
const onClear = () =>
  executeWithLoading('cmdCls', async () => {
    Object.assign(formData, defaultData);
    queryStatus.value = 'Init';
    clearValidationErrors();
    supportBranchCodeOptions.value = [
      {
        apId: 'IAM',
        idLockState: 'N',
        validSDate: '',
        validEDate: '',
        wListMark: 'N',
        wListSDate: '',
        wListEDate: '',
        lastSuccLogin: '',
        userId: '',
        branchCode: ''
      }
    ];

    alertStore.show('表單已清除', 'success');

    Object.assign(systemInfo, defaultSystemInfo);
    reloadCreatorInfo();

    if (datePickerRef.value) {
      datePickerRef.value.clearDate();
      console.log('日期已清空');
    }
  });

// 匯入使用者
const onUserImport = () =>
  executeWithLoading('onUserImport', async () => {
    // 防護檢查：確保 formData 存在
    if (!formData) {
      alertStore.warning('表單資料未初始化');
      return;
    }

    // 跳轉到使用者匯入頁面
    await router.push({
      name: 'IAMNC1051S03',
      query: {
        branchCode: formData.branchCode,
        returnTo: 'IAMNC1051S01'
      }
    });
  });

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

// 設定回填標記
const isFillingData = ref(false);

// ----- 使用 watch 監聽 branchCode 變化 -----
watch(
  () => formData.branchCode,
  async (newValue, oldValue) => {
    if (newValue === oldValue) return;

    // ✅ 如果正在回填資料，跳過 watch
    if (isFillingData.value) {
      console.log('⚠️ 正在回填資料，跳過 watch');
      return;
    }

    console.log('========================================');
    console.log('🔄 [watch] branchCode 變更');
    console.log('========================================');
    console.log('從', oldValue, '→', newValue);

    await Promise.all([getUserOrganization(newValue), getPrinterGroupList(newValue)]);

    console.log('✅ 所有選項載入完成');
    console.log('========================================');
  }
);

watch(
  () => [formData.branchCode, formData.ouId],
  async (newValue, oldValue) => {
    // ✅ 解構新舊值
    const [newBranchCode, newOuId] = newValue;
    const [oldBranchCode, oldOuId] = oldValue;

    // ✅ 檢查是否真的有變化
    if (newBranchCode === oldBranchCode && newOuId === oldOuId) {
      return;
    }

    // ✅ 如果正在回填資料，跳過 watch
    if (isFillingData.value) {
      console.log('========================================');
      console.log('⚠️ 正在回填資料，跳過 watch');
      console.log('========================================');
      return;
    }

    console.log('========================================');
    console.log('🔄 [watch] 主管代碼相關參數變更');
    console.log('========================================');
    console.log('branchCode: 從', oldBranchCode, '→', newBranchCode);
    console.log('ouId: 從', oldOuId, '→', newOuId);

    // ✅ 正確傳遞參數
    await getSupervisorList(newBranchCode, newOuId);

    console.log('✅ 所有選項載入完成');
    console.log('========================================');
  }
);

// 組件掛載時初始化資料
onMounted(async () => {
  try {
    // 1. 初始化表單（載入選項資料等）
    await initializeData();

    // 2. 註冊 modalCallback
    setupModalCallback();

    // 3. 取得應用系統下拉清單
    systemListQuery();

    // 4. 取得主管代碼清單
    getSupervisorList(authContext.branchCode, authContext.ouId);

    // 5. 取得印表機群組清單
    await getPrinterGroupList(authContext.branchCode);

    reloadCreatorInfo();
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC1051S01] onMounted - 初始化失敗', error);
    alertStore.show('頁面初始化失敗', 'danger');
  }
});

// keep-alive 恢復時執行
onActivated(() => {
  // ✅ 每次激活時都重新註冊 modalCallback，確保回調函數可用
  setupModalCallback();

  // 檢查是否有待處理的事件（從 S02 回來的資料）
  const hasPendingEvent = searchStore.hasPendingEvent();

  if (hasPendingEvent) {
    // 如果有 pendingEvent，表示是從 S02 回來，消費事件並填充資料
    consumeListEvent();
  }
});
</script>

<style lang="scss" scoped>
:deep(.btn_input_select_dropdown) {
  min-width: 100px !important;
}
</style>
