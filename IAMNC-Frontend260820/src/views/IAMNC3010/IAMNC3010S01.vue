<!-- eslint-disable max-len -->
<template>
  <div>
    <!-- ===== Top Buttons (對齊 2010 case_btn_group) ===== -->
    <!-- <div class="case_btn_group my-4">
      <BButton
        v-show="allowed('Approve')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="submit('1')"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdSubmit" />
        同意
      </BButton>

      <BButton
        v-show="allowed('Reject')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="submit('2')"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdSubmit" />
        不同意
      </BButton>

      <BButton
        v-show="allowed('Back')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click.prevent="cmdBack"
      >
        回前畫面
      </BButton>
    </div> -->

    <!-- =================== Main Fieldset (對齊 2010) =================== -->
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="20">
          <!-- 應用系統 / 角色類別 -->
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="systemId">應用系統</label>
                <BaseSelect
                  v-model="formData.systemId"
                  class="ms-3"
                  :options="systemOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="true"
                  :menuWidth="'auto'"
                  required
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="roleType">角色類別</label>
                <label class="ms-3">{{
                  roleTypeOptions.filter((opt) => opt.value === formData.roleType)[0]?.text
                }}</label>
                <!-- <BFormRadioGroup
                  id="roleType"
                  v-model="formData.roleType"
                  class="ms-3"
                  :options="roleTypeOptions"
                  name="roleType"
                  :disabled="true"
                /> -->
              </div>
            </div>
          </BaseCol>

          <!-- 申請性質 -->
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="applyType">申請性質</label>
                <label class="ms-3">{{
                  applyTypeOptions.filter((opt) => opt.value === formData.applyType)[0]?.text
                }}</label>
                <!-- <BFormRadioGroup
                  id="applyType"
                  v-model="formData.applyType"
                  class="ms-3"
                  :options="applyTypeOptions"
                  name="applyType"
                  :disabled="true"
                /> -->
              </div>
              <div class="form-pair">
                <label class="pair-label">角色建立單位</label>
                <label class="ms-3">{{
                  `${formData.submitOuId} - ${formData.submitOuName}`
                }}</label>
              </div>
            </div>
          </BaseCol>

          <!-- 角色建立單位（只顯示 label 區，若你要顯示 OUId/Name 可自行補） -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label">角色建立單位</label>
                <label class="ms-3">{{
                  `${formData.submitOuId} - ${formData.submitOuName}`
                }}</label>
              </div>
            </div>
          </BaseCol> -->

          <!-- 角色種類 / (自訂)角色 -->
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="roleKind">角色種類</label>
                <BaseSelect
                  v-model="formData.roleKind"
                  class="ms-3 w-75"
                  :options="roleKindOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="true"
                  :menuWidth="'auto'"
                  required
                />
              </div>
              <div class="form-pair">
                <label
                  class="pair-label"
                  style="font-weight: bold; color: #16858d; white-space: nowrap"
                >
                  (自訂)角色
                </label>
                <div class="inline-flex-group">
                  <BFormInput class="ms-3" v-model="formData.customRoleId" disabled />
                  <BFormInput class="ms-3" v-model="formData.customRoleName" disabled />
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- 角色說明 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="roleDesc">角色說明</label>
                <BFormTextarea
                  id="roleDesc"
                  v-model="formData.roleDesc"
                  class="ms-3"
                  rows="1"
                  type="text"
                  disabled
                />
              </div>
            </div>
          </BaseCol>

          <!-- 用途說明 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="applyDesc">用途說明</label>
                <BFormTextarea
                  id="applyDesc"
                  v-model="formData.applyDesc"
                  class="ms-3"
                  rows="1"
                  type="text"
                  disabled
                />
              </div>
            </div>
          </BaseCol>

          <!-- 是否決行 -->
          <BaseCol :span="24" v-if="formData.isDecisionAuthorized">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="selfApprovalMark">是否決行</label>
                <BFormRadioGroup
                  id="selfApprovalMark"
                  v-model="formData.selfApprovalMark"
                  class="ms-3"
                  name="selfApprovalMark"
                  :options="[
                    { value: 'Y', text: '賦予決行', id: 'SelfApproval' },
                    { value: 'N', text: '送上級主管決行', id: 'SendHighApproval' }
                  ]"
                />
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <!-- ================= 功能權限表格（審查頁） ================= -->
    <div class="form-section my-4">
      <FunctionTableSection
        :system-id="formData.systemId || ''"
        :apply-type="formData.applyType || ''"
        :merged-list="formData.functionTable"
        :role-id="formData.customRoleId || ''"
        :has-functions="hasFunctions"
        :joint-review-list="formData.jointReviewList"
        :is-loading-mapping="isLoadingMapping"
        :is-loading-roles="isLoadingRoles"
        :current-ou-id="formData.submitOuId || ''"
        :query-status="'HasData'"
      />
    </div>

    <div class="fieldset-area mt-4">
      <!-- 我的意見 -->
      <BaseCol :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair">
            <label class="pair-label" for="exmOpin">我的意見</label>
            <BFormTextarea
              id="exmOpin"
              v-model="formData.exmOpin"
              class="ms-3"
              rows="2"
              type="text"
            />
          </div>
        </div>
      </BaseCol>
    </div>

    <BaseInfoPanel
      :form-data="formData"
      :branchCodeOptions="branchCodeOptions"
      :controlDisabled="controlDisabled"
      :buttonLoading="buttonLoading"
      :isAuditPage="true"
      @query-flow="handleQueryFlow"
    />

    <!-- ================= 審查紀錄 ================= -->
    <!-- <div class="fieldset-area position-relative collapse-group">
      <div
        class="position-absolute top-0 start-1 translate-middle-y bg-white px-2 small text-body-secondary"
      >
        <a
          data-bs-toggle="collapse"
          href="#approvalHistoryCollapse"
          role="button"
          aria-expanded="true"
          aria-controls="approvalHistoryCollapse"
        >
          - 審查紀錄
        </a>
      </div>

      <div id="approvalHistoryCollapse" class="collapse show mt-2">
        <BTable
          :items="formData.reviewRecords"
          :fields="reviewTableFields"
          bordered
          responsive
          small
          empty-text="無審查紀錄"
          show-details
        >
          <template #table-colgroup>
            <col
              v-for="(colItem, index) in reviewTableFields"
              :style="`width: ${colItem.style}%`"
              :key="index"
            />
          </template>

          <template #cell(index)="{ index }">{{ index + 1 }}</template>

          <template #cell(axToggle)="{ item, index, toggleDetails }">
            <div class="text-center">
              <BButton
                v-if="isAxStep(item)"
                size="sm"
                variant="outline-primary"
                :disabled="!hasJointList"
                @click="onToggleAx(item, index, toggleDetails)"
              >
                會審清單
              </BButton>
              <span v-if="isAxStep(item) && !hasJointList" class="text-muted ms-2"
                >（無會審主管清單）</span
              >
            </div>
          </template>
          <template #cell(decideMark)="{ item }">
            {{ decideMarkText(item.decideMark) }}
          </template>
          <template #cell(reviewer)="{ item }">
            {{ item.reviewerName || '' }}
          </template>
          <template #cell(reviewOu)="{ item }">
            {{ item.reviewOuName || '' }}
          </template>
          <template #cell(addTime)="{ item }">
            {{ item.addTime || '' }}
          </template>
          <template #cell(reviewComment)="{ item }">
            {{ item.reviewComment || '' }}
          </template>
          <template #row-details="{ item, index }">
            <div v-if="isAxStep(item) && isAxRowExpanded(item, index)" class="mt-2 ps-3 pe-3">
              <div class="mb-2 fw-bold" style="color: #16858d">會審主管清單</div>
              <BTable
                :items="formData.jonintReviewList"
                :fields="jointTableFields"
                bordered
                responsive
                small
                empty-text="無會審主管清單"
              >
                <template #table-colgroup>
                  <col
                    v-for="(colItem, index) in jointTableFields"
                    :style="`width: ${colItem.style}%`"
                    :key="index"
                  />
                </template>
                <template #cell(index)="{ index }">{{ index + 1 }}</template>
                <template #cell(DecideMark)="{ item: j }">
                  {{ decideMarkText(j.DecideMark) }}
                </template>
              </BTable>
            </div>
          </template>
        </BTable>
      </div>
    </div> -->
    <div class="case_btn_group my-4">
      <BButton
        v-show="allowed('Approve')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="submit('1')"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdSubmit" />
        同意
      </BButton>

      <BButton
        v-show="allowed('Reject')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="submit('2')"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdSubmit" />
        不同意
      </BButton>

      <BButton
        v-show="allowed('Back')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click.prevent="cmdBack"
      >
        回前畫面
      </BButton>
    </div>
  </div>

  <!-- ================= 審查流程彈窗 ================= -->
  <BModal
    :model-value="isFlowModalVisible"
    :size="'xl'"
    :title="'電子表單流程'"
    no-footer
    @hide="isFlowModalVisible = false"
    @update:model-value="isFlowModalVisible = false"
  >
    <ReviewFlowModalContent
      :formData="formData"
      :reviewFlowStep="reviewFlowStep"
      :systemOptions="systemOptions"
    />
  </BModal>
</template>

<script setup>
defineOptions({ name: 'IAMNC3010S01' });

import { iamnc3010, iamnc2020 } from '../../api/modules/request';
import { ref, computed, reactive, onMounted, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { authContext } from '@/stores/auth';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { useAlertStore } from '@/stores/alertStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// 元件（沿用）
import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
import FunctionTableSection from '../IAMNC2010/components/FunctionTableSection.vue';

// 主要邏輯 Composables（沿用）
// import { useModalHandlers } from '../IAMNC2010/composables/useModalHandlers.js'; // 已移除，改為本地實現

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const route = useRoute();
const router = useRouter();
const alertStore = useAlertStore();
// Button權限控制
const { allowed } = usePageButtonPermission();
// ----------------- formData -----------------
const defaultData = {
  applyDate: '',
  applyNo: '',
  approvalDate: '',
  decideMark: '',
  exmOpin: '',
  loginBranchCode: authContext.branchCode,
  thisReviewOrder: '',
  thisReviewOrderName: '',
  thisFlowOrder: '',
  thisFlowOrderName: '',

  // ------ 申請資料 ------
  systemId: 'MED3',
  roleType: '2',
  roleKind: '',
  applyType: '',
  customRoleId: '',
  customRoleName: '',
  roleDesc: '',
  applyDesc: '',
  functionTable: [],
  reviewRecords: [],
  jonintReviewList: [],
  jointReviewList: [],
  ouIdList: [],
  branchCodeList: [],
  systemList: [],
  roleKindList: [],
  userKindList: [],
  selectedPermissions: [
    { isChecked: false, disabled: true, permissionsId: 'Clear', permissionsName: '清除' },
    { isChecked: false, disabled: true, permissionsId: 'Update', permissionsName: '更正' },
    { isChecked: false, disabled: true, permissionsId: 'Delete', permissionsName: '刪除' },
    { isChecked: false, disabled: true, permissionsId: 'Query', permissionsName: '查詢' },
    { isChecked: false, disabled: true, permissionsId: 'Add', permissionsName: '新增' },
    { isChecked: false, disabled: true, permissionsId: 'Cancel', permissionsName: '取消' },
    { isChecked: false, disabled: true, permissionsId: 'Confirm', permissionsName: '確定' },
    { isChecked: false, disabled: true, permissionsId: 'Import', permissionsName: '匯入' },
    { isChecked: false, disabled: true, permissionsId: 'Approve', permissionsName: '同意' },
    { isChecked: false, disabled: true, permissionsId: 'Reject', permissionsName: '不同意' },
    { isChecked: false, disabled: true, permissionsId: 'Change', permissionsName: '資料維護' },
    { isChecked: false, disabled: true, permissionsId: 'Copy', permissionsName: '資料複製' },
    { isChecked: false, disabled: true, permissionsId: 'Back', permissionsName: '回前畫面' },
    { isChecked: false, disabled: true, permissionsId: 'Refresh', permissionsName: '重新整理' },
    {
      isChecked: false,
      disabled: true,
      permissionsId: 'RoleImport',
      permissionsName: 'RoleImport'
    },
    {
      isChecked: false,
      disabled: true,
      permissionsId: 'PowerImport',
      permissionsName: 'PowerImport'
    }
  ], // 權限清單
  isDecisionAuthorized: false,
  selfApprovalMark: '',

  // 送件者
  submitterId: '',
  submitterName: '',
  submitOuId: '',
  submitOuName: '',
  submitBranchCode: '',
  submitBranchName: '',
  submitBranchNmae: ''
};

const formData = reactive({ ...defaultData });

// ----------------- 選項 -----------------
const roleTypeOptions = [
  // { value: '1', text: '系統內建角色' },
  { value: '2', text: '自建角色' }
];

const applyTypeOptions = [
  { value: 'A', text: 'A - 建立角色功能權利定義' },
  { value: 'D', text: 'D - 變更建立角色功能權利定義' }
];

const reviewTableFields = [
  { key: 'index', label: '項次', style: '5' },
  { key: 'axToggle', label: '會審', style: '8' },
  { key: 'reviewOrderName', label: '流程階段', style: '15' },
  { key: 'decideMark', label: '核定註記', style: '' },
  { key: 'reviewer', label: '處理人員', style: '' },
  { key: 'reviewOu', label: '處理人員隸屬單位', style: '' },
  { key: 'addTime', label: '處理日期時間', style: '' },
  { key: 'reviewComment', label: '意見', style: '25' }
];

const jointTableFields = [
  { key: 'index', label: '項次', style: '5' },
  { key: 'ReviewMgrId', label: '會審主管代號', style: '10' },
  { key: 'ReviewMgrName', label: '會審主管姓名', style: '12' },
  { key: 'ReviewOuId', label: '單位代碼', style: '10' },
  { key: 'ReviewOuName', label: '單位名稱', style: '' },
  { key: 'ReviewDate', label: '審查日期', style: '' },
  { key: 'DecideMark', label: '核定註記', style: '' },
  { key: 'ReviewComment', label: '意見', style: '30' }
];

// ----------------- 動態資料 -----------------
const isLoadingRoles = ref(false);
const systemOptions = ref([]);
const roleKindOptions = ref([]);
const branchCodeOptions = ref([]);
const isLoadingMapping = ref(false);

const { loadingState: buttonLoading } = useButtonLoadingState(controlDisableMaps.IAMNC3010);

// 審查流程彈窗處理（本地實現，與 IAMNC2020 保持一致）
const isFlowModalVisible = ref(false);
const reviewFlowStep = ref([]);

// ----------------- computed -----------------
const getBranchName = (code) => {
  const list = branchCodeOptions.value || [];
  const hit = list.find((x) => x.value === code);
  return hit ? hit.label : '';
};

const flowStatusText = computed(() => {
  const order = formData.thisReviewOrder || formData.thisFlowOrder || '';
  const name = formData.thisReviewOrderName || formData.thisFlowOrderName || '';
  if (!order && !name) {
    return '';
  }
  if (order && name) {
    return `${order} - ${name}`;
  }
  return order || name;
});

const hasFunctions = computed(() => {
  return Array.isArray(formData.functionTable) && formData.functionTable.length > 0;
});

const hasJointList = computed(() => {
  return Array.isArray(formData.jonintReviewList) && formData.jonintReviewList.length > 0;
});

const extractJointReviewListFromFunctions = (functionList, submitterOuId) => {
  if (!Array.isArray(functionList) || functionList.length === 0) {
    return [];
  }

  const submitterOuIdStr = submitterOuId ? String(submitterOuId).trim() : '';

  const ouMap = new Map();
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

// ----------------- normalize -----------------
// ⭐ 新增：取得當前申請單號（批次模式優先使用 store 中的）
// const getCurrentApplyNo = () => {
//   if (batchReviewStore.isBatchMode) {
//     return batchReviewStore.currentApplyNo || route.query.applyNo;
//   }
//   return route.query.applyNo || route.params.applyNo;
// };

const normalizeReviewRecords = (list) => {
  if (!Array.isArray(list)) {
    return [];
  }
  return list.map((r) => ({
    ...r,
    reviewOrder: r.reviewOrder || '',
    reviewOrderName: r.reviewOrderName || '',
    decideMark: r.decideMark || '',
    reviewerId: r.reviewerId || '',
    reviewerName: r.reviewerName || '',
    reviewOuId: r.reviewOuId || '',
    reviewOuName: r.reviewOuName || '',
    addTime: r.addTime || '',
    reviewComment: r.reviewComment || '',
    stepNo: r.stepNo || ''
  }));
};

const normalizeJointList = (list) => {
  if (!Array.isArray(list)) return [];
  return list.map((j) => ({
    ReviewMgrId: j.reviewMgrId || '',
    ReviewMgrName: j.reviewMgrName || '',
    ReviewBranchCode: j.reviewBranchCode || '',
    ReviewOuId: j.reviewOuId || '',
    ReviewOuName: j.reviewOuName || '',
    ReviewDate: j.reviewDate || '',
    DecideMark: j.decideMark || '0',
    ReviewComment: j.reviewComment || null
  }));
};
const getRoleFunction = (functionList, jonintReviewList) => {
  const sysId = formData.systemId || 'MED3';

  const ouNameMap = new Map();
  if (Array.isArray(jonintReviewList)) {
    jonintReviewList.forEach((j) => {
      const ouId = String(j.reviewOuId ?? j.value ?? '').trim();
      const ouName = String(j.reviewOuName ?? j.label ?? '').trim();
      if (ouId) {
        ouNameMap.set(ouId, ouName || ouId);
      }
    });
  }

  return functionList.map((f) => {
    const mgrOuRaw = f.mgrOuId ?? [];

    const mgrOuList = Array.isArray(mgrOuRaw)
      ? mgrOuRaw
          .filter((x) => typeof x === 'string' && x.trim())
          .map((ouId) => {
            const id = ouId.trim();
            const name = ouNameMap.get(id);
            return name ? `${id}-${name}` : id;
          })
      : [];

    // 設定單一查詢時，Table中各功能代號的按鈕權利
    const permissions = JSON.parse(JSON.stringify(formData.selectedPermissions));
    const selectedButtons = new Set(f.buttonId);

    permissions.forEach((p) => {
      if (selectedButtons.has(p.permissionsId)) {
        p.isChecked = true;
      }
    });

    return {
      systemId: sysId,
      txtMark: f.dataTxtMark ?? '',
      isSensitive: !!f.isSensitiveMark,
      functionId: f.functionId ?? '',
      functionName: f.functionName ?? '',
      mgrOuList,
      roleDesc: f.functionDesc ?? '',
      permissionsList: permissions || []
    };
  });
};

// ----------------- 讀取明細 -----------------
const loadDetail = async () => {
  // const applyNo = route.query.applyNo || route.params.applyNo;
  const applyNo = getCurrentApplyNo();

  if (!applyNo) {
    alertStore.show('缺少 applyNo', 'danger');
    return;
  }

  loadingStore.show('資料載入中...');

  try {
    const res = await iamnc3010.getCustomRoleFunPermissionDetail(applyNo);
    if (!res?.result || !res?.data) {
      alertStore.show(res?.message || '載入審查明細失敗', 'danger');
      return;
    }
    normalizeDetail(res.data);
  } catch (e) {
    alertStore.show('載入審查明細發生錯誤', 'danger');
  } finally {
    loadingStore.hide();
  }
};

const normalizeDetail = (d) => {
  // options
  if (Array.isArray(d.branchCodeList) && d.branchCodeList.length > 0) {
    branchCodeOptions.value = d.branchCodeList.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));
  }

  if (Array.isArray(d.systemList) && d.systemList.length > 0) {
    systemOptions.value = d.systemList.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));
  }

  if (Array.isArray(d.roleKindList) && d.roleKindList.length > 0) {
    roleKindOptions.value = d.roleKindList.map((item) => ({
      value: item.value,
      label: item.label
    }));
  }

  // base fields
  formData.applyDate = d.applyDate || '';
  formData.applyNo = d.applyNo || '';
  formData.loginBranchCode = d.loginBranchCode ?? authContext.branchCode;

  formData.submitBranchCode = d.submitBranchCode || '';
  formData.submitBranchName = getBranchName(d.submitBranchCode);
  formData.submitBranchNmae = formData.submitBranchName; // 兼容你 template 舊名

  formData.submitterId = d.submitterId || '';
  formData.submitterName = d.submitterName || '';
  formData.submitOuId = d.submitOuId || '';
  formData.submitOuName = d.submitOuName || '';

  formData.approvalDate = d.approvalDate || '';
  formData.isDecisionAuthorized = !!d.isDecisionAuthorized;

  // 流程：thisReviewOrder 為主
  formData.thisReviewOrder = d.thisReviewOrder || d.thisFlowOrder || '';
  formData.thisReviewOrderName = d.thisReviewOrderName || d.thisFlowOrderName || '';
  formData.thisFlowOrder = formData.thisReviewOrder;
  formData.thisFlowOrderName = formData.thisReviewOrderName;

  // detail

  formData.systemId = d.systemId || 'MED3';
  formData.roleType = d.roleType || '2';
  formData.roleKind = d.roleKind || '';

  formData.applyType = d.applyType || '';
  formData.applyDesc = d.applyDesc || '';

  formData.customRoleId = d.roleId || '';
  formData.customRoleName = d.roleName || '';
  formData.roleDesc = d.roleDesc || '';

  // lists
  formData.ouIdList = Array.isArray(d.ouIdList) ? d.ouIdList : [];
  formData.reviewRecords = normalizeReviewRecords(d.reviewRecords);

  // 功能表
  const funcList = Array.isArray(d.functionList) ? d.functionList : [];
  formData.functionTable = getRoleFunction(funcList, d.jonintReviewList);

  // 會審清單
  const apiJoint = normalizeJointList(d.jonintReviewList);
  formData.jonintReviewList = apiJoint;

  if (apiJoint.length > 0) {
    formData.jointReviewList = apiJoint.map((item) => ({
      ouId: item.ReviewOuId || '',
      ouName: item.ReviewOuName || item.ReviewOuId || ''
    }));
  } else {
    formData.jonintReviewList = extractJointReviewListFromFunctions(funcList, formData.submitOuId);
  }
};

// ----------------- 審查流程查詢 -----------------
const onQueryFlow = async () => {
  buttonLoading.value.cmdQueryFlow = true;
  try {
    if (!formData.applyNo) {
      return;
    }

    await queryReviewFlow();
    isFlowModalVisible.value = true;
  } finally {
    buttonLoading.value.cmdQueryFlow = false;
  }
};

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
    alertStore.show(getErrorMessage(error?.response?.data || error, '查詢審查流程失敗'), 'danger');
  }
};

// ----------------- decide mark text -----------------
const decideMarkText = (v) => {
  if (v === '1' || v === 1) {
    return `${v} 同意`;
  }
  if (v === '2' || v === 2) {
    return `${v} 不同意`;
  }
  if (v === '0' || v === 0) {
    return `${v} 待處理`;
  }
  return v ?? '';
};

// ----------------- AX 展開 -----------------
const isAxStep = (item) => {
  const order = String(item.reviewOrder || '').toUpperCase();
  return order === 'AX';
};

const expandedSet = ref(new Set());

const getStepKey = (item, index) => {
  return item.stepNo || `${item.reviewOrder || 'NA'}-${index}`;
};

const isAxRowExpanded = (item, index) => {
  return expandedSet.value.has(getStepKey(item, index));
};

const onToggleAx = (item, index, toggleDetails) => {
  const key = getStepKey(item, index);
  const set = expandedSet.value;

  if (set.has(key)) {
    set.delete(key);
  } else {
    set.add(key);
  }

  toggleDetails();
};

// ----------------- 送出審核（維持你原本 submit 流程，不加新 validateRequired） -----------------
const submit = async (decideMark) => {
  buttonLoading.value.cmdSubmit = true;

  try {
    formData.decideMark = decideMark;
    // 表單欄位驗證
    const existError = validateForm();

    if (existError) {
      buttonLoading.value.cmdSubmit = false;
      return;
    }

    const params = {
      applyNo: formData.applyNo,
      decideMark: formData.decideMark,
      reviewComment: formData.exmOpin,
      selfApprovalMark: formData.selfApprovalMark,
      // 若 thisReviewOrder 空，fallback thisFlowOrder（保險）
      thisReviewOrder: formData.thisReviewOrder || formData.thisFlowOrder,
      execUserId: authContext.userId
    };

    const response = await iamnc3010.submit(params);

    if (response.result && response) {
      sessionStorage.removeItem('systemOptions');
      sessionStorage.removeItem('branchCodeOptions');
      sessionStorage.removeItem('roleOptions');
      sessionStorage.removeItem('ouOptions');

      if (response.data.isFlowClose) {
        alertStore.show('結案成功');
      } else {
        alertStore.show('審查成功');
      }
      // router.push({ name: 'IAMNC3000S01' });

      // ⭐ 新增：批次模式處理
      // if (batchReviewStore.isBatchMode) {
      //   handleBatchNext();
      // } else {
      // }
      // 單一審查：返回列表
      router.push({ name: 'IAMNC3000S01' });
    } else {
      alertStore.show(response?.message || '提交失敗', 'danger');
    }
  } catch (error) {
    alertStore.show(getErrorMessage(error, '提交時發生錯誤'), 'danger');
  } finally {
    buttonLoading.value.cmdSubmit = false;
  }
};

// ⭐ 新增：處理批次審查的下一筆
// const handleBatchNext = () => {
//   const nextApplyNo = batchReviewStore.completeCurrentAndNext();

//   if (!nextApplyNo) {
//     // 已經是最後一筆，結束批次審查
//     alertStore.show('批次審查已完成！');
//     router.push({ name: 'IAMNC3000S01' });
//     return;
//   }

//   // 取得下一筆的路由名稱
//   const nextRouteName = batchReviewStore.getRouteNameByApplyNo(nextApplyNo);

//   // 跳轉到下一筆
//   router.push({
//     name: nextRouteName,
//     query: {
//       applyNo: nextApplyNo
//     }
//   });
// };

// ⭐ 修改：cmdBack 加入批次判斷
const cmdBack = () => {
  // if (batchReviewStore.isBatchMode) {
  //   if (confirm('確定要取消批次審查嗎？')) {
  //     batchReviewStore.endBatchReview();
  //     router.push({ name: 'IAMNC3000S01' });
  //   }
  // } else {
  // }
  router.back();
};
// const cmdBack = () => router.back();

// 表單驗證函數
// ========= 表單驗證狀態 ========
const validationErrors = reactive({
  selfApprovalMark: ''
});

const validateField = (fieldName) => {
  switch (fieldName) {
    case 'selfApprovalMark':
      if (formData.isDecisionAuthorized) {
        if (!formData.selfApprovalMark || formData.selfApprovalMark.trim() === '') {
          validationErrors.selfApprovalMark = '請選擇是否決行！';
        } else {
          validationErrors.selfApprovalMark = '';
        }
      }
      break;
  }
};

const fieldsToValidate = ['selfApprovalMark'];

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

const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  if (response?.message) {
    return response.message;
  }
  return defaultMessage;
};

onMounted(() => {
  loadDetail();
});

// ⭐ 監聽路由的 applyNo 變化
watch(
  () => route.query.applyNo,
  (newApplyNo, oldApplyNo) => {
    // 只有在 applyNo 變化且不為空時才重新載入
    if (newApplyNo && newApplyNo !== oldApplyNo) {
      console.log('applyNo 變化，重新載入:', { from: oldApplyNo, to: newApplyNo });
      loadDetail();
    }
  }
);
</script>

<style lang="scss" scoped>
/* textarea 在 inline-flex 中需要撐滿 */
textarea,
.textarea-input {
  flex: 1;
}

.collapse-group {
  a {
    text-decoration: none;
    font-weight: bold;
    font-size: 16px;
    color: #00848c;
  }
}

/* 小螢幕：維持你原本 responsive 的精神，但因為已改 BaseRow/BaseCol，這裡只留最少 */
@media (max-width: 768px) {
  .pair-label {
    width: auto;
    min-width: auto;
    text-align: left;
  }
}
</style>
