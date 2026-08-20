<template>
  <div>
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
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair">
                <label class="pair-label is-required" for="applyer">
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
                    使用者
                  </BButton>
                </label>
                <div class="inline-flex-group gap-3">
                  <BFormInput
                    id="applyerId"
                    :model-value="formData.applyerId"
                    type="text"
                    class="user-input"
                    :disabled="true"
                    @update:model-value="(val) => (formData.applyerId = val)"
                    @blur="validateField('applyerId')"
                  />
                  <BFormInput
                    id="applyerName"
                    :model-value="formData.applyerName"
                    type="text"
                    class="user-input"
                    :disabled="true"
                    @update:model-value="(val) => (formData.applyerName = val)"
                    @blur="validateField('applyerName')"
                  />
                </div>
              </div> -->
              <div class="form-pair">
                <label class="pair-label" for="systemId">應用系統</label>
                <BaseSelect
                  :model-value="formData.systemId"
                  :options="systemOptions"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdSystemList"
                  :menuWidth="'25rem'"
                  required
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="userRoleBranchCode">申請分區別</label>
                <BaseSelect
                  v-model="formData.userRoleBranchCode"
                  :options="branchCodeOptions"
                  :disabled="controlDisabled.cmdSystemList"
                />
              </div>
              <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyType">申請原因說明</label>
                <label id="applyDesc">{{ formData.applyDesc }}</label>
              </div>
            </div>
          </BaseCol>
          <!-- <PermissionSettingPanel
            :formData="formData"
            :controlDisabled="controlDisabled"
            :systemList="systemOptions"
          /> -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="applyType">申請類別</label>
                <label>{{ formData.applyType === 'A' ? 'A-新增權限' : 'D-移除權限' }}</label>
                <BFormRadioGroup
                  id="applyType"
                  :model-value="formData.applyType"
                  :options="applyTypeOptions"
                  name="applyType"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label pair-label-lg" for="multiUserMark"
                  >同單位多人申請相同權限</label
                >
                <input
                  :id="'multiUserMark'"
                  v-model="formData.multiUserMark"
                  class="form-check-input"
                  type="checkbox"
                  :disabled="controlDisabled.cmdMutiUserMark"
                />
              </div>
              <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyType">申請原因說明</label>
                <label id="applyDesc">{{ formData.applyDesc }}</label>
              </div>
            </div>
          </BaseCol> -->
        </BaseRow>
        <BaseRow :gutter="20">
          <BaseCol v-if="formData.isDecisionAuthorized" :span="24">
            <div class="responsive-form">
              <div class="form-pair textarea-pair inline-flex-group">
                <label class="pair-label" for="applyType">是否決行</label>
                <input
                  id="SelfApproval"
                  v-model="formData.selfApprovalMark"
                  class="form-check-input"
                  type="radio"
                  name="SelfApprovalMark"
                  value="Y"
                />
                <label class="form-check-label" for="SelfApproval">賦予決行</label>
                <input
                  id="SendHighApproval"
                  v-model="formData.selfApprovalMark"
                  class="form-check-input"
                  type="radio"
                  name="SelfApprovalMark"
                  value="N"
                />
                <label class="form-check-label" for="SendHighApproval">送上級主管決行</label>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <div class="fieldset-area mt-4">
      <div class="fieldset-legend">
        - 申請{{ formData.applyType === 'A' ? '新增' : '移除' }}權限的人員清單: 共
        {{ formData.appliedUsersCount }} 人
      </div>
      <table v-if="formData.appliedUsers.length > 0" class="table table-bordered align-middle">
        <thead>
          <tr>
            <th v-for="item in userTableFields" :key="item.key">
              {{ item.label }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in formData.appliedUsers" :key="item.userId">
            <td>{{ item.userId }} {{ item.userName }}</td>
            <td>{{ item.ouId }} {{ item.ouName }}</td>
            <td>{{ item.validSDate }} ~ {{ item.validEDate }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="fieldset-area my-4">
      <div class="fieldset-legend">
        - 申請{{ formData.applyType === 'A' ? '新增' : '移除' }}權限的角色清單: 共申請
        {{ formData.appliedRolesCount }} 筆
        <button
          type="button"
          class="btn btn-secondary btn-sm legend-btn"
          :disabled="buttonLoading.cmdRoleFunMapping"
          @click="showQueryRoleFunModal"
        >
          <span
            v-if="buttonLoading.cmdRoleFunMapping"
            class="spinner-border spinner-border-sm me-1"
            role="status"
            aria-hidden="true"
          />
          顯示功能權利...
        </button>
      </div>
      <table v-if="formData.appliedRoles.length > 0" class="table table-bordered align-middle">
        <thead>
          <tr>
            <th v-for="item in roleTableFields" :key="item.key">
              {{ item.label }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in formData.appliedRoles" :key="item.roleId || index">
            <td>{{ index + 1 }}</td>
            <td>{{ item.value }}</td>
            <td>{{ item.label }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="fieldset-area mt-4">
      <BaseCol :span="24">
        <div class="responsive-form">
          <div class="form-pair textarea-pair">
            <label class="pair-label" for="applyType">我的意見</label>
            <BFormTextarea id="applyDesc" v-model="formData.reviewComment" rows="2" type="text" />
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

    <!-- <div class="fieldset-area">
      <div class="fieldset-legend">- 審查紀錄</div>
      <table v-if="formData.reviewRecords.length > 0" class="table table-bordered align-middle m-0">
        <thead>
          <tr>
            <th v-for="item in reviewTableFields" :key="item.key">
              {{ item.label }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in formData.reviewRecords" :key="item.reviewerId || index">
            <td>{{ index + 1 }}</td>
            <td>{{ item.reviewOrder }} {{ item.reviewOrderName }}</td>
            <td>{{ item.decideMark }}</td>
            <td>{{ item.reviewerId }} {{ item.reviewerName }}</td>
            <td>{{ item.reviewOuId }} {{ item.reviewOuName }}</td>
            <td>{{ item.addTime }}</td>
            <td>{{ item.reviewComment }}</td>
          </tr>
        </tbody>
      </table>
    </div> -->
  </div>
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

  <!-- 角色與功能權利對照彈窗 -->
  <BModal
    v-model="isRoleFunMappingVisible"
    :size="roleFunModalSize"
    :title="roleFunModalTitle"
    no-footer
  >
    <RoleFunPreview
      :formData="formData"
      :roleFunList="roleFunList"
      :onRadioShowRoleFunChange="onRadioShowRoleFunChange"
    />
  </BModal>

  <!-- 審查流程彈窗 -->
  <BModal v-model="isFlowModalVisible" :size="'xl'" :title="'電子表單流程'" no-footer>
    <ReviewFlowModalContent
      :formData="formData"
      :reviewFlowStep="reviewFlowStep"
      :systemOptions="systemOptions"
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
defineOptions({
  name: 'IAMNC3020S01'
});
import { onMounted, ref, reactive, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { iamnc3020, iamnc2020 } from '../../api/modules/request';

// Alert store for notifications
import { useAlertStore } from '../../stores/alertStore';
// Button權限
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// 申請權限設定
import PermissionSettingPanel from '../../components/common/Panel/PermissionSettingPanel.vue';
// 角色功能預覽
import RoleFunPreview from '../../components/common/Panel/RoleFunPreview.vue';
// 審查流程內容
import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
// 已授權查詢彈窗
import AuthorizedItemsModal from '../../components/common/Modal/AuthorizedItemsModal.vue';

import { useReviewFlow } from '@/composables/useReviewFlow';
import { useRoleHandler } from '@/composables/useRoleHandler';

import { useButtonLoadingState } from '@/composables/useButtonLoadingState';
import { controlDisableMaps } from '@/config/controlDisableMaps';

const { loadingState: buttonLoading } = useButtonLoadingState(controlDisableMaps.IAMNC2020);

import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// Alert store
const alertStore = useAlertStore();

// Button權限控制
const { allowed } = usePageButtonPermission();

// System options
const systemOptions = ref([]);

// 申請清冊
const userTableFields = [
  { key: 'user', label: '申請者' },
  { key: 'ou', label: '隸屬組織單位' },
  { key: 'valid', label: '帳號有效時間' },
  { key: 'valid', label: '申請類別' }
];

// 申請角色
const roleTableFields = [
  { key: 'index', label: '項次' },
  { key: 'value', label: '角色代號' },
  { key: 'label', label: '角色名稱' }
];

// 審查紀錄
const reviewTableFields = [
  { key: 'index', label: '項次' },
  { key: 'reviewOrder', label: '流程階段' },
  { key: 'decideMark', label: '核定註記' },
  { key: 'reviewer', label: '處理人員' },
  { key: 'reviewOu', label: '處理人員隸屬單位' },
  { key: 'addTime', label: '處理日期時間' },
  { key: 'reviewComment', label: '意見' }
];

const router = useRouter();
const route = useRoute();

// 按鈕狀態控制
const buttonDiableMap = {
  cmdSearchUser: false,
  cmdQueryFlow: false,
  cmdQueryFuns: true,
  cmdMutiUserMark: true,
  cmdSystemList: true,
  cmdRoleKind: true,
  cmdRadioApplyTypeA: true,
  cmdRadioApplyTypeD: true,
  cmdRoleFunMapping: true
};

const controlDisabled = reactive({ ...buttonDiableMap });

const applyNo = ref(route.query.applyNo);

const defaultData = {
  formType: null,
  thisFlowOrder: null,
  thisFlowOrderName: null,
  thisReviewOrder: null,
  thisReviewOrderName: null,
  thisReviewBranchCode: null,
  thisReviewOrgLevelId: null,
  thisReviewOrgName: null,
  thisStepNo: null,
  nextReviewOrgLevelId: null,
  applyDate: null,
  applyNo: null,
  branchCode: null,
  branchName: null,
  submitBranchCode: null,
  submitBranchName: null,
  submitterId: null,
  submitterName: null,
  submitOuId: null,
  submitOuName: null,
  systemId: null,
  applyType: null,
  multiUserMark: false,
  jointReviewMark: false,
  applyerId: null,
  applyerName: null,
  applyDesc: null,
  appliedUsersCount: null,
  appliedUsers: [],
  appliedRolesCount: null,
  appliedRoles: [],
  reviewRecords: [],
  isDecisionAuthorized: false,
  decideMark: null,
  showRoleFunType: 'RoleFun',
  selfApprovalMark: null,
  userRoleBranchCode: null
};

const formData = reactive({ ...defaultData });

// 表單驗證狀態
const validationErrors = reactive({
  applyerId: false,
  applyerName: false,
  selfApprovalMark: ''
});

// 表單驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'applyerId':
      validationErrors.applyerId = !formData.applyerId;
      break;
    case 'applyerName':
      validationErrors.applyerName = !formData.applyerName;
      break;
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

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  // 優先使用 response.message（後端統一格式）
  if (response.message) {
    return response.message;
  }
  return defaultMessage;
};

// 流程圖查詢與彈窗控制
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);

// 角色邏輯處理
const { selectedRoleList, queryRoleFunMaping, queryFunPermission } = useRoleHandler(formData);

onMounted(async () => {
  getCurrentApplyNo();

  try {
    loadingStore.show();
    const response = await iamnc3020.getPermissionReviewDetail(applyNo.value);
    if (response.result && response.data && response) {
      initFormData(response.data);
    }
  } catch (error) {
    alertStore.show('資料載入失敗', 'danger');
  } finally {
    loadingStore.hide();
  }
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

const branchCodeOptions = ref([]);

// ⭐ 新增：取得當前申請單號（批次模式優先使用 store 中的）
// const getCurrentApplyNo = () => {
//   if (batchReviewStore.isBatchMode) {
//     applyNo.value = batchReviewStore.currentApplyNo || route.query.applyNo;
//   }
//   applyNo.value = route.query.applyNo || route.params.applyNo;

//   return;
// };

function initFormData(data) {
  Object.assign(formData, {
    formType: data.formType,
    flowStatus: data.flowOrder,
    thisFlowOrder: data.thisReviewOrder, // 添加：審查流程彈窗需要此欄位
    thisFlowOrderName: data.thisReviewOrderName, // 添加：審查流程彈窗需要此欄位
    thisReviewOrder: data.thisReviewOrder,
    thisReviewOrderName: data.thisReviewOrderName,
    thisReviewBranchCode: data.thisReviewBranchCode,
    thisReviewOrgLevelId: data.thisReviewOrgLevelId,
    thisReviewOrgName: data.thisReviewOrgName,
    thisStepNo: data.thisStepNo,
    nextReviewOrgLevelId: data.nextReviewOrgLevelId,
    applyDate: data.applyDate,
    applyNo: data.applyNo,
    branchCode: data.submitBranchCode, // 修正：使用 submitBranchCode 而不是 loginBranchCode
    submitBranchCode: data.submitBranchCode,
    submitBranchName: data.submitBranchName,
    submitterId: data.submitterId,
    submitterName: data.submitterName,
    submitOuId: data.submitOuId,
    submitOuName: data.submitOuName,
    systemId: data.systemId,
    applyType: data.applyType,
    multiUserMark: data.multiUserMark,
    jointReviewMark: data.jointReviewMark,
    applyerId: data.applyerId,
    applyerName: data.applyerName,
    applyDesc: data.applyDesc,
    appliedUsersCount: data.appliedUsersCount,
    appliedUsers: data.appliedUsers,
    appliedRolesCount: data.appliedRolesCount,
    appliedRoles: data.appliedRoles,
    reviewRecords: data.reviewRecords,
    isDecisionAuthorized: data.isDecisionAuthorized,
    decideMark: data.decideMark, // 添加：審查流程彈窗需要此欄位顯示審批狀態
    userRoleBranchCode: data.userRoleBranchCode
  });

  // 處理系統代碼清單
  const systemListData = data.systemCodeList;
  if (systemListData && Array.isArray(systemListData) && systemListData.length > 0) {
    systemOptions.value = systemListData.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));

    // 如果 systemId 不在清單中，添加它以便正確顯示
    const matchedSystem = systemOptions.value.find((opt) => opt.value === formData.systemId);
    if (!matchedSystem && formData.systemId) {
      systemOptions.value.push({
        value: formData.systemId,
        label: `${formData.systemId} - (系統代碼未在清單中)`
      });
    }
  }

  // 處理分區代碼清單
  const branchCodeListData = data.branchCodeList;
  if (branchCodeListData && Array.isArray(branchCodeListData) && branchCodeListData.length > 0) {
    branchCodeOptions.value = branchCodeListData.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));

    // 如果 API 沒有返回 submitBranchName，從 branchCodeList 中查找
    if (!formData.submitBranchName && formData.submitBranchCode) {
      const matchedBranch = branchCodeListData.find(
        (item) => item.value === formData.submitBranchCode
      );
      if (matchedBranch) {
        formData.submitBranchName = matchedBranch.label;
      }
    }

    // 如果 API 沒有返回 branchName，從 branchCodeList 中查找
    if (!formData.branchName && formData.branchCode) {
      const matchedBranch = branchCodeListData.find((item) => item.value === formData.branchCode);
      if (matchedBranch) {
        formData.branchName = matchedBranch.label;
      }
    }
  }

  // Ensure selectedRoleList is always an array
  selectedRoleList.value = Array.isArray(formData.appliedRoles) ? formData.appliedRoles : [];
}

const submit = async (decideMark) => {
  buttonLoading.value.cmdSubmit = true;
  try {
    // loadingStore.show();
    formData.decideMark = decideMark;
    // 表單欄位驗證
    const existError = validateForm();

    if (existError) {
      buttonLoading.value.cmdSubmit = false;
      return;
    }

    const params = {
      systemId: formData.systemId,
      applyNo: formData.applyNo,
      decideMark: formData.decideMark,
      reviewComment: formData.reviewComment,
      selectedRoleList: selectedRoleList.value.map((r) => r.value),
      selfApprovalMark: formData.selfApprovalMark,
      thisReviewOrder: formData.thisReviewOrder,
      selectedUserList: Array.isArray(formData.appliedUsers)
        ? formData.appliedUsers.map((u) => u.userId)
        : []
    };
    console.log('params', params);
    const response = await iamnc3020.submit(params);
    if (response.result && response) {
      // 成功後清空特定快取（保留登入資訊）
      // 清除系統相關快取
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
      alertStore.show(response.message || '提交失敗', 'danger');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdSubmit = false;
    // loadingStore.hide();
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
  window.history.back();
};

// const cmdBack = () => {
//   window.history.back();
// };

// 功能權利與角色對照 radio -------------------

const roleFunList = ref([]);
const onRadioShowRoleFunChange = async () => {
  switch (formData.showRoleFunType) {
    case 'RoleFun':
      roleFunList.value = await queryRoleFunMaping(selectedRoleList);
      break;
    case 'FunPermission':
      roleFunList.value = await queryFunPermission(selectedRoleList);
      break;
  }
};

// 控制功能權利與角色對照彈窗
const roleFunModalSize = 'lg';
const roleFunModalTitle = '角色與功能權利對照';
const isRoleFunMappingVisible = ref(false);

const showQueryRoleFunModal = async () => {
  buttonLoading.value.cmdRoleFunMapping = true;
  try {
    isRoleFunMappingVisible.value = true;
    switch (formData.showRoleFunType) {
      case 'RoleFun':
        roleFunList.value = await queryRoleFunMaping(selectedRoleList);
        break;
      case 'FunPermission':
        roleFunList.value = await queryFunPermission(selectedRoleList);
        break;
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢角色功能權限失敗');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdRoleFunMapping = false;
  }
};

// 已授權項目彈窗 --------------------------------
const isAuthorizedItemsVisible = ref(false);
const authorizedItemsList = ref([]);
const currentUserInfo = ref({
  userId: formData.userId || '',
  userName: formData.userName || '',
  ouId: formData.ouId || ''
  // ouName: authContext.ouName || '',
  // branchId: authContext.branchCode || '',
  // branchName: authContext.branchName || ''
});

const handleAuthorizedItemsCancel = () => {
  isAuthorizedItemsVisible.value = false;
};

// 已授權查詢按鈕事件
const queryAuthorizedSearch = async () => {
  buttonLoading.value.cmdAuthorizedSearch = true;
  try {
    const response = await getAuthorizedRoles();

    // 檢查回傳資料結構
    if (response && response.authorizedItems && Array.isArray(response.authorizedItems)) {
      if (response.authorizedItems.length > 0) {
        authorizedItemsList.value = response.authorizedItems;

        // 更新使用者資訊
        currentUserInfo.value = {
          userId: formData.applyerId || '',
          userName: formData.applyerName || '',
          ouId: formData.submitOuId || '',
          ouName: formData.submitOuName || '',
          branchId: formData.submitBranchCode || '',
          branchName: formData.submitBranchName || ''
        };

        isAuthorizedItemsVisible.value = true;
      } else {
        alertStore.show('目前尚無已授權項目', 'info');
      }
    } else {
      alertStore.show('目前尚無已授權項目', 'info');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢已授權項目失敗');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdAuthorizedSearch = false;
  }
};

const getAuthorizedRoles = async () => {
  try {
    // 使用新的 authorizedQuery API 取代舊的 getAuthorizedRoles
    const params = {
      branchCode: formData.branchCode,
      userIds: [formData.applyerId], // 修正：userIds 必須是陣列格式
      ouId: formData.submitOuId // 修正：使用 submitOuId
    };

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

// 控制審查流程狀態彈窗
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
</script>

<style lang="scss" scoped>
.custom-divider {
  height: 1px;
  background-color: #00848c;
  display: block; /* 確保是區塊元素 */
}

/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}

/* 區塊標題樣式 */
.fieldset-legend {
  position: absolute;
  top: -12px;
  left: 15px;
  background-color: #fafafa;
  padding: 0 10px;
  font-weight: bold;
  font-size: 16px;
  color: #00848c;
  border-radius: 4px;
}

// .legend-wrapper {
//   position: absolute;
//   top: -12px;
//   left: 15px;
//   display: inline-flex;
//   align-items: center;
//   background-color: #fafafa;
//   padding: 0 8px;
//   border-radius: 4px;
// }

/* 可選：讓 legend 文字跟按鈕間距更舒適 */
.legend-btn {
  margin-left: 0.5rem;
}
</style>
