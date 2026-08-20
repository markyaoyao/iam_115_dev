<template>
  <div class="date_same_year_months_group">
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="yearStartId"
            type="text"
            class="datepicker"
            :value="getCurrentYear"
            @keyup.enter="getStartYear"
            @change="getStartYear"
            @click.prevent="datepickerStartYear"
          >
        </div>
      </div>
    </div>
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="monthStartId"
            type="text"
            class="datepicker"
            :value="getCurrentMonth"
            @keyup.enter="getStartMonth"
            @change="getStartMonth"
            @click.prevent="datepickerStartMonth"
          >
        </div>
        <div
          v-show="errorMessage"
          class="error color-red"
        >
          {{ errorMessage }}
        </div>
      </div>
    </div>
    <div class="symbol">
      ~
    </div>
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="monthEndId"
            type="text"
            class="datepicker"
            :value="getCurrentMonth"
            @keyup.enter="getEndMonth"
            @change="getEndMonth"
            @click.prevent="datepickerEndMonth"
          >
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

const props = defineProps({
  yearStartId: { type: String },
  monthStartId: { type: String },
  monthEndId: { type: String }
});
const year = ref({
  start: ''
});
const month = ref({
  start: '',
  end: ''
});
const emits = defineEmits(['datepickerStartYear', 'datepickerStartMonth', 'datepickerEndMonth']);

const getStartYear = () => {
  return year.value.start;
};
const getStartMonth = () => {
  return month.value.start;
};
const getEndMonth = () => {
  return month.value.end;
};

const errorMessage = computed(() => {
  return month.value.start > month.value.end ? '開始月份不能大於結束月份!' : '';
});
// 年參數
const zhTwYearQuery = {
  language: 'zh-TW',
  maxViewModel: 1,
  autoclose: true,
  format: 'yyyy',
  viewMode: 'years',
  minViewMode: 'years'
};
// 月參數
const zhTwMonthQuery = {
  language: 'zh-TW',
  maxViewModel: 1,
  autoclose: true,
  format: 'mm',
  viewMode: 'months',
  minViewMode: 'months'
};
const datepickerStartYear = () => {
  $(`#${props.yearStartId}`)
    .datepicker(zhTwYearQuery)
    .on('changeDate', e => {
      year.value.start = e.currentTarget.value;
      emits('datepickerStartYear', year.value.start);
    });
};

const datepickerStartMonth = () => {
  $(`#${props.monthStartId}`)
    .datepicker(zhTwMonthQuery)
    .on('changeDate', e => {
      month.value.start = e.currentTarget.value;
      emits('datepickerStartMonth', month.value.start);
    });
};
const datepickerEndMonth = () => {
  $(`#${props.monthEndId}`)
    .datepicker(zhTwMonthQuery)
    .on('changeDate', e => {
      month.value.end = e.currentTarget.value;
      emits('datepickerEndMonth', month.value.end);
    });
};

// 共用當前時間
const getCurrentYear = computed(() => {
  if (year.value.start !== '') {
    return year.value.start;
  }
  const currentTwYear = new Date().getFullYear() - 1911;
  return currentTwYear;
});
// 共用當前時間
const getCurrentMonth = computed(() => {
  if (month.value.start !== '' || month.value.end !== '') {
    return month.value.start || month.value.end;
  }
  return new Date().getMonth() + 1;
});

onMounted(() => {
  datepickerStartYear();
  datepickerStartMonth();
  datepickerEndMonth();
});
</script>

<style scoped>
.date_same_year_months_group {
  display: flex;
  width: 100%;
}
.symbol {
  display: flex;
  margin: auto 6px;
}
.date_signle {
  display: flex;
  margin: auto 8px;
}
.date_signle .date_item .error {
  position: absolute;
  top: 30px;
  left: 0px;
  font-size: smaller;
}
</style>
