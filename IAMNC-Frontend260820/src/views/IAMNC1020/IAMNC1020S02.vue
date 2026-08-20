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
            {{ item.functionId }}
          </td>
          <td class="text-center align-middle">
            {{ item.functionName }}
          </td>
          <td class="text-center align-middle">
            {{ item.sortOrder || '-' }}
          </td>
          <td class="text-center align-middle">
            {{ item.isVisible === true || item.isVisible === 'Y' ? 'Y' : 'N' }}
          </td>
          <td class="text-center text-nowrap align-middle">
            {{ getTargetUserMarkText(item.targetUserMark) }}
          </td>
          <td class="text-center align-middle">
            {{ item.remoteCallFlag }}
          </td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { iamnc1020 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import { useRouter, useRoute } from 'vue-router';
import { useSearchStore } from '../../stores/searchStore';
import { useSystemStore } from '../../stores/systemStore';
import { useAlertStore } from '../../stores/alertStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const route = useRoute();
const searchStore = useSearchStore();
const systemStore = useSystemStore();
const alertStore = useAlertStore();

// Loading 狀態：用於選取項目時的載入動畫
const isSelectingItem = ref(false);

// 查詢條件狀態
const queryConditions = ref({
  systemId: '',
  systemName: '',
  functionId: '',
  functionName: '',
  parentFunctionId: '',
  isSingleAuth: '',
  targetUserMark: '',
  targetUserMarkName: '',
  remoteCallMark: '',
  remoteCallMarkName: ''
});

// 表格欄位定義 - 對應 VB 版 IAMI1020S01.aspx GridView 欄位
const tableColumns = [
  {
    key: 'select',
    title: '選取',
    style: { width: '80px', textAlign: 'center' }
  },
  {
    key: 'functionId',
    title: '程式功能代號',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'functionName',
    title: '程式功能名稱',
    style: { width: '40%', textAlign: 'center' }
  },
  {
    key: 'sortOrder',
    title: '排序編號',
    style: { width: '15%', textAlign: 'center' }
  },
  {
    key: 'isVisible',
    title: '是否顯示',
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'targetUserMark',
    title: '使用對象註記',
    style: { textAlign: 'center' }
  },
  {
    key: 'remoteCallMark',
    title: '遠端呼叫註記',
    style: { width: '10%', textAlign: 'center' }
  }
];

// 從 useListPage 取得必要的功能
const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1020.getFunctionsList, // API查詢函數：取得程式功能列表資料
  20 // 預設每頁顯示 20 筆資料
);

// 初始化查詢條件
const initQueryConditions = () => {
  const params = route.query;
  if (params) {
    queryConditions.value = {
      systemId: params.systemId || '',
      systemName: params.systemName || '',
      functionId: params.functionId || '',
      functionName: params.functionName || '',
      parentFunctionId: params.parentFunctionId || '',
      isSingleAuth: params.isSingleAuth || '',
      targetUserMark: params.targetUserMark || '',
      targetUserMarkName: params.targetUserMarkName || '',
      remoteCallMark: params.remoteCallMark || '',
      remoteCallMarkName: params.remoteCallMarkName || ''
    };
  }
};

// 取得使用對象註記文字 - 從 systemStore 動態 mapping
const getTargetUserMarkText = (code) => {
  const targetCode = code;

  // 優先從 systemStore 取得 mapping
  if (systemStore.targetUserMarks && systemStore.targetUserMarks.length > 0) {
    const mark = systemStore.targetUserMarks.find((item) => item.value === targetCode);
    if (mark && mark.label) {
      return mark.label;
    }
  }

  return targetCode;
};

/**
 * 列表頁（S02）點擊「選取」時的核心流程
 *
 * 流程邏輯：
 * 1. 呼叫 API 取得詳細資料（若失敗則 fallback）
 * 2. 使用 searchStore.emitSelection(data, 'list')
 *    → 這一步會把資料放進 pendingEvent
 * 3. 導航回 S01
 * 4. S01 在 onActivated 消費 pendingEvent
 */
async function handleSelectItem(item) {
  // 開始載入
  isSelectingItem.value = true;
  loadingStore.show('正在載入系統詳細資料...');

  try {
    const systemId = searchStore.lastQueryArgs?.SystemId;

    if (!systemId) {
      alertStore.show('缺少系統ID，無法查詢程式功能詳細資料', 'error');
      return;
    }

    // 調用程式功能詳細資料 API
    const response = await iamnc1020.getFunctionDetail(systemId, item.functionId);

    let detailPayload;

    // 檢查 API 是否成功
    if (response && response.result !== false && response.data) {
      // API 成功，存儲完整的程式功能詳細資料
      detailPayload = {
        selectedFunctionData: response.data, // 完整資料
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('已載入程式功能詳細資料', 'success');
    } else {
      // API 失敗 → fallback
      detailPayload = {
        selectedFunctionData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('查詢程式功能詳細資料失敗，使用列表資料回填', 'warning');
    }

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(detailPayload, 'list');

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    // ★★★ 跳回 S01
    router.push({ name: 'IAMNC1020S01' });
  } catch {
    // 萬用 fallback
    const fallbackData = {
      selectedFunctionData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();

    alertStore.show('查詢失敗，使用列表資料回填', 'warning');

    router.push({ name: 'IAMNC1020S01' });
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
</script>
