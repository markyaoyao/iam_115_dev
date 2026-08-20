<template>
  <label
    :id="sendDatePickerYearId"
    class="col-sm-2 col-form-label"
    :for="sendDateInputId"
  >
    {{ sendSubject }}</label>
  <div class="year_date_item year_input">
    <input
      :id="sendDateInputId"
      type="text"
      class="datepicker"
      :value="sendGetCurrentTwYearDate"
      @change="sendGetTwYear"
    >
  </div>
</template>

<script setup>
const props = defineProps({
  sendSubject: { type: String },
  sendDatePickerYearId: { type: String },
  sendDateInputId: { type: String },
  sendGetCurrentTwYearDate: { type: String }
});
const emits = defineEmits(['sendGetTwYear']);

const sendGetTwYear = () => {
  emits('sendGetTwYear');
};
</script>
