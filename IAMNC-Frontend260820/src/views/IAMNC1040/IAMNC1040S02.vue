<template>
  <div>
    <DisplayTable
      :items="displayList"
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
            {{ item.ouId }}
          </td>
          <td class="text-center align-middle">
            {{ item.ouName }}
          </td>
          <td class="text-center align-middle">
            {{ convertOuKind(item.ouKind) }}
          </td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue';
import { iamnc1040 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import { useRouter } from 'vue-router';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '../../stores/alertStore';
import { useSystemStore } from '../../stores/systemStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const systemStore = useSystemStore();

const ouKindList = {
  1: '公司',
  2: '組室別',
  3: '虛擬組織'
};

const convertOuKind = (value) => {
  return ouKindList[value];
};

// 選擇中的狀態
const isSelectingItem = ref(false);

// 表格欄位定義 - 對應組織維護查詢結果欄位
const tableColumns = [
  {
    key: 'select',
    title: '選取',
    style: { width: '80px', textAlign: 'center' }
  },
  {
    key: 'ouId',
    title: '組織單位代號',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'ouName',
    title: '組織單位名稱',
    style: { width: '50%', textAlign: 'center' }
  },
  {
    key: 'ouKindName',
    title: '組織單位類型',
    style: { width: '20%', textAlign: 'center' }
  }
];

// 從 useListPage 取得必要的功能
const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1040.query, // API查詢函數：取得組織列表資料
  10 // 預設每頁顯示 10 筆資料
);

// 取得組織類型文字 - 從 systemStore 動態 mapping
const getOuKindText = (code) => {
  const ouKindCode = code;

  // 優先從 systemStore 取得 mapping
  if (systemStore.ouKindList && systemStore.ouKindList.length > 0) {
    const kind = systemStore.ouKindList.find((item) => item.value === ouKindCode);
    if (kind && kind.label) {
      return kind.label;
    }
  }

  return ouKindCode;
};

// 顯示列表：將 ouKind 轉換為 ouKindName
const displayList = computed(() => {
  return list.value.map((item) => ({
    ...item,
    // API 返回的欄位已經是 ouId (小寫)，直接使用
    ouKindName: getOuKindText(item.ouKind)
  }));
});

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

  try {
    // 直接使用列表資料（沒有 getDetail API）
    const normalizedItem = {
      ouId: item.ouId,
      ouName: item.ouName,
      ouKind: item.ouKind,
      branchCode: item.branchCode || '0',
      createUserId: item.createUserId,
      createDate: item.createDate,
      txtUserId: item.txtUserId,
      txtDate: item.txtDate,
      fStart: item.fStart
    };

    const payload = {
      selectedOrgData: normalizedItem,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    // Debug log
    /* eslint-disable no-console */
    console.log('[IAMNC1040S02] 選取項目:', payload);
    /* eslint-enable no-console */

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(payload, 'list');

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    alertStore.show('已載入組織資料', 'success');

    // ★★★ 跳回 S01
    router.push({ name: 'IAMNC1040S01' });
  } catch (error) {
    // 錯誤處理
    /* eslint-disable no-console */
    console.error('[IAMNC1040S02] 選取錯誤:', error);
    /* eslint-enable no-console */

    alertStore.show('選取失敗', 'danger');
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // 注意：由於會跳轉頁面，這裡可能不會執行到，但保險起見還是加上
    isSelectingItem.value = false;
  }
}

// ★★★ 移除自動選取邏輯（暫時註解，等確認 BaseQueryModal 行為後再決定是否保留）
// onActivated(() => {
//   setTimeout(() => {
//     console.log('[IAMNC1040S02] onActivated - 檢查資料筆數');
//     console.log('  - totalCount:', totalCount.value);
//     console.log('  - list.length:', list.value?.length);

//     if (totalCount.value === 1 && list.value?.length === 1) {
//       console.log('[IAMNC1040S02] 偵測到單筆資料，自動選取並返回 S01');
//       const item = list.value[0];
//       handleSelectItem(item);
//     }
//   }, 100);
// });
</script>
