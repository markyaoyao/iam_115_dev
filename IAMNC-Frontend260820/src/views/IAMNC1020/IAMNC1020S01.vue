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
                  :class="{ 'form-grid__label--error': validationErrors.systemId }"
                  for="inputSystemId"
                >
                  應用系統
                </label>
                <BaseSelect
                  v-model="formData.systemId"
                  :options="systemOptions"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  :disabled="controlDisabled.cmdSystemId"
                  @blur="validateField('systemId')"
                  @change="clearValidationErrors"
                />
                <div v-if="validationErrors.systemId" class="field-error-msg">此欄位為必填</div>
              </div>
              <div class="form-pair">
                <!-- 子系統代號改為非必填（SA 2026-08-18 指示），僅檢查長度 -->
                <label
                  class="fw-bold text-nowrap pair-label"
                  style="color: #16858d"
                  :class="{ 'form-grid__label--error': validationErrors.busCode }"
                  for="inputSystemId"
                >
                  子系統代號
                </label>
                <BFormInput
                  id="inputBusCode"
                  v-model="formData.busCode"
                  class="w-50"
                  MaxLength="10"
                  :class="{ 'is-invalid': validationErrors.busCode }"
                  :disabled="controlDisabled.busCode"
                  @blur="validateField('busCode')"
                />
                <div v-if="validationErrors.busCode" class="field-error-msg">超過長度上限 10 碼</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required text-nowrap"
                  :class="{ 'form-grid__label--error': validationErrors.functionId }"
                  for="inputFunctionId"
                >
                  程式功能代號
                </label>
                <BFormInput
                  id="inputFunctionId"
                  v-model="formData.functionId"
                  style="width: 15rem"
                  :class="{ 'is-invalid': validationErrors.functionId }"
                  :disabled="controlDisabled.cmdFunctionId"
                  required
                  @blur="validateField('functionId')"
                />
                <div v-if="validationErrors.functionId" class="field-error-msg">此欄位為必填</div>
              </div>
              <div class="form-pair inline-flex-group">
                <label
                  class="is-required fw-bold text-nowrap"
                  style="color: #16858d"
                  :class="{ 'form-grid__label--error': validationErrors.functionName }"
                  for="inputFunctionName"
                >
                  程式功能名稱
                </label>
                <BFormInput
                  id="inputFunctionName"
                  v-model="formData.functionName"
                  class="flex-grow-1"
                  style="min-width: 20rem"
                  MaxLength="100"
                  :class="{ 'is-invalid': validationErrors.functionName }"
                  :disabled="controlDisabled.cmdFunctionName"
                  required
                  @blur="validateField('functionName')"
                />
                <BButton
                  variant="outline-success"
                  class="flex-shrink-0"
                  :disabled="
                    controlDisabled.cmdCorrespondingRole || buttonLoading.cmdCorrespondingRole
                  "
                  @click="onRoleMapping"
                >
                  <span
                    v-if="buttonLoading.cmdCorrespondingRole"
                    class="spinner-border spinner-border-sm me-1"
                    role="status"
                    aria-hidden="true"
                  />
                  對應角色...
                </BButton>
                <div v-if="validationErrors.functionName" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <!-- 按鈕定義：IAMCO_FUN_BTN 子表明細（SA 方案：先新增主檔，查詢帶出後才可維護，隨「更正」送出） -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label text-nowrap">按鈕定義</label>
                <FunButtonEditor v-model="formData.buttons" :disabled="!canEditButtons" />
              </div>
            </div>
          </BaseCol>

          <!-- 下拉選單定義（MGR_DATA）：畫面移除，一律存 N（SA 2026-08-18 指示） -->
          <!-- 單一授權功能（IS_SINGLE_AUTH）：畫面移除，一律存 N（SA 2026-08-18 指示） -->

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="inputfunctionDesc">程式功能說明</label>
                <BFormTextarea
                  id="functionDesc"
                  v-model="formData.functionDesc"
                  rows="3"
                  type="text"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.departmentId }"
                  for="inputOuId"
                >
                  科別
                </label>
                <BaseSelect
                  v-model="formData.departmentId"
                  :options="departmentOptions"
                  :class="{ 'is-invalid': validationErrors.departmentId }"
                  :disabled="controlDisabled.departmentId"
                  @blur="validateField('departmentId')"
                  @change="clearValidationErrors"
                />
                <div v-if="validationErrors.departmentId" class="field-error-msg">此欄位為必填</div>
              </div>
              <div class="form-pair">
                <label
                  class="fw-bold text-nowrap is-required pair-label"
                  style="color: #16858d"
                  for="isVisible"
                >
                  顯示與否
                </label>
                <BaseSelect
                  v-model="formData.isVisible"
                  :options="isVisible"
                  :disabled="controlDisabled.cmdIsVisible"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"">
                  同仁稽核型態
                </label>
                <BFormRadioGroup
                  id="auditType"
                  v-model="formData.auditType"
                  :options="auditTypeOptions"
                  name="auditType"
                  style="display: flex"
                  @change="clearFields"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.auditType !== '0'">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.auditLevel }"
                  for="inputAuditLevel"
                  >稽核層級</label
                >
                <!-- 稽核層級選項寫死（SA 指示），存 IAMCO_FUN.AUDIT_LEVEL -->
                <BaseSelect
                  v-model="formData.auditLevel"
                  :options="auditLevelOptions"
                  :class="{ 'is-invalid': validationErrors.auditLevel }"
                  :disabled="controlDisabled.auditLevel"
                  @blur="validateField('auditLevel')"
                  @change="clearValidationErrors"
                />
                <div v-if="validationErrors.auditLevel" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.auditType === '1'">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.auditReason }"
                  for="inputAuditReason"
                  >預設原因</label
                >
                <BFormInput
                  :class="{ 'is-invalid': validationErrors.auditReason }"
                  id="auditReason"
                  v-model="formData.auditReason"
                  MaxLength="100"
                  required
                  @blur="validateField('auditReason')"
                />
                <div v-if="validationErrors.auditReason" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.auditType !== '0'">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.extraFieldNamesOne }"
                  for="extraFieldNamesOne"
                  >擴展欄位名稱一</label
                >
                <BFormInput
                  :class="{ 'is-invalid': validationErrors.extraFieldNamesOne }"
                  id="extraFieldNamesOne"
                  v-model="formData.extraFieldNames.one"
                  MaxLength="100"
                  required
                  @blur="validateField('extraFieldNamesOne')"
                />
                <div v-if="validationErrors.extraFieldNamesOne" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.auditType !== '0'">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.extraFieldNamesTwo }"
                  for="extraFieldNamesTwo"
                  >擴展欄位名稱二</label
                >
                <BFormInput
                  :class="{ 'is-invalid': validationErrors.extraFieldNamesTwo }"
                  id="extraFieldNamesTwo"
                  v-model="formData.extraFieldNames.two"
                  MaxLength="100"
                  required
                  @blur="validateField('extraFieldNamesTwo')"
                />
                <div v-if="validationErrors.extraFieldNamesTwo" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" v-show="formData.auditType !== '0'">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.extraFieldNamesThree }"
                  for="extraFieldNamesThree"
                  >擴展欄位名稱三</label
                >
                <BFormInput
                  :class="{ 'is-invalid': validationErrors.extraFieldNamesThree }"
                  id="extraFieldNamesThree"
                  v-model="formData.extraFieldNames.three"
                  MaxLength="100"
                  required
                  @blur="validateField('extraFieldNamesThree')"
                />
                <div v-if="validationErrors.extraFieldNamesThree" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="inputFunctionPath">程式功能路徑</label>
                <!-- IAMCO_FUN.FUN_PATH 為 V50 BYTE；資料夾/外部系統無路徑與 NOT NULL 衝突 TODO(待確認#1) -->
                <BFormInput
                  id="inputFunctionPath"
                  v-model="formData.functionPath"
                  MaxLength="50"
                  :disabled="controlDisabled.cmdFunctionPath"
                  required
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label is-required"
                  :class="{ 'form-grid__label--error': validationErrors.parentFunctionId }"
                  for="inputParentFunctionId"
                >
                  父程式功能代號
                </label>
                <div class="inline-flex-group gap-2">
                  <BFormInput
                    id="inputParentFunctionId"
                    v-model="formData.parentFunctionId"
                    MaxLength="20"
                    :class="{ 'is-invalid': validationErrors.parentFunctionId }"
                    :disabled="controlDisabled.cmdParentFunctionId"
                    required
                    class="parent-function-id-input"
                    @blur="onParentFunctionIdBlur"
                  />
                  <BFormInput
                    id="inputParentFunctionName"
                    v-model="formData.parentFunctionName"
                    MaxLength="100"
                    :disabled="true"
                    class="parent-function-name-input"
                  />
                  <BButton
                    variant="outline-success"
                    :disabled="controlDisabled.cmdOpenFun || buttonLoading.cmdOpenFun"
                    class="parent-function-btn"
                    @click="onOpenParentFunction"
                  >
                    <span
                      v-if="buttonLoading.cmdOpenFun"
                      class="spinner-border spinner-border-sm me-1"
                      role="status"
                      aria-hidden="true"
                    />
                    ...
                  </BButton>
                </div>
                <div v-if="validationErrors.parentFunctionId" class="field-error-msg">此欄位為必填</div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label text-nowrap" for="inputSortOrder">排序編號</label>
                <BFormInput
                  id="inputSortOrder"
                  v-model="formData.sortOrder"
                  style="width: 15rem"
                  type="text"
                  :disabled="controlDisabled.cmdSortOrder"
                />
              </div>
              <div class="form-pair">
                <label
                  class="fw-bold text-nowrap flex-shrink-0"
                  style="color: #16858d"
                  for="inputTargetUserMark"
                >
                  使用對象註記
                </label>
                <BaseSelect
                  v-model="formData.targetUserMark"
                  :options="targetUserMarks"
                  :disabled="controlDisabled.cmdTargetUserMark"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair inline-flex-group">
                <label
                  class="fw-bold text-nowrap flex-shrink-0 pair-label"
                  style="color: #16858d"
                  for="inputRemoteCallMark"
                >
                  遠端呼叫註記
                </label>
                <BaseSelect
                  v-model="formData.remoteCallMark"
                  :options="remoteCallFlags"
                  :disabled="controlDisabled.cmdRemoteCallMark"
                />
                <!-- <BFormInput
                  id="inputSortOrder"
                  v-model="formData.sortOrder"
                  style="width: 15rem"
                  type="text"
                  :disabled="controlDisabled.cmdSortOrder"
                /> -->
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair inline-flex-group">
                <label
                  class="fw-bold text-nowrap flex-shrink-0 pair-label"
                  style="color: #16858d"
                  for="inputRemoteCallMark"
                >
                  遠端呼叫業務代碼
                </label>
                <BaseSelect
                  v-model="formData.remoteCallBizCode"
                  :options="remoteBizCodeList"
                  :disabled="checkRemoteCallMarkField"
                />
                <!-- <BFormInput
                  id="inputSortOrder"
                  v-model="formData.sortOrder"
                  style="width: 15rem"
                  type="text"
                  :disabled="controlDisabled.cmdSortOrder"
                /> -->
              </div>
              <div class="form-pair inline-flex-group">
                <label
                  class="fw-bold text-nowrap flex-shrink-0 pair-label"
                  style="color: #16858d"
                  for="inputRemoteCallMark"
                >
                  遠端呼叫功能代碼
                </label>
                <BaseSelect
                  v-model="formData.remoteCallFunctionCode"
                  :options="remoteFunctionCodeList"
                  :disabled="checkRemoteCallMarkField"
                />
                <!-- <BFormInput
                  id="inputSortOrder"
                  v-model="formData.sortOrder"
                  style="width: 15rem"
                  type="text"
                  :disabled="controlDisabled.cmdSortOrder"
                /> -->
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label
                  class="pair-label"
                  :class="{ 'is-required': formData.isAuthFunction }"
                  for="isAuthFunction"
                >
                  是否為權責設定作業
                </label>
                <BFormRadioGroup
                  id="isAuthFunction"
                  v-model="formData.isAuthFunction"
                  :options="isAuthFunctionOptions"
                  name="isAuthFunction"
                  @change="onIsAuthFunctionChange"
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="2"></BaseCol>

          <BaseCol
            v-if="formData.isAuthFunction && branchOuOptionsKey > 0"
            :key="branchOuOptionsKey"
            :span="12"
          >
            <table class="table table-bordered align-middle">
              <thead>
                <tr>
                  <th v-for="column in authFunTableColumns" :key="column.key" :style="column.style">
                    {{ column.title }}
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="(item, index) in branchOuOptions"
                  :key="`${item.branchCode}-${branchOuOptionsKey}-${index}`"
                >
                  <!-- <td>
                    <BFormCheckbox
                      :id="`chk-${item.branchCode}`"
                      :model-value="item.checked"
                      @update:model-value="(val) => updateBranchChecked(index, val)"
                    />
                  </td> -->
                  <td>
                    <label :for="`chk-${item.branchCode}`"
                      >{{ item.branchCode }}-{{ item.branchName }}</label
                    >
                  </td>
                  <td class="select-cell">
                    <div class="select-wrapper">
                      <BaseSelect
                        :id="`sel-${item.branchCode}`"
                        :model-value="item.selectedOuId"
                        :options="item.ouOptions"
                        :clearable="false"
                        :searchable="false"
                        @update:model-value="(val) => updateBranchOu(index, val)"
                      />
                    </div>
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
        @import="onImport"
        @back="onBack"
      />
    </div>
  </div>

  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'輸入查詢資料'"
    :fields="fields"
    :query="query"
    url="IAMNC1020S02"
  />

  <!-- 父功能選擇彈窗 -->
  <ParentFunctionSelectModal
    v-model:visible="isParentFunctionModalVisible"
    :system-id="formData.systemId"
    :system-name="getSystemName(formData.systemId)"
    @confirm="onParentFunctionSelected"
    @cancel="onParentFunctionCancel"
  />

  <!-- 功能對應角色彈窗 -->
  <FunctionRolesModal
    v-model:visible="isRolesModalVisible"
    :system-id="formData.systemId"
    :system-name="getSystemName(formData.systemId)"
    :function-id="formData.functionId"
    :function-name="formData.functionName"
    :target-user-mark="formData.targetUserMark"
    @cancel="onRolesModalCancel"
  />

  <!-- 刪除確認對話框 -->
  <BModal
    id="deleteConfirmModal"
    ref="deleteConfirmModal"
    ok-title="確認"
    cancel-title="取消"
    ok-variant="danger"
    size="lg"
    @ok="confirmDelete"
  >
    <div class="delete-confirmation">
      <p class="text-danger fw-bold">
        {{ deleteInfo.warningMessage }}
      </p>

      <div v-if="deleteInfo.functionToDelete" class="mb-3">
        <table class="table table-sm table-striped">
          <thead class="table-dark">
            <tr>
              <th>程式功能代號</th>
              <th>程式功能名稱</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>{{ deleteInfo.functionToDelete.functionId }}</td>
              <td>{{ deleteInfo.functionToDelete.functionName }}</td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-if="deleteInfo.relatedFunctions.length > 0" class="mb-3">
        <h6 class="text-danger">影響的子功能：</h6>
        <div class="table-responsive" style="max-height: 18.75rem; overflow-y: auto">
          <table class="table table-sm table-striped">
            <thead class="table-dark">
              <tr>
                <th>程式功能代號</th>
                <th>程式功能名稱</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="func in deleteInfo.relatedFunctions" :key="func.functionId">
                <td>{{ func.functionId }}</td>
                <td>{{ func.functionName }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
      <p class="text-muted">
        <small>此動作無法復原，請確認後再按下確認按鈕。</small>
      </p>
    </div>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1020S01'
});

import { ref, reactive, onMounted, onActivated, onBeforeUnmount, computed, watch } from 'vue';
import { useRouter } from 'vue-router';

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// Auth Context
import { authContext } from '@/stores/auth';
import { useSearchStore } from '@/stores/searchStore';

// Import fieldMap for query configuration
import { fieldMap } from '../../config/fieldMap.js';

// Import API modules
import { iamnc1020 } from '@/api/modules/request';

// Import components
import ParentFunctionSelectModal from './ParentFunctionSelectModal.vue';
import FunctionRolesModal from './FunctionRolesModal.vue';
import FunButtonEditor from './FunButtonEditor.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Alert Store for error notifications
const alertStore = useAlertStore();
const searchStore = useSearchStore();
const router = useRouter();

// Import system store
import { useSystemStore } from '@/stores/systemStore';
import BaseCol from '@/components/common/Row/BaseCol.vue';
const systemStore = useSystemStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC1020);
// Button權限控制
const { allowed, setPermissions } = usePageButtonPermission();

// 按鈕載入狀態管理
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC1020
);

// 其他狀態變數
const systemOptions = ref([]);
const remoteCallFlags = ref([]); // 遠端呼叫標記
const targetUserMarks = ref([]); // 使用對象標記
const branchOuOptions = ref([]); // 業務組選項
const branchOuOptionsKey = ref(0); // 用於強制重新渲染的 key
const deleteConfirmModal = ref(null);
const isModalVisible = ref(false);
const isParentFunctionModalVisible = ref(false);
const isRolesModalVisible = ref(false); // 功能對應角色彈窗
const departmentOptions = ref([]);

// 按鈕定義（IAMCO_FUN_BTN）：SA 方案 — 先新增主檔，查詢帶出後才可維護
const canEditButtons = computed(
  () => queryStatus.value === 'HasDatum' || queryStatus.value === 'HasData'
);

// 刪除相關的響應式資料
const deleteInfo = reactive({
  functionToDelete: null,
  relatedFunctions: [],
  warningMessage: ''
});

// 表格欄位定義 - 對應支援其他分區別
const authFunTableColumns = [
  // {
  //   key: 'select',
  //   title: '選取',
  //   style: { width: '5%', textAlign: 'center' }
  // },
  {
    key: 'branchCode',
    title: '業務組',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'authUnit',
    title: '權責單位',
    style: { width: '75%', textAlign: 'center' }
  }
];

// 表單預設數據
// 單一授權功能(IS_SINGLE_AUTH)與下拉選單定義(MGR_DATA)已自畫面移除，後端一律存 'N'
const defaultFormData = {
  busCode: '',
  systemId: 'MED3', // 預設為 'MED3'
  functionId: '',
  functionName: '',
  functionDesc: '',
  functionPath: '',
  parentFunctionId: '',
  parentFunctionName: '', // 添加父程式功能名稱
  sortOrder: null,
  isVisible: 'Y',
  auditType: '0', // 同仁稽核型態
  auditReason: '', // 稽核原因
  auditLevel: '', // 稽核層級（AUDIT_TYPE≠0 時必填）
  buttons: [], // 按鈕定義（IAMCO_FUN_BTN）
  extraFieldNames: { one: '', two: '', three: '' },
  departmentId: 'BD00A',
  isAuthFunction: false,
  targetUserMark: 'B', // 預設為 'B' (僅分區同仁使用)
  remoteCallMark: 'N', // 預設為 'N' (不允許遠端呼叫)
  remoteCallFunctionCode: '',
  remoteCallBizCode: ''
};

// 系統建立資訊(建立與異動日期&人員)
const defaultSystemInfo = {
  createUserId: '',
  createDate: '',
  modifyUserId: '',
  modifyDate: ''
};

const returnData = [
  {
    remote_call_flag: '_VN',
    bus_code: 'HMA',
    bus_name: '醫務行政',
    fun_code: 'HMAVC2100',
    fun_name: '醫務管理總表(114年新版)'
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'HMA',
    bus_name: '醫務行政',
    fun_code: 'HMAVC0100',
    fun_name: '連線資料維護(114年新版)'
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'HMA',
    bus_name: '醫務行政',
    fun_code: 'HMAVC0900',
    fun_name: '特約機構問卷調查(114年新版)'
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'IEA',
    bus_name: '院所資料交換',
    fun_code: 'IEAVC0100',
    fun_name: '院所交換檔案上傳(114年新版)'
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'IEA',
    bus_name: '院所資料交換',
    fun_code: 'IEAVC0200',
    fun_name: '院所交換檔案下載(114年新版)'
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'INC',
    bus_name: '健保資料加值認證子系統',
    fun_code: '',
    fun_name: ''
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'INA',
    bus_name: '廣播式推播作業',
    fun_code: '',
    fun_name: ''
  },
  {
    remote_call_flag: '_VN',
    bus_code: 'IPU',
    bus_name: '批次程式平台轉換作業',
    fun_code: '',
    fun_name: ''
  },
  {
    remote_call_flag: '_IN',
    bus_code: 'HMA',
    bus_nam: '醫務行政',
    fun_code: 'HMAWC2603',
    fun_name: '醫師次專科證書線上申請作業(114年新版)'
  },
  {
    remote_call_flag: '_IN',
    bus_code: 'HMA',
    bus_name: '醫務行政',
    fun_code: 'HMAWC2101',
    fun_name: '特約機構線上申請作業一(114年新版)'
  },
  {
    remote_call_flag: '_IN',
    bus_code: 'HMA',
    bus_name: '醫務行政',
    fun_code: 'HMAWC2102',
    fun_name: '特約機構線上申請作業二(114年新版)'
  },
  {
    remote_call_flag: '_IN',
    bus_code: 'TSU',
    bus_name: '0001',
    fun_code: '',
    fun_name: ''
  },
  {
    remote_call_flag: '_IN',
    bus_code: 'AAB',
    bus_name: '001',
    fun_code: '',
    fun_name: ''
  }
];

// 遠端呼叫業務代碼清單
const remoteBizCodeList = [
  ...new Set(returnData.map((data) => `${data.bus_code} - ${data.bus_name}`))
];

// 遠端呼叫功能代碼清單
const remoteFunctionCodeList = [
  ...new Set(returnData.map((data) => `${data.fun_code} - ${data.fun_name}`))
];

console.log(remoteBizCodeList, remoteFunctionCodeList);

const systemInfo = reactive({ ...defaultSystemInfo });
// const modifierInfo = reactive({ ...defaultModifierInfo });
const formData = reactive({ ...defaultFormData });

// 登入使用者資訊
const loginUserInfo = reactive({
  userId: authContext.userId,
  userName: authContext.userName,
  branchCode: authContext.loginBranchCode,
  ouId: '',
  ouName: ''
});

// 表單驗證狀態
const validationErrors = reactive({
  systemId: false,
  functionId: false,
  functionName: false,
  parentFunctionId: false,
  busCode: false,
  auditReason: false,
  auditLevel: false,
  departmentId: false,
  extraFieldNamesOne: false,
  extraFieldNamesTwo: false,
  extraFieldNamesThree: false
});

const isVisible = ref([
  { label: 'Y-顯示', value: 'Y' },
  { label: 'N-隱藏', value: 'N' }
]);

// 稽核層級選項（寫死，SA 指示；存 IAMCO_FUN.AUDIT_LEVEL V2）
const auditLevelOptions = ref([
  { label: 'N - 一般', value: 'N' },
  { label: '0 - 非常重要', value: '0' },
  { label: '1 - 重要', value: '1' },
  { label: '2 - 次要', value: '2' },
  { label: '3 - 需注意', value: '3' }
]);

const auditTypeOptions = ref([
  { text: '不留Log', value: '0' },
  { text: '留Log、原因預設', value: '1' },
  { text: '留Log、留原因', value: '2' },
  { text: '留Log、不留原因', value: '3' }
]);

const isAuthFunctionOptions = ref([
  { text: '是', value: true },
  { text: '否', value: false }
]);

// 根據遠端呼叫欄位的值來判斷是否鎖定業務代碼及功能代碼欄位
const checkRemoteCallMarkField = computed(() => {
  return formData.remoteCallMark !== '_VN' && formData.remoteCallMark !== '_IN';
});

watch(
  () => checkRemoteCallMarkField.value,
  (newVal) => {
    if (newVal) {
      formData.remoteCallBizCode = '';
      formData.remoteCallFunctionCode = '';
    }
  }
);

// 使用 fieldMap 配置查詢欄位，生成所有 fieldMap.IAMNC1020S01 中的欄位
const fields = computed(() => {
  const baseFields = fieldMap.IAMNC1020S01 || [];

  return baseFields.map((field) => {
    // 為不同欄位提供動態選項
    if (field.key === 'systemId') {
      return {
        ...field,
        options: systemOptions.value, // 動態載入系統選項
        defaultValue: 'MED3' // 預設值為 MED3
      };
    } else if (field.key === 'targetUserMark') {
      return {
        ...field,
        options: [{ value: '', label: '全部類別' }, ...targetUserMarks.value] // 動態載入使用對象選項
      };
    } else if (field.key === 'remoteCallMark') {
      return {
        ...field,
        options: remoteCallFlags.value // 動態載入遠端呼叫選項
      };
    }
    return field; // 其他欄位保持原樣
  });
});

// 更新業務組的 selectedOuId (用於 BaseSelect 的 @update:model-value)
function updateBranchOu(index, selectedOuId) {
  branchOuOptions.value[index].selectedOuId = selectedOuId;
  branchOuOptionsKey.value = Date.now(); // 強制重新渲染
  console.log('');
}

// 更新業務組的 checked (用於 BFormCheckbox 的 @update:model-value)
function updateBranchChecked(index, checked) {
  branchOuOptions.value[index].checked = checked;
  if (!checked) {
    branchOuOptions.value[index].selectedOuId = ''; // 取消勾選時清空
  }
  branchOuOptionsKey.value = Date.now(); // 強制重新渲染
}

function onIsAuthFunctionChange() {
  if (formData.isAuthFunction) {
    clearBranchSelections();
  }
}

// 參數建構函式
const createApiParams = (data, type = 'insert', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams
  };

  switch (type) {
    case 'query':
      return {
        ...commonParams,
        SystemId: data.systemId || null,
        FunctionId: data.functionId || null,
        FunctionName: data.functionName || null,
        ParentFunctionId: data.parentFunctionId || null,
        IsSingleAuth: data.isSingleAuth || null,
        TargetUserMark: data.targetUserMark || null,
        RemoteCallFlag: data.remoteCallMark || null,
        PageIndex: parseInt(data.pageIndex || '1', 10),
        PageSize: parseInt(data.pageSize || '20', 10)
      };

    case 'delete':
      return {
        ...commonParams,
        SystemId: data.systemId,
        FunctionId: data.functionId
      };

    case 'insert':
    case 'update':
      return {
        ...commonParams,
        SystemId: data.systemId,
        BusCode: data.busCode || '', // 子系統代號(SUB_SYS)，非必填
        FunctionId: data.functionId,
        FunctionName: data.functionName,
        FunctionDesc: data.functionDesc || '',
        FunctionPath: data.functionPath || '',
        ParentFunctionId: data.parentFunctionId,
        SortOrder: data.sortOrder || null,
        IsVisible: data.isVisible || 'Y', // Oracle 需要 'Y' 或 'N' 字串
        IsAuthFunction: data.isAuthFunction ? 'Y' : 'N',
        AuditType: data.auditType || '0',
        AuditLevel: data.auditType !== '0' ? data.auditLevel : '',
        AuditReason: data.auditType === '1' ? data.auditReason : '',
        OuId: data.departmentId,
        TargetUserMark: data.targetUserMark || '',
        RemoteCallFlag: data.remoteCallMark || '',
        RemoteBusCode: data.remoteCallBizCode || '',
        RemoteFunCode: data.remoteCallFunctionCode || '',
        Expand1: data.extraFieldNames.one || '',
        Expand2: data.extraFieldNames.two || '',
        Expand3: data.extraFieldNames.three || '',
        // 按鈕定義（IAMCO_FUN_BTN）：只送有填代號的列
        Buttons: (data.buttons || [])
          .filter((b) => b.btnId && b.btnId.trim() !== '')
          .map((b) => ({
            BtnId: b.btnId.trim(),
            BtnName: (b.btnName || '').trim(),
            SortOrder: String(b.sortOrder ?? '').trim()
          }))
      };

    default:
      return {
        ...commonParams,
        SystemId: data.systemId,
        FunctionId: data.functionId,
        FunctionName: data.functionName,
        FunctionDesc: data.functionDesc || '',
        FunctionPath: data.functionPath || '',
        ParentFunctionId: data.parentFunctionId,
        ParentFunctionName: data.parentFunctionName || '',
        SortOrder: data.sortOrder || null,
        IsVisible: data.isVisible || 'Y',
        isSingleAuth: data.isSingleAuth || 'N',
        TargetUserMark: data.targetUserMark || '',
        RemoteCallFlag: data.remoteCallMark || ''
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

// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'systemId':
      validationErrors.systemId = !formData.systemId || formData.systemId.trim() === '';
      break;
    case 'busCode':
      // 子系統代號非必填（SA 2026-08-18 指示），僅檢查長度（SUB_SYS V10）
      validationErrors.busCode = !!formData.busCode && formData.busCode.length > 10;
      break;
    case 'functionId':
      validationErrors.functionId = !formData.functionId || formData.functionId.trim() === '';
      break;
    case 'functionName':
      validationErrors.functionName = !formData.functionName || formData.functionName.trim() === '';
      break;
    case 'parentFunctionId':
      validationErrors.parentFunctionId =
        !formData.parentFunctionId || formData.parentFunctionId.trim() === '';
      break;
    case 'auditReason':
      validationErrors.auditReason =
        (!formData.auditReason || formData.auditReason.trim() === '') && formData.auditType === '1';
      break;
    case 'auditLevel':
      validationErrors.auditLevel =
        (!formData.auditLevel || formData.auditLevel.trim() === '') && formData.auditType !== '0';
      break;
    case 'departmentId':
      validationErrors.departmentId = !formData.departmentId || formData.departmentId.trim() === '';
      break;
    case 'extraFieldNamesOne':
      // 僅稽核型態≠不留Log 時必填（與畫面 v-show 條件一致）
      validationErrors.extraFieldNamesOne =
        formData.auditType !== '0' &&
        (!formData.extraFieldNames.one || formData.extraFieldNames.one.trim() === '');
      break;
    case 'extraFieldNamesTwo':
      validationErrors.extraFieldNamesTwo =
        formData.auditType !== '0' &&
        (!formData.extraFieldNames.two || formData.extraFieldNames.two.trim() === '');
      break;
    case 'extraFieldNamesThree':
      validationErrors.extraFieldNamesThree =
        formData.auditType !== '0' &&
        (!formData.extraFieldNames.three || formData.extraFieldNames.three.trim() === '');
      break;
  }
};

// 驗證整個表單
const validateForm = () => {
  validateField('systemId');
  validateField('busCode');
  validateField('functionId');
  validateField('functionName');
  validateField('parentFunctionId');
  validateField('auditReason');
  validateField('auditLevel');
  validateField('departmentId');
  validateField('extraFieldNamesOne');
  validateField('extraFieldNamesTwo');
  validateField('extraFieldNamesThree');

  return (
    !validationErrors.systemId &&
    !validationErrors.busCode &&
    !validationErrors.functionId &&
    !validationErrors.functionName &&
    !validationErrors.parentFunctionId &&
    !validationErrors.auditReason &&
    !validationErrors.auditLevel &&
    !validationErrors.departmentId &&
    !validationErrors.extraFieldNamesOne &&
    !validationErrors.extraFieldNamesTwo &&
    !validationErrors.extraFieldNamesThree
  );
};

// 清除欄位的錯誤/清空原因
const clearFields = () => {
  formData.auditReason = '';
  formData.extraFieldNames.one = '';
  formData.extraFieldNames.two = '';
  formData.extraFieldNames.three = '';

  validationErrors.auditReason = false;
  validationErrors.extraFieldNamesOne = false;
  validationErrors.extraFieldNamesTwo = false;
  validationErrors.extraFieldNamesThree = false;
};

// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.systemId = false;
  validationErrors.busCode = false;
  validationErrors.functionId = false;
  validationErrors.functionName = false;
  validationErrors.parentFunctionId = false;
  validationErrors.auditReason = false;
  validationErrors.auditLevel = false;
  validationErrors.departmentId = false;
  validationErrors.extraFieldNamesOne = false;
  validationErrors.extraFieldNamesTwo = false;
  validationErrors.extraFieldNamesThree = false;
};

// 查詢使用者權限申請單
const query = async (queryParams) => {
  const params = createApiParams(queryParams, 'query', {
    LoginUserId: authContext.userId
  });

  try {
    const response = await iamnc1020.getFunctionsList(params);
    if (response.result) {
      // 查詢成功
      if (response.data != null) {
        // 有找到資料
        return {
          data: response.data || response,
          totalCount: response.totalCount || (response.data && response.data.totalCount) || 0,
          params
        };
      } else {
        // 查詢成功但沒有資料
        return {
          data: [],
          totalCount: 0,
          params
        };
      }
    } else {
      // 查詢失敗
      const errorMessage = getErrorMessage(response, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return {
        data: [],
        totalCount: 0,
        params
      };
    }
  } catch (error) {
    alertStore.show(`查詢失敗: ${error.message}`, 'danger');
    return [];
  }
};

/**
 * 處理從 Store 取得的選中資料
 * 統一透過 handleQuerySelection 處理所有選中的資料
 * 支援來源：
 * 1. BaseQueryModal 的單筆查詢結果（資料直接是功能物件）
 * 2. S02 列表頁面的項目選擇（資料包在 selectedFunctionData 中）
 */
function handleQuerySelection(raw) {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1020S01] handleQuerySelection - 開始處理資料', raw);

  if (!raw) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - raw 為空');
    return;
  }

  let payload = null;

  // --- 1. S02 / S02List 回來 ---
  if (raw.selectedFunctionData && raw.isFromListPage) {
    payload = raw.selectedFunctionData;
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - 來源: S02 列表頁', payload);
  }
  // --- 2. QueryModal 單筆查詢 (data.items[0]) ---
  else {
    payload = raw;
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - 來源: QueryModal (items)', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - payload 為空');
    alertStore.show('找不到可用的資料格式', 'danger');
    return;
  }

  // 將資料填入表單
  formData.systemId = payload.systemId || '';
  formData.busCode = payload.busCode || '';
  formData.mgrOuName = payload.mgrOuName || '';
  formData.isAuthFunction = payload.isAuthFunction !== 'N';
  formData.functionId = payload.functionId || '';
  formData.functionName = payload.functionName || '';
  formData.functionDesc = payload.functionDesc || '';
  formData.functionPath = payload.functionPath || '';
  formData.parentFunctionId = payload.parentFunctionId || '';
  formData.sortOrder = payload.sortOrder || null;
  formData.isVisible = payload.isVisible === true || payload.isVisible === 'Y' ? 'Y' : 'N';
  formData.targetUserMark = payload.targetUserMark || ''; // USED_BY：空=全署/H/B
  formData.remoteCallMark = payload.remoteCallFlag || '';
  formData.remoteCallFunctionCode = payload.remoteFunCode || '';
  formData.remoteCallBizCode = payload.remoteBusCode || '';
  formData.auditType = payload.auditType || '0';
  formData.auditLevel = payload.auditLevel || '';
  formData.auditReason = payload.auditType === '1' ? payload.auditReason : '';
  formData.departmentId = payload.ouId || '';
  // 按鈕定義（IAMCO_FUN_BTN）
  formData.buttons = (payload.buttons || []).map((b) => ({
    btnId: b.btnId || '',
    btnName: b.btnName || '',
    sortOrder: String(b.sortOrder ?? '')
  }));
  formData.extraFieldNames = {
    one: payload.expand1,
    two: payload.expand2,
    three: payload.expand3
  };

  // 填充建立者資訊
  systemInfo.createUserId = payload.createUserId ?? '';
  systemInfo.createDate = payload.createDate ?? '';

  // 填充修改者資訊
  systemInfo.modifyUserId = payload.txtUserId ?? '';
  systemInfo.modifyDate = payload.txtDate ?? '';

  // 處理權責設定作業的業務組選擇
  if (formData.isAuthFunction && payload.mgrOuIdList && payload.mgrOuIdList.length > 0) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - 處理業務組選擇', payload.mgrOuIdList);

    // 先清空表格（設置 key 為 0 會卸載表格）
    branchOuOptionsKey.value = 0;

    // 使用 nextTick 替代 setTimeout，確保 Vue 更新完成
    setTimeout(() => {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1020S01] handleQuerySelection - 開始更新業務組選擇');
      console.log('[IAMNC1020S01] branchOuOptions.value:', branchOuOptions.value);

      // 更新資料 - 使用索引來更新以觸發響應式
      payload.mgrOuIdList.forEach((mgrOu) => {
        const index = branchOuOptions.value.findIndex(
          (b) => String(b.branchCode) === String(mgrOu.branchCode)
        );

        // eslint-disable-next-line no-console
        console.log(
          `[IAMNC1020S01] 處理業務組 ${mgrOu.branchCode}, ouId: ${mgrOu.ouId}, index: ${index}`
        );

        if (index !== -1) {
          const branch = branchOuOptions.value[index];
          if (branch.ouOptions) {
            const ouExists = branch.ouOptions.some((ou) => String(ou.value) === String(mgrOu.ouId));

            // eslint-disable-next-line no-console
            console.log(`[IAMNC1020S01] ouId ${mgrOu.ouId} 存在: ${ouExists}`);

            if (ouExists) {
              // 使用索引直接更新，確保響應式
              branchOuOptions.value[index].checked = true;
              branchOuOptions.value[index].selectedOuId = mgrOu.ouId;
              // eslint-disable-next-line no-console
              console.log(
                `[IAMNC1020S01] 已更新業務組 ${mgrOu.branchCode}: checked=true, selectedOuId=${mgrOu.ouId}`
              );
            }
          }
        }
      });

      // 重新掛載表格
      branchOuOptionsKey.value = Date.now();
      // eslint-disable-next-line no-console
      console.log(
        '[IAMNC1020S01] handleQuerySelection - 業務組選擇更新完成，key:',
        branchOuOptionsKey.value
      );
    }, 100); // 增加延遲到 100ms
  } else if (!formData.isAuthFunction) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] handleQuerySelection - 非權責設定作業，清空業務組選擇');
    // 非權責設定作業，清空業務組選擇
    clearBranchSelections();
  }

  // 處理父程式功能名稱：如果 parentFunctionId 為 'ROOT'，自動設置為「systemId - systemName」
  if (payload.parentFunctionId === 'ROOT') {
    const systemOption = systemOptions.value.find((opt) => opt.value === payload.systemId);
    if (systemOption) {
      formData.parentFunctionName = systemOption.label;
    } else {
      formData.parentFunctionName = payload.systemId || '';
    }
  } else {
    formData.parentFunctionName = payload.parentFunctionName || '';
  }

  clearValidationErrors();
  queryStatus.value = raw.isFromListPage ? 'HasData' : 'HasDatum';
  alertStore.show('資料已載入', 'success');
}

/* ---------------------------
   QueryModal 回填（不跳頁）
--------------------------- */
function setupModalCallback() {
  const owner = 'IAMNC1020S01';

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

// mutex promise，避免重複初始化
let initializationPromise = null;

// 從 systemStore 恢復數據到本地變數
const restoreDataFromStore = () => {
  systemOptions.value = systemStore.systemOptions;
  remoteCallFlags.value = systemStore.remoteCallFlags;
  targetUserMarks.value = systemStore.targetUserMarks;
  branchOuOptions.value = systemStore.branchOuOptions;
  departmentOptions.value = systemStore.departmentOptions;

  // 恢復登入者資訊（包含 ouId 和 ouName）
  if (systemStore.userInfo && Object.keys(systemStore.userInfo).length > 0) {
    loginUserInfo.userId = systemStore.userInfo.userId || authContext.userId;
    loginUserInfo.userName = systemStore.userInfo.userName || authContext.userName;
    loginUserInfo.branchCode = systemStore.userInfo.branchCode || authContext.loginBranchCode;
    loginUserInfo.ouId = systemStore.userInfo.ouId || '';
    loginUserInfo.ouName = systemStore.userInfo.ouName || '';

    // 🔧 恢復建立者資訊到表單顯示區域
    // 只有在 Init 狀態（沒有載入具體資料）時才恢復建立者資訊
    if (queryStatus.value === 'Init') {
      reloadCreatorInfo();
    }
  }
};

// 載入系統清單
const loadSystemOptions = (systemList) => {
  if (!systemList) {
    return false;
  }

  systemOptions.value = systemList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
  return true;
};

// 載入遠端呼叫標記
const loadRemoteCallFlags = (remoteCallFlag) => {
  if (!remoteCallFlag) {
    return false;
  }

  const formattedFlags = remoteCallFlag.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
  remoteCallFlags.value = [{ value: '', label: '' }, ...formattedFlags];
  return true;
};

// 載入使用對象標記
const loadTargetUserMarks = (targetUserMark) => {
  if (!targetUserMark) {
    return false;
  }

  targetUserMarks.value = targetUserMark.map((item) => ({
    value: item.value,
    label: item.value === 'M' ? item.label : `${item.value} - ${item.label}`
  }));
  return true;
};

// 載入科別清單
const loadDepartmentOptions = (DepartmentList) => {
  if (!DepartmentList) {
    return false;
  }

  departmentOptions.value = DepartmentList.map((item) => ({
    value: item.value,
    label: `${item.value} - ${item.label}`
  }));
  return true;
};

/**
 * 檢查 branchName 是否應該被排除
 * 排除規則：包含 "局本部"、"全局"、"全署" 等關鍵字
 * @param {string} branchName - 業務組名稱
 * @returns {boolean} true 表示應該排除，false 表示保留
 */
const shouldExcludeBranch = (branchName) => {
  if (!branchName) {
    return false;
  }

  const excludeKeywords = ['局本部', '全局', '全署'];
  return excludeKeywords.some((keyword) => branchName.includes(keyword));
};

// 載入業務組與權責單位選項
const loadBranchOuOptions = (branchOuOptionsData) => {
  if (!branchOuOptionsData) {
    return false;
  }

  // 過濾並處理業務組資料
  branchOuOptions.value = branchOuOptionsData
    .filter((b) => !shouldExcludeBranch(b.branchName)) // 排除特定的業務組
    .map((b) => ({
      branchCode: b.branchCode,
      branchName: b.branchName,
      ouOptions: (b.ouOptions || b.OuOptions || []).map((item) => ({
        value: item.value,
        label: `${item.value} - ${item.label}`
      })),
      checked: !!b.checked,
      selectedOuId: b.selectedOuId || ''
    }));

  return true;
};

/**
 * 載入使用者資訊並填入表單
 * @param {Object} userInfo - 使用者資訊
 * @returns {boolean} 是否載入成功
 */
const loadUserInfo = (userInfo) => {
  if (!userInfo || queryStatus.value !== 'Init') {
    return false;
  }

  // 載入 userInfo 到 loginUserInfo
  loginUserInfo.userId = userInfo.userId || '';
  loginUserInfo.userName = userInfo.userName || '';
  loginUserInfo.branchCode = userInfo.branchCode || '';
  loginUserInfo.ouId = userInfo.ouId || '';
  loginUserInfo.ouName = userInfo.ouName || '';

  return true;
};

// 載入建立者資訊
function reloadCreatorInfo() {
  // 🔧 優先使用 loginUserInfo（在 keep-alive 中會保留完整資料）
  // 如果 loginUserInfo 沒有完整資料，才 fallback 到 systemStore.userInfo
  const hasCompleteLoginUserInfo = loginUserInfo.ouId && loginUserInfo.ouName;
  const u = hasCompleteLoginUserInfo ? loginUserInfo : systemStore.userInfo || loginUserInfo || {};

  // eslint-disable-next-line no-console
  console.log(
    '[IAMNC1020S01] reloadCreatorInfo - 使用者資訊來源:',
    hasCompleteLoginUserInfo ? 'loginUserInfo' : 'systemStore.userInfo/fallback',
    u
  );

  systemInfo.createUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.createDate = toRocDate(new Date().toISOString().slice(0, 10));
}

// 載入修改者資訊
function reloadModifierInfo() {
  const u = systemStore.userInfo || loginUserInfo || {};
  systemInfo.modifyUserId = `${authContext.userId || ''}-${authContext.userName || ''}`;
  systemInfo.modifyDate = toRocDate(new Date().toISOString().slice(0, 10));
}

// 將資料存入 systemStore
const saveDataToStore = () => {
  systemStore.setSystemOptions(systemOptions.value);
  systemStore.setRemoteCallFlags(remoteCallFlags.value);
  systemStore.setTargetUserMarks(targetUserMarks.value);
  systemStore.setBranchOuOptions(branchOuOptions.value);
  systemStore.setUserInfo(loginUserInfo);
  systemStore.setDepartmentOptions(departmentOptions.value);
};

/**
 * 處理 API 返回的初始化資料
 * @param {Object} initData - API 返回的初始化資料
 */
const processInitData = (initData) => {
  if (!initData?.data) {
    alertStore.show('初始化資料格式錯誤', 'danger');
    return;
  }

  const data = initData.data;

  // 載入各項資料
  loadSystemOptions(data.systemList);
  loadRemoteCallFlags(data.remoteCallFlag);
  loadTargetUserMarks(data.targetUserMark);
  loadBranchOuOptions(data.branchOuOptions);
  loadUserInfo(data.userInfo);
  loadDepartmentOptions(data.organizationList);

  // 將資料存入 store
  saveDataToStore();

  // 在 userInfo 存入 store 後，才載入建立者資料到表單
  console.log('[IAMNC1020S01] processInitData - 載入建立者資訊');
  if (queryStatus.value === 'Init') {
    reloadCreatorInfo();
  }
};

/**
 * 初始化資料載入（主函數）
 * - 優先從 store 恢復資料
 * - 如無資料則調用 API 初始化
 */
const initializeData = async () => {
  // 優先從 systemStore 讀取已存在的資料（從 S02 返回時使用）
  const hasAllData =
    systemStore.hasSystemOptions() &&
    systemStore.hasRemoteCallFlags() &&
    systemStore.hasTargetUserMarks() &&
    systemStore.hasBranchOuOptions() &&
    systemStore.hasDepartmentOptions();

  if (hasAllData) {
    restoreDataFromStore();
    return Promise.resolve();
  }

  // 如果 store 中沒有數據，才執行初始化
  if (initializationPromise) {
    return initializationPromise;
  }

  initializationPromise = (async () => {
    loadingStore.show('正在初始化頁面資料...');
    try {
      const initData = await iamnc1020.initData();
      processInitData(initData);
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '初始化資料載入失敗');
      alertStore.show(errorMessage, 'danger');
    } finally {
      loadingStore.hide();
      initializationPromise = null;
    }
  })();

  return initializationPromise;
};

// 處理來自 route query 的參數（如從父功能選擇頁面回來）
const handleRouteQuery = () => {
  const currentRoute = router.currentRoute.value;

  if (currentRoute.query.parentFunctionId && currentRoute.query.parentFunctionName) {
    formData.parentFunctionId = currentRoute.query.parentFunctionId;
    formData.parentFunctionName = currentRoute.query.parentFunctionName;

    // 清除 query 參數避免重複處理
    router.replace({ query: {} });
  }
};

// ---------------------------------- 驗證

// 檢查已勾選但未選擇權責單位
function getCheckedButEmptyBranchCodes() {
  return (branchOuOptions.value || [])
    .filter((it) => it.checked && (!it.selectedOuId || String(it.selectedOuId).trim() === ''))
    .map((it) => it.branchCode);
}

// 取得已勾選的權責單位 ouId 陣列（只回傳非空字串）
function getSelectedOuIds() {
  return (branchOuOptions.value || []).reduce((acc, it) => {
    const id = it.selectedOuId && String(it.selectedOuId).trim();
    // if (it.checked && id) {
    //   acc.push(id);
    // }
    if (id !== '') {
      acc.push(id);
    }

    return acc;
  }, []);
}

/**
 * 按鈕定義驗證：有填任一欄的列，三欄皆必填；BTN_ID 不可重複；排序需為數字
 * @returns {string|null} 錯誤訊息，無誤回傳 null
 */
function validateButtons() {
  const rows = (formData.buttons || []).filter(
    (b) =>
      (b.btnId && b.btnId.trim() !== '') ||
      (b.btnName && b.btnName.trim() !== '') ||
      String(b.sortOrder ?? '').trim() !== ''
  );

  const seenIds = new Set();
  for (const row of rows) {
    const btnId = (row.btnId || '').trim();
    const btnName = (row.btnName || '').trim();
    const sortOrder = String(row.sortOrder ?? '').trim();

    if (!btnId || !btnName || !sortOrder) {
      return '按鈕定義：每列的按鈕代號、按鈕名稱與排序皆為必填';
    }
    if (btnId.length > 30) {
      return `按鈕定義：按鈕代號「${btnId}」超過長度上限 30`;
    }
    if (!/^\d+$/.test(sortOrder)) {
      return `按鈕定義：按鈕「${btnId}」的排序需為數字`;
    }
    if (seenIds.has(btnId)) {
      return `按鈕定義：按鈕代號「${btnId}」重複`;
    }
    seenIds.add(btnId);
  }

  return null;
}

/**
 * 統一前置驗證（create / update 共用）
 * @param {'create'|'update'} action
 * @returns {{ ok: boolean, selectedOuIds: string[] }}
 */
function validateBeforeSave(action = 'create') {
  // 基本欄位驗證
  if (!validateForm()) {
    const errorMessage = validationErrors.busCode ? '子系統代號超過最大字數' : '請填寫必填欄位';

    alertStore.show(errorMessage, action === 'create' ? 'danger' : 'warning', {
      blockInteraction: action === 'create',
      timeout: action === 'create' ? 0 : undefined
    });
    return { ok: false, selectedOuIds: [] };
  }

  // 按鈕定義驗證（IAMCO_FUN_BTN：三欄皆必填、BTN_ID 不可重複）
  const buttonError = validateButtons();
  if (buttonError) {
    alertStore.show(buttonError, 'warning');
    return { ok: false, selectedOuIds: [] };
  }

  // 檢查有勾選但未選 OU 的列
  // const missing = getCheckedButEmptyBranchCodes();
  // if (missing.length > 0) {
  //   alertStore.show(`請為已勾選的業務組選擇權責單位：${missing.join(', ')}`, 'warning');
  //   return { ok: false, selectedOuIds: [] };
  // }

  // 父功能與功能代號不可相同
  if (formData.parentFunctionId === formData.functionId) {
    alertStore.show('程式功能代號不可與父程式功能代號相同', 'warning');
    return { ok: false, selectedOuIds: [] };
  }

  // 取出已選的 OU Id 陣列
  const selectedOuIds = getSelectedOuIds();

  // 若為權責設定作業，必須設定所有 OU
  if (formData.isAuthFunction && selectedOuIds.length < 7) {
    alertStore.show('請選擇權責單位, 尚有業務組未選擇權責單位', 'warning');
    return { ok: false, selectedOuIds: [] };
  }

  return { ok: true, selectedOuIds };
}

function toRocDate(isoDateStr) {
  // isoDateStr 例如 "2025-11-26"
  const [year, month, day] = isoDateStr.split('-');
  const rocYear = (parseInt(year, 10) - 1911).toString();
  const mm = month.padStart(2, '0');
  const dd = day.padStart(2, '0');
  return `${rocYear}/${mm}/${dd}`;
}

// 按鈕處理函式
const onCreate = () =>
  executeWithLoading('cmdIns', async () => {
    const { ok, selectedOuIds } = validateBeforeSave('create');
    if (!ok) {
      return;
    }

    // 新增前先載入建立者資訊
    // reloadCreatorInfo();

    const insertParams = {
      ...createApiParams(formData, 'insert'),
      MgrOuIdList: selectedOuIds // 新增權責清單
    };

    try {
      const response = await iamnc1020.createFunction(insertParams);
      if (response.result && response) {
        // 新增成功，更新修改者資訊
        reloadModifierInfo();

        alertStore.show('新增成功', 'success');
        queryStatus.value = 'HasDatum';
        clearValidationErrors();
      } else {
        // 新增失敗
        const errorMessage = getErrorMessage(response, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      // 網路錯誤或 HTTP 錯誤（攔截器拋出）
      const errorMessage = getErrorMessage(error, '新增過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    const { ok, selectedOuIds } = validateBeforeSave('create');
    if (!ok) {
      return;
    }

    // 更正前先載入修改者資訊
    reloadModifierInfo();

    const updateParams = {
      ...createApiParams(formData, 'update'),
      ...systemInfo,
      MgrOuIdList: selectedOuIds
    };

    try {
      const response = await iamnc1020.updateFunction(
        formData.systemId,
        formData.functionId,
        updateParams
      );

      if (response.result && response) {
        // 更新成功
        alertStore.show('更正成功', 'success');
        queryStatus.value = 'HasDatum';
        reloadModifierInfo();
      } else {
        // 更新失敗
        const errorMessage = getErrorMessage(response, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      const errorMessage = getErrorMessage(error, '更正過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

const onDelete = () =>
  executeWithLoading('cmdDel', async () => {
    try {
      // 更新刪除資訊
      deleteInfo.functionToDelete = {
        systemId: formData.systemId,
        functionId: formData.functionId,
        functionName: formData.functionName
      };

      // 先執行刪除前檢查，取得影響的相關功能
      const response = await iamnc1020.checkBeforeDelete(formData.systemId, formData.functionId);

      if (response.result) {
        if (response.data != null) {
          // 檢查成功且有資料返回
          deleteInfo.relatedFunctions = response.data.functions || [];
          if (response.data.totalCount > 1) {
            // 有子功能會被影響
            deleteInfo.warningMessage = `小心!!本程式功能刪除將影響已設定之下一層程式功能數共 ${response.data.totalCount - 1} 項，按[確定]後刪除!!`;
          } else {
            // 只刪除自己
            deleteInfo.warningMessage = '按[確定]後刪除!!';
          }
          // 顯示刪除確認對話框
          deleteConfirmModal.value.show();
        } else {
          // 檢查成功但沒有資料 (可能是查無此功能)
          alertStore.show(response.message, 'warning');
          return;
        }
      } else {
        // 檢查失敗
        alertStore.show(response.message, 'danger');
        return;
      }
    } catch (error) {
      alertStore.show(`刪除前檢查失敗: ${error.message}`, 'danger');
    }
  });

// 確認刪除的實際執行函數
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    try {
      // 執行刪除 - 包含所有相關的功能
      const response = await iamnc1020.deleteFunction(formData.systemId, formData.functionId);
      if (response.result) {
        // 刪除成功
        if (response.data) {
          alertStore.show('刪除成功', 'success');

          // 刪除成功後清空所有表單資料
          Object.keys(defaultFormData).forEach((key) => {
            formData[key] = defaultFormData[key];
          });
          // 陣列/物件型欄位重新配置，避免與 defaultFormData 共用參考
          formData.buttons = [];
          formData.extraFieldNames = { one: '', two: '', three: '' };
          Object.keys(defaultSystemInfo).forEach((key) => {
            systemInfo[key] = defaultSystemInfo[key];
          });
          // Object.keys(defaultModifierInfo).forEach((key) => {
          //   modifierInfo[key] = defaultModifierInfo[key];
          // });

          // 填入當前登入者作為建立者
          reloadCreatorInfo();
          queryStatus.value = 'Init';
          clearValidationErrors();
          deleteInfo.value = null;
          searchStore.selectedItem = null;
        } else {
          alertStore.show(response.message, 'warning');
        }
      } else {
        // 刪除失敗
        const errorMessage = getErrorMessage(response, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      const errorMessage = getErrorMessage(error, '刪除過程中發生錯誤');
      alertStore.show(errorMessage, 'danger');
    }
  });

const onCopy = () =>
  executeWithLoading('cmdCopy', async () => {
    // 重設建立者和修改者資訊
    Object.keys(defaultSystemInfo).forEach((key) => {
      systemInfo[key] = defaultSystemInfo[key];
    });
    // Object.keys(defaultModifierInfo).forEach((key) => {
    //   modifierInfo[key] = defaultModifierInfo[key];
    // });

    // 填入當前登入者作為建立者
    reloadCreatorInfo();

    queryStatus.value = 'Init';
    clearValidationErrors();
  });

const onClear = () =>
  executeWithLoading('cmdCls', async () => {
    // 清空所有表單資料
    Object.keys(defaultFormData).forEach((key) => {
      formData[key] = defaultFormData[key];
    });
    // 陣列/物件型欄位重新配置，避免與 defaultFormData 共用參考
    formData.buttons = [];
    formData.extraFieldNames = { one: '', two: '', three: '' };
    Object.keys(defaultSystemInfo).forEach((key) => {
      systemInfo[key] = defaultSystemInfo[key];
    });
    // Object.keys(defaultModifierInfo).forEach((key) => {
    //   modifierInfo[key] = defaultModifierInfo[key];
    // });

    clearBranchSelections();

    // 填入當前登入者作為建立者
    reloadCreatorInfo();

    queryStatus.value = 'Init';
    clearValidationErrors();
    alertStore.show('表單已清除', 'success');
  });

function clearBranchSelections() {
  if (!Array.isArray(branchOuOptions.value)) {
    return;
  }
  branchOuOptions.value = branchOuOptions.value.map((branch) => ({
    branchCode: branch.branchCode,
    branchName: branch.branchName,
    ouOptions: [...branch.ouOptions],
    checked: false,
    selectedOuId: ''
  }));
  // 更新 key 強制重新渲染
  branchOuOptionsKey.value += 1;
}

const onBack = () =>
  executeWithLoading('cmdBack', async () => {
    window.history.back();
  });

const onQuery = () =>
  executeWithLoading('cmdQry', async () => {
    // 打開查詢彈窗
    isModalVisible.value = true;
  });

// 打開父程式功能選擇
const onOpenParentFunction = () =>
  executeWithLoading('cmdOpenFun', async () => {
    try {
      // ① 前端驗證：檢查「系統」是否選擇
      if (!formData || !formData.systemId || formData.systemId.trim() === '') {
        alertStore.show('系統選擇不得為空白!!', 'warning');
        return;
      }

      try {
        const response = await iamnc1020.getParentFunctions(formData.systemId);

        if (!response.result) {
          alertStore.show(response.message || '取得父功能資料失敗', 'danger');
          return;
        }

        // 打開父功能選擇彈窗
        isParentFunctionModalVisible.value = true;
      } catch {
        // 如果 API 失敗，仍然打開彈窗但使用假資料
        isParentFunctionModalVisible.value = true;
      }
    } catch (error) {
      alertStore.show(`打開父功能選擇彈窗失敗: ${error.message}`, 'danger');
    }
  });

// 取得系統名稱的輔助函數
const getSystemName = (systemId) => {
  try {
    const system = systemOptions.value?.find((opt) => opt.value === systemId);
    const result = system ? system.label : systemId || '';
    return result;
  } catch {
    return systemId || '';
  }
};

/**
 * 父功能代號Blur時驗證
 * 檢查父功能代號是否存在，並自動帶出對應的名稱
 */
const onParentFunctionIdBlur = async () => {
  try {
    // 先執行基本驗證（檢查是否為空）
    validateField('parentFunctionId');

    // 檢查必要欄位
    if (!formData.systemId || !formData.parentFunctionId) {
      // 如果系統或父功能代號為空，清空父功能名稱
      if (!formData.parentFunctionId) {
        formData.parentFunctionName = '';
      }
      return;
    }

    // 去除前後空白
    const parentFunctionId = formData.parentFunctionId.trim();
    if (!parentFunctionId) {
      formData.parentFunctionName = '';
      formData.parentFunctionId = '';
      validateField('parentFunctionId'); // 再次驗證以顯示錯誤
      return;
    }

    // 檢查是否為 ROOT
    if (parentFunctionId.toUpperCase() === 'ROOT') {
      // 如果是 ROOT，自動帶出系統名稱
      const systemOption = systemOptions.value.find((opt) => opt.value === formData.systemId);
      if (systemOption) {
        formData.parentFunctionName = systemOption.label;
        alertStore.show('已自動設定為系統根目錄', 'success');
      } else {
        formData.parentFunctionName = formData.systemId;
        alertStore.show('已設定為系統根目錄', 'success');
      }
      return;
    }

    // 呼叫 API 檢查父功能是否存在
    const response = await iamnc1020.checkParentFunction(formData.systemId, parentFunctionId);

    if (response.result && response.data) {
      // 父功能存在，自動帶出名稱
      formData.parentFunctionName = response.data.parentFunctionName || '';
      alertStore.show('父功能代號驗證成功', 'success');
    } else {
      // 父功能不存在 - 清空輸入框和名稱
      formData.parentFunctionId = '';
      formData.parentFunctionName = '';
      alertStore.show(
        response.message || '父功能代號不存在，已清空輸入，請重新輸入或點擊「...」按鈕選擇',
        'warning'
      );
    }
  } catch (error) {
    // API 呼叫失敗 - 清空輸入框和名稱
    formData.parentFunctionId = '';
    formData.parentFunctionName = '';
    alertStore.show(`驗證父功能代號時發生錯誤: ${error.message}`, 'danger');
  }
};

// 父功能選擇確認處理
const onParentFunctionSelected = (selectedFunction) => {
  try {
    // 檢查選擇的功能是否有效
    if (!selectedFunction || !selectedFunction.functionId) {
      alertStore.show('選擇的功能無效，請重新選擇', 'warning');
      return;
    }

    formData.parentFunctionId = selectedFunction.functionId;
    formData.parentFunctionName = selectedFunction.functionName;
    alertStore.show('父功能已選擇', 'success');
  } catch (error) {
    alertStore.show(`設定父功能失敗: ${error.message}`, 'danger');
  }
};

// 父功能選擇取消處理
const onParentFunctionCancel = () => {
  // 不做任何操作，彈窗會自動關閉
};

// 對應角色功能 - 顯示功能對應角色彈窗
const onRoleMapping = () =>
  executeWithLoading('cmdCorrespondingRole', async () => {
    // 防護檢查：確保 formData 存在且有必要資料
    if (!formData) {
      alertStore.show('表單資料未初始化', 'warning');
      return;
    }

    if (!formData.systemId || !formData.functionId) {
      alertStore.show('請先填寫系統代碼和程式功能代號', 'warning');
      return;
    }

    // 打開功能對應角色彈窗
    isRolesModalVisible.value = true;
  });

// 功能對應角色彈窗取消處理
const onRolesModalCancel = () => {
  isRolesModalVisible.value = false;
};

// 匯入功能 - 跳轉到匯入頁面
const onImport = () =>
  executeWithLoading(
    'cmdImport',
    async () => {
      // 防護檢查：確保 formData 存在
      if (!formData) {
        alertStore.warning('表單資料未初始化');
        return;
      }

      if (!formData.systemId) {
        alertStore.warning('請先選擇系統');
        return;
      }

      // 跳轉到匯入頁面，並將 systemOptions 透過 state 傳遞
      const systemName =
        systemOptions.value?.find((opt) => opt.value === formData.systemId)?.label || '';

      await router.push({
        name: 'IAMNC1020S04',
        query: {
          systemId: formData.systemId,
          systemName,
          returnTo: 'IAMNC1020S01'
        }
      });
    },
    100
  );

// ===========================
// 生命週期管理
// ===========================

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 * - 註冊 modalCallback
 */
onMounted(async () => {
  // setPermissions([
  //   'Add',
  //   'Update',
  //   'Delete',
  //   'Query',
  //   'Copy',
  //   'Clear',
  //   'Back',
  //   'Import',
  //   'PowerImport'
  // ]);

  // eslint-disable-next-line no-console
  console.log('[IAMNC1020S01] onMounted - 組件首次掛載');
  try {
    // 1. 初始化表單（載入選項資料等）
    await initializeData();

    // 2. 註冊 modalCallback
    setupModalCallback();

    // 3. 處理路由查詢參數
    handleRouteQuery();

    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] onMounted - 初始化完成');
  } catch {
    alertStore.show('頁面初始化失敗', 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC1020S01] onMounted - 初始化失敗');
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC1020S01] onActivated - 組件被激活');

  // 🔧 每次激活時都重新註冊 modalCallback，確保回調函數可用
  setupModalCallback();

  // 檢查是否有待處理的事件（從 S02 回來的資料）
  const hasPendingEvent = searchStore.hasPendingEvent();
  // eslint-disable-next-line no-console
  console.log('[IAMNC1020S01] onActivated - hasPendingEvent:', hasPendingEvent);

  if (hasPendingEvent) {
    // 如果有 pendingEvent，表示是從 S02 回來，消費事件並填充資料
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] onActivated - 從 S02 回來，消費 pendingEvent');
    consumeListEvent();
    // handleQuerySelection 會處理所有資料填充
  } else {
    // 如果沒有 pendingEvent，表示是從其他頁面回來或單純激活
    // 這時才清空業務組選擇
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] onActivated - 沒有 pendingEvent，清空業務組選擇');
    clearBranchSelections();
  }

  // 🔧 優先從 systemStore 恢復資料（如果可用）
  const storeReady =
    systemStore.hasSystemOptions() &&
    systemStore.hasBranchOuOptions() &&
    systemStore.userInfo &&
    Object.keys(systemStore.userInfo).length > 0;

  if (storeReady) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] onActivated - 從 systemStore 恢復資料');
    restoreDataFromStore();
    // 若 consumeListEvent 的 payload 覆蓋了建立者欄位，這裡會用 payload 的值，
    // 若 payload 沒帶建立者欄位，restoreDataFromStore 已補回 creatorInfo。
  } else {
    // eslint-disable-next-line no-console
    console.log('[IAMNC1020S01] onActivated - systemStore 不可用，檢查 loginUserInfo');

    // 🔧 如果 systemStore 不可用，檢查 loginUserInfo 是否有完整資料
    // loginUserInfo 在 keep-alive 中會保留，所以可以用來恢復建立者資訊
    const hasCompleteUserInfo = loginUserInfo.ouId && loginUserInfo.ouName;

    if (hasCompleteUserInfo) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1020S01] onActivated - 從 loginUserInfo 恢復建立者資訊');
      reloadCreatorInfo();
    } else {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1020S01] onActivated - loginUserInfo 不完整，需要重新初始化');
      // 這種情況通常發生在第一次進入頁面，會由 onMounted 處理
    }
  }

  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
});

/**
 * 組件真正銷毀前執行
 * - 清理 modalCallback
 */
onBeforeUnmount(() => {
  // 組件卸載時清理 callback（只清理自己註冊的）
  if (searchStore.modalCallbackOwner === 'IAMNC1020S01') {
    searchStore.clearModalCallback();
  }
});
</script>

<style lang="scss" scoped>
/* 父功能代號欄位寬度控制 - RWD 友善設計 */
.parent-function-id-input {
  width: 15rem !important; /* 固定寬度與其他輸入框對齊 */
  flex: 0 0 15rem !important; /* 不伸縮 */
}

.parent-function-name-input {
  flex: 1 1 auto; /* 自動填滿剩餘空間 */
  min-width: 0; /* 允許縮小 */
}

.parent-function-btn {
  flex: 0 0 auto; /* 固定寬度，不放大不縮小 */
  min-width: 3rem;
}

/* 響應式：小螢幕時調整佈局 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }

  .parent-function-btn {
    flex: 0 0 2.5rem; /* 小螢幕時按鈕稍小 */
  }
}

/* 更小螢幕時的調整 */
@media (max-width: 576px) {
  .parent-function-name-input {
    flex: 1 1 auto;
    min-width: 8rem;
  }

  .parent-function-btn {
    flex: 0 0 2.5rem;
  }
}

.select-cell .select-wrapper {
  width: 100%;
}

.select-cell .select_dropdown {
  width: 100% !important;
}

.select-cell .dropdown-toggle {
  width: 100% !important;
}

/* 統一標籤寬度，確保對齊 */
.pair-label {
  width: 11rem !important;
  min-width: 11rem !important;
}

/* inline-flex-group 中的輸入框和選擇框寬度控制 */
.inline-flex-group {
  gap: 1rem;
  align-items: center;
}

.inline-flex-group input[type='text'],
.inline-flex-group .form-control {
  min-width: 10rem;
  flex: 0 1 auto; /* 改為可縮小但不自動擴展 */
}

/* 有設定固定寬度的輸入框不受 flex 影響 */
#inputFunctionId,
#inputSortOrder {
  flex: 0 0 15rem !important; /* 固定寬度，不伸縮 */
}

.inline-flex-group .select-wrapper,
.inline-flex-group .dropdown {
  min-width: 12rem;
  flex: 0 1 auto;
}

/* 下拉選單選項列表寬度自動調整 */
:deep(.dropdown-menu) {
  min-width: 100% !important;
  width: auto !important;
  max-width: none !important;
}

/* 下拉選單選項不換行 */
:deep(.dropdown-item) {
  white-space: nowrap !important;
  overflow: visible !important;
  text-overflow: clip !important;
}

/* 必填錯誤文字：占 form-pair 第二欄，顯示在輸入框正下方（樣式比照 IAMNC1010S01） */
.field-error-msg {
  grid-column: 2;
  margin-top: -0.75rem;
  font-size: 0.875rem;
  color: #dc3545;
}

/* inline-flex 版面的列（如程式功能名稱、父程式功能代號）：換行後對齊輸入框起點 */
.form-pair.inline-flex-group {
  flex-wrap: wrap;
}
.form-pair.inline-flex-group .field-error-msg,
.form-pair > .inline-flex-group + .field-error-msg {
  flex-basis: 100%;
  margin-top: 0;
  margin-left: 12rem; /* pair-label 11rem + gap 1rem */
}
</style>
