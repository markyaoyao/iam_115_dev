<template>
  <div class="w-75 mx-auto d-block pb-2">
    <table class="table align-middle fs-6">
      <tbody>
        <tr>
          <th class="text-end">申請表單類別</th>
          <td colspan="3">單位自訂角色申請單</td>
        </tr>
        <tr>
          <th rowspan="6" class="text-end align-top">申請內容</th>
          <th class="w-25">申請內容日期</th>
          <td colspan="2">
            {{ displayFormData.applyDate }}
          </td>
        </tr>
        <tr>
          <th>申請人(填表人)</th>
          <td>{{ displayFormData.submitter }}</td>
        </tr>
        <tr>
          <th>申請單位</th>
          <td>{{ displayFormData.submitOrg }}</td>
        </tr>
        <tr>
          <th>系統別</th>
          <td>{{ displayFormData.system }}</td>
        </tr>
        <tr>
          <th>申請類別</th>
          <td colspan="3">
            <span v-if="displayFormData.applyType == 'A'" class="fs-6">A - 新增權限</span>
            <span v-else>D - 移除權限</span>
          </td>
        </tr>
        <tr>
          <th>用途說明</th>
          <td colspan="3">
            {{ displayFormData.applyDesc }}
          </td>
        </tr>
        <tr>
          <th rowspan="3" class="text-end align-top">
            <span v-if="displayFormData.thisFlowOrder === 'Z'">
              <i
                v-if="displayFormData.decideMark === '1'"
                class="bi bi-check-circle-fill text-success ms-1"
              />
              <i
                v-else-if="displayFormData.decideMark === '2' || displayFormData.decideMark === '3'"
                class="bi bi-x-circle-fill text-danger ms-1"
              />
            </span>
            <span v-else>
              <i class="bi bi-clock-history text-primary ms-1" />
            </span>
            申請狀態
          </th>
          <th>單號</th>
          <td colspan="3">
            {{ displayFormData.applyNo }}
          </td>
        </tr>
        <tr>
          <th>目前流程狀態</th>
          <td>
            <span class="fs-6"
              >{{ displayFormData.thisFlowOrder }}-{{ displayFormData.thisFlowOrderName }}</span
            >
          </td>
        </tr>
      </tbody>
    </table>
  </div>
  <ReviewFlow :steps="processedReviewFlowStep" />
  <div class="px-5 pt-2 w-100 mx-auto d-block">
    <table class="table table-bordered align-middle fs-6">
      <thead>
        <tr>
          <th>項次</th>
          <th>流程階段</th>
          <th>處理人員</th>
          <th>處理人員組織單位</th>
          <th>處理日期</th>
          <th>意見</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(step, index) in filteredReviewFlowStep" :key="step.reviewOrder">
          <td>{{ index + 1 }}</td>
          <td>
            <a
              role="button"
              data-bs-toggle="collapse"
              data-bs-target="#collapseExample"
              aria-expanded="false"
              aria-controls="collapseExample"
              v-if="step.reviewOrder === 'AX'"
            >
              {{ step.reviewOrder }}-{{ step.reviewOrderName }}
            </a>
            <span v-else> {{ step.reviewOrder }}-{{ step.reviewOrderName }} </span>
          </td>
          <td>{{ step.reviewerId }}-{{ step.reviewerName }}</td>
          <td>{{ step.reviewOuId }}-{{ step.reviewOuName }}</td>
          <td>{{ step.addTime }}</td>
          <td>{{ step.reviewComment }}</td>
        </tr>
      </tbody>
    </table>
    <div class="collapse" id="collapseExample">
      <div class="card card-body">
        <table class="table table-bordered align-middle fs-6">
          <thead>
            <tr>
              <th style="width: 5%">項次</th>
              <th style="width: 18%">會審主管</th>
              <th style="width: 30%">會審主管組織單位</th>
              <th style="width: 10%">審查日期</th>
              <th style="width: 10%">核定註記</th>
              <th style="width: 42%">意見</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(step, index) in jonintReviewListComputed" :key="step.ReviewMgrId">
              <td>{{ index + 1 }}</td>
              <td>
                {{ step.ReviewMgrId || step.reviewMgrId }}-{{
                  step.ReviewMgrName || step.reviewMgrName
                }}
              </td>
              <td>
                {{ step.ReviewOuId || step.reviewOuId }}-{{
                  step.ReviewOuName || step.reviewOuName
                }}
              </td>
              <td>{{ step.ReviewDate || step.reviewDate }}</td>
              <td>{{ decideMarkText(step.DecideMark || step.decideMark) }}</td>
              <td>{{ step.ReviewComment || step.reviewComment }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import ReviewFlow from '@/components/common/ReviewFlow/AuditStepper.vue';

const props = defineProps({
  // 原始表單資料
  formData: {
    type: Object,
    required: true
  },
  // 審核流程步驟（原始資料）
  reviewFlowStep: {
    type: Array,
    default: () => []
  },
  // 系統選項列表（用於轉換 systemId 為 label）
  systemOptions: {
    type: Array,
    default: () => []
  },
  // 會審主管列表（直接傳遞，避免從 formData 取得產生警告）
  jonintReviewList: {
    type: Array,
    default: () => []
  }
});

// 格式化後的表單資料（用於顯示）
const displayFormData = computed(() => {
  const data = props.formData;

  // 從 systemOptions 中找出對應的 label
  const systemOption = props.systemOptions.find((opt) => opt.value === data.systemId);

  return {
    applyNo: data.applyNo,
    applyDate: data.applyDate,
    submitter: `${data.submitterId} - ${data.submitterName}`,
    submitOrg: `${data.submitOuId} - ${data.submitOuName}`,
    system: systemOption ? systemOption.label : data.systemId,
    applyType: data.applyType,
    applyDesc: data.applyDesc,
    thisFlowOrder: data.thisFlowOrder,
    thisFlowOrderName: data.thisFlowOrderName,
    decideMark: data.decideMark
  };
});

// 處理審核流程步驟，根據 decideMark 設置 Z 節點的狀態
const processedReviewFlowStep = computed(() => {
  if (!props.reviewFlowStep || props.reviewFlowStep.length === 0) return [];

  const steps = [...props.reviewFlowStep];

  // 如果目前流程狀態為 Z，根據 decideMark 設置 Z 節點的狀態
  if (props.formData?.thisFlowOrder === 'Z') {
    const zNode = steps.find((step) => step.reviewOrder === 'Z');
    if (zNode) {
      if (props.formData.decideMark === '1') {
        zNode.status = 'approved';
      } else if (props.formData.decideMark === '2' || props.formData.decideMark === '3') {
        zNode.status = 'rejected';
      }
    }
  }

  return steps;
});

// 過濾掉虛擬節點：開始(0) 和 結束(Z)，並且只顯示已審核的步驟（有處理時間的步驟）
const filteredReviewFlowStep = computed(() => {
  return processedReviewFlowStep.value.filter(
    (step) => step.reviewOrder !== '0' && step.reviewOrder !== 'Z' && step.addTime
  );
});

const jonintReviewListComputed = computed(() => {
  // 優先使用傳入的 prop
  if (props.jonintReviewList && props.jonintReviewList.length > 0) {
    return props.jonintReviewList;
  }

  // 否則從 formData 中取得
  const jonintReview = props.formData?.jonintReviewList ?? [];
  const jonintReviewOrder = props.formData?.jonintReviewOrderList ?? [];

  if (jonintReview.length !== 0) {
    return jonintReview;
  } else if (jonintReviewOrder.length !== 0) {
    return jonintReviewOrder;
  }

  return [];
});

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
</script>
