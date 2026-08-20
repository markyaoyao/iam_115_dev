<template>
  <div class="date-range-picker">
    <div class="form-group row">
      <label class="col-sm-2 col-form-label">{{ label }}</label>
      <div class="col-sm-10">
        <div class="row">
          <div class="col-md-5">
            <input
              type="date"
              class="form-control"
              :value="modelValue?.startDate || startDate"
              :placeholder="startPlaceholder"
              :disabled="disabled"
              @input="updateStartDate"
            >
          </div>
          <div class="col-md-2 text-center align-self-center">
            <span>至</span>
          </div>
          <div class="col-md-5">
            <input
              type="date"
              class="form-control"
              :value="modelValue?.endDate || endDate"
              :placeholder="endPlaceholder"
              :disabled="disabled"
              @input="updateEndDate"
            >
          </div>
        </div>
        <div
          v-if="error"
          class="text-danger mt-1"
        >
          {{ error }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch } from 'vue';

// Props 定義
const props = defineProps({
  modelValue: {
    type: Object,
    default: () => ({ startDate: '', endDate: '' })
  },
  label: {
    type: String,
    default: '日期區間'
  },
  startPlaceholder: {
    type: String,
    default: '開始日期'
  },
  endPlaceholder: {
    type: String,
    default: '結束日期'
  },
  disabled: {
    type: Boolean,
    default: false
  },
  required: {
    type: Boolean,
    default: false
  },
  validateRange: {
    type: Boolean,
    default: true
  }
});

// Emits 定義
const emit = defineEmits(['update:modelValue', 'change']);

// 響應式資料
const startDate = ref(props.modelValue?.startDate || '');
const endDate = ref(props.modelValue?.endDate || '');
const error = ref('');

// 更新開始日期
const updateStartDate = event => {
  const {value} = event.target;
  startDate.value = value;

  const newValue = {
    startDate: value,
    endDate: endDate.value
  };

  validateDates(newValue);
  emit('update:modelValue', newValue);
  emit('change', newValue);
};

// 更新結束日期
const updateEndDate = event => {
  const {value} = event.target;
  endDate.value = value;

  const newValue = {
    startDate: startDate.value,
    endDate: value
  };

  validateDates(newValue);
  emit('update:modelValue', newValue);
  emit('change', newValue);
};

// 日期驗證
const validateDates = dateRange => {
  error.value = '';

  if (!props.validateRange) {return;}

  if (dateRange.startDate && dateRange.endDate) {
    const start = new Date(dateRange.startDate);
    const end = new Date(dateRange.endDate);

    if (start > end) {
      error.value = '開始日期不能大於結束日期';
      return false;
    }
  }

  if (props.required) {
    if (!dateRange.startDate || !dateRange.endDate) {
      error.value = '請選擇完整的日期區間';
      return false;
    }
  }

  return true;
};

// 監聽 modelValue 變化
watch(
  () => props.modelValue,
  newValue => {
    if (newValue) {
      startDate.value = newValue.startDate || '';
      endDate.value = newValue.endDate || '';
    }
  },
  { deep: true, immediate: true }
);

// 暴露方法給父元件
defineExpose({
  validate: () =>
    validateDates({
      startDate: startDate.value,
      endDate: endDate.value
    }),
  reset: () => {
    startDate.value = '';
    endDate.value = '';
    error.value = '';
    emit('update:modelValue', { startDate: '', endDate: '' });
  }
});
</script>

<style scoped>
.date-range-picker {
  margin-bottom: 1rem;
}

.form-control {
  border-radius: 0.375rem;
  border: 1px solid #dee2e6;
  padding: 0.375rem 0.75rem;
  font-size: 1rem;
  line-height: 1.5;
}

.form-control:focus {
  border-color: #80bdff;
  box-shadow: 0 0 0 0.2rem rgba(0, 123, 255, 0.25);
  outline: 0;
}

.form-control:disabled {
  background-color: #e9ecef;
  opacity: 1;
}

.col-form-label {
  padding-top: calc(0.375rem + 1px);
  padding-bottom: calc(0.375rem + 1px);
  margin-bottom: 0;
  font-size: inherit;
  line-height: 1.5;
}

.text-danger {
  color: #dc3545 !important;
  font-size: 0.875rem;
}

@media (max-width: 768px) {
  .col-md-2 {
    margin: 0.5rem 0;
  }

  .col-md-5 {
    margin-bottom: 0.5rem;
  }
}
</style>
