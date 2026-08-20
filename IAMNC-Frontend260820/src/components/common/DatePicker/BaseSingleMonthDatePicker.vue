<template>
  <div class="date_item">
    <input
      :id="datepickerId"
      type="text"
      class="datepicker"
      :value="getCurrentMonth"
      @change="sendGetStartDate"
      @click="sendDatepickerStartDate"
      @blur="sendValidateEndDate"
    >
  </div>
</template>

<script setup>
import { ref, onMounted, watchEffect, computed } from 'vue';
const props = defineProps({
  datepickerId: { type: String }
});
const currentMonth = ref('');

// 如果小於10補零
const setZero = value => {
  if (value < 10) {value = `0${value}`;}
  return value;
};
const getCurrentMonth = computed(() => {
  if (currentMonth.value !== '') {
    return currentMonth.value;
  }

  const currentMonth = setZero(new Date().getMonth() + 1);
  return setZero(new Date().getMonth() + 1);
});

const datepickerCaseStartDate = () => {
  $(`#${datepickerId}`)
    .datepicker(zhTWQuery)
    .on('changeDate', e => {
      selectCaseTwStartDate.value = e.currentTarget.value;
      caseStartDate.value =
        `${e.date.getFullYear() 
        }-${ 
          setZero(e.date.getMonth() + 1) 
        }-${ 
          setZero(e.date.getDate())}`;
    });
};
</script>
