<template>
  <div
    class="form-item"
    :class="{ 'has-error': error, required: required }"
  >
    <label
      v-if="label"
      class="form-label"
      :for="id"
    >
      <span
        v-if="required"
        class="required-asterisk"
      >*</span>
      {{ label }}
    </label>
    <div class="form-control-wrapper">
      <slot />
    </div>
    <div
      v-if="error"
      class="error-message"
    >
      {{ error }}
    </div>
    <div
      v-if="helpText"
      class="help-text"
    >
      {{ helpText }}
    </div>
  </div>
</template>

<script setup>
/**
 * BaseFormItem 表單項目元件
 *
 * 功能說明：
 * - 提供統一的表單項目外觀和結構
 * - 支援標籤顯示
 * - 支援必填標記
 * - 支援錯誤訊息顯示
 * - 支援幫助文字
 * - 使用插槽方式包裹表單控制項
 *
 * Props:
 * - label: 標籤文字
 * - required: 是否必填
 * - error: 錯誤訊息
 * - helpText: 幫助文字
 * - id: 表單控制項 ID
 */

defineProps({
  label: {
    type: String,
    default: '',
    description: '標籤文字'
  },
  required: {
    type: Boolean,
    default: false,
    description: '是否必填項目'
  },
  error: {
    type: String,
    default: '',
    description: '錯誤訊息'
  },
  helpText: {
    type: String,
    default: '',
    description: '幫助說明文字'
  },
  id: {
    type: String,
    default: '',
    description: '關聯的表單控制項 ID'
  }
});
</script>

<style scoped>
.form-item {
  margin-bottom: 1rem;
}

.form-label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #374151;
  font-size: 0.875rem;
}

.required-asterisk {
  color: #ef4444;
  margin-right: 0.25rem;
}

.form-control-wrapper {
  position: relative;
}

.has-error .form-control-wrapper {
  border-color: #ef4444;
}

.error-message {
  color: #ef4444;
  font-size: 0.75rem;
  margin-top: 0.25rem;
  display: flex;
  align-items: center;
}

.error-message::before {
  content: '⚠';
  margin-right: 0.25rem;
}

.help-text {
  color: #6b7280;
  font-size: 0.75rem;
  margin-top: 0.25rem;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .form-item {
    margin-bottom: 0.75rem;
  }

  .form-label {
    font-size: 0.8125rem;
  }
}
</style>
