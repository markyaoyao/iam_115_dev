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
          <td class="text-center align-middle">{{ item.applyNo }}</td>
          <td class="text-center align-middle">{{ item.applyDate }}</td>
          <td class="text-center align-middle">{{ item.submitterId }} {{ item.submitterName }}</td>
          <td class="text-center align-middle">
            {{ item.currentFlowOrder }} {{ item.currentFlowOrderName }}
          </td>
          <td class="text-center align-middle">{{ item.decideMark }} {{ item.decideMarkName }}</td>
          <td class="text-center align-middle">{{ item.decideDate }}</td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script>
export default {
  name: 'IAMNC2010S02'
};
</script>

<script setup>
import { ref } from 'vue';
import { iamnc2010 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '../../stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const loadingStore = useLoadingStore();

// 當前選中的申請單號（用於顯示按鈕 spinner）
const selectedItemApplyNo = ref(null);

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
} = useListPage(
  async (params) => {
    // 合併 searchStore 中的查詢條件和分頁參數
    const apiParams = {
      SystemId: params.systemId || params.SystemId || 'MED3',
      BranchCode: params.branchCode || params.BranchCode || '1',
      ApplyType: params.applyType || params.ApplyType || '',
      ApplyNo: params.applyNo || params.ApplyNo || '',
      ApplySDate: params.applySDate || params.ApplySDate || '',
      ApplyEDate: params.applyEDate || params.ApplyEDate || '',
      IsApproved: params.isApproved || params.IsApproved || false,
      PageIndex: parseInt(params.pageIndex || params.PageIndex || 1),
      PageSize: parseInt(params.pageSize || params.PageSize || 10)
    };

    return await iamnc2010.searchApplicationRecords(apiParams);
  },
  10 // 預設每頁顯示 10 筆資料
);

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  await loadingStore.withLoading(async () => {
    await originalHandlePageChange(page, size);
  }, '載入分頁資料中...');
}

/**
 * 處理列表項目選擇
 */
async function handleSelectItem(item) {
  selectedItemApplyNo.value = item.applyNo; // 設置當前選中的申請單號

  if (!item.applyNo) {
    alertStore.show('缺少申請單號，無法查詢詳細資料', 'error');
    selectedItemApplyNo.value = null;
    return;
  }

  let detailPayload;
  let shouldShowWarning = false;

  // 在 loading 內執行 API 查詢
  const success = await loadingStore.withLoading(async () => {
    try {
      // eslint-disable-next-line no-console
      console.log('[IAMNC2010S02] 查詢申請單號:', item.applyNo);

      // 調用申請明細 API
      const response = await iamnc2010.getApplicationByNo(item.applyNo);

      if (response && response.result !== false && response.data) {
        // API 成功，存儲完整的申請明細資料
        detailPayload = {
          selectedApplyData: response.data,
          isFromListPage: true,
          lastQueryArgs: searchStore.lastQueryArgs
        };
        return true;
      } else {
        // API 失敗 → fallback 使用列表資料
        // eslint-disable-next-line no-console
        console.warn('[IAMNC2010S02] API 回應 success=false，使用列表資料 fallback');
        detailPayload = {
          selectedApplyData: item,
          isFromListPage: true,
          lastQueryArgs: searchStore.lastQueryArgs
        };
        shouldShowWarning = true;
        return true;
      }
    } catch (error) {
      // 網路錯誤或其他異常 → 萬用 fallback
      // eslint-disable-next-line no-console
      console.error('[IAMNC2010S02] handleSelectItem error:', error);

      detailPayload = {
        selectedApplyData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };
      shouldShowWarning = true;
      return true;
    }
  }, '載入申請記錄中...');

  // Loading 結束後，清除選中狀態
  selectedItemApplyNo.value = null;

  // 確認有資料後才執行後續操作
  if (success && detailPayload) {
    // S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(detailPayload, 'list');

    // 清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    // 顯示警告訊息（如果需要）
    if (shouldShowWarning) {
      alertStore.show('查詢申請詳細資料失敗，使用列表資料回填', 'warning');
    }

    // 跳回 S01
    router.push({ name: 'IAMNC2010S01' });
  }
}
</script>
