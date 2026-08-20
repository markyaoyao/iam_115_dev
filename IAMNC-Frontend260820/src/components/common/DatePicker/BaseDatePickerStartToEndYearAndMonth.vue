<template>
  <div class="start_end_year_month_group">
    <label
      class="col-sm-1 col-form-label"
      for="pleaseSelect"
    >{{ sendLabel }}</label>
    <!--年-->
    <div class="date_item year_input">
      <input
        :id="sendDatepickerStartYearId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwYearDate"
        @change="sendGetStartTwYear"
      >
    </div>
    <div class="year">
      年
    </div>
    <!--月-->
    <div class="date_item month_input">
      <input
        :id="sendDatepickerStartMonthId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwMonthDate"
        @change="sendGetStartTwMonth"
      >
    </div>
    <div class="year">
      月
    </div>
    <div class="symbol">
      ~
    </div>
    <!--年-->
    <div class="date_item year_input">
      <input
        :id="sendDatepickerEndYearId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwYearDate"
        @change="sendGetEndTwYear"
      >
    </div>
    <div class="year">
      年
    </div>
    <!--月-->
    <div class="date_item month_input">
      <input
        :id="sendDatepickerEndMonthId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentTwMonthDate"
        @change="sendGetEndTwMonth"
      >
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  sendLabel: { type: String },
  sendDatepickerStartYearId: { type: String },
  sendGetCurrentTwYearDate: { type: String },
  sendDatepickerStartMonthId: { type: String },
  sendGetCurrentTwMonthDate: { type: String },
  sendDatepickerEndYearId: { type: String },
  sendGetCurrentTwYearDate: { type: String },
  sendDatepickerEndMonthId: { type: String },
  sendGetCurrentTwMonthDate: { type: String }
});

const emits = defineEmits([
  'sendGetStartTwYear',
  'sendGetStartTwMonth',
  'sendGetEndTwYear',
  'sendGetEndTwMonth'
]);
const sendGetStartTwYear = () => {
  emits('sendGetStartTwYear');
};
const sendGetStartTwMonth = () => {
  emits('sendGetStartTwMonth');
};
const sendGetEndTwYear = () => {
  emits('sendGetEndTwYear');
};

const sendGetEndTwMonth = () => {
  emits('sendGetEndTwMonth');
};
</script>
