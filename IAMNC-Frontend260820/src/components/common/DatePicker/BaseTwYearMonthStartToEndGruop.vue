<template>
  <div
    :id="sendDatepickerGroupId"
    class="year_month_group"
  >
    <div class="year_input">
      <input
        :id="sendDatepickerGroup.startYearId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwStartYear"
        @change="sendGetTwStartYear"
      >
    </div>
    <div class="month_input">
      <input
        :id="sendDatepickerGroup.startMonthId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentStartMonth"
        @change="sendGetStartMonth"
      >
    </div>
    <span class="symbol">~</span>
    <div class="year_input">
      <input
        :id="sendDatepickerGroup.endYearId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwEndYear"
        @change="sendGetTwEndYear"
      >
    </div>
    <div class="month_input">
      <input
        :id="sendDatepickerGroup.endMonthId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentEndMonth"
        @change="sendGetEndMonth"
      >
    </div>
  </div>
  <div class="error_message">
    {{ sendErrorDatepickerYearAndMonthMessage }}
  </div>
</template>

<script setup>
const props = defineProps({
  sendDatepickerGroupId: { type: String },
  sendDatepickerGroup: { type: Object },
  sendErrorDatepickerYearAndMonthMessage: { type: String },
  sendGetCurrentTwStartYear: { type: Number },
  sendGetCurrentTwEndYear: { type: Number },
  sendGetCurrentStartMonth: { type: Number },
  sendGetCurrentEndMonth: { type: Number }
});

const emits = defineEmits([
  'sendGetTwStartYear',
  'sendGetStartMonth',
  'sendGetTwEndYear',
  'sendGetEndMonth'
]);
const sendGetTwStartYear = () => {
  emits('sendGetTwStartYear');
};
const sendGetStartMonth = () => {
  emits('sendGetStartMonth');
};
const sendGetTwEndYear = () => {
  emits('sendGetTwEndYear');
};
const sendGetEndMonth = () => {
  emits('sendGetEndMonth');
};
</script>

<style lang="css" scoped>
.year_month_group {
  display: flex;
}
.year_month_group .year_input,
.year_month_group .month_input,
.symbol {
  display: flex;
}
</style>
