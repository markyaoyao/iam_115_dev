<template>
  <div class="date_item">
    <div
      class="date_item"
      :class="{ default_date_single: sendIsDefaultSingle }"
    >
      <input
        :id="sendDatepickerId"
        type="text"
        class="datepicker"
        :value="sendGetCurrentDate"
        @change="sendGetDate"
        @click="sendDatepickerDate"
      >
    </div>
  </div>
  <div class="hour_input">
    <input
      :id="sendHourId"
      type="text"
      :class="{ hour: true }"
      :value="sendHour"
      class="picker time_picker"
    >
  </div>
  <div class="time_input">
    <input
      :id="sendMinuteId"
      type="text"
      :class="{ minute: true }"
      :value="sendMinute"
      class="picker time_picker"
    >
  </div>
  <div class="second_input">
    <input
      :id="sendSecondId"
      type="text"
      :class="{ second: true }"
      :value="sendSecond"
      class="picker time_picker"
    >
  </div>
  <a
    class="btn btn_confirm"
    @click="sendConfirm"
  >{{ sendGroupSubject }}</a>
</template>

<script setup>
const props = defineProps({
  sendGroupSubject: { type: String },
  sendDatepickerId: { type: String },
  sendIsDefaultSingle: { type: Boolean },
  sendGetCurrentDate: { type: String },
  sendHourId: { type: String },
  sendHour: { type: String },
  sendMinuteId: { type: String },
  sendMinute: { type: String },
  sendSecondId: { type: String },
  sendSecond: { type: String }
});
const emits = defineEmits(['sendGetDate', 'sendDatepickerDate', 'sendConfirm']);

const sendGetDate = () => {
  emits('sendGetDate');
};

const sendDatepickerDate = () => {
  emits('sendDatepickerDate');
};

const sendConfirm = () => {
  emits('sendConfirm');
};
</script>
