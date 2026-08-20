<template>
  <div>
    <div class="fieldset-area mb-4">
      <BaseForm>
        <BaseRow :gutter="20">
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemId }"
                  for="systemId"
                >
                  應用系統
                </label>
                <BaseSelect
                  v-model="formData.systemId"
                  class="ms-3"
                  :options="systemOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdSystemList"
                  :menuWidth="'auto'"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  required
                  @change="onSystemOptionsChange"
                  @blur="validateField('systemId', formData.systemId)"
                />
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.applyType }"
                  for="applyType"
                >
                  申請性質
                </label>
                <BFormRadioGroup
                  id="applyType"
                  v-model="formData.applyType"
                  :disabled="controlDisabled.cmdApplyType || isHandlingApplyTypeChange"
                  class="ms-3"
                  :options="applyTypeOptions"
                  name="applyType"
                  @change="onRadioApplyTypeChange"
                  @blur="validateField('applyType', formData.applyType)"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label
                  :class="{
                    'form-grid__label--error':
                      validationErrors.customRoleId || validationErrors.customRoleName
                  }"
                  style="font-weight: bold; color: #16858d; white-space: nowrap"
                  for="customRole"
                  class="pair-label is-required"
                >
                  (自訂)角色
                </label>
                <div class="inline-flex-group">
                  <template v-if="formData.applyType == 'D'">
                    <BaseSelect
                      v-model="formData.customRoleId"
                      class="ms-3"
                      :options="roleOptions"
                      :disabled="controlDisabled.cmdRoleKind"
                      :class="{ 'is-invalid': validationErrors.customRoleId }"
                      clearable
                      :menuWidth="'auto'"
                      style="width: 200px"
                      @change="handleRoleIdChange"
                      @blur="validateField('customRoleId', formData.customRoleId)"
                    />
                  </template>
                  <template v-else-if="formData.applyType == 'A'">
                    <BFormInput
                      v-model="formData.customRoleId"
                      class="ms-3"
                      :disabled="false"
                      :class="{ 'is-invalid': validationErrors.customRoleId }"
                      style="width: 100px"
                      @blur="validateField('customRoleId', formData.customRoleId)"
                    />
                    <BFormInput
                      v-model="formData.customRoleName"
                      class="ms-3"
                      :disabled="false"
                      :class="{ 'is-invalid': validationErrors.customRoleName }"
                      style="width: 140px"
                      @blur="validateField('customRoleName', formData.customRoleName)"
                    />
                  </template>
                  <!-- 未選擇 applyType：鎖定欄位 -->
                  <template v-else>
                    <BFormInput
                      v-model="formData.customRoleId"
                      class="ms-3"
                      :disabled="true"
                      :class="{ 'is-invalid': validationErrors.customRoleId }"
                      style="width: 100px"
                    />
                    <BFormInput
                      v-model="formData.customRoleName"
                      class="ms-3"
                      :disabled="true"
                      :class="{ 'is-invalid': validationErrors.customRoleName }"
                      style="width: 140px"
                    />
                  </template>
                  <!-- applyType = 'A' (建立)：顯示文字輸入框 -->
                </div>
              </div>
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.roleKind }"
                  for="roleKind"
                >
                  角色分區別
                </label>
                <!-- applyType = 'D' (變更)：使用下拉選單，選項來自該單位已有的權責角色 -->
                <BaseSelect
                  v-if="formData.applyType == 'D'"
                  id="roleKind"
                  v-model="formData.roleKind"
                  class="ms-3 role-kind-select"
                  :options="roleKindOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdRoleKind"
                  :menuWidth="'auto'"
                  :class="{ 'is-invalid': validationErrors.roleKind }"
                  required
                  style="max-width: 250px !important"
                  @change="onRoleKindChange"
                  @blur="validateField('roleKind', formData.roleKind)"
                />
                <!-- applyType = 'A' (建立)：使用下拉選單，選項來自 initData 載入的 roleKindList -->
                <BaseSelect
                  v-else-if="formData.applyType == 'A'"
                  id="roleKind"
                  v-model="formData.roleKind"
                  class="ms-3 role-kind-select"
                  :options="roleKindOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdRoleKind"
                  :menuWidth="'auto'"
                  :class="{ 'is-invalid': validationErrors.roleKind }"
                  required
                  style="max-width: 250px !important"
                  @blur="validateField('roleKind', formData.roleKind)"
                />
                <!-- 未選擇 applyType：顯示鎖定的輸入框 -->
                <BFormInput
                  v-else
                  v-model="formData.roleKind"
                  class="ms-3"
                  :disabled="true"
                  :class="{ 'is-invalid': validationErrors.roleKind }"
                  style="width: 250px"
                  @blur="validateField('roleKind', formData.roleKind)"
                />
              </div>

              <div class="form-pair">
                <label class="pair-label" for="roleCreatUnit">角色科別</label>
                <div class="inline-flex-group">
                  <label class="ms-3" for="">{{ formData.customRoleMgrOuId }}</label
                  ><span v-if="formData.customRoleMgrOuId && formData.customRoleMgrOuName">
                    -
                  </span>
                  <label for="">{{ formData.customRoleMgrOuName }}</label>
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.roleDesc }"
                  for="roleDesc"
                >
                  角色說明
                </label>
                <BFormInput
                  id="roleDesc"
                  v-model="formData.roleDesc"
                  class="ms-3"
                  :class="{ 'is-invalid': validationErrors.roleDesc }"
                  :disabled="!formData.applyType"
                  @blur="validateField('roleDesc', formData.roleDesc)"
                />
              </div>

              <div class="form-pair" v-if="!formData.multiUserMark">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.applyDesc }"
                  for="applyDesc"
                >
                  申請用途說明
                </label>
                <BFormTextarea
                  id="applyDesc"
                  v-model="formData.applyDesc"
                  class="ms-3"
                  :class="{ 'is-invalid': validationErrors.applyDesc }"
                  :disabled="!formData.applyType"
                  rows="2"
                  type="text"
                  @blur="validateField('applyDesc', formData.applyDesc)"
                />
              </div>
            </div>
          </BaseCol>

          <!-- <div class="custom-divider--dash custom-divider--muted my-3" /> -->

          <!-- <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="submitterId">填表人</label>
                <div class="inline-flex-group">
                  <label class="ms-3" for="">{{ formData.submitterId }}</label
                  ><span v-if="formData.submitterId && formData.submitterName"> - </span>
                  <label for="">{{ formData.submitterName }}</label>
                </div>
              </div>
              <div class="form-pair">
                <div class="inline-flex-group">
                  <label class="pair-label" for="submitterId">填表人原隸屬單位</label>
                  <label class="ms-3" for="">{{ formData.submitOuId }}</label
                  ><span v-if="formData.submitterId && formData.submitterName"> - </span>
                  <label for="">{{ formData.submitOuName }}</label>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="mgrBranchCode"> 填表人原屬分區別 </label>
                <div class="inline-flex-group">
                  <label class="ms-3" for="">{{ formData.submitBranchCode }}</label
                  ><span v-if="formData.submitBranchCode && formData.submitBranchCode"> - </span>
                  <label for="">{{ formData.submitBranchName }}</label>
                </div>
              </div>
            </div>
          </BaseCol> -->

          <!-- <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="mgrBranchCode"> 申請日期 </label>
                <label class="ms-3" for="applyDate">{{ formData.applyDate }}</label>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="applyNo">申請表單編號</label>
                <label class="ms-3" for="applyNo">{{ formData.applyNo }}</label>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="mgrBranchCode"> 分區別 </label>
                <BaseSelect
                  v-model="formData.loginBranchCode"
                  :class="'ms-3'"
                  :options="branchCodeOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="true"
                  :menuWidth="'10rem'"
                  required
                />
              </div>
            </div>
          </BaseCol> -->

          <!-- <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="mgrBranchCode"> 分區別 </label>
                <BaseSelect
                  v-model="formData.loginBranchCode"
                  :class="'ms-3'"
                  :options="branchCodeOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="true"
                  :menuWidth="'10rem'"
                  required
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="flowOrder">目前流程狀態</label>
                <div class="inline-flex-group">
                  <label v-if="formData.thisFlowOrder" class="ms-3" for="flowOrder"
                    >{{ formData.thisFlowOrder }} - {{ formData.thisFlowOrderName }}</label
                  >
                  <BButton
                    id="queryReviewFlow"
                    class="ms-3"
                    :disabled="controlDisabled.cmdQueryFlow || buttonLoading.cmdQueryFlow"
                    @click="onQueryFlow"
                  >
                    <span
                      v-if="buttonLoading.cmdQueryFlow"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    審查流程查詢
                  </BButton>
                </div>
              </div>
            </div>
          </BaseCol> -->

          <!-- <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="mgrBranchCode"> 填表人原屬分區別 </label>
                <div class="inline-flex-group">
                  <label class="ms-3" for="">{{ formData.submitBranchCode }}</label
                  ><span v-if="formData.submitBranchCode && formData.submitBranchCode"> - </span>
                  <label for="">{{ formData.submitBranchName }}</label>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="submitOuId">核定日期</label>
                <label class="ms-3" for="approvalDate">{{ formData.approvalDate }}</label>
              </div>
            </div>
          </BaseCol> -->

          <!-- 🔹 fieldset 1：申請基本資料 -->
          <BaseInfoPanel
            :form-data="formData"
            :branchCodeOptions="branchCodeOptions"
            :controlDisabled="controlDisabled"
            :buttonLoading="buttonLoading"
            @query-flow="handleQueryFlow"
          />
        </BaseRow>
      </BaseForm>
    </div>

    <div class="form-section form-section--p-lg form-section--m-lg position-relative">
      <!-- ⭐ Loading 覆蓋層：切換到 D 時顯示 -->
      <div v-if="isLoadingRoles || isHandlingApplyTypeChange" class="loading-overlay">
        <BSpinner class="loading-spinner" />
        <p class="loading-text">載入角色功能權限資料中...</p>
      </div>

      <!-- 功能權限表格區塊 -->
      <FunctionTableSection
        :system-id="formData.systemId"
        :apply-type="formData.applyType"
        :merged-list="formData.functionTable"
        :role-id="
          roleFunctionMapping?.roleId || formData.applyItemId || formData.customRoleId || ''
        "
        :is-loading-mapping="isLoadingMapping"
        :is-loading-roles="isLoadingRoles"
        :has-functions="hasFunctions"
        :current-ou-id="formData.customRoleMgrOuId"
        :query-status="queryStatus"
        :joint-review-list="formData.jointReviewList"
        @query-apply-items="onQueryApplyItems"
        @file-export="handlefileExport"
      />
    </div>

    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="finalControlDisabled"
        :buttonLoading="buttonLoading"
        @submit="submit"
        @delete="deleteApplicationByKey"
        @query="onQuery"
        @clear="onClear"
        @back="$router.back()"
      />
    </div>
  </div>

  <!-- 審查流程彈窗 -->
  <BModal v-model="isFlowModalVisible" :size="'xl'" title="電子表單流程" no-footer>
    <ReviewFlowContent :formData="formData" :reviewFlowStep="reviewFlowStep" :systemOptions="[]" />
  </BModal>

  <!-- 查詢條件彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'(自訂)角色權限申請查詢'"
    url="IAMNC2010S02"
    :fields="fields"
    :query="query"
    @select="handleQuerySelection"
  />

  <!-- 申請項目選取彈窗 -->
  <BModal
    v-model="isApplyItemSelectorVisible"
    size="xl"
    title="申請項目查詢選取"
    no-footer
    @hide="onApplyItemSelectorClose"
  >
    <ApplyItemSelectorModal
      :visible="isApplyItemSelectorVisible"
      :form-data="formData"
      @select="onApplyItemSelect"
      @close="onApplyItemSelectorClose"
    />
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC2010S01'
});
import { ref, onMounted, onActivated, onBeforeUnmount, nextTick, computed, reactive } from 'vue';
import dayjs from 'dayjs';

// ========================================
// Composables
// ========================================
import { authContext, ensureAuthContext } from '@/stores/auth';
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// ========================================
// API 模組
// ========================================
import { iamnc2010 } from '../../api/modules/request';

// ========================================
// 元件導入
// ========================================
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
import FunctionTableSection from './components/FunctionTableSection.vue';
import ReviewFlowContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
import BaseQueryModal from '../../components/common/Modal/BaseQueryModal.vue';
import ApplyItemSelectorModal from './ApplyItemSelectorModal.vue';

// ========================================
// 配置導入
// ========================================
import { useQueryModalConfig } from '../../composables/useQueryModal.js';
import { fieldMap } from '../../config/fieldMap.js';

// ========================================
// Composables - 業務邏輯
// ========================================
import { useReviewFlow } from '@/composables/useReviewFlow.js';
import { useFieldValidation } from '@/composables/useFieldValidation';

// ========================================
// Stores
// ========================================
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import { useLoadingStore } from '@/stores/loadingStore';

// ========================================
// 工具函數
// ========================================
import { getErrorMessage } from '@/utils/apiResponse';

// ========================================
// 初始化 Stores
// ========================================
const alertStore = useAlertStore();
const searchStore = useSearchStore();
const systemStore = useSystemStore();
const loadingStore = useLoadingStore();

// ========================================
// 狀態與按鈕控制
// ========================================
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2010
);

// ========================================
// 工具函數：台灣日期 (yyy/MM/DD)
// ========================================
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

// =============== 表單基本狀態 ===============
const today = dayjs().format('YYYY-MM-DD');
const defaultData = {
  applyDate: formatTaiwanDate(today),
  applyNo: null,
  thisFlowOrder: null,
  thisFlowOrderName: null,
  approvalDate: null,
  decideMark: '',
  loginBranchCode: authContext.branchCode,

  // ------
  systemId: 'MED3',
  roleType: '2',
  roleKind: null,
  roleCreatingUnitId: null,
  roleCreatingUnitName: null,
  applyType: null,
  customRoleId: null,
  customRoleName: null,
  customRoleMgrOuId: authContext.ouId,
  customRoleMgrOuName: authContext.ouName,
  // mgrOuId: '',
  // mgrOuName:'',
  roleDesc: '',
  applyDesc: '',
  functionTable: [], // 異動總表 ()：用於彈窗往返傳遞資料
  jointReviewList: [], // 會審單位清單（包含 ouId 和 ouName）
  jonintReviewOrderList: [], // 會審單位清單（審核資料）
  selectedPermissions: [
    { isChecked: false, disabled: false, permissionsId: 'Clear', permissionsName: '清除' },
    { isChecked: false, disabled: false, permissionsId: 'Update', permissionsName: '更正' },
    { isChecked: false, disabled: false, permissionsId: 'Delete', permissionsName: '刪除' },
    { isChecked: false, disabled: false, permissionsId: 'Query', permissionsName: '查詢' },
    { isChecked: false, disabled: false, permissionsId: 'Add', permissionsName: '新增' },
    { isChecked: false, disabled: false, permissionsId: 'Cancel', permissionsName: '取消' },
    { isChecked: false, disabled: false, permissionsId: 'Confirm', permissionsName: '確定' },
    { isChecked: false, disabled: false, permissionsId: 'Import', permissionsName: '匯入' },
    { isChecked: false, disabled: false, permissionsId: 'Approve', permissionsName: '同意' },
    { isChecked: false, disabled: false, permissionsId: 'Reject', permissionsName: '不同意' },
    { isChecked: false, disabled: false, permissionsId: 'Change', permissionsName: '資料維護' },
    { isChecked: false, disabled: false, permissionsId: 'Copy', permissionsName: '資料複製' },
    { isChecked: false, disabled: false, permissionsId: 'Back', permissionsName: '回前畫面' },
    { isChecked: false, disabled: false, permissionsId: 'Refresh', permissionsName: '重新整理' },
    {
      isChecked: false,
      disabled: false,
      permissionsId: 'RoleImport',
      permissionsName: 'RoleImport'
    },
    {
      isChecked: false,
      disabled: false,
      permissionsId: 'PowerImport',
      permissionsName: 'PowerImport'
    }
  ] // 權限清單
};

// 送件者資訊預設數據 (預設為登入者)
const defaultSubmitterInfo = {
  submitterId: authContext.userId,
  submitterName: authContext.userName,
  submitOuId: authContext.ouId,
  submitOuName: authContext.ouName,
  submitOrgLevelId: null,
  submitBranchCode: authContext.branchCode,
  submitBranchName: null
};

// 登入者資訊
const loginUserInfo = reactive({
  userId: authContext.userId,
  userName: authContext.userName,
  branchCode: authContext.loginBranchCode,
  branchName: '', // 需要從 branchCodeOptions 查找，所以初始為空
  ouId: authContext.ouId,
  ouName: authContext.ouName,
  orgLevelId: '' // 需要從 API 取得，所以初始為空
});

// 主表單資料（合併所有預設值）
const formData = reactive({ ...defaultData, ...defaultSubmitterInfo });

// =============== 動態資料 ===============
const branchCodeOptions = ref([]);

// ====== QueryModal 動態欄位 ======
const dynamicOptions = reactive({
  branchCode: []
});

const { openModal, fields, isModalVisible } = useQueryModalConfig(
  fieldMap,
  'IAMNC2010S01',
  dynamicOptions
);

// ========================================
// 表單驗證狀態
// ========================================

const {
  errors: validationErrors,
  validateField,
  clearErrors: clearValidationErrors
} = useFieldValidation([
  'applyType',
  'applyDesc',
  'systemId',
  'submitterId',
  'submitBranchCode',
  'submitOuId',
  'submitOrgLevelId',
  'customRoleId',
  'customRoleName',
  'customRoleMgrOuId',
  'roleType',
  'roleKind',
  'roleDesc'
]);

// ========================================
// 狀態管理
// ========================================

// 初始化狀態追蹤
const isInitialized = ref(false);
const isInitializing = ref(false);
const initializationPromise = ref(null);

const previousApplyType = ref(null);
const previousRoleKind = ref(null);

// ====== 按鈕狀態控制 ======
const queryStatus = ref('Init');
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2010);

// 按鈕覆蓋系統
const buttonOverrides = reactive({});

// 最終的按鈕禁用狀態（合併基礎狀態和覆蓋狀態）
const finalControlDisabled = computed(() => {
  return {
    ...controlDisabled,
    ...buttonOverrides
  };
});

// =============== 選項選單 ===============
const applyTypeOptions = [
  { value: 'A', text: 'A - 建立角色功能權利' },
  { value: 'D', text: 'D - 變更建立角色功能權利' }
];

// ====== 審查流程 ======
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);
const isFlowModalVisible = ref(false);

// =============== 輔助函數 ===============
/**
 * 從 functionList 中提取會審單位清單並排除填表人單位
 * @param {Array} functionList - 功能權限清單
 * @param {String} submitterOuId - 填表人單位 ID
 * @returns {Array} 會審單位清單 [{ ouId, ouName }]
 */
const extractJointReviewListFromFunctions = (functionList, submitterOuId) => {
  if (!Array.isArray(functionList) || functionList.length === 0) {
    return [];
  }

  // 使用 Map 來去重並儲存 ouId 和 ouName
  const ouMap = new Map();

  // 統一轉換 submitterOuId 為字串以便比較
  const submitterOuIdStr = submitterOuId ? String(submitterOuId).trim() : '';

  functionList.forEach((func) => {
    const mgrOuList = func.mgrOuList || [];

    mgrOuList.forEach((ouId) => {
      // 統一轉換為字串
      const ouIdStr = ouId ? String(ouId).trim() : '';

      // 排除填表人單位和空值
      if (ouIdStr && ouIdStr !== submitterOuIdStr && !ouMap.has(ouIdStr)) {
        ouMap.set(ouIdStr, {
          ouId: ouIdStr,
          ouName: ouIdStr // ⚠️ API 可能需要另外查詢 ouName，暫時使用 ouId
        });
      }
    });
  });

  const result = Array.from(ouMap.values());

  return result;
};

// =============== 動態資料 ===============
const rolesList = ref([]); // 完整的角色物件清單
const isLoadingRoles = ref(false);
const systemOptions = ref([]);
const roleKindOptions = ref([]);

// 防止 handleRoleIdChange 重複執行的標記
const isHandlingRoleChange = ref(false);
const lastRoleId = ref(null);

// 防止ApplyType快速切換
const isHandlingApplyTypeChange = ref(false);

// ========================================
// 本地狀態管理 - 角色功能對應
// ========================================
// roleFunctionMapping: 角色目前已有的程式功能對應資料（從 API 查詢）
const roleFunctionMapping = ref(null);
const isLoadingMapping = ref(false);

// applyItemChanges: 角色與程式功能異動清單（使用者選取要新增/移除的項目）
const applyItemChanges = ref([]);

const hasFunctions = computed(() => {
  // ⭐ 統一使用 formData.functionTable 作為唯一資料來源
  return Array.isArray(formData.functionTable) && formData.functionTable.length > 0;
});

// 清除角色功能對應
const clearRoleFunctionMapping = () => {
  roleFunctionMapping.value = null;
  formData.functionTable = []; // ⭐ 同時清空 functionTable
};

// 設定角色功能對應
const setRoleFunctionMapping = (data) => {
  roleFunctionMapping.value = data;
  // 標準化字段名稱，將 API 返回的字段名映射到內部使用的字段名
  const functions = data.functions.map((item) => {
    // 處理 mgrOuId：將字符串轉換為數組格式
    let mgrOuList = [];
    const mgrOuIdValue = item.mgrOuId || item.MgrOuId || '';

    if (mgrOuIdValue && typeof mgrOuIdValue === 'string') {
      // 如果是逗號分隔的字符串，分割成數組
      mgrOuList = mgrOuIdValue
        .split(',')
        .map((id) => id.trim())
        .filter((id) => id);
    } else if (Array.isArray(item.mgrOuList)) {
      mgrOuList = item.mgrOuList;
    } else if (Array.isArray(item.MgrOuList)) {
      mgrOuList = item.MgrOuList;
    }

    return {
      ...item,
      funId: item.funId || item.functionId || item.FunctionId,
      functionId: item.functionId || item.funId || item.FunctionId,
      funName: item.funName || item.functionName || item.FunctionName,
      functionName: item.functionName || item.funName || item.FunctionName,
      funDesc: item.funDesc || item.functionDesc || item.FunctionDesc,
      functionDesc: item.functionDesc || item.funDesc || item.FunctionDesc,
      mgrOuId: mgrOuIdValue,
      mgrOuList: mgrOuList, // ⭐ 轉換為數組格式
      isSensitive: item.isSensitive || item.isSensitiveMark || false,
      txtMark: item.txtMark || item.dataTxtMark || item.DataTxtMark || ''
    };
  });

  // ⭐ 同時更新 formData.functionTable 和 searchStore.applyItems
  formData.functionTable = functions;
  searchStore.setApplyItems(functions);
};

// 清除異動清單
const clearApplyItemChanges = () => {
  applyItemChanges.value = [];
};

// 設定異動清單
const setApplyItemChanges = (items) => {
  applyItemChanges.value = items;
};

// =============== 總表：異動與未異動的總表 ===============
// =============== 計算屬性 ===============
const roleOptions = computed(() => {
  // 根據當前選中的 roleKind 過濾角色
  const filteredRoles = rolesList.value.filter((r) => r.roleKind === formData.roleKind);

  return filteredRoles.map((r) => ({
    value: r.value,
    label: `${r.value}-${r.label}`,
    roleKind: r.roleKind,
    roleDesc: r.roleDesc,
    createOuId: r.createOuId,
    createOuName: r.createOuName
  }));
});

// 參數建構函式 - 根據不同用途選擇需要的欄位
const createApiParams = (data, type = 'submit', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams
  };

  switch (type) {
    case 'query': {
      const queryParams = {
        SystemId: data.systemId || data.SystemId || 'MED3',
        BranchCode: data.branchCode || data.BranchCode || authContext.branchCode || '1',
        ApplyType: data.applyType || data.ApplyType || '',
        ApplyNo: data.applyNo || data.ApplyNo || '',
        ApplySDate: data.applySDate || data.ApplySDay || data.ApplySDate || '',
        ApplyEDate: data.applyEDate || data.ApplyEDay || data.ApplyEDate || '',
        IsApproved: data.isApproved === true || data.IsApproved === true,
        PageIndex: parseInt(data.pageIndex ?? data.PageIndex ?? 1),
        PageSize: parseInt(data.pageSize ?? data.PageSize ?? 10),
        ...commonParams
      };

      return queryParams;
    }

    case 'radioButtonAdd':
      return {
        ApplyType: data.ApplyType || data.applyType,
        SystemId: data.SystemId || data.systemId,
        ...commonParams
      };

    case 'radioButtonRemove':
      return {
        ApplyType: data.ApplyType || data.applyType,
        SystemId: data.SystemId || data.systemId,
        RoleKind: data.RoleKind || data.roleKind || '',
        SubmitOuId: data.SubmitOuId || data.submitOuId,
        ...commonParams
      };

    case 'roleList':
      return {
        RoleId: data.RoleId || data.roleId,
        RoleKind: data.RoleKind || data.roleKind,
        SystemId: data.SystemId || data.systemId,
        ...commonParams
      };

    case 'delete':
      return {
        ...commonParams,
        applyNo: data.applyNo
      };

    case 'submit':
    default:
      return {
        FormType: 'A',
        ApplyType: data.ApplyType || data.applyType,
        ApplyDesc: data.ApplyDesc || data.applyDesc,
        SystemId: data.SystemId || data.systemId,
        SubmitterId: data.SubmitterId || data.submitterId,
        SubmitBranchCode: data.SubmitBranchCode || data.submitBranchCode,
        SubmitOuId: data.SubmitOuId || data.submitOuId,
        RoleId: data.RoleId || data.roleId || data.CustomRoleId || data.customRoleId,
        RoleName: data.RoleName || data.roleName || data.CustomRoleName || data.customRoleName,
        AuthOuId: data.AuthOuId || data.authOuId || data.SubmitOuId || data.submitOuId,
        RoleType: data.RoleType || data.roleType,
        RoleKind: data.RoleKind || data.roleKind,
        RoleDesc: data.RoleDesc || data.roleDesc,
        Functions: data.Functions || data.functions || data.FunctionTable,
        JointReviewList: data.JointReviewList || data.jointReviewList || [], // ⭐ 新增：會審單位清單
        // ✅ 確保 SubmitOrgLevelId 一定有值（不可為 null）
        SubmitOrgLevelId:
          data.submitOrgLevelId ?? data.SubmitOrgLevelId ?? loginUserInfo.orgLevelId,
        ...commonParams
      };
  }
};

// ========================================
// 匯出檔案
// ========================================
const handlefileExport = async () => {
  try {
    // 1. 直接用 axios/fetch 發送下載請求，responseType 設為 'blob'
    const response = await iamnc2010.getExportFile(formData.applyNo);

    // 2. 取得檔名
    let filename = 'export.csv';
    const disposition =
      response.headers?.['content-disposition'] || response.headers?.get?.('content-disposition');
    if (disposition && disposition.includes('filename=')) {
      filename = decodeURIComponent(
        disposition
          .split(';')
          .find((part) => part.trim().startsWith('filename='))
          ?.split('=')[1]
          ?.trim()
      );
    }

    // 3. 建立 blob 下載
    const blob = response.data instanceof Blob ? response.data : new Blob([response.data]);
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return null;
  }
};

// ========================================
// 申請項目查詢選取
// ========================================
const isApplyItemSelectorVisible = ref(false);

const onQueryApplyItems = async () => {
  // 先檢查必要欄位
  if (!formData.systemId) {
    alertStore.show('請先選擇系統', 'warning');
    return;
  }

  if (!formData.customRoleId) {
    alertStore.show('請先選擇角色', 'warning');
    return;
  }

  // 直接使用 searchStore.applyItems（在 setRoleFunctionMapping 中已經設定好 txtMark）
  // 不需要重新過濾，因為資料已經根據 applyType 設定了正確的 txtMark

  // 打開申請項目選取彈窗
  isApplyItemSelectorVisible.value = true;
};

const onApplyItemSelect = (selectedItem) => {
  // 處理選取的申請項目
  if (selectedItem && Array.isArray(selectedItem)) {
    // ⭐ 將權限附加到每個功能項目上
    const itemsWithPermissions = selectedItem.map((item) => ({
      ...item,
      permissionsList: JSON.parse(JSON.stringify(formData.selectedPermissions)) || [] // ⭐ 整合權限到功能項目
    }));

    // ⭐ 關鍵 1：更新 formData.functionTable（異動總表 E）
    // formData.functionTable = selectedItem;
    formData.functionTable = itemsWithPermissions;

    // ⭐ 關鍵 2：更新 searchStore.applyItems（觸發 UI 更新）
    // searchStore.setApplyItems(selectedItem);
    searchStore.setApplyItems(itemsWithPermissions);

    // 將使用者選取的異動項目存入 applyItemChanges
    // setApplyItemChanges(selectedItem);
    setApplyItemChanges(itemsWithPermissions);
  }
  isApplyItemSelectorVisible.value = false;
};

const onApplyItemSelectorClose = () => {
  isApplyItemSelectorVisible.value = false;
};

// ========================================
// Modal Callback 設定
// BaseQueryModal 查詢單筆資料回填（不跳頁）
// ========================================
const setupModalCallback = () => {
  const owner = 'IAMNC2010S01';
  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};

const onQuery = () =>
  executeWithLoading('cmdQry', async () => {
    setupModalCallback();
    await new Promise((resolve) => setTimeout(resolve, 100));
    openModal();
  });

// 查詢功能 - 呼叫後端 API（參考 IAMNC2020S01）
const query = async (form) => {
  try {
    const params = createApiParams(
      {
        ...form
      },
      'query'
    );

    const response = await iamnc2010.searchApplicationRecords(params);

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

/**
 * 處理從 Store 取得的選中資料
 * 統一處理所有選中的資料來源：
 * 1. BaseQueryModal 的單筆查詢結果
 * 2. S02 列表頁面的項目選擇（透過 pendingEvent）
 */
const handleQuerySelection = async (raw) => {
  if (!raw) {
    return; // 靜默返回
  }

  let payload = null;

  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
  }
  // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
  }
  // --- 3. QueryModal 單筆資料直接回傳 (兼容性) ---
  else if (raw.applyNo) {
    payload = raw;
  }

  if (!payload) {
    return; // 沒有可用資料，靜默返回
  }

  try {
    // ⭐ 查詢模式：清除所有驗證錯誤（因為載入的是完整資料）
    clearValidationErrors();
    // 填入表單資料
    Object.assign(formData, {
      applyNo: payload.applyNo || '',
      applyDate: payload.applyDate || '',
      applyType: payload.applyType || '',
      applyDesc: payload.applyDesc || '',
      systemId: payload.systemId || formData.systemId,
      customRoleId: payload.roleId || '',
      customRoleName: payload.roleName || '',
      customRoleMgrOuId: payload.authOuId || payload.customRoleMgrOuId || payload.submitOuId || '',
      customRoleMgrOuName:
        payload.authOuName || payload.customRoleMgrOuName || payload.submitOuName || '',
      roleType: payload.roleType || '',
      roleKind: payload.roleKind || '',
      roleDesc: payload.roleDesc || '',
      submitterId: payload.submitterId || '',
      submitterName: payload.submitterName || '',
      submitBranchCode: payload.submitBranchCode || '',
      submitBranchName: payload.submitBranchName || getBranchName(payload.submitBranchCode || ''),
      submitOuId: payload.submitOuId || '',
      submitOuName: payload.submitOuName || '',
      submitOrgLevelId: payload.submitOrgLevelId ?? null,
      thisFlowOrder: payload.currentFlowOrder || payload.thisFlowOrder || '',
      thisFlowOrderName: payload.currentFlowOrderName || payload.thisFlowOrderName || '',
      decideMark: payload.decideMark || '',
      approvalDate: payload.decideDate || '',
      jonintReviewOrderList: payload.jonintReviewOrderList || [] // ⭐ 會審單位清單（審核資料）
    });

    // ⭐ 載入功能權限資料（完整帶入所有欄位）
    const functionData = payload.functionList || [];
    let normalizedFunctions = []; // ⭐ 提升到外層作用域

    if (functionData.length > 0) {
      // 標準化功能資料欄位，確保所有欄位都正確映射
      normalizedFunctions = functionData.map((item) => {
        // 處理 mgrOuId：統一轉換為 mgrOuList 陣列格式
        let mgrOuList = [];
        if (Array.isArray(item.mgrOuId)) {
          mgrOuList = item.mgrOuId.filter((id) => id); // 過濾空值
        } else if (item.mgrOuId && typeof item.mgrOuId === 'string') {
          mgrOuList = item.mgrOuId
            .split(',')
            .map((id) => id.trim())
            .filter((id) => id);
        } else if (Array.isArray(item.mgrOuList)) {
          mgrOuList = item.mgrOuList.filter((id) => id);
        }

        // 設定單一查詢時，Table中各功能代號的按鈕權利
        const permissions = JSON.parse(JSON.stringify(formData.selectedPermissions));
        const selectedButtons = new Set(item.buttonId);

        permissions.forEach((p) => {
          p.disabled = true;
          if (selectedButtons.has(p.permissionsId)) {
            p.isChecked = true;
          }
        });

        return {
          functionId: item.functionId || item.funId,
          funId: item.functionId || item.funId,
          funtionId: item.functionId || item.funId, // 相容舊欄位名
          functionName: item.functionName || item.funName || '',
          funName: item.functionName || item.funName || '',
          functionDesc: item.functionDesc || item.funDesc || item.roleDesc || '',
          funDesc: item.functionDesc || item.funDesc || item.roleDesc || '',
          roleDesc: item.functionDesc || item.funDesc || item.roleDesc || '',
          mgrOuId: Array.isArray(item.mgrOuId) ? item.mgrOuId.join(', ') : item.mgrOuId || '',
          mgrOuList: mgrOuList, // ⭐ 統一使用陣列格式
          txtMark: item.dataTxtMark || item.txtMark || '',
          dataTxtMark: item.dataTxtMark || item.txtMark || '',
          isSensitive: item.isSensitiveMark || item.isSensitive || false,
          isSensitiveMark: item.isSensitiveMark || item.isSensitive || false,
          permissionsList: permissions || []
        };
      });

      // ⭐ 查詢模式：設定所有資料來源
      searchStore.setApplyItems(normalizedFunctions); // 供 ApplyItemSelectorModal 使用
      roleFunctionMapping.value = { functions: normalizedFunctions }; // 供內部使用
      formData.functionTable = normalizedFunctions; // ⭐ 供 FunctionTableSection 顯示
    } else {
      // eslint-disable-next-line no-console
      console.warn('[IAMNC2010S01] 沒有功能權限資料');
    }

    // 處理會審單位清單
    // 查詢模式：優先使用 API 回傳的 jointReviewList（已包含 ouName）
    // 如果沒有，則從 functionList 提取（僅有 ouId）
    if (payload.jointReviewList && payload.jointReviewList.length > 0) {
      formData.jointReviewList = payload.jointReviewList.map((item) => ({
        ouId: item.ouId || '',
        ouName: item.ouName || item.ouId || ''
      }));
    } else {
      const submitterOuId = payload.submitOuId || formData.submitOuId;
      formData.jointReviewList = extractJointReviewListFromFunctions(
        normalizedFunctions,
        submitterOuId
      );
    }

    // 不呼叫 API，避免干擾已載入的完整 functionList
    if (formData.applyType === 'D') {
      const storedRoles = systemStore.allRoles || [];
      if (storedRoles.length > 0) {
        rolesList.value = storedRoles;

        // 從 rolesList 提取角色種類選項
        const uniqueRoleKinds = [
          ...new Set(storedRoles.map((role) => role.roleKind).filter(Boolean))
        ];
        roleKindOptions.value = uniqueRoleKinds.map((kind) => {
          const roleWithKind = storedRoles.find((r) => r.roleKind === kind);
          return {
            value: kind,
            label: roleWithKind?.roleKindName || kind
          };
        });
      } else {
        // ⭐ 如果 store 中沒有角色資料，初始化空陣列
        rolesList.value = [];
        roleKindOptions.value = [];
      }

      // ⭐ 確認當前 roleKind 值是否在選項列表中
      const currentRoleKind = formData.roleKind;
      if (currentRoleKind) {
        const kindExists = roleKindOptions.value.some((opt) => opt.value === currentRoleKind);

        if (!kindExists) {
          // 嘗試從 storedRoles 中找到這個角色種類並添加
          const roleWithKind = storedRoles.find((r) => r.roleKind === currentRoleKind);
          if (roleWithKind) {
            roleKindOptions.value.push({
              value: currentRoleKind,
              label: roleWithKind.roleKindName || currentRoleKind
            });
          } else {
            // 如果 storedRoles 中也沒有，直接從 payload 建立
            roleKindOptions.value.push({
              value: currentRoleKind,
              label: payload.roleKindName || currentRoleKind
            });
          }
        }
      }

      // ⭐ 驗證當前 customRoleId 是否在角色列表中
      const currentRoleId = formData.customRoleId;
      if (currentRoleId) {
        const roleExists = rolesList.value.some(
          (r) => (r.value || r.roleId) === currentRoleId && r.roleKind === formData.roleKind
        );
        if (!roleExists) {
          // ⭐ 如果角色不在列表中，從 payload 建立一個臨時項目
          const newRoleItem = {
            value: formData.customRoleId,
            label: formData.customRoleName || formData.customRoleId,
            roleId: formData.customRoleId,
            roleName: formData.customRoleName || '',
            roleKind: formData.roleKind,
            roleKindName: payload.roleKindName || formData.roleKind,
            roleDesc: formData.roleDesc || '',
            createOuId: formData.customRoleMgrOuId || '',
            createOuName: formData.customRoleMgrOuName || ''
          };
          rolesList.value.push(newRoleItem);
        }
      }
      // 設定下拉選單為 disabled（查詢模式不允許修改）
      controlDisabled.cmdRoleKind = true;
    } else {
      // ⭐ 對於新增（A）申請，也要確保 roleKind 在選項中
      const currentRoleKind = formData.roleKind;
      if (currentRoleKind && roleKindOptions.value.length > 0) {
        const kindExists = roleKindOptions.value.some((opt) => opt.value === currentRoleKind);
        if (!kindExists) {
          // eslint-disable-next-line no-console
          console.warn(
            '[IAMNC2010S01] ⚠️ roleKind 不在選項列表中，從 payload 添加:',
            currentRoleKind
          );
          // 從 payload 建立 roleKind 選項
          roleKindOptions.value.push({
            value: currentRoleKind,
            label: payload.roleKindName || currentRoleKind
          });
        }
      }
    }

    const canDelete = formData.thisFlowOrder === 'A1';

    // 判斷狀態：HasData（可回列表頁）或 HasDatum（單筆查詢）
    queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';

    // 清空按鈕覆蓋狀態
    Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

    // 判斷是否來自列表頁面
    const isFromListPage = raw.selectedApplyData && raw.isFromListPage;

    // 按鈕控制邏輯（IAMNC2010 只有列表頁和單一查詢，沒有直接傳入）
    if (isFromListPage) {
      // 1. 從列表頁進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (!canDelete) {
        // 2. 從列表頁 + flowStatus !== 'A1' - 回前畫面啟用, 刪除禁用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = true;
      } else {
        // 3. 從列表頁 + flowStatus == 'A1' - 兩者都啟用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = false;
      }
    } else {
      // 4. 單一查詢進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (!canDelete) {
        // 5. 單一查詢 + flowStatus !== 'A1' - 兩者都禁用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = true;
      } else {
        // 6. 單一查詢 + flowStatus == 'A1' - 回前畫面禁用, 刪除啟用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = false;
      }
    }

    alertStore.show('申請記錄資料已載入', 'success');
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC2010S01] handleQuerySelection error', error);
    alertStore.show('處理查詢結果時發生錯誤', 'danger');
  }
};

/**
 * 載入使用者已授權角色清單（廢止申請專用）
 * 統一處理 API 呼叫和資料存儲，避免重複程式碼
 * @returns {Promise<boolean>} 是否成功載入
 */
const loadAuthorizedRoles = async () => {
  try {
    const params = createApiParams(
      {
        applyType: formData.applyType,
        systemId: formData.systemId,
        roleKind: formData.roleKind,
        submitOuId: formData.submitOuId
      },
      'radioButtonRemove'
    );

    const response = await iamnc2010.removeApplicationType(params);

    if (!response?.result || !response?.data) {
      return false;
    }

    // 處理 API 回應資料
    processRemoveApplicationTypeResponse(response.data);
    return true;
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC2010S01] loadAuthorizedRoles - 錯誤:', error);
    throw error;
  }
};

// ========================================
// 查詢審查流程
// ========================================
const onQueryFlow = async () => {
  await executeWithLoading('cmdQueryFlow', async () => {
    if (formData.applyNo) {
      await queryReviewFlow();
      isFlowModalVisible.value = true;
    } else {
      alertStore.show('請先查詢申請單資料', 'warning');
    }
  });
};

// ========================================
// API 呼叫函數
// ========================================

// 載入系統角色
const loadSystemRoles = async () => {
  if (!formData.systemId || !formData.roleType) {
    return;
  }

  isLoadingRoles.value = true;
  try {
    const response = await iamnc2010.getRoleKinds(formData.systemId);

    if (response && response.result && response.data) {
      roleKindOptions.value = response.data || [];
      alertStore.show('載入角色類別成功', 'success');
    } else {
      roleKindOptions.value = [];
      alertStore.show(response?.message || '載入角色類別失敗', 'warning');
    }
  } catch (error) {
    roleKindOptions.value = [];
    alertStore.show('載入角色類別失敗', 'danger');
  } finally {
    isLoadingRoles.value = false;
  }
};

const onRoleKindChange = () =>
  executeWithLoading('cmdRoleKind', async () => {
    // ⭐ 查詢模式防護：避免覆蓋已載入的查詢結果
    if (queryStatus.value === 'HasData' || queryStatus.value === 'HasDatum') {
      return;
    }

    // 更新追蹤值
    previousRoleKind.value = formData.roleKind;

    // 清空角色相關欄位
    formData.customRoleId = '';
    formData.customRoleName = '';
    formData.roleDesc = '';

    // ⭐ 角色種類切換：先清空異動/總表，避免殘留
    searchStore.setApplyItems([]);
    formData.functionTable = [];
    clearApplyItemChanges();

    // 清空功能權限
    clearRoleFunctionMapping();

    // 如果是申請性質 D（變更），自動選擇第一個角色
    if (formData.applyType === 'D') {
      const filteredRoles = rolesList.value.filter((role) => role.roleKind === formData.roleKind);

      const [firstRole] = filteredRoles;
      if (firstRole) {
        const roleId = firstRole.roleId || firstRole.value;

        // 設定基本資訊（從本地資料）
        formData.customRoleId = roleId;
        formData.customRoleName = firstRole.roleName || firstRole.label;
        formData.roleDesc = firstRole.roleDesc || '';

        // 等待下一個 tick，確保 formData.customRoleId 已更新
        await nextTick();

        // 自動觸發搜尋角色詳細資訊（功能權限）
        // 因為程式化設定 v-model 不一定會觸發 @change 事件
        // 傳入 isAutoSelect = true，不顯示警告訊息
        await handleRoleIdChange(roleId, true);
      }
    }
  });

const onSystemOptionsChange = () =>
  executeWithLoading('cmdSystem', async () => {
    if (queryStatus.value === 'HasData' || queryStatus.value === 'HasDatum') {
      return;
    }

    if (!formData || formData.systemId === undefined) {
      return;
    }

    await loadSystemRoles();
  });

// // =============== 事件處理 ===============
// const onRadioRoleTypeChange = () =>
//   executeWithLoading('cmdRoleType', async () => {
//     if (queryStatus.value === 'HasData' || queryStatus.value === 'HasDatum') {
//       return;
//     }

//     // 清空角色功能對應
//     clearRoleFunctionMapping();
//     // 重置角色選擇
//     resetRoleSelection(formData);
//     // 載入系統角色
//     await loadSystemRoles();
//   });

// 申請性質切換 ---------------
/**
 * 處理申請性質變更 (新增 A / 廢止 D)
 * - A: 清空所有角色和功能資料，允許手動輸入，呼叫新增 API
 * - D: 載入使用者已授權角色，自動選擇第一個角色種類和角色
 */
const onRadioApplyTypeChange = () =>
  executeWithLoading('cmdApplyType', async () => {
    // ⭐ 防止快速切換：如果正在處理申請性質變更，則忽略新的變更
    if (isHandlingApplyTypeChange.value) {
      return;
    }

    // ⭐ 移除 queryStatus 檢查，允許申請性質切換
    // 原邏輯會阻止申請性質 D 時載入資料

    if (!formData.applyType) {
      return;
    }

    // ⭐ 設定處理中標記，防止快速重複切換
    isHandlingApplyTypeChange.value = true;

    try {
      // ⭐ 重置 queryStatus，允許載入新資料
      queryStatus.value = 'Init';

      previousApplyType.value = formData.applyType;

      if (formData.applyType === 'A') {
        await handleApplyTypeAdd();
      } else if (formData.applyType === 'D') {
        await handleApplyTypeRemove();
      }
    } finally {
      // ⭐ 處理完成後釋放鎖定，允許下一次切換
      isHandlingApplyTypeChange.value = false;
    }
  });

/**
 * 處理申請性質 A (新增) 邏輯
 * - 清空所有角色和功能相關欄位
 * - 從 initData 載入的 roleKindList 恢復 roleKindOptions（作為下拉選單）
 * - 如果 systemId 存在，呼叫新增 API 載入片語
 */
const handleApplyTypeAdd = async () => {
  // ⭐ 清除所有驗證錯誤（切換申請性質時重置驗證狀態）
  clearValidationErrors();

  // 清空角色相關欄位
  formData.roleKind = '';
  formData.customRoleId = '';
  formData.customRoleName = '';
  formData.roleDesc = '';
  formData.applyDesc = '';

  // ⭐ 重置 lastRoleId，允許重新載入相同角色的資料
  lastRoleId.value = null;

  // 清空功能權限資料
  formData.functionTable = [];
  searchStore.setApplyItems([]);
  clearApplyItemChanges();
  clearRoleFunctionMapping();
  resetRoleSelection(formData);

  // ⭐ 恢復 roleKindOptions：從 systemStore 或 initData 載入的 roleKindList
  // applyType = 'A' 時，使用初始化時載入的角色種類清單作為下拉選單
  const storedRoleKindOptions = systemStore.roleKindOptions;
  if (
    storedRoleKindOptions &&
    Array.isArray(storedRoleKindOptions) &&
    storedRoleKindOptions.length > 0
  ) {
    roleKindOptions.value = storedRoleKindOptions;
  } else {
    // 如果 store 中沒有，清空 roleKindOptions（等待使用者選擇系統後重新載入）
    roleKindOptions.value = [];
  }

  // 防呆：systemId 為空時不呼叫 API
  if (!formData.systemId) {
    return;
  }

  const params = createApiParams(
    {
      applyType: formData.applyType,
      systemId: formData.systemId
    },
    'radioButtonAdd'
  );

  await iamnc2010.addApplicationType(params);
};

/**
 * 處理申請性質 D (廢止) 邏輯
 * - 載入使用者已授權角色清單
 * - 自動選擇第一個角色種類和該種類的第一個角色
 * - 呼叫 handleRoleIdChange 載入角色詳細功能權限
 */
const handleApplyTypeRemove = async () => {
  isLoadingRoles.value = true;

  try {
    // ⭐ 清除所有驗證錯誤（切換申請性質時重置驗證狀態）
    clearValidationErrors();

    // ⭐ 立即清空功能權限表格，避免快速切換時顯示舊資料
    formData.functionTable = [];
    searchStore.setApplyItems([]);
    clearRoleFunctionMapping();

    // 重置角色相關狀態
    formData.roleKind = null;
    formData.customRoleId = null;
    formData.customRoleName = null;
    roleKindOptions.value = [];

    // ⭐ 重置 lastRoleId，允許重新載入相同角色的資料
    lastRoleId.value = null;

    // 呼叫統一的 API 載入函數
    const success = await loadAuthorizedRoles();

    if (!success) {
      return;
    }
    // 自動選擇第一個角色種類和角色
    await autoSelectFirstRoleKindAndRole();
    controlDisabled.cmdRoleKind = false;
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC2010S01] handleApplyTypeRemove - 錯誤:', error);

    // 清空所有資料
    roleKindOptions.value = [];
    rolesList.value = [];
    clearRoleFunctionMapping();
    resetRoleSelection(formData);
  } finally {
    isLoadingRoles.value = false;
  }
};

/**
 * 處理廢止申請類型 API 回應
 * @param {Object} data - API 回應資料
 */
const processRemoveApplicationTypeResponse = (data) => {
  // 設定申請說明（片語）
  if (data.phase) {
    formData.applyDesc = data.phase.label;
  }

  // 設定已授權角色清單
  if (data.authorityRoleList) {
    rolesList.value = data.authorityRoleList;
    systemStore.setAllRoles(rolesList.value);
  }

  // 設定角色種類選項
  if (data.roleKindList) {
    roleKindOptions.value = data.roleKindList;
  }

  // 清空申請項目
  clearRoleFunctionMapping();
};

/**
 * 自動選擇第一個角色種類和該種類的第一個角色
 */
const autoSelectFirstRoleKindAndRole = async () => {
  if (roleKindOptions.value.length === 0) {
    return;
  }

  const firstRoleKind = roleKindOptions.value[0].value;
  formData.roleKind = firstRoleKind;

  // 過濾該種類的角色
  const filteredRoles = rolesList.value.filter((role) => role.roleKind === firstRoleKind);

  if (filteredRoles.length === 0) {
    return;
  }

  const [firstRole] = filteredRoles;
  const roleId = firstRole.value || firstRole.roleId;

  // 設定角色基本資訊
  formData.customRoleId = roleId;
  formData.customRoleName = firstRole.label || firstRole.roleName;
  formData.roleDesc = firstRole.roleDesc || '';

  // 等待 DOM 更新
  await nextTick();

  // 自動載入角色詳細功能權限
  await handleRoleIdChange(roleId, true);
};

const resetRoleSelection = (formData) => {
  formData.roleKind = null;
  formData.roleId = null;
  formData.roleName = null;
  rolesList.value = [];
  roleKindOptions.value = [];
};

// ========================================
// 資料處理輔助函數
// ========================================

/**
 * 處理系統清單資料
 */
const handleSystemListData = (systemList) => {
  if (!systemList || !Array.isArray(systemList)) {
    return [];
  }
  return systemList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
};

/**
 * 處理分區代碼資料
 * 過濾規則：
 * 1. 排除 "局本部"、"全局"、"全署" 等項目
 * 2. 當有重複的 value 時，保留最後一個（例如：0-局本部 vs 0-署本部，保留署本部）
 */
const handleBranchCodeListData = (branchCodeList) => {
  if (!branchCodeList || !Array.isArray(branchCodeList)) {
    return [];
  }

  // 使用 Map 處理重複的 value（Map 會自動覆蓋，保留最後一個）
  const branchMap = new Map();

  branchCodeList.forEach((item) => {
    // 排除不需要的項目：局本部、全局、全署
    if (
      item.label.includes('局本部') ||
      item.label.includes('全局') ||
      item.label.includes('全署')
    ) {
      return;
    }

    // 將項目加入 Map（如果 value 重複，會覆蓋前一個）
    branchMap.set(item.value, {
      value: item.value,
      label: `${item.value} - ${item.label}`
    });
  });

  // 轉換 Map 為陣列並返回
  return Array.from(branchMap.values());
};

/**
 * 根據分區代碼查找分區名稱
 * @param {string} branchCode - 分區代碼
 * @returns {string} 分區名稱
 */
const getBranchName = (branchCode) => {
  if (!branchCode) {
    return '';
  }
  // ⭐ 檢查 branchCodeOptions 是否已載入
  if (!branchCodeOptions.value || branchCodeOptions.value.length === 0) {
    return '';
  }
  const branch = branchCodeOptions.value.find((b) => b.value === branchCode);
  if (!branch) {
    return '';
  }
  const parts = branch.label.split('-').map((p) => p.trim());
  return parts.length > 1 ? parts.slice(1).join('-') : '';
};

/**
 * 設置填表人資訊（共用函數）
 * 從 authContext 取得登入者資訊並設置到 formData
 */
const setSubmitterInfo = () => {
  // 設置填表人基本資訊
  formData.submitterId = authContext.userId || '';
  formData.submitterName = authContext.userName || '';
  formData.submitBranchCode = authContext.branchCode || '';
  formData.submitOuId = authContext.ouId || '';
  formData.submitOuName = authContext.ouName || '';
  formData.submitOrgLevelId = loginUserInfo.orgLevelId || null;
  formData.branchCode = authContext.branchCode || '';
  formData.submitBranchName = getBranchName(authContext.branchCode);

  // 設置申請人資訊（預設為填表人）
  formData.applyerId = authContext.userId || '';
  formData.applyerName = authContext.userName || '';
  formData.applyerOuId = authContext.ouId || '';

  // ⭐ 設置角色建立單位（與填表人原隸屬單位相同）
  formData.customRoleMgrOuId = authContext.ouId || '';
  formData.customRoleMgrOuName = authContext.ouName || '';
};

// ========================================
// 資料處理函數
// ========================================

// 將資料存入 systemStore
function saveDataToStore() {
  systemStore.setSystemOptions(systemOptions.value);
  systemStore.setBranchCodeOptions(branchCodeOptions.value);
  systemStore.setUserInfo(loginUserInfo);
  // ⭐ 儲存 roleKindOptions 以供 applyType = 'A' 時使用
  if (roleKindOptions.value && roleKindOptions.value.length > 0) {
    systemStore.setRoleKindOptions(roleKindOptions.value);
  }
}

// 從 systemStore 恢復資料
const restoreDataFromStore = () => {
  systemOptions.value = systemStore.systemOptions;
  branchCodeOptions.value = systemStore.branchCodeOptions;

  dynamicOptions.systemId = systemOptions.value;
  dynamicOptions.branchCode = branchCodeOptions.value;

  // 恢復 loginUserInfo
  if (systemStore.userInfo && Object.keys(systemStore.userInfo).length > 0) {
    loginUserInfo.userId = systemStore.userInfo.userId || authContext.userId;
    loginUserInfo.userName = systemStore.userInfo.userName || authContext.userName;
    loginUserInfo.branchCode = systemStore.userInfo.branchCode || authContext.loginBranchCode;
    loginUserInfo.branchName = systemStore.userInfo.branchName || '';
    loginUserInfo.ouId = systemStore.userInfo.ouId || authContext.ouId;
    loginUserInfo.ouName = systemStore.userInfo.ouName || authContext.ouName;
    loginUserInfo.orgLevelId = systemStore.userInfo.orgLevelId;

    // 只有在 Init 狀態（沒有載入具體資料）時才恢復填表人資訊
    if (queryStatus.value === 'Init') {
      // 重新設置填表人資訊（從 authContext 取得）
      setSubmitterInfo();
    }
  }

  // ⭐ 恢復角色種類選項（2010 特有）
  if (systemStore.roleKindOptions && systemStore.roleKindOptions.length > 0) {
    roleKindOptions.value = systemStore.roleKindOptions;
  }
};

// 初始化
const initializeData = async (forceInit = false) => {
  // 檢查是否需要強制重新初始化（HMR 或 store 被清空）
  const hasStoreData = systemStore.hasSystemOptions() && systemStore.hasBranchCodeOptions();
  const needsForceInit = !hasStoreData && isInitialized.value;

  let force = forceInit;
  if (needsForceInit) {
    force = true;
    isInitialized.value = false;
  }

  // 避免重複初始化
  if (isInitialized.value && !force) {
    return;
  }

  // 如果已有進行中的初始化，等待它完成
  if (initializationPromise.value && !force) {
    return await initializationPromise.value;
  }

  // 強制重新初始化時清除舊的 promise
  if (force) {
    initializationPromise.value = null;
  }

  initializationPromise.value = loadingStore.withLoading(async () => {
    isInitializing.value = true;

    // 確保 authContext 有完整資料（從 localStorage 補充）
    ensureAuthContext();

    // 優先從 systemStore 讀取已存在的資料（從 S02 返回時使用）
    // ⚠️ 但如果是強制重新初始化（清除表單），則不使用 store 資料
    const hasAllData = systemStore.hasSystemOptions() && systemStore.hasBranchCodeOptions();

    if (hasAllData && !force) {
      restoreDataFromStore();
      isInitialized.value = true;
      return Promise.resolve();
    }

    try {
      // 調用初始化 API
      const initData = await iamnc2010.initData();

      if (initData && initData.data) {
        // 處理系統清單
        const systemListData = initData.data.systemList;

        if (systemListData && Array.isArray(systemListData) && systemListData.length > 0) {
          systemOptions.value = handleSystemListData(systemListData);
          dynamicOptions.systemId = systemOptions.value;
        }

        // 處理分區代碼清單
        const branchCodeListData = initData.data.branchCodeList;
        if (
          branchCodeListData &&
          Array.isArray(branchCodeListData) &&
          branchCodeListData.length > 0
        ) {
          branchCodeOptions.value = handleBranchCodeListData(branchCodeListData);
          dynamicOptions.branchCode = branchCodeOptions.value;
        }

        // 處理角色種類（2010 特有）
        const roleKindData = initData.data.roleKindList;
        if (roleKindData && Array.isArray(roleKindData) && roleKindData.length > 0) {
          roleKindOptions.value = roleKindData;
        }

        // 設置登入者資訊到 loginUserInfo（用於後續參考）
        const tempUserInfo = initData.data.userInfo;

        if (tempUserInfo) {
          loginUserInfo.userId = tempUserInfo.userId || authContext.userId;
          loginUserInfo.userName = tempUserInfo.userName || authContext.userName;
          loginUserInfo.ouId = tempUserInfo.ouId;
          loginUserInfo.ouName = tempUserInfo.ouName;
          loginUserInfo.branchCode = tempUserInfo.branchCode || authContext.branchCode;
          loginUserInfo.orgLevelId = tempUserInfo.orgLevelId;
          loginUserInfo.branchName = getBranchName(
            loginUserInfo.branchCode || authContext.branchCode
          );
        }

        // 直接設置 formData 的填表人資訊（從 authContext 取得，因為填表人就是登入者）
        setSubmitterInfo();

        saveDataToStore();

        // 更新 dynamicOptions 以觸發查詢彈窗響應式更新
        dynamicOptions.branchCode = branchCodeOptions.value;

        // ⚠️ 設置追蹤值（記錄當前的 applyType 和 roleKind）
        previousApplyType.value = formData.applyType;
        previousRoleKind.value = formData.roleKind;

        isInitialized.value = true;
        queryStatus.value = 'Init';
      }
    } catch (error) {
      initializationPromise.value = null;
      isInitialized.value = false;
      const errorMessage = getErrorMessage(error, '初始化失敗');
      alertStore.show(errorMessage, 'danger');
      throw error;
    } finally {
      isInitializing.value = false;
    }
  }, '初始化資料中...');

  return await initializationPromise.value;
};

// 處理角色ID變更（使用者手動選擇時）
// isAutoSelect: 是否為自動選擇（不顯示警告訊息）
const handleRoleIdChange = async (newRoleId, isAutoSelect = false) => {
  // ⭐ 修改：只在查詢回填狀態時才阻止變更
  // 允許申請性質 D 切換時載入資料
  if ((queryStatus.value === 'HasData' || queryStatus.value === 'HasDatum') && !isAutoSelect) {
    return;
  }

  if (!newRoleId) {
    return;
  }

  // 防止重複執行：檢查是否正在處理或 roleId 沒有改變
  if (isHandlingRoleChange.value || lastRoleId.value === newRoleId) {
    return;
  }

  // 設定處理中標記
  isHandlingRoleChange.value = true;
  lastRoleId.value = newRoleId;

  try {
    // 根據選中的角色ID自動設定對應的角色資訊（從本地資料）
    const selectedOption = roleOptions.value.find((option) => option.value === newRoleId);
    if (selectedOption) {
      const labelParts = selectedOption.label.split('-');
      formData.customRoleName = labelParts[1]?.trim() || selectedOption.label;
      formData.roleDesc = selectedOption.roleDesc || '';
    }

    // 呼叫 API 載入角色功能資料（API 回傳的資料會覆蓋上面的本地資料）
    const params = createApiParams(
      {
        SystemId: formData.systemId,
        RoleKind: formData.roleKind,
        RoleId: newRoleId
      },
      'roleList'
    );

    const response = await iamnc2010.getRoleFunctionMappingCurrent(params);

    if (response && response.result && response.data) {
      // 從 API 回傳資料更新欄位（會覆蓋本地資料）
      if (response.data.createOuId) {
        formData.customRoleMgrOuId = response.data.createOuId;
      }
      if (response.data.createOuName) {
        formData.customRoleMgrOuName = response.data.createOuName;
      }
      if (response.data.roleDesc) {
        formData.roleDesc = response.data.roleDesc;
      }

      // 檢查功能權限資料是否為空
      const functions = response.data.functions || response.data.functionList || [];

      // ⭐ 處理會審單位清單：從 functions 中提取並排除填表人單位
      const submitterOuId = formData.submitOuId;
      formData.jointReviewList = extractJointReviewListFromFunctions(functions, submitterOuId);

      if (functions.length === 0) {
        // 功能權限為空
        // 只有在非自動選擇時才顯示警告訊息
        if (!isAutoSelect) {
          alertStore.show('此角色目前沒有設定任何功能權限', 'warning');
        }
        clearRoleFunctionMapping();
      } else {
        // 功能權限不為空，設定到 store 中供 FunctionTableSection 使用
        setRoleFunctionMapping(response.data);
      }
    } else {
      // API 回應失敗或無資料
      // 只有在非自動選擇時才顯示警告訊息
      if (!isAutoSelect) {
        alertStore.show('無法載入角色功能權限資料', 'warning');
      }
      clearRoleFunctionMapping();
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '載入角色資料失敗');
    // 只有在非自動選擇時才顯示錯誤訊息
    if (!isAutoSelect) {
      alertStore.show(errorMessage, 'danger');
    }
    clearRoleFunctionMapping();
  } finally {
    // 重置處理中標記
    isHandlingRoleChange.value = false;
  }
};

/**
 * 批次驗證欄位並收集錯誤訊息
 * @param {Array} fieldConfigs - 欄位配置 [{ fieldName, errorMessage }]
 * @returns {Array} 錯誤訊息陣列
 */
const batchValidateFields = (fieldConfigs) => {
  const errors = [];

  fieldConfigs.forEach(({ fieldName, errorMessage }) => {
    // ⭐ 修正：傳入欄位值以正確驗證
    validateField(fieldName, formData[fieldName]);
    if (validationErrors[fieldName]) {
      errors.push(errorMessage);
    }
  });

  return errors;
};

/**
 * 驗證功能清單
 * @param {Array} functionList - 功能清單
 * @returns {Array} 錯誤訊息陣列
 */
const validateFunctionList = (functionList) => {
  const errors = [];

  // 功能清單不可為空
  if (!functionList || functionList.length === 0) {
    errors.push('請至少選擇一個申請項目');
    return errors;
  }

  // 過濾出有異動標記的項目（txtMark 為 'A' 或 'D'）
  const changedFunctions = functionList.filter(
    (item) => item.txtMark === 'A' || item.txtMark === 'D'
  );

  if (changedFunctions.length === 0) {
    errors.push('請至少選擇一個有異動的申請項目');
  }

  // 驗證每個功能項目的必填欄位（參考 IAMNC1050）
  functionList.forEach((item, index) => {
    const fieldErrors = [];

    // FunctionId - 必填
    if (!item.functionId && !item.funId && !item.funtionId) {
      fieldErrors.push('功能代號');
    }

    // FunctionName - 必填
    if (!item.functionName && !item.funName) {
      fieldErrors.push('功能名稱');
    }

    if (fieldErrors.length > 0) {
      errors.push(`第 ${index + 1} 個功能項目缺少必填欄位: ${fieldErrors.join(', ')}`);
    }
  });

  return errors;
};

/**
 * 驗證送出前的所有必填欄位（批次驗證模式）
 * 同時更新視覺化驗證狀態（validationErrors）
 * @returns {Object} { isValid: boolean, errors: string[], functionList: Array }
 */
const validateSubmitData = () => {
  // ========================================
  // 1. 驗證基本資料必填欄位（批次驗證）
  // ========================================
  const fieldValidationConfig = [
    { fieldName: 'applyType', errorMessage: '請選擇申請性質' },
    { fieldName: 'applyDesc', errorMessage: '請輸入用途說明' },
    { fieldName: 'systemId', errorMessage: '請選擇應用系統' },
    { fieldName: 'submitterId', errorMessage: '申請人代碼不可為空' },
    { fieldName: 'submitBranchCode', errorMessage: '申請人原屬分區別不可為空' },
    { fieldName: 'submitOuId', errorMessage: '申請人隸屬組織單位代碼不可為空' },
    { fieldName: 'submitOrgLevelId', errorMessage: '申請人職等不可為空' },
    { fieldName: 'customRoleId', errorMessage: '請輸入角色代號' },
    { fieldName: 'customRoleName', errorMessage: '請輸入角色名稱' },
    { fieldName: 'customRoleMgrOuId', errorMessage: '角色建立單位不可為空' },
    { fieldName: 'roleType', errorMessage: '請選擇角色類型' },
    { fieldName: 'roleKind', errorMessage: '請選擇角色種類' },
    { fieldName: 'roleDesc', errorMessage: '請輸入角色說明' }
  ];

  const errors = batchValidateFields(fieldValidationConfig);

  // ========================================
  // 2. 驗證功能清單 (Functions)
  // ========================================
  const functionList = searchStore.applyItems || [];
  const functionErrors = validateFunctionList(functionList);
  errors.push(...functionErrors);

  // 計算有異動的項目（用於返回）
  const changedFunctions = functionList.filter(
    (item) => item.txtMark === 'A' || item.txtMark === 'D'
  );

  // ========================================
  // 3. 返回驗證結果
  // ========================================
  return {
    isValid: errors.length === 0,
    errors,
    functionList,
    changedFunctions
  };
};

const submit = async () => {
  await executeWithLoading('cmdIns', async () => {
    // ========================================
    // ✅ 步驟1：驗證所有必填欄位
    // ========================================
    const validation = validateSubmitData();

    if (!validation.isValid) {
      // 顯示第一個錯誤訊息
      const errorMessage = validation.errors[0] || '請填寫必填欄位';
      alertStore.show(errorMessage, 'danger');
      // eslint-disable-next-line no-console
      console.error('[IAMNC2010S01] 驗證失敗:', validation.errors);
      return;
    }

    const { functionList } = validation;

    // ========================================
    // ✅ 步驟2：轉換為後端期望的格式
    // ========================================
    const formattedFunctions = functionList.map((item) => {
      // ⭐ 處理 MgrOuId：提取單位代碼（移除 " - 單位名稱" 部分）
      let mgrOuId = item.mgrOuId || item.manageFunctionOuId || item.mangeeFunctionOuId || '';

      if (mgrOuId && typeof mgrOuId === 'string' && mgrOuId.includes(' - ')) {
        // 如果是 "BSC0D - 臺北業務組承保三科" 格式，只取前面的代碼部分
        mgrOuId = mgrOuId.split(' - ')[0].trim();
      }

      let ButtonList = [];
      item.permissionsList.map((p) => {
        if (p.isChecked) {
          ButtonList.push(p.permissionsId);
        }
      });

      return {
        FunctionId: item.functionId || item.funtionId || item.funId || '',
        FunctionName: item.functionName || item.funName || '',
        FunctionDesc: item.functionDesc || item.funDesc || item.roleDesc || '',
        MgrOuId: mgrOuId, // ⭐ 只送出單位代碼，不包含名稱（符合資料庫 30 字元限制）
        DataTxtMark: item.txtMark || '', // 有異動的會有 'A' 或 'D'，沒異動的是空字串
        IsSensitiveMark: item.isSensitive ? 'Y' : 'N',
        PermissionsList: item.permissionsList,
        ButtonId: ButtonList
      };
    });

    // ========================================
    // ✅ 步驟3：收集會審單位清單 (List<string> 格式)
    // ========================================
    // ⭐ 從 functionList 中即時提取所有 mgrOuId，排除填表人單位
    const ouSet = new Set();
    const submitterOuId = formData.submitOuId ? String(formData.submitOuId).trim() : '';

    functionList.forEach((func) => {
      const mgrOuId = func.mgrOuId || func.manageFunctionOuId || func.mangeeFunctionOuId || '';

      if (mgrOuId && typeof mgrOuId === 'string') {
        // MgrOuId 可能是 "BSC0D - 臺北業務組承保三科" 格式，提取前面的 ouId
        const ouId = mgrOuId.split('-')[0].trim();

        // 排除填表人單位和空值
        if (ouId && ouId !== submitterOuId) {
          ouSet.add(ouId);
        }
      }
    });

    const reviewUnits = Array.from(ouSet).sort();

    try {
      // ========================================
      // ✅ 步驟4：建立 API 參數
      // ========================================
      const params = createApiParams(
        {
          ApplyType: formData.applyType,
          ApplyDesc: formData.applyDesc,
          SystemId: formData.systemId,
          SubmitterId: formData.submitterId,
          SubmitBranchCode: formData.submitBranchCode,
          SubmitOuId: formData.submitOuId,
          SubmitOrgLevelId: String(formData.submitOrgLevelId || ''),
          RoleId: formData.customRoleId,
          RoleName: formData.customRoleName,
          AuthOuId: formData.customRoleMgrOuId || formData.submitOuId,
          RoleType: formData.roleType,
          RoleKind: formData.roleKind,
          RoleDesc: formData.roleDesc,
          Functions: formattedFunctions,
          JointReviewList: reviewUnits
        },
        'submit'
      );

      // ========================================
      // ✅ 步驟6：呼叫 API 送出申請
      // ========================================
      const response = await iamnc2010.submitPermissionApplication(params);

      if (response && response.result) {
        // ⭐ 取得 API 回傳的資訊
        const responseData = response.data || {};
        const applyNo = responseData.applyNo || '';
        const thisFlowOrder = responseData.thisFlowOrder || '';
        const thisFlowOrderName = responseData.thisFlowOrderName || '';

        // ⭐ 更新 formData 顯示回傳資訊（保留其他欄位不變）
        formData.applyNo = applyNo;
        formData.thisFlowOrder = thisFlowOrder;
        formData.thisFlowOrderName = thisFlowOrderName;

        // ⭐ 如果 API 有回傳其他欄位，也需要更新（但要保留原有值）
        // 例如：角色建立單位通常不會被清空，除非 API 明確回傳了新值
        if (responseData.authOuId) {
          formData.customRoleMgrOuId = responseData.authOuId;
        }
        if (responseData.authOuName) {
          formData.customRoleMgrOuName = responseData.authOuName;
        }

        // ⭐ 組合成功訊息
        let successMessage = '申請已成功送出';
        if (applyNo) {
          successMessage += `\n申請表單編號: ${applyNo}`;
        }
        if (thisFlowOrder) {
          successMessage += `\n目前流程階段: ${thisFlowOrder}`;
          if (thisFlowOrderName) {
            successMessage += ` - ${thisFlowOrderName}`;
          }
        }

        // ⭐ 送出表單後，Disable按鈕權利
        formData.functionTable.permissionsList = formData.functionTable.forEach((t) => {
          t.permissionsList.forEach((p) => {
            p.disabled = true;
          });
        });

        alertStore.show(successMessage, 'success');
        queryStatus.value = 'HasDatum';
      } else {
        // ⭐ API 回傳失敗時顯示 alert
        const errorMessage = response?.message || '申請失敗，請稍後再試';
        alertStore.show(errorMessage, 'danger');
        // eslint-disable-next-line no-console
        console.error('[IAMNC2010S01] ❌ 申請失敗:', response);
      }
    } catch (error) {
      // ⭐ 例外錯誤時顯示 alert
      const errorMessage =
        error?.response?.data?.message || error?.message || '申請失敗，請稍後再試';
      alertStore.show(errorMessage, 'danger');
      // eslint-disable-next-line no-console
      console.error('[IAMNC2010S01] ❌ 申請例外錯誤:', error);
    }
  });
};

// 刪除申請
const deleteApplicationByKey = async () => {
  if (!formData.applyNo) {
    alertStore.show('請先選擇要刪除的申請單', 'warning');
    return;
  }

  // ✅ 確認刪除對話框
  const confirmed = window.confirm(
    `確定要刪除申請單「${formData.applyNo}」嗎？\n\n` +
      `申請日期：${formData.applyDate || '未知'}\n` +
      `申請人：${formData.submitterName || '未知'} (${formData.submitterId || '未知'})\n` +
      `申請說明：${formData.applyDesc || '未知'}\n` +
      `申請類型：${formData.applyType === 'A' ? '新增' : formData.applyType === 'M' ? '修改' : formData.applyType === 'D' ? '刪除' : '未知'}\n\n` +
      `此操作無法復原，請確認！`
  );

  if (!confirmed) {
    return; // 使用者取消刪除
  }

  await executeWithLoading('cmdDel', async () => {
    // 呼叫 API 刪除申請單
    const response = await iamnc2010.deletePermissionApplication(formData.applyNo);

    if (response && response.result) {
      alertStore.show('刪除成功', 'success');
      // 刪除成功後，清除表單
      onClear();
      await initializeData();
    } else {
      const errorMessage = response.message ? response.message : '刪除失敗';
      alertStore.show(errorMessage, 'danger');
    }
  });
};

// 清除表單
async function onClear() {
  await executeWithLoading('cmdCls', async () => {
    try {
      // 清除 formData 中的陣列（保持響應式）
      formData.functionTable.splice(0);
      formData.jointReviewList.splice(0);
      formData.jonintReviewOrderList.splice(0);

      // 申請基本資料
      formData.applyDate = defaultData.applyDate;
      formData.applyNo = defaultData.applyNo;
      formData.thisFlowOrder = defaultData.thisFlowOrder;
      formData.thisFlowOrderName = defaultData.thisFlowOrderName;
      formData.approvalDate = defaultData.approvalDate;
      formData.decideMark = defaultData.decideMark;
      formData.loginBranchCode = defaultData.loginBranchCode;

      // 角色相關資料
      formData.systemId = defaultData.systemId;
      formData.roleType = defaultData.roleType;
      formData.roleKind = defaultData.roleKind;
      formData.roleCreatingUnitId = defaultData.roleCreatingUnitId;
      formData.roleCreatingUnitName = defaultData.roleCreatingUnitName;
      formData.applyType = defaultData.applyType;
      formData.customRoleId = defaultData.customRoleId;
      formData.customRoleName = defaultData.customRoleName;
      formData.customRoleMgrOuId = defaultData.customRoleMgrOuId;
      formData.customRoleMgrOuName = defaultData.customRoleMgrOuName;
      formData.roleDesc = defaultData.roleDesc;
      formData.applyDesc = defaultData.applyDesc;

      // 送件者資訊
      formData.submitterId = defaultSubmitterInfo.submitterId;
      formData.submitterName = defaultSubmitterInfo.submitterName;
      formData.submitOuId = defaultSubmitterInfo.submitOuId;
      formData.submitOuName = defaultSubmitterInfo.submitOuName;
      formData.submitOrgLevelId = defaultSubmitterInfo.submitOrgLevelId;
      formData.submitBranchCode = defaultSubmitterInfo.submitBranchCode;
      formData.submitBranchName = defaultSubmitterInfo.submitBranchName;

      // 申請人資訊（預設為填表人）
      formData.applyerId = defaultSubmitterInfo.submitterId;
      formData.applyerName = defaultSubmitterInfo.submitterName;
      formData.applyerOuId = defaultSubmitterInfo.submitOuId;
      formData.branchCode = defaultSubmitterInfo.submitBranchCode;

      // ✅ 徹底清除查詢回填時可能添加的所有額外欄位
      delete formData.currentFlowOrder;
      delete formData.currentFlowOrderName;
      delete formData.decideDate;
      delete formData.decideMarkName;

      // 重新設置填表人資訊（從 authContext 取得，確保 submitBranchName 等欄位正確）
      setSubmitterInfo();

      // 清除相關資料
      clearApplyItemChanges(); // 清除異動清單
      clearRoleFunctionMapping(); // 清除角色功能對應
      searchStore.setApplyItems([]); // 清空 searchStore 中的 applyItems

      // ⭐ 清除所有驗證錯誤狀態（紅框）
      clearValidationErrors();

      // ⭐ 重置追蹤變數
      previousApplyType.value = null;
      previousRoleKind.value = null;
      isHandlingRoleChange.value = false;
      lastRoleId.value = null;

      // ⭐ 重置查詢狀態為初始化狀態
      queryStatus.value = 'Init';

      // 清空按鈕覆蓋狀態
      Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

      alertStore.show('表單已清除', 'success');
    } catch (err) {
      const errorMessage = getErrorMessage(err.response?.data || err, '清除表單失敗');
      alertStore.show(errorMessage, 'danger');
    }
  });
}

// ========================================
// 生命週期
// ========================================

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 */
onMounted(() => {
  // 在鉤子內部執行非同步操作
  initializeData()
    .then(() => {
      setupModalCallback();
    })
    .catch((error) => {
      alertStore.show('頁面初始化失敗', 'danger');
      // eslint-disable-next-line no-console
      console.error('[IAMNC2010S01] onMounted - 初始化失敗', error);
    });
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 */
onActivated(() => {
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  setupModalCallback();

  // 檢查是否有 pendingEvent（從 S02 回來）
  const hasPendingEvent = searchStore.hasPendingEvent();

  if (hasPendingEvent) {
    const pendingData = searchStore.consumePendingEvent();
    if (pendingData) {
      handleQuerySelection(pendingData);
    }
    return;
  }

  // ⭐ 檢查是否因為熱更新導致資料遺失，需要重新初始化
  // 如果下拉選單沒有資料，但頁面顯示已初始化，表示發生了熱更新
  const hasData =
    systemOptions.value &&
    branchCodeOptions.value &&
    systemOptions.value.length > 0 &&
    branchCodeOptions.value.length > 0;
  if (!hasData && isInitialized.value) {
    initializeData(true).catch((error) => {
      // eslint-disable-next-line no-console
      console.error('[IAMNC2010S01] onActivated - 重新初始化失敗', error);
    });
  }
});

onBeforeUnmount(() => {
  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC2010S01') {
    searchStore.clearModalCallback();
  }
});
</script>

<style lang="scss" scoped>
/* Loading 覆蓋層樣式：覆蓋功能權限表格區域 */
.position-relative {
  position: relative;
}

.loading-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(255, 255, 255, 0.95);
  backdrop-filter: blur(2px);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  z-index: 100;
  border-radius: 0.5rem;
}

.loading-spinner {
  width: 3rem;
  height: 3rem;
  color: #00848c;
  margin-bottom: 1rem;
}

.loading-text {
  color: #00848c;
  font-size: 1rem;
  font-weight: 600;
  margin: 0;
  text-align: center;
  animation: pulse 1.5s ease-in-out infinite;
}

@keyframes pulse {
  0%,
  100% {
    opacity: 1;
  }
  50% {
    opacity: 0.6;
  }
}
</style>
