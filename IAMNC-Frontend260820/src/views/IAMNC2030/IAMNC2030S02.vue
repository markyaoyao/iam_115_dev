<template>
  <div>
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
      <template #table-header>
        <th v-for="column in tableColumns" :key="column.key" :style="column.style">
          {{ column.title }}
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
          <td class="text-center align-middle">
            {{ item.applyNo }}
          </td>
          <td class="text-center align-middle">
            {{ item.applyDate }}
          </td>
          <td class="text-center align-middle">{{ item.submitterId }} {{ item.submitterName }}</td>
          <td class="text-center align-middle">{{ item.flowStatus }} {{ item.flowStatusName }}</td>
          <td class="text-center align-middler">{{ item.decideMark }} {{ item.decideMarkName }}</td>
          <td class="text-center align-middle">
            {{ item.decideDate }}
          </td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script>
// ⭐ 重要：keep-alive 需要明確的組件名稱來進行快取匹配
export default {
  name: 'IAMNC2030S02'
};
</script>

<script setup>
import { ref } from 'vue';
import { iamnc2030 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '../../stores/alertStore';
import { authContext } from '@/stores/auth';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

// // Loading 狀態：分頁切換時使用
// const isPaginating = ref(false);
// // Loading 狀態：選取項目時使用
// const isSelectingItem = ref(false);

const Pagesize = ref(10);

// 表格欄位定義
const tableColumns = [
  {
    key: 'select',
    title: '選取',
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'applyNo',
    title: '申請表單編號',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'applyDate',
    title: '申請日期',
    style: { width: '12%', textAlign: 'center' }
  },
  {
    key: 'submitter',
    title: '填表人',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'currentFlowOrder',
    title: '目前流程階段',
    style: { width: '15%', textAlign: 'center' }
  },
  {
    key: 'decideMark',
    title: '核定註記',
    style: { width: '15%', textAlign: 'center' }
  },
  {
    key: 'decideDate',
    title: '核定日期',
    style: { width: '12%', textAlign: 'center' }
  }
];

// 從 useListPage 取得必要的功能
const {
  list,
  totalCount,
  pageIndex,
  pageSize,
  isLoading,
  refresh,
  handlePageChange: originalHandlePageChange
} = useListPage(async (params) => {
  // 合併 searchStore 中的查詢條件和分頁參數
  // params 包含 pageIndex 和 pageSize，以及 searchStore.lastQueryArgs 中的查詢條件
  const apiParams = {
    BranchCode: params.branchCode || params.BranchCode || '1',
    LoginUserId: authContext.userId || 'B150441',
    ApplyNo: params.applNo || params.applyNo || params.ApplyNo || '',
    ApplStartDate: params.applStartDate || params.ApplStartDate || '',
    ApplEndDate: params.applEndDate || params.ApplEndDate || '',
    IncludeDecided: params.includeDecided || params.isApproved || params.IncludeDecided || false,
    PageIndex: parseInt(params.pageIndex || params.PageIndex || 1),
    PageSize: params.pageSize || Pagesize.value
  };

  return await iamnc2030.query(apiParams);
}, Pagesize.value);

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  // isPaginating.value = true;
  loadingStore.show('正在載入資料...');
  try {
    await originalHandlePageChange(page, size);
  } finally {
    // isPaginating.value = false;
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
  // isSelectingItem.value = true;
  loadingStore.show('正在載入申請記錄...');
  try {
    // 檢查是否有 applyNo
    if (!item.applyNo) {
      alertStore.show('缺少申請單號，無法查詢詳細資料', 'error');
      return;
    }

    // IAMNC2030 列表資料已足夠完整，直接使用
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
    router.push({ name: 'IAMNC2030S01' });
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
    router.push({ name: 'IAMNC2030S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // isSelectingItem.value = false;
    loadingStore.hide();
  }
}
</script>

<style scoped>
/* Loading 遮罩層樣式 */
.loading-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9999;
}

.loading-spinner {
  background-color: white;
  padding: 2rem 3rem;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  display: flex;
  flex-direction: column;
  align-items: center;
}

.spinner-border {
  width: 3rem;
  height: 3rem;
  border-width: 0.3rem;
}

.loading-text {
  color: #00848c;
  font-size: 1rem;
  font-weight: 500;
  margin: 0;
}
</style>
