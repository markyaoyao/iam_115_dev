<template>
  <div class="form-pair inputs">
    <label :class="{ 'form-grid__label--error': false }" for="">使用者代號/名稱</label>
    <div class="d-flex gap-1">
      <BFormInput
        v-model="tempModel.a"
        :disabled="false"
        :class="{ 'is-invalid': false }"
        required
      />
      <BFormInput
        v-model="tempModel.b"
        :disabled="false"
        :class="{ 'is-invalid': false }"
        required
      />
    </div>
  </div>

  <DisplayTable
    :items="mockList"
    :total-count="1"
    :page-index="1"
    :page-size="1"
    :is-loading="false"
  >
    <template #table-header>
      <th class="header" v-for="field in tableColumns" :style="field.style" :key="field.key">
        {{ field.label }}
      </th>
    </template>

    <template #table-row="{ item }">
      <tr class="user-row">
        <td class="text-center"><input type="checkbox" /></td>
        <td>{{ item.type }}</td>
        <td>{{ item.agent }}</td>
        <td>{{ item.start }}</td>
        <td>{{ item.end }}</td>
      </tr>
    </template>
  </DisplayTable>
</template>

<script setup>
defineOptions({
  name: 'IAMNC1060S04'
});

import { ref, reactive } from 'vue';

const tempModel = reactive({
  a: '',
  b: ''
});

const tableColumns = [
  { key: 'select', label: '選擇', style: { width: '15px' } },
  { key: 'type', label: '代理業務類別', style: { width: '40%' } },
  { key: 'agent', label: '代理人' },
  { key: 'start', label: '代理期間(起)', style: { width: '15%' } },
  { key: 'end', label: '代理期間(迄)', style: { width: '15%' } }
];

const mockList = ref([
  { agent: 'A', type: '使用者權限申請作業', start: '115/07/27', end: '115/08/31' },
  { agent: 'B', type: 'Type2' },
  { agent: 'C', type: 'Type3' }
]);
</script>

<style lang="scss" scoped>
.inputs {
  min-width: 500px;
  width: 40%;
  margin: 0 8px;
}

.header {
  text-align: center;
}
</style>
