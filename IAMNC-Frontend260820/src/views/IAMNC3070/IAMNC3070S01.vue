<template>
  <div>
    <!-- 🔹 fieldset：帳戶恢復審查主區塊 -->
    <div class="fieldset-area">
      <!-- 申請原因 / 帳戶狀態 / 是否決行 / 我的意見 -->
      <div class="form-section form-section--p-lg form-section--m-lg">
        <BaseForm>
          <BaseRow :gutter="20">
            <BaseCol :span="24">
              <div class="responsive-form triple-column">
                <div class="form-pair">
                  <label class="pair-label is-required" for="userKind">應用系統</label>
                  <BaseSelect
                    v-model="formData.systemId"
                    :options="systemOptions"
                    :class="{ 'is-invalid': validationErrors.systemId }"
                    :disabled="controlDisabled.cmdSystemId"
                    @blur="validateField('systemId')"
                  />
                </div>
                <div class="form-pair">
                  <label class="pair-label is-required" for="funcCode">程式功能代號</label>
                  <BFormInput
                    id="funcCode"
                    v-model="formData.funcCode"
                    maxlength="20"
                    :class="{ 'is-invalid': validationErrors.funcCode }"
                    @blur="onUserIdBlur"
                  />
                </div>
                <div class="form-pair">
                  <label class="pair-label is-required" for="funcName">程式功能名稱</label>
                  <BFormInput
                    id="funcName"
                    v-model="formData.funcName"
                    maxlength="20"
                    :class="{ 'is-invalid': validationErrors.funcName }"
                    @blur="onUserIdBlur"
                  />
                </div>
              </div>
            </BaseCol>

            <BaseCol :span="24">
              <div class="responsive-form single-column">
                <div class="form-pair textarea-pair">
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
                      :disabled="controlDisabled.cmdbtnPhrase"
                      @click="showApplReasonPhrases(true)"
                    >
                      片語
                    </BButton>
                  </div>
                </div>
              </div>
            </BaseCol>

            <BaseCol :span="24">
              <div class="responsive-form double-column">
                <div class="form-pair">
                  <label class="pair-label">請勾選申請項目</label>
                </div>
              </div>
            </BaseCol>

            <BaseCol :span="24" class="pl-72">
              <div class="responsive-form single-column">
                <div class="form-pair">
                  <div class="inline-flex-group gap-2">
                    <BFormCheckbox
                      input-class="me-0"
                      id="whiteFlagMark"
                      v-model="formData.whiteFlagMark"
                      :disabled="controlDisabled.cmdWhiteFlagMark || formData.userKind === '0'"
                      @update:modelValue="onWhiteListChange"
                    />
                    <label class="pair-label wide-label">同仁稽核型態</label>
                    <BFormRadioGroup
                      id="auditType"
                      v-model="formData.auditType"
                      :options="auditTypeOptions"
                      name="auditType"
                      style="display: flex"
                    />
                  </div>
                </div>
              </div>
            </BaseCol>

            <BaseCol :span="24" class="pl-72">
              <div class="responsive-form single-column">
                <div class="form-pair">
                  <div class="inline-flex-group gap-2">
                    <BFormCheckbox
                      input-class="me-0"
                      id="whiteFlagMark"
                      v-model="formData.whiteFlagMark"
                      :disabled="controlDisabled.cmdWhiteFlagMark || formData.userKind === '0'"
                      @update:modelValue="onWhiteListChange"
                    />
                    <label class="pair-label wide-label">是否為權責設定作業</label>
                    <BFormRadioGroup
                      id="isAuthFunction"
                      v-model="formData.isAuthFunction"
                      :options="isAuthFunctionOptions"
                      name="isAuthFunction"
                      @change="onIsAuthFunctionChange"
                    />
                  </div>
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
                    <th
                      v-for="column in authFunTableColumns"
                      :key="column.key"
                      :style="column.style"
                    >
                      {{ column.title }}
                    </th>
                  </tr>
                </thead>
                <tbody>
                  <tr
                    v-for="(item, index) in branchOuOptions"
                    :key="`${item.branchCode}-${branchOuOptionsKey}-${index}`"
                  >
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
          </BaseRow>
        </BaseForm>
      </div>
    </div>

    <div class="fieldset-area mt-4">
      <!-- 我的意見 -->
      <BaseCol :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair">
            <label class="pair-label is-required" for="selfApprovalMark">處理方式</label>
            <BFormRadioGroup
              id="selfApprovalMark"
              v-model="formData.selfApprovalMark"
              name="selfApprovalMark"
              :options="[
                { value: 'Y', text: '決行', id: 'SelfApproval' },
                { value: 'N', text: '不決行(送上一層主管)', id: 'SendHighApproval' }
              ]"
            />
          </div>
        </div>
      </BaseCol>

      <BaseCol :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair textarea-pair">
            <label class="pair-label" for="exmOpin">我的意見</label>
            <div class="inline-flex-group textarea-bottom-align">
              <BFormTextarea id="exmOpin" v-model="formData.exmOpin" rows="2" type="text" />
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
</template>

<script setup>
defineOptions({
  name: 'IAMNC3070S01'
});
import { onMounted, ref, reactive, computed, onBeforeUnmount, watch } from 'vue';

import { useRouter, useRoute } from 'vue-router';
import { iamnc3060 } from '../../api/modules/request';
import { useAlertStore } from '@/stores/alertStore';

// 審查流程內容
import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
import { useReviewFlow } from '@/composables/useReviewFlow.js';

import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
const { loadingState: buttonLoading } = useButtonLoadingState(controlDisableMaps.IAMNC2030);
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
// Button權限控制
const { allowed } = usePageButtonPermission();

import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();
const alertStore = useAlertStore();

// System options
const systemOptions = ref([]);
const branchCodeOptions = ref([]);

const controlDisabled = computed(() => ({
  cmdQueryFlow: false
}));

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

const router = useRouter();
const route = useRoute();
const applyNo = computed(() => route.query.applyNo);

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
  IDEnable: '', // 帳戶狀態
  applyType: null, // 申請類型
  applyDesc: '', // 申請原因說明
  isDecisionAuthorized: false, // 授權執行？
  selfApprovalMark: null, // 是否決行
  exmOpin: '', // 核定說明
  appliedUsersCount: null,
  appliedUsers: []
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

// ========= 資料載入 ========
const loadDetail = async () => {
  if (!applyNo.value) {
    return;
  }
  const response = await iamnc3060.getUserAccountRecoveryDetail(applyNo.value);
  if (response.result && response.data && response) {
    initFormData(response.data);
  }
};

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
    idEnable: data.idEnable,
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
    decideMark: data.decideMark // 添加：審查流程彈窗需要此欄位顯示審批狀態
  });

  console.log('formData', data);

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
    // console.log('submit-params', params);
    const response = await iamnc3060.submit(params);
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
        // alertStore.show('結案成功');
        // router.push({ name: 'IAMNC3000S01' });

        // ⭐ 新增：批次模式處理
        // if (batchReviewStore.isBatchModee) {
        //   handleBatchNext();
        // } else {
        // }
        alertStore.show('結案成功');
        // 單一審查：返回列表
        router.push({ name: 'IAMNC3000S01' });
      } else {
        // 未結案, 回到列表頁
        // alertStore.show('審查成功');
        // router.push({ name: 'IAMNC3000S01' });

        // if (batchReviewStore.isBatchMode) {
        //   handleBatchNext();
        // } else {
        // }
        alertStore.show('審查成功');
        // 單一審查：返回列表
        router.push({ name: 'IAMNC3000S01' });
      }
    } else {
      alertStore.show(response.message || '提交失敗', 'danger');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdSubmit = false;
    loadingStore.hide();
  }
};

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
      alertStore.show('申請編號不存在', 'warning');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '查詢審查流程失敗');
    alertStore.show(errorMessage, 'danger');
  } finally {
    buttonLoading.value.cmdQueryFlow = false;
  }
};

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
/* 中間分隔線 */
.custom-divider {
  height: 1px;
  background-color: #00848c;
  opacity: 0.5;
}

.textarea-input {
  flex: 1;
  resize: vertical;
}

.textarea-btn {
  flex-shrink: 0;
  margin-bottom: 0;
}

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

.wide-label {
  width: fit-content;
  text-align: left;
  opacity: 1 !important;
}

.pl-72 {
  padding-left: 72px;
}
</style>
