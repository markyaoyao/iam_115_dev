<script setup>
const props = defineProps({
  label: String,
  textareaId: String,
  size: { String, default: '3' },
  isDisabled: { Boolean, default: false }
});
const model = defineModel();
</script>
<template>
  <div
    class=""
    style=""
  >
    <label
      v-if="label"
      :for="textareaId"
      class="form-label"
    >{{ label }}</label>
    <textarea
      :id="textareaId"
      v-model="model"
      class="form-control form-control-sm"
      :rows="size"
      :disabled="isDisabled"
    />
  </div>
</template>
