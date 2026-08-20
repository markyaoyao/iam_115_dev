<template>
  <div class="base_group_data">
    <div class="date_group">
      <div class="date_signle">
        <div class="date_item">
          <div
            class="date_item"
            :class="{ default_date_single: true }"
          >
            <input
              :id="dateId"
              type="text"
              class="datepicker"
              :value="getCurrentDate"
              :disabled="isDisabled"
              @keyup.enter="getDate"
              @change="getDate"
              @click.prevent="datepickerDate"
            >
          </div>
        </div>
      </div>
      <div
        class="all_time"
        :class="{ disabled: isDisabled }"
      >
        <div class="date_item_signle">
          <div
            class="input"
            :class="{ error_input: isShowError }"
          >
            <label :for="'hour'" />
            <input
              :id="dateId + 'hour'"
              v-model="hour"
              type="number"
              :value="hour"
              class="hour"
              :disabled="isDisabled"
              @blur="validateHour"
            >
          </div>
        </div>

        <div class="date_item_signle">
          <div
            class="input"
            :class="{ error_input: isShowErrorMinute }"
          >
            <label :for="'minute'" />
            <input
              :id="dateId + 'minute'"
              v-model="minute"
              type="number"
              :value="minute"
              class="minute"
              :disabled="isDisabled"
              @blur="validateMinute"
            >
          </div>
        </div>

        <div class="date_item_signle">
          <div
            class="input"
            :class="{ error_input: isShowErrorSecond }"
          >
            <label :for="'second'" />
            <input
              :id="dateId + 'second'"
              v-model="second"
              type="number"
              :value="second"
              class="second"
              :disabled="isDisabled"
              @blur="validateSecond"
            >
          </div>
        </div>
      </div>
      <!-- <a class="btn btn_confirm" @click.prevent="confirm">開始時間</a> -->
    </div>

    <div class="error_area">
      <div
        v-show="isShowMessage"
        class="error_message"
        :style="{ marginLeft: marginLeft }"
      >
        {{ warnInfo.message }}
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { setZero } from '../../../helpers/format';
import { dateFomat, fomatTwYear, fomatMonth, fomatDate, zhTWQuery } from '../../../helpers/date';
const props = defineProps({
  dateId: { type: String },
  marginLeft: { type: String },
  isDisabled: { type: Boolean }
});
const selectDate = ref('');
const emits = defineEmits(['datepickerDate']);

const getDate = () => {
  return selectDate.value;
};

// 參數
// let zhTWQuery = {
//   language: 'zh-TW',
//   maxViewModel: 1,
//   autoclose: true,
// }

const dateSelect = ref(dateFomat(new Date()));

const datepickerDate = () => {
  $(`#${props.dateId}`)
    .datepicker(zhTWQuery)
    .on('changeDate', e => {
      dateSelect.value = dateFomat(e.date);
      // 這裡是顯示
      selectDate.value = e.currentTarget.value;
    });
  $(`#${props.dateId}`)
    .datepicker(zhTWQuery)
    .keyup('changeDate', e => {
      console.log('e', e);
      if (e.currentTarget.value.length === 7) {
        console.log('7', e.currentTarget.value);
        const test = e.currentTarget.value.toString();
        const year = test.substring(0, 3);
        const month = test.substring(3, 5);
        const date = test.substring(5, 7);
        // 這裡是顯示
        selectDate.value = `${year}/${month}/${date}`;
      }
    });
};

const getCurrentDate = computed(() => {
  if (selectDate.value !== '') {
    return selectDate.value;
  }
  dateSelect.value = dateFomat(new Date());
  const currentYear = fomatTwYear(new Date());
  const currentMonth = fomatMonth(new Date());
  const currentDate = fomatDate(new Date());

  // 這裡是一開始的顯示
  return `${currentYear}/${currentMonth}/${currentDate}`;
});

const hour = ref(setZero(new Date().getHours()));
const minute = ref(setZero(new Date().getMinutes()));
const isShowMessage = ref(false);
const isShowError = ref(false);
const warnInfo = ref({
  effect: '',
  message: ''
});
const validateHour = () => {
  if (hour.value === null || hour.value === '' || hour.value === undefined) {
    hour.value = null;
  } else if (hour.value > 23) {
    isShowMessage.value = true;
    isShowError.value = true;
    warnInfo.value.effect = 'warn';
    warnInfo.value.message = '時間輸入錯誤 !';
    marginLeft.value = '55%';
    hour.value = null;
    return true;
  } else if (hour.value < 0) {
    isShowMessage.value = true;
    isShowError.value = true;
    warnInfo.value.effect = 'warn';
    warnInfo.value.message = '時間輸入不能負值 !';
    marginLeft.value = '53%';
    hour.value = null;
    return true;
  } else {
    isShowError.value = false;
    warnInfo.value.message = '';
    return false;
  }
};

const isShowErrorMinute = ref(false);
const marginLeft = ref('');
const validateMinute = () => {
  if (minute.value === null || minute.value === '' || minute.value === undefined) {
    isShowMessage.value = true;
    minute.value = null;
  } else if (minute.value > 59) {
    isShowMessage.value = true;
    isShowErrorMinute.value = true;
    warnInfo.value.message = '時間輸入錯誤 !';
    marginLeft.value = '72%';
    minute.value = null;
    return true;
  } else if (minute.value < 0) {
    isShowMessage.value = true;
    isShowErrorMinute.value = true;
    warnInfo.value.message = '時間輸入不能負值 !';
    marginLeft.value = '70%';
    minute.value = null;
  } else {
    isShowErrorMinute.value = false;
    warnInfo.value.message = '';
    return false;
  }
};
// 秒
const isShowErrorSecond = ref(false);
const second = ref(setZero(new Date().getSeconds()));
const validateSecond = () => {
  if (second.value === null || second.value === '' || second.value === undefined) {
    isShowMessage.value = true;
    second.value = null;
  } else if (second.value > 59) {
    isShowMessage.value = true;
    isShowErrorSecond.value = true;
    warnInfo.value.message = '時間輸入錯誤 !';
    marginLeft.value = '72%';
    minute.value = null;
    return true;
  } else if (minute.value < 0) {
    isShowMessage.value = true;
    isShowErrorSecond.value = true;
    warnInfo.value.message = '時間輸入不能負值 !';
    marginLeft.value = '70%';
    minute.value = null;
  } else {
    isShowErrorSecond.value = false;
    warnInfo.value.message = '';
    return false;
  }
};

const confirm = () => {
  const confirmTime =
    `${dateSelect.value 
    }T${ 
      setZero(hour.value) 
    }:${ 
      setZero(minute.value) 
    }:${ 
      setZero(second.value)}`;
  emits('confirm', confirmTime);
};

onMounted(() => {
  datepickerDate();
});
</script>

<style lang="scss" scoped>
.base_group_data {
  display: flex;
}
.date_group {
  display: flex;
  width: 100%;
  flex-wrap: wrap;
  .date_signle {
    display: flex;
    margin-left: 10px;
    &:first-child {
      width: 50%;
    }
    // &:not(:first-child) {
    //   width: 16%;
    // }
    // &:nth-child(3) {
    //   position: relative;
    //   &:after {
    //     position: absolute;
    //     content: '：';
    //     left: -20px;
    //     top: 2px;
    //     font-size: 22px;
    //   }
    // }
    .input {
      width: 100%;
      position: relative;
      overflow: hidden;
      background-color: white;
      border: 1px solid #ddd;
      border-radius: 0.375rem;
      height: 39.2px;
      line-height: 39.2px;
      display: flex;
      position: relative;
      z-index: 1;
      &.error_input {
        border: 1px solid #ff0000;
      }
      input {
        border-color: transparent;
        width: 100%;
        &:disabled {
          background-color: #e9ecef;
          opacity: 1;
        }
        &:focus-visible {
          outline: #198754 auto 1px;
        }
      }
      label {
        position: absolute;
        width: 0;
      }
    }
  }
  .all_time {
    display: flex;
    width: 46.5%;
    border-radius: 0.375rem;
    .date_item_signle {
      display: flex;
      margin-left: 5px;
      width: 32%;
      border-radius: 0.375rem;
      .input {
        width: 100%;
        position: relative;
        display: flex;
        position: relative;
        z-index: 1;
        input {
          line-height: 38px;
          border: 2px solid #e9ecef;
          width: 100%;
          border-radius: 0.375rem;
        }
        label {
          display: none;
        }
      }
    }
    &:disabled {
      background-color: #e9ecef;
      opacity: 1;
    }
  }
  .all_time.disabled {
    background-color: #e9ecef;
  }
}

.error_area {
  display: flex;
}

@media screen and (width<=1260px) {
  .date_group .date_signle {
    &:first-child {
      width: 40%;
    }
  }
}
@media screen and (width<=1220px) {
  .date_group .date_signle {
    &:first-child {
      width: 100%;
    }
  }
}
</style>
