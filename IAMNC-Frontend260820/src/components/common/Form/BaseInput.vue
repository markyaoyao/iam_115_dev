<script setup>
const props = defineProps({
  label: String,
  inputId: String,
  inputValue: String,
  isDisabled: { Boolean, default: false },
  isReadonly: { Boolean, default: false }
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
      :for="inputId"
    >{{ label }}</label>
    <input
      v-if="props.isReadonly"
      :id="inputId"
      v-model="model"
      type="text"
      :value="inputValue"
      class="form-control-plaintext form-control-sm"
      :disabled="isDisabled"
      :readonly="isReadonly"
    >
    <input
      v-else
      :id="inputId"
      v-model="model"
      type="text"
      :value="inputValue"
      class="form-control form-control-sm"
      :disabled="isDisabled"
      :readonly="isReadonly"
    >
  </div>
</template>
