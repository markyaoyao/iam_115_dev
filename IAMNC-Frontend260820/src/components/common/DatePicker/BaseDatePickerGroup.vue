<template>
  <div class="date_item">
    <div
      class="date_item"
      :class="{ default_date_single: sendIsDefaultSingle }"
    >
      <input
        :id="datepickerId"
        type="text"
        class="datepicker"
        :value="getCurrentDate"
        @change="getCaseDate"
        @click="datepickerDate"
        @keyup.enter="getCaseDate"
      >
    </div>
  </div>
  <!-- <div class="hour_input">
        <input type="text" :class="{ 'hour': true }" :id="hourId" :value="hour" class="picker time_picker" />
    </div>
    <div class="time_input">
        <input type="text" :class="{ 'minute': true }" :id="minuteId" :value="minute"
            class="picker time_picker" />
    </div>
    <div class="second_input">
        <input type="text" :class="{ 'second': true }" :id="secondId" :value="second"
            class="picker time_picker" />
    </div> -->
  <a
    class="btn btn_confirm"
    @click="sendConfirm"
  >{{ subject }}</a>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
const props = defineProps({
  datepickerId: { type: String },
  sendIsDefaultSingle: { type: Boolean },
  sendGetCurrentDate: { type: String },
  sendHourId: { type: String },
  sendHour: { type: String },
  sendMinuteId: { type: String },
  sendMinute: { type: String },
  sendSecondId: { type: String },
  sendSecond: { type: String }
});
const subject = ref('開始時間');
const datepickerId = ref('datepickerId');
const selectDate = ref('');
// 共用當前時間
const getCurrentDate = computed(() => {
  if (selectDate.value !== '') {
    return selectDate.value;
  }
  const currentYear = new Date().getFullYear() - 1911;
  let currentMonth = new Date().getMonth() + 1;
  let currentDate = new Date().getDate();
  if (new Date().getMonth() + 1 < 10) {
    currentMonth = `0${new Date().getMonth() + 1}`;
  }
  if (new Date().getDate() < 9) {
    currentDate = `0${new Date().getDate()}`;
  }
  return `${currentYear}-${currentMonth}-${currentDate}`;
});

const zhTWQuery = {
  language: 'zh-TW',
  maxViewModel: 1,
  autoclose: true
};
const datepickerDate = () => {
  $(`#${datepickerId.value}`)
    .datepicker(zhTWQuery)
    .on('changeDate', e => {
      console.log('69', e);
      selectDate.value = e.currentTarget.value;
      console.log('selectDate.value', selectDate.value);
    });
};
const abc = computed(() => {
  return $(`#${datepickerId.value}`).val();
});
const emits = defineEmits(['sendGetDate', 'sendDatepickerDate', 'confirm']);

const sendGetDate = () => {
  emits('sendGetDate');
};

const sendDatepickerDate = () => {
  emits('sendDatepickerDate');
};

const confirm = () => {
  console.log('確認');
  emits('confirm');
};

onMounted(async () => {
  console.log(abc.value);
});
</script>
