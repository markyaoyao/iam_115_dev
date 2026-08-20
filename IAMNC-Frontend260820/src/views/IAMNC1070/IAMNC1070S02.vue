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
          <td><!-- @vue-ignore -->{{ item.typeId }}</td>
          <td><!-- @vue-ignore -->{{ item.typeName }}</td>
          <td><!-- @vue-ignore -->{{ item.typeCode }}</td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>
<script setup>
/** @typedef {import('./types').AgentTypeItem} AgentTypeItem */
/** @typedef {import('./types').AgentTypeDetailParams} AgentTypeDetailParams */
/** @typedef {import('./types').TypeId} TypeId */

import { ref } from 'vue';
import { iamnc1070 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';
import { useLoadingStore } from '@/stores/loadingStore';
import { useRequest1070 } from './composables/useRequest1070';

const loadingStore = useLoadingStore();

const { getDetail } = useRequest1070();

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

// Loading 狀態：用於選取項目時的載入動畫
const isSelectingItem = ref(false);

const tableColumns = [
  { key: 'select', label: '選取', style: { width: '5%' } },
  { key: 'typeId', label: '業務類別代號', style: { width: '10%' } },
  { key: 'typeName', label: '業務名稱', style: { width: '30%' } },
  { key: 'typeCode', label: '程式代號', style: { width: '20%' } }
];

/**
 * 列表頁（S02 / S02List）點擊「選取」時的核心流程
 *
 * 流程邏輯：
 * 1. 呼叫 API 取得詳細資料（若失敗則 fallback）
 * 2. 使用 searchStore.emitSelection(data, 'list')
 *    → 這一步會把資料放進 pendingEvent
 * 3. 導航回 S01
 * 4. S01 在 onMounted / onActivated 消費 pendingEvent
 * @param {AgentTypeItem} item
 */
async function handleSelectItem(item) {
  isSelectingItem.value = true;
  loadingStore.show('正在載入代理人業務詳細資料...');

  try {
    /** @type {AgentTypeDetailParams} */
    const apiParams = { TypeId: item.typeId };

    const response = await getDetail(apiParams);

    let detailPayload;

    if (response != null) {
      detailPayload = {
        selectedDetailData: response,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('已載入代理人業務詳細資料', 'success');
    } else {
      detailPayload = {
        selectedDetailData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('查詢代理人業務詳細資料失敗，使用列表資料回填', 'warning');
    }

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(detailPayload, 'list');

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    // ★★★ 跳回 S01
    router.push({ name: 'IAMNC1070S01' });
  } catch {
    // 萬用 fallback
    const fallbackData = {
      selectedDetailData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();

    alertStore.show('查詢失敗，使用列表資料回填', 'warning');

    router.push({ name: 'IAMNC1070S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // 注意：由於會跳轉頁面，這裡可能不會執行到，但保險起見還是加上
    isSelectingItem.value = false;
    loadingStore.hide();
  }
}

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1070.getAgentTypeList
);
</script>
