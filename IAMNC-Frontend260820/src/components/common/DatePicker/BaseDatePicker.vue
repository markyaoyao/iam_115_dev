<template>
  <div :class="{ default_date_single: sendIsDefaultSingle }">
    <input
      :id="sendDatepickerId"
      type="text"
      class="datepicker"
      :value="sendGetCurrentDate"
      @change="sendGetDate"
      @click="sendDatepickerDate"
    >
  </div>
</template>

<script setup>
const props = defineProps({
  sendDatepickerId: { type: String },
  sendIsDefaultSingle: { type: Boolean },
  sendDate: { type: String },
  sendGetCurrentDate: { type: String }
});

const emits = defineEmits(['sendGetDate', 'sendDatepickerDate']);
const sendGetDate = () => {
  emits('sendGetDate');
};
const sendDatepickerDate = () => {
  emits('sendDatepickerDate');
};
</script>
