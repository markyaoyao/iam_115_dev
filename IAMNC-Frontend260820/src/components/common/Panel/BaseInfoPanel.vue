<template>
  <!-- XX建立資訊 -->
  <BaseCol :span="24">
    <div class="responsive-form single-column">
      <div
        style="
          display: flex;
          align-items: center;
          padding: 0 0.5rem;
          gap: 0.5rem;
          color: #00848c;
          font-weight: 600;
          font-size: 1rem;
          justify-content: center;
        "
      >
        <i class="bi bi-info-circle-fill" />
        <span>表單{{ formType === 'audit' ? '審核' : '建立' }}資訊</span>
        <div style="border-bottom: 1px solid #00848c; width: 80%"></div>
      </div>
    </div>
  </BaseCol>
  <BaseCol :span="24" v-if="formType !== 'audit'">
    <div class="responsive-form double-column">
      <div class="form-pair">
        <label class="pair-label" for="applyDate"
          >{{ formType === 'audit' ? '審核' : '申請' }}日期</label
        >
        <label class="" for="applyDate">{{ formData.applyDate }}</label>
      </div>
      <div class="form-pair">
        <label class="pair-label" for="submitterId"
          >{{ formType === 'audit' ? '審核' : '申請' }}人員</label
        >
        <div class="inline-flex-group">
          <label for="">{{ formData.submitterId }}-{{ formData.submitterName }}</label>
        </div>
      </div>
    </div>
  </BaseCol>
  <BaseCol :span="24" v-else>
    <div
      class="responsive-form"
      :class="formType === 'audit' ? 'triple-column' : 'double-column'"
      v-for="record in reviewRecords"
    >
      <div class="form-pair">
        <label class="pair-label" for="applyDate"
          >{{ formType === 'audit' ? '審核' : '申請' }}日期{{record.stepNo - 1}}</label
        >
        <label for="applyDate">{{ record.applyDate }}</label>
      </div>
      <div class="form-pair">
        <label class="pair-label" for="submitterId"
          >{{ formType === 'audit' ? '審核' : '申請' }}人員{{record.stepNo - 1}}</label
        >
        <div class="inline-flex-group">
          <label>{{ record.reviewUserId }}</label>
        </div>
      </div>
      <div class="form-pair" v-show="record.reviewComment">
        <label class="pair-label" for="reviewComment"
          >{{ formType === 'audit' ? '審核' : '申請' }}意見{{record.stepNo - 1}}</label
        >
        <label for="reviewComment">{{ record.reviewComment }}</label>
      </div>
    </div>
  </BaseCol>
</template>

<script setup>
defineProps({
  formData: {
    type: Object,
    required: true
  },
  formType: {
    type: String,
    required: false,
    default: ''
  },
  reviewRecords: {
    type: Array,
    required: false,
    default: () => []
  }
});
</script>
