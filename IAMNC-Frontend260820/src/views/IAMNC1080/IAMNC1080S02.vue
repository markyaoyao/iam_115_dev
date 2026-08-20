<template>
  <div class="section">
    <DisplayTable
      :items="list"
      :totalCount="totalCount"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onRefresh="refresh"
      :onSelect="handleSelectItem"
      :onPageChange="handlePageChange"
      :isLoading="isLoading"
      :stickyHeader="false"
    >
      <template #header />
      <template #table-header>
        <th
          v-for="column in tableColumns"
          :key="column.key"
          :style="column.style"
          class="text-center"
        >
          {{ column.label }}
        </th>
      </template>
      <template #table-row="{ item }">
        <!-- @vue-ignore -->
        <tr :key="item.typeId" class="align-middle">
          <!-- @vue-ignore -->
          <td style="cursor: pointer" class="text-center" @click="handleSelectItem(item)">
            <BButton class="btn-standard-outline" size="sm">
              <i class="bi bi-search" />
              選取
            </BButton>
          </td>
          <td><!-- @vue-ignore -->{{ item.userId }}</td>
          <td><!-- @vue-ignore -->{{ item.userName }}</td>
          <td><!-- @vue-ignore -->{{ item.leaveDate }}</td>
          <td><!-- @vue-ignore -->{{ item.leaveKind }}</td>
          <td><!-- @vue-ignore -->{{ item.ouId }}</td>
          <td><!-- @vue-ignore -->{{ item.txtDate }}</td>
          <td><!-- @vue-ignore -->{{ item.createDate }}</td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>
<script setup>
import { iamnc1080 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

import { useItemSelection } from './composables/useItemSelection';

const { handleSelectItem } = useItemSelection();

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1080.getSearchList
);

const tableColumns = [
  { key: 'select', label: '選取', style: { width: '8%' } },
  { key: 'userId', label: '使用者代號' },
  { key: 'userName', label: '使用者名稱' },
  { key: 'leaveDate', label: '離職/轉調日期' },
  { key: 'leaveKind', label: '離職/轉調類別' },
  { key: 'ouId', label: '組織單位' },
  { key: 'txtDate', label: '異動日期' },
  { key: 'createDate', label: '處理日期' }
];
</script>
