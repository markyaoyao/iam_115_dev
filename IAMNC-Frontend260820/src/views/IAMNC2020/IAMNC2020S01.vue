<template>
  <div>
    <!-- <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="controlDisabled"
        :buttonLoading="buttonLoading"
        @submit="submit"
        @delete="deleteApplicationByKey"
        @query="onQuery"
        @clear="clear"
        @back="$router.back()"
      />
    </div> -->
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="20">
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{
                    'form-grid__label--error':
                      validationErrors.applyerId || validationErrors.applyerName
                  }"
                  for="applyer"
                >
                  <!-- 使用者 -->
                  <BButton
                    :disabled="controlDisabled.cmdSearchUser || buttonLoading.cmdSearchUser"
                    @click="clickSearchUser"
                  >
                    <span
                      v-if="buttonLoading.cmdSearchUser"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    選擇使用者
                  </BButton>
                </label>
                <div class="inline-flex-group gap-3">
                  <BFormTextarea
                    id="selectedUserText"
                    :model-value="selectedUserText"
                    rows="3"
                    disabled
                    style="width: 480px"
                  />
                  <!-- <BButton
                    :disabled="
                      controlDisabled.cmdAuthorizedSearch || buttonLoading.cmdAuthorizedSearch
                    "
                    @click="queryAuthorizedSearch"
                  >
                    <span
                      v-if="buttonLoading.cmdAuthorizedSearch"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    已授權查詢
                  </BButton> -->
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{
                    'form-grid__label--error':
                      validationErrors.applyerId || validationErrors.applyerName
                  }"
                  for="applyer"
                >
                  使用者
                </label>
                <div class="inline-flex-group gap-3" style="width: 70%">
                  <BFormInput
                    id="applyerId"
                    :model-value="formData.applyerId"
                    type="text"
                    class="user-input"
                    :class="{ 'is-invalid': validationErrors.applyerId }"
                    style="width: 60%"
                    :disabled="true"
                    @update:model-value="(val) => (formData.applyerId = val)"
                    @blur="validateField('applyerId')"
                  />
                  <BFormInput
                    id="applyerName"
                    :model-value="formData.applyerName"
                    type="text"
                    class="user-input"
                    :class="{ 'is-invalid': validationErrors.applyerName }"
                    :disabled="true"
                    @update:model-value="(val) => (formData.applyerName = val)"
                    @blur="validateField('applyerName')"
                  />
                  <BButton
                    :disabled="controlDisabled.cmdSearchUser || buttonLoading.cmdSearchUser"
                    @click="clickSearchUser"
                  >
                    <span
                      v-if="buttonLoading.cmdSearchUser"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    尋找...
                  </BButton>
                  <BButton
                    :disabled="
                      controlDisabled.cmdAuthorizedSearch || buttonLoading.cmdAuthorizedSearch
                    "
                    @click="queryAuthorizedSearch"
                  >
                    <span
                      v-if="buttonLoading.cmdAuthorizedSearch"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    已授權查詢
                  </BButton>

                  <label class="pair-label" for="userRoleBranchCode">申請分區別</label>
                  <BaseSelect
                    v-model="formData.userRoleBranchCode"
                    :options="branchCodeOptions"
                    :disabled="controlDisabled.cmdSystemList"
                  />
                </div>
              </div>
            </div>
          </BaseCol> -->

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <!-- <div class="form-pair">
                <label class="pair-label" for="userRoleBranchCode">申請分區別</label>
                <BaseSelect
                  v-model="formData.userRoleBranchCode"
                  :options="branchCodeOptions"
                  :disabled="controlDisabled.cmdSystemList"
                  :menuWidth="'180px'"
                  style="width: 180px"
                />
              </div> -->
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.systemId }"
                  for="systemId"
                >
                  應用系統
                </label>
                <BaseSelect
                  :model-value="formData.systemId"
                  :options="systemOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdSystemList"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  required
                  @update:model-value="onSystemChange"
                  @blur="validateField('systemId')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="applyType"> 申請類別 </label>
                <BFormRadioGroup
                  id="applyType"
                  v-model="formData.applyType"
                  :options="applyTypeOptions"
                  :disabled="controlDisabled.cmdRadioApplyType"
                  name="applyType"
                  style="display: flex"
                  @blur="validateField('applyType')"
                  @change="onRadioApplyTypeChange"
                />
              </div>
              <!-- <div class="form-pair">
                <label class="pair-label pair-label-lg" for="multiUserMark"
                  >同單位多人申請相同權限</label
                >
                <BFormCheckbox
                  id="multiUserMark"
                  v-model="formData.multiUserMark"
                  type="checkbox"
                  :disabled="controlDisabled.cmdMutiUserMark"
                  @change="onMultiUserMarkChange"
                />
              </div> -->
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.applyDesc }"
                >
                  申請原因說明
                </label>
                <div class="d-flex align-items-end gap-2">
                  <BFormTextarea
                    id="applyDesc"
                    key="single-user-desc"
                    v-model="formData.applyDesc"
                    :class="{ 'is-invalid': validationErrors.applyDesc }"
                    rows="2"
                    @blur="validateField('applyDesc')"
                  />
                  <BButton
                    id="showApplReasonPhrases"
                    :disabled="controlDisabled.cmdbtnPhrase"
                    @click="showApplReasonPhrases"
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

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair role-apply-row">
                <div class="required-button-wrap">
                  <span class="required-mark">*</span>

                  <BButton
                    variant="outline-success"
                    :disabled="!formData.applyType"
                    @click="handleRoleApplyModal"
                  >
                    選擇角色申請
                  </BButton>
                </div>

                <BFormTextarea
                  :model-value="selectedRoleText"
                  rows="3"
                  disabled
                  placeholder="尚未選取角色申請"
                  class="role-apply-textarea"
                />
              </div>
            </div>
          </BaseCol>

          <!-- 🔹 fieldset 1：申請基本資料 -->
          <BaseInfoPanel :form-data="formData" />
        </BaseRow>
      </BaseForm>
    </div>
    <!-- 多人申請雙欄清單 -->
    <!-- <div v-show="formData.multiUserMark" class="fieldset-area mt-4">
      <MultiUserPanel
        v-model:available-list="availableUsersList"
        v-model:selected-list="selectedUsersList"
        :init-pulse="initPulse"
        :formData="formData"
        :controlDisabled="controlDisabled"
        :allowSelectOriginal="false"
      />
    </div> -->
    <!-- <div v-if="formData.multiUserMark" class="responsive-form single-column">
      <div class="form-pair" style="margin: 2.5rem">
        <label class="pair-label is-required" for="applyDescMulti"> 申請原因(多人模式) </label>
        <div class="d-flex align-items-end gap-2">
          <BFormTextarea
            id="applyDescMulti"
            key="multi-user-desc"
            v-model="formData.applyDesc"
            rows="2"
          />
          <BButton
            id="showApplReasonPhrasesMulti"
            :disabled="controlDisabled.cmdbtnPhrase"
            @click="showApplReasonPhrases"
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
    </div> -->
    <!-- <div class="fieldset-area p-4 mt-4">
      <BaseForm>
        <BaseRow :gutter="20">
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair role-apply-row">
                <div class="required-button-wrap">
                  <span class="required-mark">*</span>

                  <BButton
                    variant="outline-success"
                    :disabled="!formData.applyType"
                    @click="isRoleApplyVisible = true"
                  >
                    選擇角色申請
                  </BButton>
                </div>

                <BFormTextarea
                  :model-value="selectedRoleText"
                  rows="3"
                  disabled
                  placeholder="尚未選取角色申請"
                  class="role-apply-textarea"
                />
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div> -->

    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="controlDisabled"
        :buttonLoading="buttonLoading"
        @submit="submit"
        @delete="deleteApplicationByKey"
        @query="onQuery"
        @clear="clear"
        @back="$router.back()"
      />
    </div>
  </div>

  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :fields="fields"
    :query="query"
    url="IAMNC2020S02"
    @select="handleQuerySelection"
  />

  <BModal v-model="isUserSearchVisible" size="xl" title="選擇使用者" no-footer>
    <div class="fieldset-area mb-3">
      <BaseForm @submit.prevent>
        <BaseRow :gutter="20">
          <BaseCol :span="24">
            <div class="responsive-form">
              <div class="form-pair inline-flex-group">
                <label class="pair-label" for="searchUserId">使用者代號</label>

                <BFormInput
                  id="searchUserId"
                  v-model="searchUserId"
                  type="text"
                  class="form-input"
                  @keyup.enter="performUserSearch"
                />

                <BButton type="button" @click="performUserSearch"> 尋找 </BButton>

                <BButton v-if="searchUserId" variant="outline-secondary" @click="clearUserSearch">
                  清除
                </BButton>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <DisplayTable
      :items="userSearchList"
      :total-count="userSearchTotalCount"
      :page-index="userSearchCurrentPage"
      :page-size="userSearchPageSize"
      :is-loading="isUserSearchLoading"
      :on-refresh="refreshUserSearchData"
      :on-page-change="goToUserSearchPage"
      :default-button-group="false"
    >
      <template #table-header>
        <th>
          <BFormCheckbox
            :model-value="isAllUserChecked"
            :indeterminate="isSomeUserChecked"
            @update:model-value="toggleAllUsers"
          />
        </th>
        <th>項次</th>
        <th>使用者代碼</th>
        <th>使用者名稱</th>
        <th>組織代碼</th>
      </template>

      <template #table-row="{ item }">
        <tr class="user-row" style="cursor: pointer" @click="toggleUserChecked(item)">
          <td>
            <BFormCheckbox
              :model-value="isUserChecked(item)"
              @click.stop
              @update:model-value="toggleUserChecked(item)"
            />
          </td>
          <td>
            {{
              userSearchList.indexOf(item) + 1 + (userSearchCurrentPage - 1) * userSearchPageSize
            }}
          </td>
          <td class="text-primary">
            {{ item.value || item.userId }}
          </td>
          <td>{{ item.label || item.userName }}</td>
          <td>{{ item.ouId }}</td>
        </tr>
      </template>

      <template #custom-button>
        <div class="d-flex justify-content-center gap-2 mt-3">
          <BButton variant="outline-success" @click="confirmUserSelection"> 確定 </BButton>
          <BButton variant="outline-success" @click="isUserSearchVisible = false"> 取消 </BButton>
        </div>
      </template>
    </DisplayTable>
  </BModal>

  <!-- <BModal v-model="isRoleApplyVisible" size="xl" title="角色申請" no-footer>
    <RoleApplyPanel
      v-model:role-list="userRoleMappingList"
      v-model:selected-role-list="selectedRoleList"
      :init-pulse="initPulse"
      :formData="formData"
      :roleKindList="roleKindOptions"
      :controlDisabled="controlDisabled"
      :onRoleKindChange="onRoleKindChange"
      :showQueryRoleFunModal="showQueryRoleFunModal"
    />

    <div class="d-flex justify-content-center gap-2 mt-3">
      <BButton variant="outline-success" @click="isRoleApplyVisible = false"> 確定 </BButton>

      <BButton variant="outline-success" @click="isRoleApplyVisible = false"> 關閉 </BButton>
    </div>
  </BModal> -->

  <RoleApplyModal v-model:visible="isRoleApplyVisible" :roleList="userRoleMappingList" />

  <!-- 片語彈窗 -->
  <BModal v-model="isPhraseVisible" size="lg" no-footer @hidden="handlePhrasesModalCancel">
    <BTable
      :items="applReasonPhrases"
      :fields="tableColumns"
      hover
      responsive
      @row-clicked="handlePhrasesModalSelect"
    >
      <!-- 自定義項次欄位 -->
      <template #cell(index)="data">
        {{ data.index + 1 }}
      </template>
    </BTable>
    <div class="text-center">
      <BButton variant="secondary" @click="handlePhrasesModalCancel"> 取消 </BButton>
    </div>
  </BModal>

  <!-- 審查流程彈窗 -->
  <BModal v-model="isFlowModalVisible" :size="'xl'" :title="'電子表單流程'" no-footer>
    <ReviewFlowModalContent
      :formData="formData"
      :reviewFlowStep="reviewFlowStep"
      :systemOptions="systemOptions"
    />
  </BModal>

  <!-- 角色與功能權利對照彈窗 -->
  <BModal
    v-model="isRoleFunMappingVisible"
    :size="roleFunModalSize"
    :title="roleFunModalTitle"
    no-footer
  >
    <RoleFunPreview
      :formData="formData"
      :systemList="systemOptions"
      :roleFunList="roleFunList"
      :onRadioShowRoleFunChange="showQueryRoleFunModal"
    />
  </BModal>

  <!-- 已授權項目查詢彈窗 -->
  <AuthorizedItemsModal
    v-model:visible="isAuthorizedItemsVisible"
    :authorized-items="authorizedItemsList"
    :system-options="systemOptions"
    :user-info="currentUserInfo"
    @cancel="handleAuthorizedItemsCancel"
  />
</template>

<script setup>
// ========================================
// 組件定義
// ========================================
defineOptions({
  name: 'IAMNC2020S01'
});

// ========================================
// Vue 核心導入
// ========================================
import { ref, reactive, computed, onMounted, onActivated, onBeforeUnmount, nextTick } from 'vue';
// import { useRouter } from 'vue-router';

// ========================================
// API 模組
// ========================================
import { iamnc2020 } from '../../api/modules/request';

// ========================================
// Stores
// ========================================
import { queryStore } from '@/stores/queryStore';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';

// ========================================
// Composables
// ========================================
import { authContext, ensureAuthContext } from '@/stores/auth';
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';
import { useValidation, commonRules } from '../../composables/useValidation.js'; // 新增：統一驗證系統
// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// ========================================
// 組件導入
// ========================================
// import MultiUserPanel from '../../components/common/Panel/MultiUserPanel.vue';
import RoleApplyModal from '../../components/common/Modal/RoleApplyModal.vue';
import RoleFunPreview from '../../components/common/Panel/RoleFunPreview.vue';
import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
import BaseQueryModal from '../../components/common/Modal/BaseQueryModal.vue';
import AuthorizedItemsModal from '../../components/common/Modal/AuthorizedItemsModal.vue';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

// ========================================
// 配置導入
// ========================================
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { fieldMap } from '../../config/fieldMap.js';

// ========================================
// 初始化 Router 和 Stores
// ========================================
// const router = useRouter();
const alertStore = useAlertStore();
const queryUserStore = queryStore();
const searchStore = useSearchStore();
const systemStore = useSystemStore();

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// ========================================
// 工具函數
// ========================================
import { getErrorMessage } from '@/utils/apiResponse';

// ========================================
// 狀態管理
// ========================================

// 按鈕狀態控制
const queryStatus = ref('Init');
const initPulse = ref(0);

// 初始化狀態追蹤
const isInitialized = ref(false);
const isInitializing = ref(false);
const initializationPromise = ref(null);

const isUserSearchVisible = ref(false);
const isUserSearchLoading = ref(false);

const searchUserId = ref('');
const allUserSearchList = ref([]);
const userSearchList = ref([]);

const userSearchCurrentPage = ref(1);
const userSearchPageSize = ref(10);
const userSearchTotalCount = ref(0);
const isRoleApplyVisible = ref(false);

const selectedRoleText = computed(() => {
  return selectedRoleList.value.map((role) => role.label || role.value).join('；') || '';
});

const selectedUserText = computed(() => {
  if (selectedUsersList.value.length > 0) {
    return selectedUsersList.value.map((user) => user.label).join('；');
  }

  if (!formData.applyerId && !formData.applyerName) return '';

  return `${formData.applyerId || ''} - ${formData.applyerName || ''}`;
});

// 按鈕 loading 與控制狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2020);
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2020
);

const handleRoleApplyModal = () => {
  isRoleApplyVisible.value = !isRoleApplyVisible.value;
};

// ========================================
// 表單數據定義
// ========================================

// 工具函數：日期轉換
const toRocDate = (isoDateStr) => {
  const [year, month, day] = isoDateStr.split('-');
  const rocYear = (parseInt(year, 10) - 1911).toString();
  return `${rocYear}/${month.padStart(2, '0')}/${day.padStart(2, '0')}`;
};

// 表單預設數據（申請基本資料）
const defaultFormData = {
  applyDate: toRocDate(new Date().toISOString().slice(0, 10)),
  applyType: null,
  multiUserMark: false,
  applyDesc: '',
  systemId: 'MED3',
  selectedUserList: [],
  selectedRoleList: [],
  showRoleFunType: 'FunPermission'
};

// 申請單資訊預設數據
const defaultApplicationInfo = {
  applyNo: null,
  thisFlowOrder: null,
  thisFlowOrderName: null,
  approvalDate: null,
  decideMark: null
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

// 申請人資訊預設數據(預設為submitter)
const defaultApplyerInfo = {
  applyerId: authContext.userId,
  applyerName: authContext.userName,
  applyerOuId: authContext.ouId,
  branchCode: authContext.branchCode,
  userRoleBranchCode: authContext.branchCode
};

// ========================================
// 響應式數據實例
// ========================================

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
const formData = reactive({
  ...defaultFormData,
  ...defaultApplicationInfo,
  ...defaultSubmitterInfo,
  ...defaultApplyerInfo
});

// ========================================
// 表單驗證（使用統一驗證系統）
// ========================================
const {
  errors: validationErrors,
  validate,
  validateField: validateSingleField,
  clearErrors
} = useValidation();

// 驗證規則定義
const validationRules = {
  systemId: [commonRules.required('申請系統為必填')],
  branchCode: [commonRules.required('分區別為必填')],
  applyType: [commonRules.required('申請類別為必填')],
  applyerId: [commonRules.required('申請人代碼為必填')],
  applyerName: [commonRules.required('申請人姓名為必填')],
  applyDesc: [
    {
      validator: (value) => {
        // 多人申請時不需要填寫申請原因
        if (formData.multiUserMark) {
          return true;
        }
        // 單人申請時，申請原因為必填
        if (!value || !value.trim()) {
          return '申請原因為必填';
        }
        return true;
      }
    }
  ]
};

// ========================================
// 選項資料
// ========================================

// 系統與角色選項
const systemOptions = ref([]);
const roleKindOptions = ref([]);
const branchCodeOptions = ref([]);
const userRoleMappingList = ref([]);
const originalUserRoleMappingList = ref([]);

// 角色選擇相關變數
const selectedRoleList = ref([]);

// 多人申請相關
// const userListOfSameUnit = ref([]);
const selectedUsersList = ref([]);

// 過濾掉已選擇的使用者,只顯示可選擇的使用者
// const availableUsersList = computed(() => {
//   if (!userListOfSameUnit.value.length) {
//     return [];
//   }

//   // 如果沒有已選擇的使用者，返回全部清單
//   if (!selectedUsersList.value || selectedUsersList.value.length === 0) {
//     return userListOfSameUnit.value;
//   }

//   const selectedValues = selectedUsersList.value.map((user) => user.value);
//   return userListOfSameUnit.value.filter((user) => !selectedValues.includes(user.value));
// });

const applyTypeOptions = ref([
  { value: 'A', text: 'A-新增權限', id: 'applyTypeA' },
  { value: 'D', text: 'D-移除權限', id: 'applyTypeD' }
]);

// 片語表 - 簡化為直接變數定義
const tableColumns = ref([
  { key: 'index', label: '項次' },
  { key: 'value', label: '代碼' },
  { key: 'label', label: '片語' }
]);

// 角色與功能對照彈窗
const roleFunModalSize = 'lg';
const roleFunModalTitle = '角色與功能權利對照';

// ========================================
// 彈窗狀態管理
// ========================================

// 查詢彈窗
const dynamicOptions = reactive({
  systemId: [],
  branchCode: []
});

const { fields, isModalVisible } = useQueryModalConfig(fieldMap, 'IAMNC2020S01', dynamicOptions);

// 其他彈窗
const isPhraseVisible = ref(false);
const isFlowModalVisible = ref(false);
const isRoleFunMappingVisible = ref(false);
const isAuthorizedItemsVisible = ref(false);

// 彈窗資料
const applReasonPhrases = ref([]);
const reviewFlowStep = ref([]);
const roleFunList = ref([]);
const authorizedItemsList = ref([]);

// ========================================
// 工具函數
// ========================================

// ========================================
// API 參數建構函式
// ========================================

/**
 * 根據不同 API 類型建構參數
 * @param {Object} data - 表單資料
 * @param {string} type - API 類型: 'query' | 'submit' | 'delete' | 'authorizedQuery' 等
 * @param {Object} additionalParams - 額外參數
 * @returns {Object} API 參數物件
 */
const createApiParams = (data, type = 'submit', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams
  };

  switch (type) {
    case 'query':
      // 後端 [FromBody] ApplicationRecordQuery query，直接傳遞查詢物件
      return {
        SystemId: data.systemId || 'MED3', // 後端 optional，預設 MED3
        BranchCode: data.branchCode || authContext.branchCode || '1', // 後端 required，字串格式
        ApplyType: data.applyType || '', // 後端 optional，空字串表示查詢全部
        ApplyNo: data.applyNo || '',
        ApplySDate: data.applySDate || data.ApplySDay || '', // 直接傳遞民國年日期
        ApplyEDate: data.applyEDate || data.ApplyEDay || '', // 直接傳遞民國年日期
        IsApproved: data.isApproved === true, // 後端 boolean，預設 false
        PageIndex: data.pageIndex ?? data.PageIndex ?? 1, // 後端分頁參數
        PageSize: data.pageSize ?? data.PageSize ?? 10, // 後端分頁參數
        ...commonParams
      };

    case 'radioButtonAdd':
      // radioButtonAddAction API 參數
      return {
        // FormType: data.FormType || 'B',
        FormType: 'B',
        ApplyType: data.ApplyType || data.applyType,
        SystemId: data.SystemId || data.systemId,
        BranchCode: data.BranchCode || data.branchCode,
        UserId: data.UserId || data.userId || data.applyerId,
        OuId: data.OuId || data.ouId || data.applyerOuId,
        ...commonParams
      };

    case 'radioButtonRemove':
      // radioButtonRemoveAction API 參數
      return {
        // FormType: data.FormType || 'B',
        FormType: 'B',
        ApplyType: data.ApplyType || data.applyType,
        SystemId: data.SystemId || data.systemId,
        BranchCode: data.BranchCode || data.branchCode,
        UserId: data.UserId || data.userId || data.applyerId,
        OuId: data.OuId || data.ouId || data.applyerOuId,
        ...commonParams
      };

    case 'authorizedQuery': {
      // 處理使用者ID（支援單個或陣列）
      let userIds = data.userIds || data.UserIds || data.UserId || data.userId || data.applyerId;
      if (!Array.isArray(userIds)) {
        userIds = userIds ? [userIds] : [];
      }

      // 處理組織單位ID（支援單個或陣列）
      let ouIds = data.ouIds || data.OuIds || data.OuId || data.ouId || data.applyerOuId;
      if (ouIds && !Array.isArray(ouIds)) {
        ouIds = ouIds
          .split(',')
          .map((id) => id.trim())
          .filter((id) => id);
      }

      return {
        BranchCode: data.branchCode || data.BranchCode || authContext.branchCode || '',
        UserIds: userIds,
        OuIds: ouIds || undefined,
        ...commonParams
      };
    }

    case 'getUsersOfSameUnit':
      // getUsersOfSameUnitByUnit API 參數
      return {
        orgbranchCode: data.orgbranchCode || data.submitBranchCode || data.branchCode,
        orgOuId: data.orgOuId || data.applyerOuId,
        branchCode: data.branchCode,
        userId: data.userId || data.applyerId,
        searchMethod: data.searchMethod ?? null,
        ...commonParams
      };

    case 'queryRoleFunMapping':
      // queryRoleFunMapping API 參數
      return {
        systemId: data.systemId,
        roleIds: data.roleIds || [],
        ...commonParams
      };

    case 'queryFunPermission':
      // queryFunPermission API 參數
      return {
        systemId: data.systemId,
        roleIds: data.roleIds || [],
        ...commonParams
      };

    case 'delete':
      return {
        applyNo: data.applyNo,
        ...commonParams
      };

    case 'submit':
    default:
      return {
        ApplyType: data.applyType || data.ApplyType,
        BranchCode: data.branchCode || data.BranchCode || authContext.branchCode,
        ApplyDesc: data.applyDesc || data.ApplyDesc || '',
        SystemId: data.systemId || data.SystemId,
        ApplyerId: data.applyerId || data.ApplyerId,
        ApplyerOuId: data.applyerOuId || data.ApplyerOuId,
        MultiUserMark: data.multiUserMark || data.MultiUserMark || false,
        SelectedUserList: data.selectedUserList || data.SelectedUserList || [],
        SelectedRoleList: data.selectedRoleList || data.SelectedRoleList || [],
        SubmitterId: data.submitterId || data.SubmitterId,
        SubmitBranchCode: data.submitBranchCode || data.SubmitBranchCode,
        SubmitOuId: data.submitOuId || data.SubmitOuId,
        // ✅ 確保 SubmitOrgLevelId 一定有值（不可為 null）
        SubmitOrgLevelId:
          data.submitOrgLevelId ?? data.SubmitOrgLevelId ?? loginUserInfo.orgLevelId,
        UserRoleBranchCode: data.UserRoleBranchCode || data.userRoleBranchCode,
        ...commonParams
      };
  }
};

// ========================================
// 資料處理函數
// ========================================

/**
 * 處理系統選項資料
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

// ========================================
// 表單驗證
// ========================================

/**
 * 驗證單一欄位（使用統一驗證系統）
 */
const validateField = (fieldName) => {
  const rules = validationRules[fieldName];
  if (!rules) {
    return true;
  }

  const fieldValue = formData[fieldName];
  return validateSingleField(fieldName, fieldValue, rules);
};

/**
 * 驗證整個表單（使用統一驗證系統）
 */
const validateForm = () => {
  // 驗證所有必填欄位
  const fieldsToValidate = ['systemId', 'applyType', 'applyerId', 'applyerName', 'applyDesc'];
  let isValid = true;

  fieldsToValidate.forEach((fieldName) => {
    const valid = validateField(fieldName);
    if (!valid) {
      isValid = false;
    }
  });

  return isValid;
};

/**
 * 清除驗證錯誤（使用統一驗證系統）
 */
const clearValidationErrors = () => {
  clearErrors();
};

// ========================================
// 初始化與資料載入
// ========================================

/**
 * 初始化表單資料
 */
const initializeData = async (force = false) => {
  // 檢查是否需要強制重新初始化（HMR 或 store 被清空）
  const hasStoreData = systemStore.hasSystemOptions() && systemStore.hasBranchCodeOptions();
  const needsForceInit = !hasStoreData && isInitialized.value;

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
    const hasAllData = systemStore.hasSystemOptions() && systemStore.hasBranchCodeOptions();

    if (hasAllData) {
      restoreDataFromStore();
      return Promise.resolve();
    }

    try {
      // 調用初始化 API
      const initData = await iamnc2020.initData();

      if (initData && initData.data) {
        // 處理系統清單
        const systemListData = Array.isArray(initData.data)
          ? initData.data
          : initData.data.systemList;

        if (systemListData?.length > 0) {
          systemOptions.value = handleSystemListData(systemListData);
          dynamicOptions.systemId = systemOptions.value;
        }

        // 處理分區代碼清單
        const branchCodeListData = initData.data.branchCodeList;
        if (branchCodeListData?.length > 0) {
          branchCodeOptions.value = handleBranchCodeListData(branchCodeListData);
          dynamicOptions.branchCode = branchCodeOptions.value;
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

// ========================================
// 業務邏輯函數
// ========================================

/**
 * 根據分區代碼查找分區名稱
 * @param {string} branchCode - 分區代碼
 * @returns {string} 分區名稱
 */
const getBranchName = (branchCode) => {
  if (!branchCode) {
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
  formData.branchCode = authContext.branchCode || '';
  formData.submitBranchName = getBranchName(authContext.branchCode);

  // 設置申請人資訊（預設為填表人）
  formData.applyerId = authContext.userId || '';
  formData.applyerName = authContext.userName || '';
  formData.applyerOuId = authContext.ouId || '';

  // 設置申請分區別（與分區別同步）
  formData.userRoleBranchCode = authContext.branchCode || '';
};

// 系統變更處理
function onSystemChange(val) {
  if (formData.systemId !== val) {
    formData.systemId = val;

    // ✅ 重設 formData 中的陣列欄位為新陣列
    formData.selectedUserList = [];
    formData.selectedRoleList = [];

    // 重設申請基本資料(除了applyNO與systemId的非陣列欄位)
    formData.applyDate = defaultFormData.applyDate;
    formData.applyType = defaultFormData.applyType;
    formData.multiUserMark = defaultFormData.multiUserMark;
    formData.applyDesc = defaultFormData.applyDesc;
    formData.showRoleFunType = defaultFormData.showRoleFunType;

    // 清空角色相關數據
    userRoleMappingList.value = [];
    originalUserRoleMappingList.value = [];
    selectedRoleList.value = [];
    controlDisabled.cmdRoleKind = true;
    // 重置狀態為 Init
    queryStatus.value = 'Init';

    // 清空驗證錯誤
    clearValidationErrors();
  }
}

// 申請類別變更處理
async function onRadioApplyTypeChange() {
  const loadingMsg = formData.applyType === 'D' ? '載入移除權限資料...' : '載入新增權限資料...';

  await loadingStore.withLoading(async () => {
    try {
      switch (formData.applyType) {
        case 'A':
          controlDisabled.cmdRoleFunMapping = false;
          controlDisabled.cmdRoleKind = false;
          controlDisabled.cmdQueryFuns = false;

          // 使用統一的 radioButtonAction API 一次取得所有資料
          try {
            const params = createApiParams(
              {
                FormType: 'B',
                ApplyType: formData.applyType,
                SystemId: formData.systemId,
                BranchCode: formData.branchCode,
                UserId: formData.applyerId,
                OuId: formData.applyerOuId
              },
              'radioButtonAdd'
            );

            const response = await iamnc2020.radioButtonAddAction(params);

            if (response && response.result && response.data) {
              const { phase, roleKindList, userRoleMappingList: roleData } = response.data;

              // 設置角色類別選項
              if (roleKindList && Array.isArray(roleKindList)) {
                controlDisabled.cmdRoleKind = false;
                roleKindOptions.value = ['', ...roleKindList];
              }

              // 設置角色列表
              if (roleData && Array.isArray(roleData)) {
                const mappedRoleData = [...roleData];

                // 保存原始完整清單用於角色類別篩選和恢復順序
                originalUserRoleMappingList.value = [...mappedRoleData];
                userRoleMappingList.value = [...mappedRoleData];
              }

              // 設置片語
              if (phase) {
                formData.applyDesc = phase.label;
              }
            }
            initPulse.value++;
          } catch (error) {
            // eslint-disable-next-line no-console
            console.error('radioButtonAddAction 失敗:', error);
            alertStore.show('載入新增權限資料失敗', 'error');
          }

          clearAllRoleList();
          break;
        case 'D': {
          formData.roleKind = '';
          userRoleMappingList.value = [];
          controlDisabled.cmdRoleFunMapping = false;
          controlDisabled.cmdRoleKind = true;
          controlDisabled.cmdQueryFuns = false;
          try {
            const params = createApiParams(
              {
                FormType: 'B',
                ApplyType: formData.applyType,
                SystemId: formData.systemId,
                BranchCode: formData.branchCode,
                UserId: formData.applyerId,
                OuId: formData.applyerOuId
              },
              'radioButtonRemove'
            );

            const response = await iamnc2020.radioButtonRemoveAction(params);

            if (response && response.result && response.data) {
              const { phase, authorizedRoles } = response.data;

              // 設置角色列表
              if (authorizedRoles && Array.isArray(authorizedRoles)) {
                const mappedRoleData = authorizedRoles.map((role) => ({
                  value: role.roleId,
                  label: role.label
                }));

                // 保存原始完整清單用於角色類別篩選和恢復順序
                originalUserRoleMappingList.value = [...mappedRoleData];
                userRoleMappingList.value = [...mappedRoleData];
              } else {
                const userLabel = formData.applyerId
                  ? `${formData.applyerId} - ${formData.applyerName || ''}`
                  : '使用者';
                // alertStore 不支援換行，改為單行顯示
                alertStore.show(`${userLabel} 查無已授權之角色`, 'warning');
              }

              // 設置片語
              if (phase) {
                formData.applyDesc = phase.label;
              }
            }

            initPulse.value++;
          } catch (error) {
            alertStore.show('載入移除權限資料失敗', 'error');
          }

          clearAllRoleList();
          break;
        }
      }
    } catch (error) {
      // eslint-disable-next-line no-console
      console.error('[onRadioApplyTypeChange] 處理失敗:', error);
    }
  }, loadingMsg); // ← withLoading 的第二個參數
}

// 多人申請切換處理
// async function onMultiUserMarkChange() {
//   await loadingStore.withLoading(async () => {
//     try {
//       if (formData.multiUserMark) {
//         await handleEnterMultiUserMode();
//       } else {
//         handleExitMultiUserMode();
//       }
//     } catch (error) {
//       // eslint-disable-next-line no-console
//       console.error('[onMultiUserMarkChange] Error:', error);
//     }
//   }, '載入同單位使用者中...');
// }

/**
 * 進入多人申請模式
 */
// async function handleEnterMultiUserMode() {
//   // 檢查是否有必要參數
//   if (!validateMultiUserParams()) {
//     alertStore.show('請先選擇使用者後，再勾選多人申請', 'warning');
//     formData.multiUserMark = false;
//     return;
//   }

//   // 從 store 恢復參數（如果需要）
//   restoreParamsFromStore();

//   // 載入同單位人員
//   try {
//     await getUsersOfSameUnitByUnit();

//     // 設置預選使用者（申請人自己）
//     selectedUsersList.value = [
//       { value: formData.applyerId, label: `${formData.applyerId} - ${formData.applyerName}` }
//     ];
//     formData.selectedUserList = selectedUsersList.value;

//     // 儲存到 store 供其他頁面使用
//     saveMultiUserParamsToStore();

//     // 觸發 DualListBox 初始化
//     initPulse.value++;
//   } catch {
//     alertStore.show('載入同單位人員清單失敗', 'warning');
//   }
// }

/**
 * 退出多人申請模式
 */
// function handleExitMultiUserMode() {
//   userListOfSameUnit.value = [];
//   selectedUsersList.value = [];
//   formData.selectedUserList = [];
//   initPulse.value++;
// }

/**
 * 驗證多人申請所需參數
 */
// function validateMultiUserParams() {
//   const hasFormDataParams = formData.applyerOuId && formData.branchCode && formData.applyerId;
//   const hasStoreParams =
//     queryUserStore.searchParams?.ouId &&
//     queryUserStore.searchParams?.branchCode &&
//     queryUserStore.searchParams?.userId;
//   const isInitialState =
//     (!queryUserStore.hasSearchedUsers || !queryUserStore.searchedUsers.userId) &&
//     formData.applyerId === formData.submitterId;

//   return hasFormDataParams || hasStoreParams || isInitialState;
// }

/**
 * 從 store 恢復參數
 */
// function restoreParamsFromStore() {
//   const hasFormDataParams = formData.applyerOuId && formData.branchCode && formData.applyerId;
//   const hasStoreParams =
//     queryUserStore.searchParams?.ouId &&
//     queryUserStore.searchParams?.branchCode &&
//     queryUserStore.searchParams?.userId;

//   if (!hasFormDataParams && hasStoreParams) {
//     formData.applyerOuId = queryUserStore.searchParams.ouId;
//     formData.branchCode = queryUserStore.searchParams.branchCode;
//     formData.applyerId = queryUserStore.searchParams.userId;
//     if (queryUserStore.searchParams.applyerName) {
//       formData.applyerName = queryUserStore.searchParams.applyerName;
//     }
//   }
// }

/**
 * 儲存多人申請參數到 store
 */
// function saveMultiUserParamsToStore() {
//   const isInitialState =
//     (!queryUserStore.hasSearchedUsers || !queryUserStore.searchedUsers.userId) &&
//     formData.applyerId === formData.submitterId;

//   if (isInitialState || !queryUserStore.hasSearchedUsers) {
//     queryUserStore.setSearchParams({
//       ouId: formData.applyerOuId,
//       branchCode: formData.branchCode,
//       userId: formData.applyerId,
//       applyerName: formData.applyerName,
//       systemId: formData.systemId,
//       submitOuId: formData.submitOuId,
//       submitBranchCode: formData.submitBranchCode,
//       from: 'IAMNC2020S01'
//     });

//     queryUserStore.setSearchedUsers({
//       userId: formData.applyerId,
//       list: userListOfSameUnit.value
//     });
//   }
// }

// 角色類別變更處理
function onRoleKindChange(val) {
  // 更新 formData 中的角色類別
  formData.roleKind = val;

  // 根據角色類別篩選角色列表
  if (val && originalUserRoleMappingList.value.length > 0) {
    userRoleMappingList.value = originalUserRoleMappingList.value.filter(
      (item) => item.roleKind === val
    );
  } else {
    // 如果沒有選擇角色類別，顯示所有角色
    userRoleMappingList.value = [...originalUserRoleMappingList.value];
  }
}

// ========================================
// 彈窗處理函數
// ========================================

// 片語表函數
const showApplReasonPhrases = () =>
  executeWithLoading('cmdShowPhrases', async () => {
    // 如果 applyType 為空，預設使用 'A'
    const applyType = formData.applyType || 'A';

    const response = await iamnc2020.getPhraseList({ applyType });
    if (response && response.data && response.result) {
      applReasonPhrases.value = response.data || [];
    }

    isPhraseVisible.value = true;
  });

// 審查流程彈窗
const queryReviewFlow = async () => {
  try {
    if (!formData.applyNo) {
      return;
    }
    const response = await iamnc2020.queryReviewFlow(formData.applyNo);
    if (response && response.data && response.result) {
      reviewFlowStep.value = response.data || [];
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢審查流程失敗');
    alertStore.show(errorMessage, 'danger');
  }
};

// 角色功能對照彈窗
async function showQueryRoleFunModal() {
  isRoleFunMappingVisible.value = true;
  switch (formData.showRoleFunType) {
    case 'RoleFun':
      roleFunList.value = await queryRoleFunMaping(selectedRoleList.value);
      break;
    case 'FunPermission':
      roleFunList.value = await queryFunPermission(selectedRoleList.value);
      break;
  }
}

// 已授權查詢彈窗
// const queryAuthorizedSearch = () =>
//   executeWithLoading('cmdAuthorizedSearch', async () => {
//     const response = await getAuthorizedRoles();

//     // 檢查回傳資料結構
//     const hasItems = response?.authorizedItems && Array.isArray(response.authorizedItems);

//     if (hasItems && response.authorizedItems.length > 0) {
//       authorizedItemsList.value = response.authorizedItems;
//       isAuthorizedItemsVisible.value = true;
//     } else {
//       alertStore.show('目前尚無已授權項目', 'info');
//     }
//   });

// ========================================
// 按鈕動作處理
// ========================================

/**
 * 送出按鈕
 */
const submit = async () => {
  await executeWithLoading('cmdIns', async () => {
    try {
      // 表單驗證
      if (!validateForm()) {
        alertStore.show('請檢查必填欄位', 'warning');
        return;
      }

      const selectedRoleValues = selectedRoleList.value.map((item) => item.value);
      const selectedUserValues = selectedUsersList.value.map((item) => item.value);

      const params = createApiParams(
        {
          ...formData,
          selectedRoleList: selectedRoleValues,
          selectedUserList: selectedUserValues
        },
        'submit'
      );

      const response = await iamnc2020.submit(params);

      if (response.result && response && response.data) {
        alertStore.show('送出成功', 'success');
        formData.applyNo = response.data.applyNo;
        formData.thisFlowOrder = response.data.thisFlowOrder;
        formData.thisFlowOrderName = response.data.thisFlowOrderName;
        controlDisabled.cmdRoleKind = true;
        queryStatus.value = 'HasDatum';
      } else {
        const errorMessage = getErrorMessage(response, '送出失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (err) {
      const errorMessage = getErrorMessage(err.response?.data || err, '送出失敗');
      alertStore.show(errorMessage, 'danger');
    }
  });
};

/**
 * 清除按鈕
 * @param {boolean} showMessage - 是否顯示清除成功訊息（預設 true）
 */
const clear = async (showMessage = true) => {
  await executeWithLoading('cmdCls', async () => {
    try {
      // 使用 splice 清空所有 ref 陣列，保持響應式追蹤
      userRoleMappingList.value.splice(0);
      originalUserRoleMappingList.value.splice(0);
      userListOfSameUnit.value.splice(0);
      selectedRoleList.value.splice(0);
      selectedUsersList.value.splice(0);

      // 使用 splice 清空 formData 中的陣列，保持響應式追蹤
      formData.selectedUserList.splice(0);
      formData.selectedRoleList.splice(0);

      // 申請基本資料
      formData.applyDate = defaultFormData.applyDate;
      formData.applyType = defaultFormData.applyType;
      formData.multiUserMark = defaultFormData.multiUserMark;
      formData.applyDesc = defaultFormData.applyDesc;
      formData.systemId = defaultFormData.systemId;
      formData.showRoleFunType = defaultFormData.showRoleFunType;

      // 申請單資訊
      formData.applyNo = defaultApplicationInfo.applyNo;
      formData.thisFlowOrder = defaultApplicationInfo.thisFlowOrder;
      formData.thisFlowOrderName = defaultApplicationInfo.thisFlowOrderName;
      formData.approvalDate = defaultApplicationInfo.approvalDate;
      formData.decideMark = defaultApplicationInfo.decideMark;

      // 送件者資訊
      formData.submitterId = defaultSubmitterInfo.submitterId;
      formData.submitterName = defaultSubmitterInfo.submitterName;
      formData.submitOuId = defaultSubmitterInfo.submitOuId;
      formData.submitOuName = defaultSubmitterInfo.submitOuName;
      formData.submitOrgLevelId = defaultSubmitterInfo.submitOrgLevelId;
      formData.submitBranchCode = defaultSubmitterInfo.submitBranchCode;
      formData.submitBranchName = defaultSubmitterInfo.submitBranchName;

      // 申請人資訊
      formData.applyerId = defaultApplyerInfo.applyerId;
      formData.applyerName = defaultApplyerInfo.applyerName;
      formData.applyerOuId = defaultApplyerInfo.applyerOuId;
      formData.branchCode = defaultApplyerInfo.branchCode;
      formData.userRoleBranchCode = defaultApplyerInfo.userRoleBranchCode;

      // 徹底清除查詢回填時可能添加的所有額外欄位
      delete formData.roleKind;
      delete formData.currentFlowOrder;
      delete formData.currentFlowOrderName;
      delete formData.decideDate;
      delete formData.decideMarkName;

      // 重新設置填表人資訊（從 authContext 取得）
      setSubmitterInfo();

      // 重置狀態為 Init
      queryStatus.value = 'Init';

      // 清除驗證錯誤
      clearValidationErrors();

      // 觸發 DualListBox 重新初始化
      initPulse.value++;

      // 只有在 showMessage 為 true 時才顯示訊息
      if (showMessage) {
        alertStore.show('表單已清除', 'success');
      }
    } catch (err) {
      const errorMessage = getErrorMessage(err.response?.data || err, '清除表單失敗');
      alertStore.show(errorMessage, 'danger');
    }
  });
};

/**
 * 刪除按鈕
 */
const deleteApplicationByKey = async () => {
  if (!formData.applyNo) {
    alertStore.show('請先選擇要刪除的申請單', 'warning');
    return;
  }

  const confirmed = window.confirm(
    `確定要刪除申請單「${formData.applyNo}」嗎？\n\n` +
      `申請日期：${formData.applyDate || '未知'}\n` +
      `申請人：${formData.applyerName || '未知'} (${formData.applyerId || '未知'})\n` +
      `申請類型：${formData.applyType === 'A' ? '新增權限' : '移除權限'}\n\n` +
      `此操作無法復原，請確認！`
  );

  if (!confirmed) {
    return;
  }

  await executeWithLoading('cmdDel', async () => {
    try {
      const params = createApiParams(formData, 'delete');
      const response = await iamnc2020.delete(params.applyNo);

      if (response.result && response) {
        alertStore.show('刪除成功', 'success');
        await clear();
      } else {
        const errorMessage = getErrorMessage(response.message, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (err) {
      const errorMessage = getErrorMessage(err.response?.data || err, '刪除失敗');
      alertStore.show(errorMessage, 'danger');
    }
  });
};

/**
 * 查詢按鈕
 */
const onQuery = () =>
  executeWithLoading('cmdQry', async () => {
    setupModalCallback();
    await new Promise((resolve) => setTimeout(resolve, 100));
    isModalVisible.value = true;
  });

// ========================================
// 資料選擇處理
// ========================================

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
  console.log('paylod>>>>>', raw);

  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
  }
  // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    console.log('paylod>>>>>', raw);
  }
  // --- 3. QueryModal 單筆資料直接回傳 (兼容性) ---
  else if (raw.applyNo || raw.applyerId) {
    payload = raw;
  }
  console.log('paylod>>>>>', payload);
  if (!payload) {
    return; // 沒有可用資料，靜默返回
  }

  try {
    // 提取角色資料
    const appliedRoles =
      payload.appliedRoles?.map((item) => ({
        value: item.value,
        label: item.label
      })) || [];

    const isMulti =
      payload?.multiUserMark === true || String(payload?.multiUserMark).toUpperCase() === 'Y';

    const appliedUsers =
      isMulti && Array.isArray(payload?.appliedUsers)
        ? payload.appliedUsers
            .map((item) => {
              const id = item.value ?? item.USER_ID ?? item.Value ?? '';
              const name = item.label ?? item.USER_NAME ?? item.Label ?? '';
              const displayLabel = name ? `${id} - ${name}` : id;
              return { value: id, label: displayLabel };
            })
            .filter((u) => u.value)
        : [];

    // 清空所有清單
    userRoleMappingList.value = [];
    originalUserRoleMappingList.value = [];
    userListOfSameUnit.value = [];
    selectedRoleList.value = [];
    selectedUsersList.value = [];

    // 處理流程狀態名稱
    const thisFlowOrder = payload.currentFlowOrder || payload.thisFlowOrder || '';
    const decideDate = payload.decideDate || '';
    const decideMarkName = payload.decideMarkName || '';
    let thisFlowOrderName = payload.currentFlowOrderName || payload.thisFlowOrderName || '';

    if (thisFlowOrder === 'Z' && decideDate) {
      thisFlowOrderName = `${thisFlowOrderName}${decideMarkName ? `(${decideMarkName})` : ''}`;
    }

    // 调试：输出 thisFlowOrder 的值和类型
    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] thisFlowOrder:', {
      value: thisFlowOrder,
      type: typeof thisFlowOrder,
      fromPayload: {
        currentFlowOrder: payload.currentFlowOrder,
        thisFlowOrder: payload.thisFlowOrder
      }
    });

    // 检查是否允许删除（只有流程状态为 A1 时才可以删除）
    const canDelete = thisFlowOrder === 'A1';

    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] canDelete:', canDelete, '(thisFlowOrder === "A1")');

    // 重設 formData 中的陣列欄位為新陣列
    formData.selectedUserList = [];
    formData.selectedRoleList = [];

    // 申請單資訊
    formData.applyNo = payload.applyNo || '';
    formData.applyDate = payload.applyDate || '';
    formData.thisFlowOrder = thisFlowOrder;
    formData.thisFlowOrderName = thisFlowOrderName;
    formData.approvalDate = decideDate;
    formData.decideMark = payload.decideMark || '';

    // 送件者資訊
    formData.submitterId = payload.submitterId || '';
    formData.submitterName = payload.submitterName || '';
    formData.submitOuId = payload.submitOuId || '';
    formData.submitOuName = payload.submitOuName || '';
    formData.submitBranchCode = payload.submitBranchCode || '';
    formData.submitBranchName = payload.submitBranchName || getBranchName(payload.submitBranchCode);
    formData.submitOrgLevelId = payload.submitOrgLevelId ?? null;

    // 申請人資訊
    formData.applyerId = payload.applyerId || '';
    formData.applyerName = payload.applyerName || '';
    formData.applyerOuId = payload.applyOuId || payload.applyerOuId || '';
    formData.branchCode = defaultApplyerInfo.branchCode;
    formData.userRoleBranchCode = payload.userRoleBranchCode || '';

    // 申請基本資料
    formData.applyType = payload.applyType || '';
    formData.applyDesc = payload.applyDesc || '';
    formData.systemId = payload.systemId || 'MED3';
    formData.multiUserMark = payload.multiUserMark || false;
    formData.showRoleFunType = defaultFormData.showRoleFunType;

    // 載入明細
    selectedRoleList.value = [...appliedRoles];
    formData.selectedRoleList = appliedRoles.map((r) => r.value);
    selectedUsersList.value = [...appliedUsers];

    // 判斷狀態：HasData（可回列表頁）或 HasDatum（單筆查詢）
    queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';

    // ⚠️ 重要：在 nextTick 中設置刪除按鈕狀態，確保在 controlDisabled 響應式更新後執行
    await nextTick();

    // 根据流程状态动态控制删除按钮（只有 A1 狀態才能刪除）
    controlDisabled.cmdDel = !canDelete;

    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] 刪除按鈕狀態:', {
      queryStatus: queryStatus.value,
      thisFlowOrder,
      canDelete,
      'controlDisabled.cmdDel': controlDisabled.cmdDel,
      說明: controlDisabled.cmdDel ? '❌ 刪除按鈕停用' : '✅ 刪除按鈕啟用'
    });

    // 清空驗證錯誤
    clearValidationErrors();

    alertStore.show('申請記錄資料已載入', 'success');
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[IAMNC2020S01] handleQuerySelection error', error);
    alertStore.show('處理查詢結果時發生錯誤', 'danger');
  }
};

/**
 * 處理從 S03 使用者查詢頁面回傳的選擇項目
 * @param {Object} selectedUser - 選擇的使用者資料
 * @param {string} selectedUser.userId - 使用者代號
 * @param {string} selectedUser.userName - 使用者名稱
 * @param {string} selectedUser.ouId - 組織代碼
 * @param {Array} selectedUser.allUsersList - 同單位所有使用者清單（供多人模式使用）
 */
const handleUserSelection = async (selectedUser) => {
  // ===== 修改：使用全域 loadingStore =====
  await loadingStore.withLoading(async () => {
    try {
      // 1. 驗證輸入參數
      if (!selectedUser || !selectedUser.userId) {
        alertStore.show('選擇的使用者資料不完整', 'warning');
        return;
      }

      // 2. 重置多人申請相關狀態（切換回單人模式）
      formData.multiUserMark = false;
      formData.selectedUserList = [];
      selectedUsersList.value = [];
      userListOfSameUnit.value = [];

      // 3. 更新申請人資訊（保持欄位存在性檢查，避免覆蓋未定義值）
      if (selectedUser.userId) {
        formData.applyerId = selectedUser.userId;
      }
      if (selectedUser.userName) {
        formData.applyerName = selectedUser.userName;
      }
      if (selectedUser.ouId) {
        formData.applyerOuId = selectedUser.ouId;
      }

      // 4. 載入同單位人員清單（供未來切換多人模式使用）
      // 此步驟會呼叫 API，需要 await
      try {
        await getUsersOfSameUnitByUnit();
      } catch (apiError) {
        // API 失敗不中斷流程，只記錄錯誤（使用者資料已更新）
        alertStore.show('載入同單位人員清單失敗，多人申請功能可能無法使用', 'warning');
      }

      // 5. 若 S03 有帶回完整使用者清單（allUsersList），也更新到 store
      if (selectedUser.allUsersList && Array.isArray(selectedUser.allUsersList)) {
        userListOfSameUnit.value = selectedUser.allUsersList.map((user) => ({
          value: user.userId || user.value,
          label: `${user.userId || user.value} - ${user.userName || user.label}`,
          userName: user.userName || user.label, // 保存純名稱
          display: `${user.userId || user.value} - ${user.userName || user.label}`
        }));
      }

      // 6. 清除 queryUserStore 中的選擇項目（避免重複處理）
      queryUserStore.clearSelectedItem();
    } catch (error) {
      alertStore.show('處理使用者選擇時發生錯誤', 'danger');
    }
  }, '處理使用者選擇...'); // ← withLoading 的第二個參數
};

/**
 * 設置 modal callback
 * QueryModal 回填（不跳頁）
 */

const setupModalCallback = () => {
  const owner = 'IAMNC2020S01';
  searchStore.registerModalCallback((data) => {
    handleQuerySelection(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};

/**
 * 消費 pending event
 * S02 列表回填（會跳頁）
 */
const consumeListEvent = () => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] consumeListEvent 執行');

  const event = searchStore.consumePendingEvent();

  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] consumePendingEvent 返回:', event);

  if (event) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] 呼叫 handleQuerySelection');
    handleQuerySelection(event);
  } else {
    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] event 為空，不執行 handleQuerySelection');
  }
};

// 從 systemStore 恢復數據到本地變數
const restoreDataFromStore = () => {
  systemOptions.value = systemStore.systemOptions;
  branchCodeOptions.value = systemStore.allBranchCodeOptions;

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
};

// 將資料存入 systemStore
function saveDataToStore() {
  systemStore.setSystemOptions(systemOptions.value);
  systemStore.setBranchCodeOptions(branchCodeOptions.value);
  systemStore.setUserInfo(loginUserInfo);
}

// ========================================
// 生命週期鉤子
// ========================================

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 * - 註冊 modalCallback
 * - 檢查是否有 pendingEvent（從 S02 回來，但 keep-alive 未生效時）
 */
onMounted(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] onMounted 觸發');

  // 在鉤子內部執行非同步操作
  initializeData()
    .then(() => {
      setupModalCallback();

      // ⭐ 檢查是否有 pendingEvent（從 S02 回來）
      const hasPendingEvent = searchStore.hasPendingEvent();

      // eslint-disable-next-line no-console
      console.log('[IAMNC2020S01] onMounted - hasPendingEvent:', hasPendingEvent);

      if (hasPendingEvent) {
        // eslint-disable-next-line no-console
        console.log('[IAMNC2020S01] onMounted - 執行 consumeListEvent');
        consumeListEvent();
      }
    })
    .catch((error) => {
      alertStore.show('頁面初始化失敗', 'danger');
      // eslint-disable-next-line no-console
      console.error('[IAMNC2020S01] onMounted - 初始化失敗', error);
    });
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] onActivated 觸發');

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  setupModalCallback();

  // 檢查是否有 pendingEvent（從 S02 回來）
  const hasPendingEvent = searchStore.hasPendingEvent();

  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] hasPendingEvent:', hasPendingEvent);
  // eslint-disable-next-line no-console
  console.log('[IAMNC2020S01] pendingEvent:', searchStore.pendingEvent);

  if (hasPendingEvent) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC2020S01] 執行 consumeListEvent');
    consumeListEvent();
    return;
  }

  // 處理從 S03 回來的使用者選擇
  if (queryUserStore.hasSelectedItem) {
    const selectedUser = queryUserStore.selectionItem;

    if (selectedUser?.userId) {
      // 使用立即執行的 async 函數來處理非同步操作
      (async () => {
        try {
          // 檢查是否已有初始化資料（透過 keep-alive 快取）
          const hasData = systemOptions.value.length > 0 && branchCodeOptions.value.length > 0;
          if (!hasData) {
            await initializeData();
          }

          // 處理使用者選擇
          await handleUserSelection(selectedUser);
        } catch (error) {
          // eslint-disable-next-line no-console
          console.error('[IAMNC2020S01] onActivated - 處理使用者選擇失敗', error);
        }
      })();
    }
  }
});

/**
 * 組件真正銷毀前執行
 * - 清理 modalCallback
 */
onBeforeUnmount(() => {
  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC2020S01') {
    searchStore.clearModalCallback();
  }
});

const onQueryFlow = () =>
  executeWithLoading('cmdQueryFlow', async () => {
    if (!formData.applyNo) {
      alertStore.show('請先查詢申請單資料', 'warning');
      return;
    }

    await queryReviewFlow();
    isFlowModalVisible.value = true;
  });

const handlePhrasesModalSelect = (item) => {
  if (item && item.label) {
    formData.applyDesc = item.label;
  }
  isPhraseVisible.value = false;
};

const handlePhrasesModalCancel = () => {
  isPhraseVisible.value = false;
};

// 清空角色選取相關參數
function clearAllRoleList() {
  roleFunList.value = [];
  selectedRoleList.value = [];
  formData.selectedRoleList = [];
}

// ======== 函數定義區 ========

const getAuthorizedRoles = async () => {
  try {
    // 使用新的 authorizedQuery API 取代舊的 getAuthorizedRoles
    const params = createApiParams(
      {
        branchCode: formData.branchCode,
        userIds: formData.applyerId,
        ouId: formData.applyerOuId
      },
      'authorizedQuery'
    );
    const response = await iamnc2020.authorizedQuery(params);
    if (response && response.data && response.result !== false) {
      return response.data || [];
    }
    return [];
  } catch (error) {
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢已授權角色失敗');
    alertStore.show(errorMessage, 'danger');
    return [];
  }
};

const queryRoleFunMaping = async (roleList) => {
  try {
    if (!roleList || !Array.isArray(roleList) || roleList.length === 0) {
      return [];
    }
    // 提取 roleIds（從 {value, label} 格式中取出 value）
    const roleIds = roleList.map((role) => role.value || role);
    const params = createApiParams(
      {
        systemId: formData.systemId,
        roleIds
      },
      'queryRoleFunMapping'
    );
    const response = await iamnc2020.queryRoleFunMapping(params);
    // API 回傳格式：{ success, data: [...] }
    return response?.data || [];
  } catch {
    return [];
  }
};

const queryFunPermission = async (roleList) => {
  try {
    if (!roleList || !Array.isArray(roleList) || roleList.length === 0) {
      return [];
    }
    // 提取 roleIds（從 {value, label} 格式中取出 value）
    const roleIds = roleList.map((role) => role.value || role);
    const params = createApiParams(
      {
        systemId: formData.systemId,
        roleIds
      },
      'queryFunPermission'
    );
    const response = await iamnc2020.queryFunPermission(params);
    // API 回傳格式：{ success, data: [...] }
    return response?.data || [];
  } catch {
    return [];
  }
};

// 使用者處理函數
const getUsersOfSameUnitByUnit = async () => {
  try {
    if (!formData.applyerOuId) {
      return;
    }

    // 根據後端 API 參數結構調整
    const params = createApiParams(
      {
        orgbranchCode: formData.submitBranchCode || formData.branchCode,
        orgOuId: formData.applyerOuId,
        branchCode: formData.branchCode,
        userId: formData.applyerId,
        searchMethod: null
      },
      'getUsersOfSameUnit'
    );

    const response = await iamnc2020.getUsersOfSameUnitByUnit(params);
    if (response && response.result && response.data) {
      const rawData = response.data || [];

      userListOfSameUnit.value = rawData.map((user) => ({
        value: user.userId,
        label: `${user.userId} - ${user.userName}`,
        userName: user.userName // 額外保存純名稱，方便解析
      }));
    } else {
      // eslint-disable-next-line no-console
      console.warn('[getUsersOfSameUnitByUnit] API 回應格式不正確或 success = false');
      // eslint-disable-next-line no-console
      console.warn('[getUsersOfSameUnitByUnit] response.result:', response?.success);
      // eslint-disable-next-line no-console
      console.warn(
        '[getUsersOfSameUnitByUnit] Array.isArray(response.data):',
        Array.isArray(response?.data)
      );
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢同單位人員失敗');
    alertStore.show(errorMessage, 'danger');
    throw error;
  }
};

// 查詢按鈕點擊事件 - 傳遞搜尋參數至 S03 頁面（S03 負責分頁查詢）
const clickSearchUser = async () => {
  await executeWithLoading('cmdSearchUser', async () => {
    if (!formData.applyerOuId || !formData.branchCode || !formData.applyerId) {
      alertStore.show('缺少必要的查詢參數，請確認申請人資訊已完整填寫', 'warning');
      return;
    }

    isUserSearchVisible.value = true;

    await loadUserSearchData();
  });
};

const loadUserSearchData = async () => {
  isUserSearchLoading.value = true;

  try {
    const params = createApiParams(
      {
        orgbranchCode: formData.submitBranchCode || formData.branchCode,
        orgOuId: formData.applyerOuId,
        branchCode: formData.branchCode,
        userId: formData.applyerId,
        searchMethod: null
      },
      'getUsersOfSameUnit'
    );

    const response = await iamnc2020.getUsersOfSameUnitByUnit(params);

    if (response && response.result && Array.isArray(response.data)) {
      allUserSearchList.value = response.data.map((user) => ({
        value: user.userId,
        label: user.userName,
        userId: user.userId,
        userName: user.userName,
        ouId: user.ouId
      }));

      userSearchCurrentPage.value = 1;
      applyUserSearchFilter();
    } else {
      allUserSearchList.value = [];
      userSearchList.value = [];
      userSearchTotalCount.value = 0;
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢使用者失敗');
    alertStore.show(errorMessage, 'danger');
  } finally {
    isUserSearchLoading.value = false;
  }
};

const applyUserSearchFilter = () => {
  const keyword = String(searchUserId.value || '')
    .trim()
    .toLowerCase();

  const filtered = allUserSearchList.value.filter((user) => {
    if (!keyword) return true;

    return (
      String(user.userId || '')
        .toLowerCase()
        .includes(keyword) ||
      String(user.userName || '')
        .toLowerCase()
        .includes(keyword)
    );
  });

  userSearchTotalCount.value = filtered.length;

  const start = (userSearchCurrentPage.value - 1) * userSearchPageSize.value;
  const end = start + userSearchPageSize.value;

  userSearchList.value = filtered.slice(start, end);
};

const performUserSearch = () => {
  userSearchCurrentPage.value = 1;
  applyUserSearchFilter();
};

const clearUserSearch = () => {
  searchUserId.value = '';
  userSearchCurrentPage.value = 1;
  applyUserSearchFilter();
};

const goToUserSearchPage = (page) => {
  userSearchCurrentPage.value = page;
  applyUserSearchFilter();
};

const refreshUserSearchData = async () => {
  await loadUserSearchData();
};

const selectUserFromDialog = async (item) => {
  await handleUserSelection({
    userId: item.userId || item.value,
    userName: item.userName || item.label,
    ouId: item.ouId,
    allUsersList: allUserSearchList.value
  });

  isUserSearchVisible.value = false;
};

const dialogSelectedUsers = ref([]);

const isUserChecked = (item) => {
  const id = item.userId || item.value;
  return dialogSelectedUsers.value.some((user) => (user.userId || user.value) === id);
};

const toggleUserChecked = (item) => {
  const id = item.userId || item.value;
  const index = dialogSelectedUsers.value.findIndex((user) => (user.userId || user.value) === id);

  if (index >= 0) {
    dialogSelectedUsers.value.splice(index, 1);
    return;
  }

  dialogSelectedUsers.value.push(item);
};

const confirmUserSelection = async () => {
  if (dialogSelectedUsers.value.length === 0) {
    alertStore.show('請至少選擇一位使用者', 'warning');
    return;
  }

  const mappedUsers = dialogSelectedUsers.value.map((user) => ({
    value: user.userId || user.value,
    label: `${user.userId || user.value} - ${user.userName || user.label}`,
    userId: user.userId || user.value,
    userName: user.userName || user.label,
    ouId: user.ouId
  }));

  selectedUsersList.value = mappedUsers;
  formData.selectedUserList = mappedUsers.map((user) => user.value);

  const firstUser = mappedUsers[0];

  formData.applyerId = firstUser.userId;
  formData.applyerName = firstUser.userName;
  formData.applyerOuId = firstUser.ouId || '';

  formData.multiUserMark = mappedUsers.length > 1;

  isUserSearchVisible.value = false;
};

const isAllUserChecked = computed(() => {
  if (userSearchList.value.length === 0) return false;

  return userSearchList.value.every((item) => isUserChecked(item));
});

const isSomeUserChecked = computed(() => {
  if (userSearchList.value.length === 0) return false;

  const checkedCount = userSearchList.value.filter((item) => isUserChecked(item)).length;

  return checkedCount > 0 && checkedCount < userSearchList.value.length;
});

const toggleAllUsers = (checked) => {
  userSearchList.value.forEach((item) => {
    const id = item.userId || item.value;
    const exists = dialogSelectedUsers.value.some((user) => (user.userId || user.value) === id);

    if (checked && !exists) {
      dialogSelectedUsers.value.push(item);
    }

    if (!checked && exists) {
      dialogSelectedUsers.value = dialogSelectedUsers.value.filter(
        (user) => (user.userId || user.value) !== id
      );
    }
  });
};

// 已授權項目彈窗 --------------------------------
// 使用計算屬性提供當前使用者資訊（從 formData 取得申請人資訊）
const currentUserInfo = computed(() => ({
  userId: formData.applyerId || '',
  userName: formData.applyerName || '',
  ouId: formData.submitOuId || '',
  ouName: formData.submitOuName || '',
  branchId: formData.submitBranchCode || '',
  branchName: formData.submitBranchName || ''
}));

const handleAuthorizedItemsCancel = () => {
  isAuthorizedItemsVisible.value = false;
};

// 查詢申請單 ------------------------------------

// 查詢使用者權限申請單
const query = async (form) => {
  try {
    const params = createApiParams(
      {
        ...form
      },
      'query'
    );

    const response = await iamnc2020.query(params);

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
</script>
<style scoped>
.role-apply-row {
  display: flex;
  align-items: center;
  gap: 1rem;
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

/* .role-apply-textarea {
  width: 100%;
  min-height: 80px;
} */
</style>
