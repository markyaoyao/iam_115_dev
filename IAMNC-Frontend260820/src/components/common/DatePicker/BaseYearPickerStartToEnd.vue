<template>
  <div class="date_years_group">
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
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

const year = ref({
  start: '',
  end: ''
});
const props = defineProps({
  yearStartId: { type: String },
  yearEndId: { type: String }
});

const emits = defineEmits(['datepickerStartYear', ' datepickerEndYear']);

const getStartYear = () => {
  return year.value.start;
};

// 共用參數
const zhTwYearQuery = {
  language: 'zh-TW',
  maxViewModel: 1,
  autoclose: true,
  format: 'yyyy',
  viewMode: 'years',
  minViewMode: 'years'
};

const datepickerStartDate = () => {
  $(`#${props.yearStartId}`)
    .datepicker(zhTwYearQuery)
    .on('changeDate', e => {
      year.value.start = e.currentTarget.value;
      emits('datepickerStartDate', year.value.start);
    });
};
const datepickerEndDate = () => {
  $(`#${props.yearEndId}`)
    .datepicker(zhTwYearQuery)
    .on('changeDate', e => {
      year.value.end = e.currentTarget.value;
      emits(' datepickerEndDate', year.value.end);
    });
};

const getCurrentYear = computed(() => {
  if (year.value.start !== '' || year.value.end !== '') {
    return year.value.start || year.value.start;
  }
  const currentTwYear = new Date().getFullYear() - 1911;
  return currentTwYear;
});

onMounted(() => {
  datepickerStartDate();
  datepickerEndDate();
});
</script>

<style scoped>
.date_years_group {
  display: flex;
  width: 100%;
}
.symbol {
  display: flex;
  margin: auto 6px;
}
.date_signle {
  display: flex;
}
</style>
