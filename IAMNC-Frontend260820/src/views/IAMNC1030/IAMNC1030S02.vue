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
          <td class="text-left align-middle">
            {{ item.apId }}
          </td>
          <td class="text-left align-middle">
            {{ convertRoleType(item.roleType) }}
          </td>
          <td class="text-left align-middle">
            {{ item.roleId }}
          </td>
          <td class="text-left align-middle">
            {{ item.roleName }}
          </td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { iamnc1030 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter, useRoute } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const route = useRoute();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

// Loading 狀態：用於選取項目時的載入動畫
const isSelectingItem = ref(false);

// 查詢條件狀態
const queryConditions = ref({
  apId: '',
  systemName: '',
  roleKind: '',
  roleId: '',
  roleName: '',
  isAccessRestricted: ''
});

const roleTypeList = {
  1: '系統預設角色',
  2: '單位自訂角色'
};


const convertRoleType = (value) => {
  return roleTypeList[value];
};

// 表格欄位定義 - 角色列表
const tableColumns = [
  {
    key: 'select',
    title: '選取',
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'apId',
    title: '系統代號',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'roleType',
    title: '角色類型',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'roleId',
    title: '角色代號',
    style: { width: '25%', textAlign: 'center' }
  },
  {
    key: 'roleName',
    title: '角色名稱',
    style: { width: '45%', textAlign: 'center' }
  }
];

// 從 useListPage 取得必要的功能
const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1030.queryRoles, // API查詢函數：取得角色列表資料
  10 // 預設每頁顯示 10 筆資料
);

// 初始化查詢條件
const initQueryConditions = () => {
  const params = route.query;
  if (params) {
    queryConditions.value = {
      apId: params.apId || '',
      systemName: params.systemName || '',
      roleKind: params.roleKind || '',
      roleId: params.roleId || '',
      roleName: params.roleName || '',
      isAccessRestricted: params.isAccessRestricted || ''
    };
  }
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
  loadingStore.show('載入中...');
  try {
    const apId = searchStore.lastQueryArgs?.apId || item.apId;

    if (!apId) {
      alertStore.show('缺少系統ID，無法查詢角色詳細資料', 'error');
      return;
    }

    // 調用角色詳細資料 API
    const response = await iamnc1030.getRoleDetail(
      apId,
      item.roleId,
      item.ouId,
      item.roleType
    );

    let detailPayload;

    // 檢查 API 是否成功
    if (response && response.result !== false && response.data) {
      // API 成功，存儲完整的角色詳細資料
      detailPayload = {
        selectedRoleData: response.data, // 完整資料
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('已載入角色詳細資料', 'success');
    } else {
      // API 失敗 → fallback
      detailPayload = {
        selectedRoleData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      alertStore.show('查詢角色詳細資料失敗，使用列表資料回填', 'warning');
    }

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(detailPayload, 'list');

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    // ★★★ 跳回 S01
    router.push({ name: 'IAMNC1030S01' });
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

    router.push({ name: 'IAMNC1030S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // 注意：由於會跳轉頁面，這裡可能不會執行到，但保險起見還是加上
    isSelectingItem.value = false;
    loadingStore.hide();
  }
}

// /**
//  * 處理列表項目選擇
//  * 1. 調用 getRoleDetail API 取得完整角色資料
//  * 2. 將詳細資料存入 searchStore.selectedItem
//  * 3. 導航回 S01 頁面進行資料回填
//  */
// async function handleSelectItem(item) {
//   try {
//     // 顯示載入狀態
//     alertStore.show('正在載入角色詳細資料...', 'info');
//     const systemId = searchStore.lastQueryArgs?.SystemId || item.systemId;

//     if (!systemId) {
//       alertStore.show('缺少系統ID，無法查詢角色詳細資料', 'error');
//       return;
//     }

//     // 調用角色詳細資料 API
//     const response = await iamnc1030.getRoleDetail(systemId, item.roleId);

//     // 檢查 API 是否成功
//     if (response && response.result !== false && response.data) {
//       // API 成功，存儲完整的角色詳細資料
//       const detailData = {
//         ...searchStore.lastQueryArgs, // 保留上次查詢條件
//         selectedRoleData: response.data, // 存儲從 API 取得的完整詳細資料
//         isFromListPage: true // 標記這是來自列表頁選擇的資料
//       };

//       // 同步設置詳細資料並立即觸發所有監聽器
//       searchStore.selectItem(detailData);

//       // 顯示成功訊息並導航回 S01 頁面
//       alertStore.show('已載入角色詳細資料', 'success');
//       router.push({ name: 'IAMNC1030S01' });
//     } else {
//       // API 回傳失敗或沒有詳細資料 API，使用列表資料作為備用
//       const fallbackData = {
//         ...searchStore.lastQueryArgs, // 保留上次查詢條件
//         selectedRoleData: item, // 直接使用列表項目資料
//         isFromList: true // 標記這是來自列表的備用資料
//       };

//       // 同步設置備用資料並立即觸發所有監聽器
//       searchStore.selectItem(fallbackData);

//       // 顯示備用資料訊息並導航回 S01 頁面
//       alertStore.show('已載入角色資料（使用列表資料）', 'warning');
//       router.push({ name: 'IAMNC1030S01' });
//     }
//   } catch {
//     // 網路錯誤或其他異常，使用列表資料作為備用
//     const fallbackData = {
//       ...searchStore.lastQueryArgs, // 保留上次查詢條件
//       selectedRoleData: item, // 直接使用列表項目資料
//       isFromList: true // 標記這是來自列表的備用資料
//     };

//     // 同步設置備用資料並立即觸發所有監聽器
//     searchStore.selectItem(fallbackData);

//     // 顯示備用資料訊息並導航回 S01 頁面
//     alertStore.show('查詢角色詳細資料失敗，使用列表資料回填', 'warning');
//     router.push({ name: 'IAMNC1030S01' });
//   }
// }

// 組件掛載時初始化
onMounted(() => {
  initQueryConditions();
});
</script>
