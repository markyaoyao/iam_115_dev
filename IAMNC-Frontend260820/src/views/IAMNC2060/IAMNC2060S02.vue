<template>
  <div class="section">
    <DisplayTable
      :items="list"
      :totalCount="totalCount"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onRefresh="refresh"
      :onPageChange="handlePageChange"
      :isLoading="isLoading"
    >
      <template #header />
      <template #table-header>
        <th v-for="column in tableColumns" :key="column.key">
          {{ column.label }}
        </th>
      </template>
      <template #table-row="{ item }">
        <tr style="cursor: pointer" class="align-middle">
          <td style="cursor: pointer" class="text-center" @click="handleSelectItem(item)">
            <BButton class="btn-standard-outline" size="sm">
              <i class="bi bi-search" />
              選取
            </BButton>
          </td>
          <td>{{ item.applyNo }}</td>
          <td>{{ item.applyDate }}</td>
          <td>{{ item.submitUserId }} {{ item.submitUserName }}</td>
          <td>{{ item.reviewStatus }} {{ item.reviewStatusName }}</td>
          <td>
            {{
              item.decideMark == 1
                ? `${item.decideMark} - 同意`
                : item.decideMark == 2
                  ? `${item.decideMark} - 不同意`
                  : ''
            }}
          </td>
          <td>{{ item.decideDate }}</td>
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
import { iamnc2060 } from '../../api/modules/request';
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

const Pagesize = ref(10);

const tableColumns = [
  { key: 'select', label: '選取' },
  { key: 'applyNo', label: '申請表單編號' },
  { key: 'applyDate', label: '申請日期' },
  { key: 'submitter', label: '填表人' },
  { key: 'currentFlowOrder', label: '目前流程階段' },
  { key: 'decideMark', label: '核定註記' },
  { key: 'decideDate', label: '核定日期' }
];

// 查詢條件狀態
// const qyertPayload = ref({
//   branchCode: '',
//   applyNo: '',
//   applySDate: '',
//   applyEDate: '',
//   includeDecided: '',
//   loginUserId: '',
//   pageIndex: 1,
//   pageSize: 20
// });

const {
  list,
  totalCount,
  pageIndex,
  pageSize,
  isLoading,
  refresh,
  handlePageChange: originalHandlePageChange
} = useListPage(async (params) => {
  const payload = {
    branchCode: params.branchCode || '',
    applyNo: params.applyNo || '',
    applySDate: params.applySDate || '',
    applyEDate: params.applyEDate || '',
    includeDecided: params.includeDecided || true,
    loginUserId: params.loginUserId || '',
    pageIndex: params.pageIndex || 1,
    pageSize: params.pageSize || Pagesize.value
  };
  return await iamnc2060.getAcountReactiveApplyList(payload);
}, Pagesize.value);

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  loadingStore.show('正在載入資料...');
  // isPaginating.value = true;
  try {
    await originalHandlePageChange(page, size);
  } finally {
    // isPaginating.value = false;
    loadingStore.hide();
  }
}

/**
 * 處理選擇項目
 * - IAMNC2060 不需要額外的詳情 API，直接使用列表資料
 * - 發送 pendingEvent 並跳轉到 S01
 */
async function handleSelectItem(item) {
  // 開始載入
  // isSelectingItem.value = true;
  loadingStore.show('正在載入申請記錄...');
  try {
    // 檢查是否有 applyNo
    if (!item.applyNo) {
      alertStore.show('缺少申請單號，無法查詢詳細資料', 'error');
      return;
    }

    // IAMNC2060 列表資料已足夠完整，直接使用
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
    router.push({ name: 'IAMNC2060S01' });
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
    router.push({ name: 'IAMNC2060S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // isSelectingItem.value = false;
    loadingStore.hide();
  }
}
</script>
