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
          <td class="text-center align-middle">
            {{ item.branchCodeName }}
          </td>
          <td class="text-center align-middle">
            {{ item.userKind }}
          </td>
          <td class="text-center align-middle">
            {{ item.userId }}
          </td>
          <td class="text-center align-middle">
            {{ item.userName }}
          </td>
          <td class="text-center align-middle">
            {{ item.ouId }}
          </td>
          <td class="text-center align-middle">
            {{
              item.mgrId && item.mgrName
                ? `${item.mgrId} - ${item.mgrName}`
                : item.mgrId
                  ? `${item.mgrId}`
                  : ''
            }}
          </td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { iamnc1050 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter, useRoute } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';
import { useSystemStore } from '@/stores/systemStore';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const route = useRoute();

const systemStore = useSystemStore();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

// Loading 狀態：選取項目時顯示
const isSelectingItem = ref(false);

// 查詢條件狀態
const queryConditions = ref({
  branchCode: '',
  userId: '',
  userName: '',
  userKind: '',
  ouId: '',
  mgrId: '',
  isIdEnabled: '',
  validEDate: ''
});

// 表格欄位定義 - 使用者列表
const tableColumns = [
  {
    key: 'select',
    label: '選取',
    style: { width: '5%', textAlign: 'center' }
  },
  {
    key: 'branchCode',
    label: '分區別',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'userKind',
    label: '身分別',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'userId',
    label: '使用者代號',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'userName',
    label: '使用者名稱',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'ouId',
    label: '隸屬組織',
    style: { width: '15%', textAlign: 'center' }
  },
  {
    key: 'mgrId',
    label: '主管',
    style: { width: '15%', textAlign: 'center' }
  }
];

// 從 useListPage 取得必要的功能
const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  iamnc1050.searchUsers, // API查詢函數：取得使用者列表資料
  10 // 預設每頁顯示 10 筆資料
);

// 初始化查詢條件
const initQueryConditions = () => {
  const params = route.query;
  if (params) {
    queryConditions.value = {
      branchCode: params.BranchCode || '',
      userId: params.UserId || '',
      userName: params.UserName || '',
      userKind: params.UserKind || '',
      ouId: params.OuId || '',
      mgrId: params.MgrId || '',
      isIdEnabled: params.IsIdEnabled || '',
      validEDate: params.ValidEDate || ''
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
  loadingStore.show('正在載入使用者資料...');
  try {
    const branchCode = item.branchCode || searchStore.lastQueryArgs?.branchCode;
    const userId = item.userId || searchStore.lastQueryArgs?.userId;

    if (!branchCode || !userId) {
      alertStore.show('缺少必要參數，無法查詢使用者詳細資料', 'error');
      return;
    }

    // 檢查是否有詳細資料 API (getUserDetail)
    if (iamnc1050.getUserDetail && typeof iamnc1050.getUserDetail === 'function') {
      // 有詳細資料 API，調用取得完整資料
      const response = await iamnc1050.getUserDetail(branchCode, userId);

      let detailPayload;

      // 檢查 API 是否成功
      if (response && response.result !== false && response.data) {
        // API 成功，存儲完整的使用者詳細資料
        detailPayload = {
          selectedUserData: response.data, // 完整資料
          isFromListPage: true,
          lastQueryArgs: searchStore.lastQueryArgs
        };

        alertStore.show('已載入使用者詳細資料', 'success');
      } else {
        // API 失敗 → fallback 使用列表資料
        detailPayload = {
          selectedUserData: item,
          isFromListPage: true,
          lastQueryArgs: searchStore.lastQueryArgs
        };

        alertStore.show('查詢使用者詳細資料失敗，使用列表資料回填', 'warning');
      }

      // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
      searchStore.emitSelection(detailPayload, 'list');

      // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
      searchStore.clearModalCallback();

      // ★★★ 跳回 S01
      router.push({ name: 'IAMNC1050S01', state: { isRouterPush: true } });
    } else {
      // 沒有詳細資料 API，直接使用列表資料
      const fallbackData = {
        selectedUserData: item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      };

      searchStore.emitSelection(fallbackData, 'list');
      searchStore.clearModalCallback();

      alertStore.show('已載入使用者資料', 'success');

      router.push({ name: 'IAMNC1050S01' });
    }
  } catch {
    // 萬用 fallback - 網路錯誤或其他異常
    const fallbackData = {
      selectedUserData: item,
      isFromListPage: true,
      lastQueryArgs: searchStore.lastQueryArgs
    };

    searchStore.emitSelection(fallbackData, 'list');
    searchStore.clearModalCallback();

    alertStore.show('查詢失敗，使用列表資料回填', 'warning');

    router.push({ name: 'IAMNC1050S01' });
  } finally {
    // 無論成功或失敗，都要關閉 loading
    // 注意：由於會跳轉頁面，這裡可能不會執行到，但保險起見還是加上
    isSelectingItem.value = false;
    loadingStore.hide();
  }
}

// 取得分區別名字 - 從 systemStore 動態 mapping
const getBranchName = (code) => {
  const branchCode = code;

  // 優先從 systemStore 取得 mapping
  if (systemStore.allBranchCodeOptions && systemStore.allBranchCodeOptions.length > 0) {
    const branch = systemStore.allBranchCodeOptions.find((item) => item.value === branchCode);
    if (branch && branch.label) {
      return branch.label;
    }
  }
  return branchCode;
};

// 取得使用者身份別 - 從 systemStore 動態 mapping
const getUserKindName = (code) => {
  const userKindCode = code;

  // 優先從 systemStore 取得 mapping
  if (systemStore.allUserKinds && systemStore.allUserKinds.length > 0) {
    const userKind = systemStore.allUserKinds.find((item) => item.value === userKindCode);
    if (userKind && userKind.label) {
      return userKind.label;
    }
  }
  return userKindCode;
};

// 取得使用者身份別 - 從 systemStore 動態 mapping
const getOrgName = (code) => {
  const orgCode = code;

  // 優先從 systemStore 取得 mapping
  if (systemStore.allOrganizations && systemStore.allOrganizations.length > 0) {
    const org = systemStore.allOrganizations.find((item) => item.value === orgCode);
    if (org && org.label) {
      return org.label;
    }
  }
  return orgCode;
};

// 顯示列表：將 branchCode 轉換為 branchName
const displayList = computed(() => {
  return list.value.map((item) => ({
    ...item,
    userKind: getUserKindName(item.userKind),
    branchCodeName: getBranchName(item.branchCode),
    ouId: getOrgName(item.ouId)
  }));
});

// 組件掛載時初始化
onMounted(() => {
  initQueryConditions();
});
</script>

<style scoped>
/* 帳號狀態 badge 樣式 */
.badge {
  font-size: 0.75rem;
  font-weight: 500;
}
</style>
