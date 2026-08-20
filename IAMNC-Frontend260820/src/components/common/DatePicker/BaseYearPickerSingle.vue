<template>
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
          :value="getCurrentYear"
          @keyup.enter="getYear"
          @change="getYear"
          @click.prevent="datepickerYear"
        >
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
const groupSubject = ref('開始時間');
const selectYear = ref('');
const props = defineProps({
  dateId: { type: String }
});

const emits = defineEmits(['datepickerYear']);

const getYear = () => {
  return selectYear.value;
};

// 日期參數共用
// 依年度統計=>受理日期年
const zhTwYearQuery = {
  language: 'zh-TW',
  maxViewModel: 1,
  autoclose: true,
  format: 'yyyy',
  viewMode: 'years',
  minViewMode: 'years'
};

const datepickerYear = () => {
  $(`#${props.dateId}`)
    .datepicker(zhTwYearQuery)
    .on('changeDate', e => {
      selectYear.value = e.currentTarget.value;
      emits('datepickerYear', selectYear.value);
    });
};
// 共用當前時間
const getCurrentYear = computed(() => {
  if (selectYear.value !== '') {
    return selectYear.value;
  }

  return new Date().getFullYear() - 1911;
});

onMounted(async () => {
  datepickerYear();
});
</script>

<style scoped>
.test_content {
  position: fixed;
  bottom: 150px;
  left: 50%;
}
</style>
