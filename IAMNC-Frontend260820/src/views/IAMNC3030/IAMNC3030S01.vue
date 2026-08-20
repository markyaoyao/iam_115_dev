<template>
  <div>
    <!-- 申請內容 / 審查意見 -->
    <div class="fieldset-area my-4">
      <BaseForm>
        <BaseRow :gutter="20">
          <!-- 使用者代號/名稱 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="userId">使用者代號/名稱</label>
                <div class="inline-flex-group gap-2">
                  <BFormInput
                    id="usrID"
                    type="text"
                    class="form-input"
                    v-model="formData.userId"
                    disabled
                    required
                  />
                  <BFormInput
                    id="usrName"
                    type="text"
                    class="form-input"
                    v-model="formData.userName"
                    disabled
                    required
                  />
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="userKind">使用者身分別</label>
                <BaseSelect
                  v-model="formData.userKind"
                  :options="userKindListOptions"
                  :clearable="false"
                  :searchable="false"
                  disabled
                  required
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="OuIdList">隸屬組織單位</label>
                <BaseSelect
                  v-model="formData.userOuId"
                  :options="ouOptions"
                  :clearable="false"
                  :searchable="false"
                  disabled
                  required
                />
              </div>
            </div>
          </BaseCol>

          <!-- 隸屬組織單位 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair">
                <label class="pair-label" for="accountDateRange">帳號有效期間</label>
                <BaseDatePickerStartToEnd
                  start-id="sA"
                  end-id="eA"
                  :display-roc="true"
                  :use-popup-calendar="true"
                  :is-start-disabled="true"
                  :is-end-disabled="true"
                  :custom-start-date="formData.accountStartDate"
                  :custom-end-date="formData.accountEndDate"
                />
              </div> -->
              <div class="form-pair">
                <label class="pair-label" for="printerGroup">印表機群組</label>
                <BaseSelect
                  v-model="formData.printerGroup"
                  :options="printerGroupOptions"
                  :clearable="false"
                  :searchable="false"
                  disabled
                />
              </div>

              <div class="form-pair">
                <label class="pair-label" for="email">使用者電子郵件</label>
                <BFormInput id="email" v-model="formData.email" style="width: 250px" disabled />
              </div>

              <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyDesc">申請原因說明</label>
                <div class="inline-flex-group textarea-bottom-align">
                  {{ formData.applyDesc }}
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- 使用者身分別 -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column"></div>
          </BaseCol> -->

          <!-- 主管代號 / 名稱 -->
          <!-- <BaseCol :span="24">
              <div class="responsive-form single-column">
                <div class="form-pair">
                  <label class="pair-label" for="userMgrId">主管代號/名稱</label>
                  <div class="inline-flex-group">
                    <BFormInput
                      id="userMgrId"
                      type="text"
                      class="form-input"
                      disabled
                      v-model="formData.userMgrId"
                    />
                    <BFormInput
                      id="userMgrName"
                      type="text"
                      class="form-input"
                      disabled
                      v-model="formData.userMgrName"
                    />
                  </div>
                </div>
              </div>
            </BaseCol> -->

          <!-- 說明 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyDesc">申請原因說明</label>
                <div class="inline-flex-group textarea-bottom-align">
                  {{ formData.applyDesc }}
                </div>
              </div> -->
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
                <BaseSelect
                  id="mgrId"
                  v-model="formData.userMgrId"
                  :options="mgrIdOptions"
                  disabled
                />
              </div>

              <div class="form-pair">
                <label class="pair-label" for="applyDate">申請日期</label>
                <label class="" for="applyDate">{{ formData.applyDate }}</label>
              </div>
            </div>
          </BaseCol>

          <!-- 帳號有效期間 -->
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <!-- <div class="form-pair">
                <label class="pair-label" for="accountDateRange">帳號有效期間</label>
                <BaseDatePickerStartToEnd
                  start-id="sA"
                  end-id="eA"
                  :display-roc="true"
                  :use-popup-calendar="true"
                  :is-start-disabled="true"
                  :is-end-disabled="true"
                  :custom-start-date="formData.accountStartDate"
                  :custom-end-date="formData.accountEndDate"
                />
              </div> -->
              <!-- <div class="form-pair">
                <label class="pair-label" for="isWhiteListMark">使用密碼登入有效期間</label>
                <div class="inline-flex-group gap-2">
                  <BFormCheckbox
                    v-model="formData.isWhiteListMark"
                    id="isWhiteListMark"
                    disabled
                    :unchecked-value="false"
                  >
                    <span for="isWhiteListMark">白名單註記</span>
                  </BFormCheckbox>

                  <BaseDatePickerStartToEnd
                    start-id="whiteListStartDate"
                    end-id="whiteListEndDate"
                    :display-roc="true"
                    :use-popup-calendar="true"
                    :is-start-disabled="true"
                    :is-end-disabled="true"
                    :custom-start-date="formData.whiteListStartDate"
                    :custom-end-date="formData.whiteListEndDate"
                  />
                </div>
              </div> -->
              <!-- <div class="form-pair">
                <label class="pair-label" for="applyDate">申請日期</label>
                <label class="" for="applyDate">{{ formData.applyDate }}</label>
              </div> -->
              <div class="form-pair">
                <label class="pair-label" for="submitterId">申請人員</label>
                <label for="">{{ formData.applyerId }}</label>
              </div>
            </div>
          </BaseCol>

          <!-- 密碼重設 -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="isPassWordChanged">密碼重設</label>
                <BFormCheckbox v-model="formData.isPassWordChanged" id="isPassWordChanged" disabled>
                </BFormCheckbox>
              </div>
            </div>
          </BaseCol> -->

          <!-- 白名單有效期限 -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="isWhiteListMark">白名單有效期限</label>
                <div class="inline-flex-group gap-2">
                  <BFormCheckbox
                    v-model="formData.isWhiteListMark"
                    id="isWhiteListMark"
                    disabled
                    :unchecked-value="false"
                  >
                    <span for="isWhiteListMark">白名單註記</span>
                  </BFormCheckbox>

                  <BaseDatePickerStartToEnd
                    start-id="whiteListStartDate"
                    end-id="whiteListEndDate"
                    :display-roc="true"
                    :use-popup-calendar="true"
                    :is-start-disabled="true"
                    :is-end-disabled="true"
                    :custom-start-date="formData.whiteListStartDate"
                    :custom-end-date="formData.whiteListEndDate"
                  />
                </div>
              </div>
            </div>
          </BaseCol> -->

          <!-- 申請類型 -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="applyType">申請類型</label>
                <label>{{ formData.applyType === 'A' ? 'A - 新增' : 'U - 更新' }}</label>
                <BFormRadioGroup
                  id="applyType"
                  v-model="formData.applyType"
                  :options="applyTypeOptions"
                  name="applyType"
                  disabled
                  required
                />
              </div>
              <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyDesc">申請原因說明</label>
                <div class="inline-flex-group textarea-bottom-align">
                  {{ formData.applyDesc }}
                </div>
              </div>
            </div>
          </BaseCol> -->

          <!-- 申請原因說明（只顯示文字） -->
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair textarea-pair">
                <label class="pair-label" for="applyDesc">申請原因說明</label>
                <div class="inline-flex-group textarea-bottom-align">
                  {{ formData.applyDesc }}
                </div>
              </div>
            </div>
          </BaseCol> -->
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 🔹 fieldset 3：審查紀錄（保留收合） -->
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
    </div> -->

    <div class="fieldset-area mt-4">
      <!-- 是否決行 -->
      <!-- <BaseCol v-if="formData.isDecisionAuthorized" :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair">
            <label class="pair-label" for="selfApprovalMark">是否決行</label>

            <BFormRadioGroup
              id="selfApprovalMark"
              v-model="formData.selfApprovalMark"
              name="selfApprovalMark"
              :options="[
                { value: 'Y', text: '決行', id: 'SelfApproval' },
                { value: 'N', text: '不決行', id: 'SendHighApproval' }
              ]"
            />
          </div>
        </div>
      </BaseCol> -->
      <!-- 我的意見 -->
      <BaseCol :span="24">
        <div class="responsive-form single-column">
          <div class="form-pair textarea-pair">
            <label class="pair-label" for="exmOpin">我的意見</label>
            <div class="inline-flex-group">
              <BFormTextarea id="exmOpin" v-model="formData.exmOpin" rows="2" type="text" />
            </div>
          </div>
        </div>
      </BaseCol>
    </div>

    <!-- 審核資訊 -->
    <BaseInfoPanel :formData="formData" :review-records="reviewRecords" :formType="'audit'" />

    <!-- 🔹 下方按鈕 -->
    <div class="case_btn_group my-4">
      <BButton
        v-show="allowed('Approve')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="showApproveModal"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdSubmit" />
        同意
      </BButton>
      <BButton
        v-show="allowed('Reject')"
        variant="outline-success"
        :disabled="buttonLoading.cmdSubmit"
        @click="handleDisAgree"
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
  <!-- <BModal v-model="isFlowModalVisible" :size="'xl'" :title="'電子表單流程'" no-footer>
    <ReviewFlowModalContent
      :formData="formData"
      :reviewFlowStep="reviewFlowStep"
      :systemOptions="systemOptions"
    />
  </BModal> -->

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

  <BModal
    id="isApprovedModal"
    ref="isApprovedModal"
    ok-title="決行"
    cancel-title="不決行"
    ok-variant="success"
    cancel-variant="danger"
    size="lg"
    @ok="handleAgree('ok')"
    @cancel="handleAgree('cancel')"
  >
    <div class="delete-confirmation">
      <p class="text-muted">是否同意決行？</p>
    </div>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC3030S01'
});
import { onMounted, ref, reactive, computed, onBeforeUnmount, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { iamnc3030, iamnc1050 } from '../../api/modules/request';
import { authContext } from '@/stores/auth';
import BaseInfoPanel from '@/components/common/Panel/BaseInfoPanel.vue';
import { useAlertStore } from '@/stores/alertStore';

// 審查流程內容
// import ReviewFlowModalContent from '../../components/common/Modal/ReviewFlowModalContent.vue';
// import { useReviewFlow } from '@/composables/useReviewFlow.js';

import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
const { loadingState: buttonLoading } = useButtonLoadingState(controlDisableMaps.IAMNC2030);
import { useLoadingStore } from '@/stores/loadingStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// Button權限控制
const { allowed } = usePageButtonPermission();

const loadingStore = useLoadingStore();

// Alert store
const alertStore = useAlertStore();

// ⭐ 新增：批次審查 Store
// import { useBatchReviewStore } from '@/stores/batchReview';
// const batchReviewStore = useBatchReviewStore();

// const applyTypeOptions = [
//   { value: 'A', text: 'A-新增', id: 'applyTypeA' },
//   { value: 'U', text: 'U-更新', id: 'applyTypeU' }
// ];

// const historyColumns = [
//   { value: 'procNo', label: '項次' },
//   { value: 'procStatus', label: '流程階段' },
//   { value: 'decideMark', label: '核定註記' },
//   { value: 'procUsr', label: '處理人員' },
//   { value: 'procOu', label: '處理人員組織單位' },
//   { value: 'procDateTime', label: '處理日期時間' },
//   { value: 'exmOpin', label: '意見' }
// ];

const router = useRouter();
const route = useRoute();

const applyNo = computed(() => route.query.applyNo);

const defaultData = {
  applyDate: null, // 申請日期
  applyNo: null, // 申請表單編號
  // branchCode: null, // 分區別id
  // branchCodeName: '', // 分區別中文名稱
  // flowStatus: '', // 目前流程狀態
  // submitBranchCode: '', // 填表人原屬分區別id
  // submitBranchName: '', // 填表人原屬分區別
  approvalDate: '', // 核定日期
  applyerId: '',
  // submitterId: null, // 填表人id
  // submitterName: '', // 填表人
  // submitOuID: null, // 填表人原隸屬單位id
  // submitOuName: '', // 填表人原隸屬單位
  applyDesc: '', // 申請原因說明
  accountStartDate: null, // 帳號有效日期(起)
  accountEndDate: null, // 帳號有效日期(迄)
  userId: '',
  userName: '',
  // applicantUserId: '',
  // applicantUserName: '',
  userKind: '',
  userOuId: '',
  // userOuName: '',
  userMgrId: '',
  // userMgrName: '',
  email: '',
  // applyType: null, // 申請類型
  // isPassWordChanged: false,
  isWhiteListMark: false,
  whiteListStartDate: '',
  whiteListEndDate: '',
  auditLevel: '',
  // decideMark: '', // 核定註記
  // isDecisionAuthorized: false, // 授權執行？
  // selfApprovalMark: null, // 是否決行
  exmOpin: '', // 核定說明
  // appliedUsersCount: null,
  // appliedUsers: []
  thisReviewOrder: ''
};

const formData = reactive({ ...defaultData });

// ========= 表單驗證狀態 ========
// const validationErrors = reactive({
//   applyDesc: '',
//   applyerId: '',
//   selfApprovalMark: '',
//   exmOpin: ''
// });

// const validateField = (field) => {
//   switch (field) {
//     case 'selfApprovalMark':
//       if (formData.isDecisionAuthorized) {
//         if (!formData.selfApprovalMark || formData.selfApprovalMark.trim() === '') {
//           validationErrors.selfApprovalMark = '請選擇是否決行！';
//         } else {
//           validationErrors.selfApprovalMark = '';
//         }
//       }
//       break;
//     case 'exmOpin':
//       if (!formData.exmOpin || formData.exmOpin.trim() === '') {
//         validationErrors.exmOpin = '我的意見不可空白';
//       } else {
//         validationErrors.exmOpin = '';
//       }
//       break;
//   }
// };

// const fieldsToValidate = ['selfApprovalMark'];

// const validateForm = () => {
//   fieldsToValidate.forEach((field) => validateField(field));

//   // 只要有任何一個欄位有錯誤訊息就算有錯
//   const firstErrorMsg = Object.values(validationErrors).find((msg) => msg);

//   if (firstErrorMsg) {
//     // 這裡可以用「第一個錯誤」當 alert 訊息
//     alertStore.show(firstErrorMsg, 'warning');
//     return true; // 有錯
//   }

//   return false; // 沒錯
// };

// 顯示是否同意決行跳窗
const showApproveModal = () => {
  if (formData.thisReviewOrder === '61') {
    handleAgree('cancel');
  } else {
    isApprovedModal.value.show();
  }
};

// 處理表單同意
const handleAgree = (str) => {
  const params = {
    applyNo: formData.applyNo,
    decideMark: '1',
    reviewComment: formData.exmOpin,
    selfApprovalMark: '',
    thisReviewOrder: '',
    execBranchCode: '',
    execOuId: '',
    execUserId: str === 'ok' ? authContext.userId : ''
  };

  handleFormSubmit(params);
};

// 處理表單不同意
const handleDisAgree = () => {
  const params = {
    applyNo: formData.applyNo,
    decideMark: '2',
    reviewComment: formData.exmOpin,
    selfApprovalMark: '',
    thisReviewOrder: '',
    execBranchCode: '',
    execOuId: '',
    execUserId: ''
  };

  handleFormSubmit(params);
};

// 處理表單提交
const handleFormSubmit = async (params) => {
  try {
    loadingStore.show();
    const response = await iamnc3030.submit(params);
    if (response.result && response) {
      alertStore.show(
        `${response.data.isFlowClose ? '提交成功，申請已結案' : '提交成功'}
      `,
        'success'
      );

      router.push({ name: 'IAMNC3000S01' });
    } else if (!response.result) {
      alertStore.show(response.message, 'warning');
    }
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alertStore.show(errorMessage, 'danger');
  } finally {
    // buttonLoading.value.cmdSubmit = false;
    loadingStore.hide();
  }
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
  const response = await iamnc3030.getUserAccountApplyFormReviewDetail(applyNo.value);
  if (response.result && response.data && response) {
    initFormData(response.data);
  }
};

// const branchCodeOptions = ref([]);
// const systemOptions = ref([]);
// const ouIdListOptions = ref([]);
const userKindListOptions = ref([]);
const printerGroupOptions = ref([]);
const auditLevelOptions = ref([]); // 批核層級
const mgrIdOptions = ref([]); // 主管代碼
const ouOptions = ref([]); // 隸屬組織單位
const isApprovedModal = ref(null);
const reviewRecords = ref([]);

// const controlDisabled = computed(() => ({
//   cmdQueryFlow: false
// }));

function initFormData(data) {
  const [{ applY_NO, useR_ID, useR_NAME, useR_KIND, oU_ID, printeR_GROUP, useR_EMAIL, mgR_ID }] =
    data.contents.applyUsers;
  const { applyDate, applyDesc, agentUserId, approLevel } = data.header;

  Object.assign(formData, {
    formType: data.formType,
    // applyType: data.applyType,
    applyDate: applyDate,
    applyNo: applY_NO,
    applyerId: agentUserId,
    // applyerName: data.applyerName,
    applyDesc: applyDesc,
    // branchCode: data.submitBranchCode, // 修正：使用 submitBranchCode 而不是 loginBranchCode
    // flowStatus: data.flowOrder,
    // approvalDate: data.approvalDate, // 核定日期
    accountStartDate: data.validSDate, // 帳號有效日期(起)
    accountEndDate: data.validEDate, // 帳號有效日期(迄)
    // applicantUserId: data.userId,
    // applicantUserName: data.userName,
    userId: useR_ID,
    userName: useR_NAME,
    userKind: useR_KIND,
    userOuId: oU_ID,
    // userOuName: data.userOuName,
    userMgrId: mgR_ID,
    // userMgrName: data.userMgrName,
    // isPassWordChanged: data.isPassWordChanged,
    isWhiteListMark: data.isWhiteListMark,
    whiteListStartDate: data.whiteListStartDate,
    whiteListEndDate: data.whiteListEndDate,
    email: useR_EMAIL,

    // submitBranchCode: data.submitBranchCode,
    // submitBranchName: data.submitBranchName,
    // submitterId: data.submitterId,
    // submitterName: data.submitterName,
    // submitOuId: data.submitOuId,
    // submitOuName: data.submitOuName,
    // thisFlowOrder: data.thisReviewOrder, // 添加：審查流程彈窗需要此欄位
    // thisFlowOrderName: data.thisReviewOrderName, // 添加：審查流程彈窗需要此欄位
    thisReviewOrder: data.thisReviewOrder,
    // thisReviewOrderName: data.thisReviewOrderName,
    // thisReviewBranchCode: data.thisReviewBranchCode,
    // thisReviewOrgLevelId: data.thisReviewOrgLevelId,
    // thisReviewOrgName: data.thisReviewOrgName,
    // thisStepNo: data.thisStepNo,
    // nextReviewOrgLevelId: data.nextReviewOrgLevelId,

    // multiUserMark: data.multiUserMark,
    // jointReviewMark: data.jointReviewMark,

    // appliedUsersCount: data.appliedUsersCount,
    // appliedUsers: data.appliedUsers,
    // reviewRecords: data.reviewRecords,
    // isDecisionAuthorized: data.isDecisionAuthorized,
    // decideMark: data.decideMark, // 添加：審查流程彈窗需要此欄位顯示審批狀態
    printerGroup: printeR_GROUP,
    auditLevel: approLevel
  });

  reviewRecords.value = data.records?.filter((item) => !item.decideMark.includes('0')) || [];

  // const ouIdListData = data.ouIdList;
  // if (ouIdListData && Array.isArray(ouIdListData) && ouIdListData.length > 0) {
  //   ouIdListOptions.value = ouIdListData.map((item) => ({
  //     value: item.value,
  //     label: `${item.value} - ${item.label}`
  //   }));
  // }

  const userKindListData = data.contents.userKindList;
  if (userKindListData && Array.isArray(userKindListData) && userKindListData.length > 0) {
    userKindListOptions.value = userKindListData.map((item) => ({
      value: item.value,
      label: `${item.value} - ${item.label}`
    }));
  }

  // const printerGroupListData = data.printerGroupList;
  // if (
  //   printerGroupListData &&
  //   Array.isArray(printerGroupListData) &&
  //   printerGroupListData.length > 0
  // ) {
  //   printerGroupListOptions.value = printerGroupListData.map((item) => ({
  //     value: item.value,
  //     label: `${item.value} - ${item.label}`
  //   }));
  // }

  // const branchCodeListData = data.branchCodeList;
  // if (branchCodeListData && Array.isArray(branchCodeListData) && branchCodeListData.length > 0) {
  //   branchCodeOptions.value = branchCodeListData.map((item) => ({
  //     value: item.value,
  //     label: `${item.value} - ${item.label}`
  //   }));

  //   // 如果 API 沒有返回 submitBranchName，從 branchCodeList 中查找
  //   if (!formData.submitBranchName && formData.submitBranchCode) {
  //     const matchedBranch = branchCodeListData.find(
  //       (item) => item.value === formData.submitBranchCode
  //     );
  //     if (matchedBranch) {
  //       formData.submitBranchName = matchedBranch.label;
  //     }
  //   }

  //   // 如果 API 沒有返回 branchName，從 branchCodeList 中查找
  //   if (!formData.branchName && formData.branchCode) {
  //     const matchedBranch = branchCodeListData.find((item) => item.value === formData.branchCode);
  //     if (matchedBranch) {
  //       formData.branchName = matchedBranch.label;
  //     }
  //   }
  // }

  buttonLoading.value.cmdSubmit = false;
}

// ----- 取得印表機群組清單 -----
const getPrinterGroupList = async () => {
  try {
    const response = await iamnc1050.getPrinterGroupList(authContext.branchCode);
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
const getSupervisorList = async () => {
  const queryParams = {
    branchCode: authContext.branchCode,
    ouId: '',
    approLevel: formData.auditLevel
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

// ----- 取得使用者隸屬單位清單 -----
const getUserOrganization = async () => {
  console.log('========================================');
  console.log('🔍 [getUserOrganization] 取得使用者隸屬單位清單');
  console.log('========================================');
  console.log('branchCode:', authContext.branchCode);
  console.log('觸發時間:', new Date().toISOString());

  loadingStore.show('載入使用者隸屬組織單位清單中，請稍候');
  try {
    const response = await iamnc1050.getUserOuidList(authContext.branchCode);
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

  return true;
};

// ========= 事件 ========
// const submit = async (decideMark) => {
//   buttonLoading.value.cmdSubmit = true;
//   // 表單欄位驗證
//   const existError = validateForm();

//   if (existError) {
//     buttonLoading.value.cmdSubmit = false;
//     return;
//   }

//   try {
//     loadingStore.show();
//     formData.decideMark = decideMark;

//     const params = {
//       applyNo: formData.applyNo,
//       decideMark: formData.decideMark,
//       reviewComment: formData.exmOpin,
//       selfApprovalMark: formData.selfApprovalMark,
//       thisReviewOrder: formData.thisReviewOrder
//     };

//     const response = await iamnc3030.submit(params);
//     if (response.result && response) {
//       // 成功後清空特定快取（保留登入資訊）
//       // 清除系統相關快取
//       sessionStorage.removeItem('systemOptions');
//       sessionStorage.removeItem('branchCodeOptions');
//       sessionStorage.removeItem('roleOptions');
//       sessionStorage.removeItem('ouOptions');

//       if (response.data.isFlowClose) {
//         // 已結案，帶完整資料到 IAMNC2020S01
//         // searchStore.setSelectedItem({
//         //   ...formData,
//         //   isFlowClose: response.data.isFlowClose,
//         //   isFromListPage: false
//         // });

//         // router.push({
//         //   name: 'IAMNC2040S01'
//         // });
//         // alert.show('結案成功');
//         // router.push({ name: 'IAMNC3000S01' });

//         // ⭐ 新增：批次模式處理
//         if (batchReviewStore.isBatchMode) {
//           handleBatchNext();
//         } else {
//           // 單一審查：返回列表
//           alertStore.show('結案成功');
//           router.push({ name: 'IAMNC3000S01' });
//         }
//       } else {
//         // 未結案, 回到列表頁
//         // alert.show('審查成功');
//         // router.push({ name: 'IAMNC3000S01' });
//         if (batchReviewStore.isBatchMode) {
//           handleBatchNext();
//         } else {
//           // 單一審查：返回列表
//           alertStore.show('審查成功');
//           router.push({ name: 'IAMNC3000S01' });
//         }
//       }
//     } else {
//       alertStore.show(response.message || '提交失敗', 'danger');
//     }
//   } catch (error) {
//     const errorMessage = getErrorMessage(error, '提交時發生錯誤');
//     alertStore.show(errorMessage, 'danger');
//   } finally {
//     buttonLoading.value.cmdSubmit = false;
//     loadingStore.hide();
//   }
// };

// ⭐ 新增：處理批次審查的下一筆
// const handleBatchNext = () => {
//   const nextApplyNo = batchReviewStore.completeCurrentAndNext();

//   if (!nextApplyNo) {
//     // 已經是最後一筆，結束批次審查
//     alert.show('批次審查已完成！');
//     router.push({ name: 'IAMNC3000S01' });
//     return;
//   }

//   // 取得下一筆的路由名稱
//   const nextRouteName = batchReviewStore.getRouteNameByApplyNo(nextApplyNo);

//   // 跳轉到下一筆
//   router.push({
//     name: nextRouteName,
//     query: {
//       applyNo: nextApplyNo,
//       batch: 'true'
//     }
//   });
// };

// 回前畫面
const cmdBack = () => {
  router.push({ name: 'IAMNC3000S01' });
  // if (batchReviewStore.isBatchMode) {
  //   if (confirm('確定要取消批次審查嗎？')) {
  //     batchReviewStore.endBatchReview();
  //     router.push({ name: 'IAMNC3000S01' });
  //   }
  // } else {
  //   window.history.back();
  // }
};

// const cmdBack = () => {
//   window.history.back();
// };

// ========= 審查流程狀態彈窗 ========
// const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);
// const isFlowModalVisible = ref(false);
// const handleQueryFlow = async () => {
//   buttonLoading.value.cmdQueryFlow = true;
//   try {
//     if (formData.applyNo) {
//       await queryReviewFlow();
//       isFlowModalVisible.value = true;
//     } else {
//       alertStore.show('申請編號不存在', 'warning');
//     }
//   } catch (error) {
//     const errorMessage = getErrorMessage(error, '查詢審查流程失敗');
//     alertStore.show(errorMessage, 'danger');
//   } finally {
//     buttonLoading.value.cmdQueryFlow = false;
//   }
// };

// ========= 離開 ========
const resetState = () => {
  // 還原 formData
  Object.assign(formData, { ...defaultData });

  // 還原驗證錯誤
  // Object.assign(validationErrors, {
  //   applyerId: '',
  //   applyerName: ''
  // });

  // 清掉下拉 / 系統清單
  // branchCodeOptions.value = [];
  // systemOptions.value = [];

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
  auditLevelOptions.value = [
    { value: '70', label: '70 - 承辦' },
    { value: '60', label: '60 - 承辦' },
    { value: '61', label: '61 - 視察' },
    { value: '51', label: '51 - 科長' },
    { value: '41', label: '41 - 專委,高分,副組長' },
    { value: '31', label: '31 - 組長' }
  ];

  try {
    loadingStore.show();

    // 取得主管代碼清單
    getSupervisorList();

    // 取得隸屬組織單位
    getUserOrganization();

    await loadDetail();

    // 取得印表機群組清單
    await getPrinterGroupList(authContext.branchCode);
  } catch (error) {
    const errorMessage = getErrorMessage(error, '提交時發生錯誤');
    alertStore.show(errorMessage, 'danger');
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
</style>
