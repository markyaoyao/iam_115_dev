<template>
  <CommonForm page="1061" v-model:show-user-select="showUserSelect">
    <template #userInput="{ userId, userName, invalid }">
      <BFormInput :model-value="userId" required readonly :class="{ 'is-invalid': invalid }" />
      <BFormInput :model-value="userName" required readonly :class="{ 'is-invalid': invalid }" />
      <span>
        <BButton @click="showUserSelect = true"> 查詢 </BButton>
      </span>
    </template>
  </CommonForm>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1061S01'
});

import CommonForm from '../IAMNC1060/components/CommonForm.vue';

import { ref } from 'vue';

const showUserSelect = ref(false);
</script>
