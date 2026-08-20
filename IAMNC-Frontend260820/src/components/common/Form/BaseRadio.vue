<template>
  <div class="radio_group">
    <div
      v-for="(item, index) in radioContents"
      :key="index"
      class="form-check form-check-inline"
    >
      <input
        :id="`${radioId}${index}`"
        v-model="model"
        class="form-check-input"
        type="radio"
        :name="name"
        :value="item.id"
        :checked="item.checked"
        :disabled="item.disabled"
      >
      <label
        class="form-check-label"
        :for="`${radioId}${index}`"
      >{{ item.label }}</label>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  name: String,
  radioId: String,
  radioContents: Object
});
const model = defineModel();
const emits = defineEmits(['getRadio']);

const getRadio = item => {
  emits('getRadio', item);
};
</script>

<style scoped>
.form-check-input:disabled {
  background-color: #ddd !important;
  opacity: 1 !important;
}
</style>
