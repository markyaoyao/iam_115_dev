<template>
  <BModal
    id="function-roles-modal"
    v-model="isVisible"
    title="功能角色設定"
    size="lg"
    hide-footer
  >
    <div class="p-3">
      <p>功能角色設定內容待實作</p>
    </div>
    
    <template #footer>
      <BButton
        variant="secondary"
        @click="handleClose"
      >
        關閉
      </BButton>
      <BButton
        variant="primary"
        @click="handleConfirm"
      >
        確認
      </BButton>
    </template>
  </BModal>
</template>

<script setup>
import { ref, watch } from 'vue';

const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['update:modelValue', 'confirm']);

const isVisible = ref(false);

watch(() => props.modelValue, (newVal) => {
  isVisible.value = newVal;
});

watch(isVisible, (newVal) => {
  emit('update:modelValue', newVal);
});

const handleClose = () => {
  isVisible.value = false;
};

const handleConfirm = () => {
  emit('confirm');
  isVisible.value = false;
};
</script>

<style scoped>
/* 功能角色設定 Modal 樣式 */
</style>
