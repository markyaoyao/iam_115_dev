<template>
  <CommonForm>
    <template #userInput="{ userId, userName, invalid }">
      <BFormInput :model-value="userId" :class="{ 'is-invalid': invalid }" required disabled />
      <BFormInput :model-value="userName" :class="{ 'is-invalid': invalid }" required disabled />
    </template>
  </CommonForm>
</template>

<script setup>
import CommonForm from './components/CommonForm.vue';

defineOptions({
  name: 'IAMNC1060S01'
});
</script>
