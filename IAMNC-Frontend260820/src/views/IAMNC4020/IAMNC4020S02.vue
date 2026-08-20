<template>
  <div>
    <DisplayTable
      :items="list"
      :totalCount="totalCount"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onRefresh="refresh"
      :onSelect="select"
      :onPageChange="handlePageChange"
      :isLoading="isLoading"
    >
      <template #header> </template>
      <template #table-header>
        <th v-for="column in tableColumns" :key="column.key">{{ column.label }}</th>
      </template>
      <template #table-row="{ item }">
        <tr style="cursor: pointer">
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
          <td>{{ item.systemCode }} - {{ item.systemName }}</td>
          <td>{{ item.procCode }} - {{ item.procName }}</td>
          <td>{{ item.procDesc }}</td>
          <td>{{ item.fileName }}</td>
          <!-- For 未來有多個檔案的話 -->
          <!-- <td>
            <BTooltip>
              <template #target>
                <div>{{ `${fileList[0]} ... ` }}</div>
              </template>
              <div class="text-start">
                <div v-for="fileItem in fileList" :key="fileItem.objectKey">
                  {{ fileItem }}
                </div>
              </div>
            </BTooltip>
          </td> -->
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>
<script>
// ⭐ 重要：keep-alive 需要明確的組件名稱來進行快取匹配
export default {
  name: 'IAMNC2060S02'
};
</script>

<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { iamnc4020 } from '../../api/modules/request';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';
import { useListPage } from '../../composables/useListPage.js';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const loadingStore = useLoadingStore();

// Loading 狀態：分頁切換時使用
const isPaginating = ref(false);
// Loading 狀態：選取項目時使用
const isSelectingItem = ref(false);

const tableColumns = [
  { key: 'item', label: '選取' },
  { key: 'systemCode', label: '系統代號' },
  { key: 'procCode', label: '作業(畫面)對應代碼' },
  { key: 'procDesc', label: '作業說明' },
  { key: 'fileName', label: '說明附件' }
];

// 查詢條件狀態
const qyertPayload = ref({
  sysCode: '',
  procCode: '',
  pageIndex: 1,
  pageSize: 10
});

const {
  list,
  totalCount,
  pageIndex,
  pageSize,
  isLoading,
  refresh,
  handlePageChange: originalHandlePageChange
} = useListPage(
  async (params) => {
    const payload = {
      systemCode: params.systemCode,
      procCode: params.procCode || null,
      pageIndex: params.pageIndex || 1,
      pageSize: params.pageSize || 10
    };
    return await iamnc4020.getProcDescList(payload);
  },
  10 // 預設每頁顯示 10 筆資料
);

const select = () => {
  // 保留給未來使用
};

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  loadingStore.show();
  try {
    await originalHandlePageChange(page, size);
  } finally {
    loadingStore.hide();
  }
}

/**
 * 處理選擇項目
 * - IAMNC2030 不需要額外的詳情 API，直接使用列表資料
 * - 發送 pendingEvent 並跳轉到 S01
 */
async function handleSelectItem(item) {
  // 開始載入
  isSelectingItem.value = true;

  try {
    // IAMNC4020 列表資料已足夠完整，直接使用
    const detailPayload = {
      selectedApplyData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    // S02 → S01 使用 pendingEvent 機制傳遞資料
    searchStore.emitSelection(detailPayload, 'list');

    // 清除可能殘留的 modal callback
    searchStore.clearModalCallback();

    // 跳轉回 S01
    router.push({ name: 'IAMNC4020S01' });
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('[handleSelectItem] error:', error);

    // 即使發生錯誤，仍然嘗試跳轉並傳遞資料
    const fallbackData = {
      selectedApplyData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();

    alertStore.show('處理選擇時發生錯誤，使用列表資料回填', 'warning');
    router.push({ name: 'IAMNC4020S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    isSelectingItem.value = false;
  }
}
</script>
