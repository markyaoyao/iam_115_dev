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
          <td class="text-center">{{ item.submitterId }} {{ item.submitterName }}</td>
          <td class="text-center">{{ item.currentFlowOrder }} {{ item.currentFlowOrderName }}</td>
          <td class="text-center">
            {{ item.decideMark }}
            {{ item.decideMarkName }}
          </td>
          <td class="text-center">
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
  name: 'IAMNC2020S02'
};
</script>

<script setup>
import { ref } from 'vue';
import { iamnc2020 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '../../stores/alertStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';
import { useLoadingStore } from '@/stores/loadingStore';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const loadingStore = useLoadingStore();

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
    // params 包含 pageIndex 和 pageSize，以及 searchStore.lastQueryArgs 中的查詢條件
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

    return await iamnc2020.query(apiParams);
  }, // API查詢函數：查詢使用者權限申請記錄
  10 // 預設每頁顯示 10 筆資料
);

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  loadingStore.show('正在載入資料...');
  try {
    await originalHandlePageChange(page, size);
  } finally {
    loadingStore.hide();
  }
}

/**
 * 處理列表項目選擇
 */
async function handleSelectItem(item) {
  loadingStore.show('正在載入申請記錄...');

  try {
    if (!item.applyNo) {
      alertStore.show('缺少申請單號，無法查詢詳細資料', 'error');
      return;
    }

    const response = await iamnc2020.queryDetailByKey(item.applyNo);

    let detailPayload;

    if (response && response.result !== false && response.data) {
      detailPayload = {
        selectedApplyData: response.data,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };
    } else {
      detailPayload = {
        selectedApplyData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };
      alertStore.show('查詢申請詳細資料失敗，使用列表資料回填', 'warning');
    }

    searchStore.emitSelection(detailPayload, 'list');
    searchStore.clearModalCallback();
    router.push({ name: 'IAMNC2020S01' });
  } catch (error) {
    // eslint-disable-next-line no-console
    console.error('handleSelectItem error:', error);

    const fallbackData = {
      selectedApplyData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();
    alertStore.show('查詢申請明細失敗，使用列表資料回填', 'warning');
    router.push({ name: 'IAMNC2020S01' });
  } finally {
    loadingStore.hide();
  }
}
</script>
