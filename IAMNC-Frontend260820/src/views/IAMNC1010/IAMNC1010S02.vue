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
        <th v-for="column in tableColumns" :key="column.key" :style="column.style">
          {{ column.label }}
        </th>
      </template>
      <template #table-row="{ item }">
        <tr>
          <td
            style="cursor: pointer"
            class="text-center align-middle"
            @click="handleSelectItem(item)"
          >
            <BButton class="btn-standard-outline" size="sm">
              <i class="bi bi-search" />
              選取
            </BButton>
          </td>
          <td class="align-middle">{{ item.systemId }}</td>
          <td class="align-middle">{{ item.systemName }}</td>
          <td class="align-middle">{{ item?.activateStartDate }} ~ {{ item?.activateEndDate }}</td>
          <td class="align-middle">{{ item.systemPrgPath ?? '' }}</td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>
<script setup>
import { ref, onMounted } from 'vue';
import { iamnc1010 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

// Loading 狀態：用於選取項目時的載入動畫
const isSelectingItem = ref(false);

// 查詢條件狀態
const queryConditions = ref({
  systemId: '',
  systemName: '',
  pageIndex: '',
  pageSize: ''
});

const tableColumns = [
  { value: 'select', label: '選取', style: { width: '5%', textAlign: 'center' } },
  { value: 'systemId', label: '系統代碼', style: { width: '10%', textAlign: 'center' } },
  { value: 'systemName', label: '系統名稱', style: { width: '30%', textAlign: 'center' } },
  { value: 'activeDate', label: '啟用日期', style: { width: '20%', textAlign: 'center' } },
  { value: 'systemPrgPath', label: '啟動位址', style: { width: '30%', textAlign: 'center' } }
];

// 載入loading進S02時的參數
const initQueryConditions = () => {
  const params = searchStore.lastQueryArgs;
  if (params) {
    queryConditions.value = {
      systemId: params.systemId || '',
      systemName: params.systemName || '',
      pageIndex: params.pageIndex,
      pageSize: params.pageSize
    };
  }
};

/**
 * 列表頁（S02 / S02List）點擊「選取」時的核心流程
 *
 * 流程邏輯：
 * 1. 呼叫 API 取得詳細資料（若失敗則 fallback）
 * 2. 使用 searchStore.emitSelection(data, 'list')
 *    → 這一步會把資料放進 pendingEvent
 * 3. 導航回 S01
 * 4. S01 在 onMounted / onActivated 消費 pendingEvent
 */
async function handleSelectItem(item) {
  // 開始載入
  isSelectingItem.value = true;
  loadingStore.show('正在載入系統詳細資料...');

  try {
    const apiParams = {
      systemId: item.systemId,
      systemName: item.systemName
    };

    const response = await iamnc1010.detail(apiParams);

    let detailPayload;

    if (response && response.result === true && response.data) {
      detailPayload = {
        selectedSystemData: response.data, // 完整資料
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('已載入系統詳細資料', 'success');
    } else {
      // API 失敗 → fallback
      detailPayload = {
        selectedSystemData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('查詢系統詳細資料失敗，使用列表資料回填', 'warning');
    }

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(detailPayload, 'list');

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    // ★★★ 跳回 S01
    router.push({ name: 'IAMNC1010S01' });
  } catch {
    // 萬用 fallback
    const fallbackData = {
      selectedSystemData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();

    alertStore.show('查詢失敗，使用列表資料回填', 'warning');

    router.push({ name: 'IAMNC1010S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // 注意：由於會跳轉頁面，這裡可能不會執行到，但保險起見還是加上
    isSelectingItem.value = false;
    loadingStore.hide();
  }
}

// 組件掛載時初始化
onMounted(() => {
  initQueryConditions();
});
const defaultPageSize = Number(queryConditions.value.pageSize) || 10;

// 從 useListPage 取得必要的功能，但不使用原生的 select 函數
const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1010.query, // API查詢函數：取得系統列表資料
  defaultPageSize
);
</script>
