<template>
  <div class="date_years_month_group">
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
      </div>
    </div>
    <div class="symbol">
      ~
    </div>
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="yearEndId"
            type="text"
            class="datepicker"
            :value="getCurrentYear"
            @keyup.enter="getEndYear"
            @change="getEndYear"
            @click.prevent="datepickerEndYear"
          >
        </div>
      </div>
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
  yearEndId: { type: String },
  monthStartId: { type: String },
  monthEndId: { type: String }
});
const year = ref({
  start: '',
  end: ''
});
const month = ref({
  start: '',
  end: ''
});
const emits = defineEmits([
  'datepickerStartYear',
  ' datepickerEndYear',
  'datepickerStartMonth',
  'datepickerEndMonth'
]);

const getStartYear = () => {
  return year.value.start;
};
const getEndYear = () => {
  return year.value.end;
};
const getStartMonth = () => {
  return month.value.start;
};
const getEndMonth = () => {
  return month.value.end;
};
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
const datepickerEndYear = () => {
  $(`#${props.yearEndId}`)
    .datepicker(zhTwYearQuery)
    .on('changeDate', e => {
      year.value.end = e.currentTarget.value;
      emits('datepickerEndYear', year.value.end);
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
  if (year.value.start !== '' || year.value.end !== '') {
    return year.value.start || year.value.end;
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
  datepickerEndYear();
  datepickerStartMonth();
  datepickerEndMonth();
});
</script>

<style lang="scss" scoped>
.date_years_month_group {
  display: flex;
  width: 100%;
  .symbol {
    display: flex;
    margin: auto 6px;
  }
  .date_signle {
    display: flex;
    width: 100%;
    &:nth-child(2),
    &:nth-child(5) {
      margin-left: 8px;
    }
  }
}
</style>
