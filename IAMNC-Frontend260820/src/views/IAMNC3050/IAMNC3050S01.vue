<template>
  <div>
    <!-- 上方按鈕 -->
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

    <!-- 🔹 fieldset：基本資訊 + 複製來源 + 我的意見 -->
    <div class="fieldset-area">
      <!-- 複製來源 + 申請原因 + 是否決行 + 我的意見 -->
      <div class="form-section form-section--p-lg form-section--m-lg">
        <BaseForm>
          <BaseRow>
            <!-- 複製方法 -->
            <BaseCol :span="24">
              <div class="responsive-form form-grid double-column">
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
                  <label class="pair-label is-required" for="copyMethod">複製方法</label>
                  <label>{{
                    formData.copyType === '0'
                      ? '完全取代'
                      : formData.copyType === '1'
                        ? '額外附加'
                        : ''
                  }}</label>
                  <!-- <BFormRadioGroup
                    id="copyType"
                    v-model="formData.copyType"
                    :options="copyTypeOptions"
                    name="copyType"
                    class="d-flex flex-row"
                    :disabled="true"
                  /> -->
                </div>
              </div>
            </BaseCol>

            <!-- 複製來源人員 / 單位 -->
            <BaseCol :span="24">
              <div class="responsive-form double-column">
                <div class="form-pair">
                  <label class="pair-label" for="copyOu">複製來源單位別</label>
                  <div class="inline-flex-group">
                    {{ formData.copyOuId }} {{ formData.copyOuName }}
                  </div>
                </div>
                <div class="form-pair">
                  <label class="pair-label" for="copyUsr">複製來源人員</label>
                  <div class="inline-flex-group gap-2">
                    <BaseSelect
                      v-model="formData.copyUserId"
                      :options="copyUserOptions"
                      :clearable="false"
                      :searchable="false"
                      :disabled="true"
                      required
                    />
                    <BButton
                      :disabled="buttonLoading.cmdAuthorizedSearch"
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
                  </div>
                </div>
              </div>
            </BaseCol>

            <!-- 申請原因說明 -->
            <BaseCol :span="24">
              <div class="responsive-form single-column">
                <div class="form-pair textarea-pair">
                  <label class="pair-label" for="applyDesc">申請原因說明</label>
                  <div class="inline-flex-group">
                    {{ formData.applyDesc }}
                  </div>
                </div>
              </div>
            </BaseCol>

            <!-- 是否決行 -->
            <BaseCol v-if="formData.isDecisionAuthorized" :span="24">
              <div class="responsive-form single-column">
                <div class="form-pair">
                  <label class="pair-label" for="selfApprovalMark">是否決行</label>

                  <BFormRadioGroup
                    id="selfApprovalMark"
                    v-model="formData.selfApprovalMark"
                    name="selfApprovalMark"
                    :options="[
                      { value: 'Y', text: '賦予決行', id: 'SelfApproval' },
                      { value: 'N', text: '送上級主管決行', id: 'SendHighApproval' }
                    ]"
                  />
                </div>
              </div>
            </BaseCol>
            <!-- <BaseCol v-if="formData.isDecisionAuthorized" :span="24">
              <div class="responsive-form">
                <div class="form-pair textarea-pair inline-flex-group">
                  <label class="pair-label" for="applyType">是否決行</label>

                  <input
                    class="form-check-input"
                    type="radio"
                    id="SelfApproval"
                    name="SelfApprovalMark"
                    value="Y"
                    v-model="formData.selfApprovalMark"
                  />
                  <label class="form-check-label" for="SelfApproval">賦予決行</label>

                  <input
                    class="form-check-input"
                    type="radio"
                    id="SendHighApproval"
                    name="SelfApprovalMark"
                    value="N"
                    v-model="formData.selfApprovalMark"
                  />
                  <label class="form-check-label" for="SendHighApproval">送上級主管決行</label>
                </div>
              </div>
            </BaseCol> -->
          </BaseRow>
        </BaseForm>
      </div>
    </div>

    <!-- 🔹 fieldset：申請清冊（保留收合） -->
    <div class="fieldset-area position-relative collapse-group my-4">
      <div
        class="position-absolute top-0 start-1 translate-middle-y bg-white px-2 small text-body-secondary"
      >
        <a
          data-bs-toggle="collapse"
          href="#applyListCollapse"
          role="button"
          aria-expanded="true"
          aria-controls="applyListCollapse"
        >
          - 申請清冊：共 {{ formData.appliedUsersCount ?? 0 }} 人
        </a>
      </div>

      <div id="applyListCollapse" class="collapse show mt-2">
        <table
          v-if="formData.appliedUsers && formData.appliedUsers.length > 0"
          class="table table-bordered align-middle"
        >
          <thead>
            <tr>
              <th v-for="item in applyListColumns" :key="item.key">
                {{ item.label }}
              </th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(item, index) in formData.appliedUsers" :key="item.userId || index">
              <td>{{ item.userId }} {{ item.userName }}</td>
              <td>{{ item.ouId }} {{ item.ouName }}</td>
              <td>{{ item.validSDate }} ~ {{ item.validEDate }}</td>
            </tr>
          </tbody>
        </table>

        <div v-else class="text-center text-muted py-2">查無資料</div>
      </div>
    </div>

    <!-- 🔹 fieldset：審查紀錄（保留收合） -->
    <div class="fieldset-area position-relative collapse-group">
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
        <table
          v-if="formData.reviewRecords && formData.reviewRecords.length > 0"
          class="table table-bordered align-middle m-0"
        >
          <thead>
            <tr>
              <th v-for="item in historyColumns" :key="item.key">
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

        <div v-else class="text-center text-muted py-2">查無資料</div>
      </div>
    </div>

    <div class="fieldset-area mt-4">
      <!-- 我的意見 -->
      <BaseCol :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair textarea-pair">
            <label class="pair-label" for="exmOpin">我的意見</label>
            <div class="inline-flex-group">
              <BFormTextarea id="exmOpin" v-model="formData.exmOpin" rows="2" type="text" />
              <!-- 預留片語按鈕位置 -->
              <!-- <BButton id="showApplReasonPhrases" @click="showApplReasonPhrases(true)">片語</BButton> -->
            </div>
          </div>
        </div>
      </BaseCol>
    </div>

    <!-- 🔹 fieldset 1：申請基本資料 -->
    <BaseInfoPanel
      :form-data="formData"
      :branchCodeOptions="branchCodeOptions"
      :controlDisabled="controlDisabled"
      :buttonLoading="buttonLoading"
      :isAuditPage="true"
      @query-flow="handleQueryFlow"
    />

    <!-- 下方按鈕 -->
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

  <!-- 片語彈窗 -->
  <!-- <BModal v-model="isPhraseVisible" size="lg" no-footer @hidden="handlePhrasesModalCancel">
    <BTable
      :items="applReasonPhrases"
      :fields="tableColumns"
      hover
      responsive
      @row-clicked="handlePhrasesModalSelect"
    />
    <div class="text-center">
      <BButton variant="secondary" @click="handlePhrasesModalCancel">取消</BButton>
    </div>
  </BModal> -->
</template>

<script setup>
defineOptions({
  name: 'IAMNC3050S01'
});
import { onMounted, ref, reactive, computed, onBeforeUnmount, watch } from 'vue';

import { useRouter, useRoute } from 'vue-router';
import { iamnc3050 } from '../../api/modules/request';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';

// 審查流程內容
import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
import { useReviewFlow } from '@/composables/useReviewFlow.js';

// 已授權查詢彈窗
import AuthorizedItemsModal from '../../components/common/Modal/AuthorizedItemsModal.vue';

import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
// Button權限控制
const { allowed } = usePageButtonPermission();

const { loadingState: buttonLoading } = useButtonLoadingState(controlDisableMaps.IAMNC2050);

const loadingStore = useLoadingStore();
const alert = useAlertStore();

// 申請人清冊
const applyListColumns = [
  { value: 'user', label: '申請者' },
  { value: 'ou', label: '隸屬組織單位' },
  { value: 'validDate', label: '帳號有效期間' }
];

const historyColumns = [
  { value: 'procNo', label: '項次' },
  { value: 'procStatus', label: '流程階段' },
  { value: 'decideMark', label: '核定註記' },
  { value: 'procUsr', label: '處理人員' },
  { value: 'procOu', label: '處理人員組織單位' },
  { value: 'procDateTime', label: '處理日期時間' },
  { value: 'exmOpin', label: '意見' }
];

const router = useRouter();
const route = useRoute();
const applyNo = computed(() => route.query.applyNo);

const controlDisabled = computed(() => ({
  cmdQueryFlow: false
}));

const defaultData = {
  applyDate: null, // 申請日期
  applyNo: null, // 申請表單編號
  branchCode: null, // 分區別id
  branchCodeName: '', // 分區別中文名稱
  flowStatus: '', // 目前流程狀態
  submitBranchCode: '', // 填表人原屬分區別id
  submitBranchName: '', // 填表人原屬分區別
  approvalDate: '', // 核定日期
  submitterId: null, // 填表人id
  submitterName: '', // 填表人
  submitOuID: null, // 填表人原隸屬單位id
  submitOuName: '', // 填表人原隸屬單位

  copyUserList: [],
  copyUserId: '', // 複製來源人員id
  copyUserName: '',
  copyOuId: '', // 複製來源單位別id
  copyOuName: '', // 複製來源單位別
  applyDesc: '', // 申請原因說明
  applyType: null, // 申請類型
  // decideMark: '', // 核定註記
  isDecisionAuthorized: false, // 授權執行？
  selfApprovalMark: null, // 是否決行
  exmOpin: '', // 核定說明
  appliedUsersCount: null,
  appliedUsers: [],
  copyType: null // 權限複製方式:0-完全取代,1-額外附加
};

const formData = reactive({ ...defaultData });

// ========= 表單驗證狀態 ========
const validationErrors = reactive({
  applyDesc: '',
  applyerId: '',
  selfApprovalMark: '',
  exmOpin: ''
});

const validateField = (field) => {
  switch (field) {
    case 'selfApprovalMark':
      if (formData.isDecisionAuthorized) {
        if (!formData.selfApprovalMark || formData.selfApprovalMark.trim() === '') {
          validationErrors.selfApprovalMark = '請選擇是否決行！';
        } else {
          validationErrors.selfApprovalMark = '';
        }
      }
      break;
    case 'exmOpin':
      if (!formData.exmOpin || formData.exmOpin.trim() === '') {
        validationErrors.exmOpin = '我的意見不可空白';
      } else {
        validationErrors.exmOpin = '';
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
    alert.show(firstErrorMsg, 'warning');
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

// ========= 資料載入 ========
const loadDetail = async () => {
  if (!applyNo.value) {
    return;
  }
  const response = await iamnc3050.getCopyPermissionDetail(applyNo.value);
  if (response.result && response.data && response) {
    initFormData(response.data);
  }
};

const systemOptions = ref([]);
const branchCodeOptions = ref([]);
const copyUserOptions = ref([]);
const copyTypeOptions = ref([
  { text: '完全取代', value: '0' },
  { text: '額外附加', value: '1' }
]);

function initFormData(data) {
  Object.assign(formData, {
    formType: data.formType,
    applyType: data.applyType,
    applyDate: data.applyDate,
    applyNo: data.applyNo,
    applyerId: data.applyerId,
    applyerName: data.applyerName,
    applyDesc: data.applyDesc,
    branchCode: data.submitBranchCode, // 修正：使用 submitBranchCode 而不是 loginBranchCode
    flowStatus: data.flowOrder,
    approvalDate: data.approvalDate, // 核定日期
    copyOuId: data.copyOuId,
    copyOuName: data.copyOuName,
    copyUserList: data.copyUserList,
    copyUserId: data.copyUserId,
    copyUserName: data.copyUserName,
    submitBranchCode: data.submitBranchCode,
    submitBranchName: data.submitBranchName,
    submitterId: data.submitterId,
    submitterName: data.submitterName,
    submitOuId: data.submitOuId,
    submitOuName: data.submitOuName,
    thisFlowOrder: data.thisReviewOrder, // 添加：審查流程彈窗需要此欄位
    thisFlowOrderName: data.thisReviewOrderName, // 添加：審查流程彈窗需要此欄位
    thisReviewOrder: data.thisReviewOrder,
    thisReviewOrderName: data.thisReviewOrderName,
    thisReviewBranchCode: data.thisReviewBranchCode,
    thisReviewOrgLevelId: data.thisReviewOrgLevelId,
    thisReviewOrgName: data.thisReviewOrgName,
    thisStepNo: data.thisStepNo,
    nextReviewOrgLevelId: data.nextReviewOrgLevelId,
    multiUserMark: data.multiUserMark,
    jointReviewMark: data.jointReviewMark,
    appliedUsersCount: data.appliedUsersCount,
    appliedUsers: data.appliedUsers,
    reviewRecords: data.reviewRecords,
    isDecisionAuthorized: data.isDecisionAuthorized,
    decideMark: data.decideMark, // 添加：審查流程彈窗需要此欄位顯示審批狀態
    copyType: data.copyType // 添加：複製方式
  });

  console.log('formData', data);

  const copyUserData = data.copyUserList;

  if (copyUserData && Array.isArray(copyUserData) && copyUserData.length > 0) {
    copyUserOptions.value = copyUserData.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));
  }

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
}

// ========= 事件 ========
const submit = async (decideMark) => {
  buttonLoading.value.cmdSubmit = true;
  // 表單欄位驗證
  const existError = validateForm();

  if (existError) {
    buttonLoading.value.cmdSubmit = false;
    return;
  }

  try {
    loadingStore.show();
    formData.decideMark = decideMark;
    const selectedUserList = (formData.appliedUsers || [])
      .map((u) => u.userId)
      .filter((id) => !!id);

    const params = {
      applyNo: formData.applyNo,
      decideMark: formData.decideMark,
      reviewComment: formData.exmOpin,
      selectedUserList,
      selfApprovalMark: formData.selfApprovalMark,
      thisReviewOrder: formData.thisReviewOrder
    };
    console.log('submit-params', params);
    const response = await iamnc3050.SubmitCopyPermissionsReviewDetailDecision(params);
    if (response.result && response) {
      // 成功後清空特定快取（保留登入資訊）
      // 清除系統相關快取
      sessionStorage.removeItem('systemOptions');
      sessionStorage.removeItem('branchCodeOptions');
      sessionStorage.removeItem('roleOptions');
      sessionStorage.removeItem('ouOptions');

      if (response.data.isFlowClose) {
        // 已結案，帶完整資料到 IAMNC2020S01
        // searchStore.setSelectedItem({
        //   ...formData,
        //   isFlowClose: response.data.isFlowClose,
        //   isFromListPage: false
        // });

        // router.push({
        //   name: 'IAMNC2040S01'
        // });
        // alert.show('結案成功');
        // router.push({ name: 'IAMNC3000S01' });

        // ⭐ 新增：批次模式處理
        // if (batchReviewStore.isBatchMode) {
        //   handleBatchNext();
        // } else {
        // }
        alert.show('結案成功');
        // 單一審查：返回列表
        router.push({ name: 'IAMNC3000S01' });
      } else {
        // 未結案, 回到列表頁
        // alert.show('審查成功');
        // router.push({ name: 'IAMNC3000S01' });
        
        // if (batchReviewStore.isBatchMode) {
        //   handleBatchNext();
        // } else {
        // }
        alert.show('審查成功');
        // 單一審查：返回列表
        router.push({ name: 'IAMNC3000S01' });
      }
    } else {
      alert.show(response.message || '提交失敗', 'danger');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alert.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdSubmit = false;
    loadingStore.hide();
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

// ========= 已授權項目彈窗 ========
const isAuthorizedItemsVisible = ref(false);
const authorizedItemsList = ref([]);
const currentUserInfo = ref({
  userId: formData.copyUserId || '',
  userName: formData.copyUserName || '',
  ouId: formData.copyOuId || ''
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
          userId: formData.copyUserId || '',
          userName: formData.copyUserName || '',
          ouId: formData.copyOuId || '',
          ouName: formData.copyOuName || '',
          branchId: formData.submitBranchCode || '',
          branchName: formData.submitBranchName || ''
        };

        isAuthorizedItemsVisible.value = true;
      } else {
        alert.show('目前尚無已授權項目', 'info');
      }
    } else {
      alert.show('目前尚無已授權項目', 'info');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢已授權項目失敗');
    alert.show(errorMessage, 'danger');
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
    alert.show(errorMessage, 'danger');
    return [];
  }
};

// ========= 審查流程狀態彈窗 ========
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);
const isFlowModalVisible = ref(false);
const handleQueryFlow = async () => {
  buttonLoading.value.cmdQueryFlow = true;
  try {
    if (formData.applyNo) {
      await queryReviewFlow();
      isFlowModalVisible.value = true;
    } else {
      alert.show('申請編號不存在', 'warning');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢審查流程失敗');
    alert.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdQueryFlow = false;
  }
};

// ========= 離開 ========
const resetState = () => {
  // 還原 formData
  Object.assign(formData, { ...defaultData });

  // 還原驗證錯誤
  Object.assign(validationErrors, {
    applyerId: false,
    applyerName: false
  });

  // 清掉下拉 / 系統清單
  branchCodeOptions.value = [];
  systemOptions.value = [];

  // 如有其他暫存資料也可一起清
  // isFlowModalVisible.value = false;
  // isPhraseVisible.value = false;
};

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

// ===== 生命週期 =====
onMounted(async () => {
  try {
    loadingStore.show();
    await loadDetail();
  } catch (error) {
    //
  } finally {
    loadingStore.hide();
  }
});
// 離開或被解除啟用時清空
onBeforeUnmount(() => {
  resetState();
});
</script>

<style lang="scss" scoped>
.collapse-group {
  a {
    text-decoration: none;
    font-weight: bold;
    font-size: 16px;
    color: #00848c;
  }
}

/* 小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}
</style>
