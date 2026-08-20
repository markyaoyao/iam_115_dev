<!--
S3 尋找使用者列表
-->

<template>
  <!-- Loading 遮罩層 -->
  <div v-if="isLoading" class="loading-overlay">
    <div class="loading-spinner">
      <div class="spinner-border text-primary" role="status">
        <span class="visually-hidden">載入中...</span>
      </div>
      <p class="loading-text mt-3">Loading...</p>
    </div>
  </div>

  <!-- 搜尋條件區 -->
  <div class="fieldset-area">
    <BaseForm>
      <BaseRow :gutter="20">
        <BaseCol :span="24">
          <div class="responsive-form">
            <div class="form-pair inline-flex-group">
              <label class="pair-label" for="searchUserId">使用者代號</label>
              <BFormInput
                id="searchUserId"
                v-model="searchUserId"
                type="text"
                class="form-input"
                @keyup.enter="performSearch"
              />
              <BButton type="button" @click="performSearch"> 尋找 </BButton>
              <BButton v-if="searchUserId" variant="outline-secondary" @click="clearSearch">
                清除
              </BButton>
            </div>
          </div>
        </BaseCol>
        <BaseCol :span="24">
          <div class="responsive-form">
            <div class="form-pair">
              <label class="pair-label" for="ouIdSelected">組織單位選擇</label>
              <BaseSelect
                id="ouIdSelected"
                v-model="ouIdSelected"
                :options="ouList"
                :clearable="false"
                :searchable="true"
                @update:model-value="onOuChange"
              />
            </div>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>
  </div>

  <!-- 使用 DisplayTable 顯示資料 -->
  <DisplayTable
    :items="userList"
    :total-count="totalCount"
    :page-index="currentPage"
    :page-size="pageSize"
    :is-loading="isLoading"
    :on-refresh="refreshData"
    :on-page-change="goToPage"
  >
    <!-- 表格標題 -->
    <template #table-header>
      <th v-for="field in tableColumns" :key="field.key">{{ field.label }}</th>
    </template>
    <!-- 表格內容 -->
    <template #table-row="{ item }">
      <tr class="user-row" @click="clickUserId(item)">
        <td>{{ userList.indexOf(item) + 1 + (currentPage - 1) * pageSize }}</td>
        <td class="text-primary" style="cursor: pointer">{{ item.value }}</td>
        <td>{{ item.label }}</td>
      </tr>
    </template>
  </DisplayTable>
</template>

<script>
// ⭐ 重要：keep-alive 需要明確的組件名稱來進行快取匹配
export default {
  name: 'IAMNC1060S03'
};
</script>

<script setup>
import { computed, ref , onMounted, onActivated} from 'vue';
import { iamnc1060, iamnc2020 } from '../../api/modules/request';
import { useRouter } from 'vue-router';
import { queryStore } from '../../stores/queryStore';
import { useAlertStore } from '../../stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';

// Alert Store for error notifications
const router = useRouter();
const queryUserStore = queryStore();
const alertStore = useAlertStore();
const systemStore = useSystemStore();

// Loading 狀態：用於主要操作的載入動畫
const isLoading = ref(false);

// 選擇中的狀態
const isSelectingItem = ref(false);

// 基本資料
const ouId = ref(null);
const branchCode = ref(null);
const userId = ref(null);
const mode = ref(null);
const ouList = ref([]);
const ouIdSelected = ref(null);

// 原始完整數據（從後端取得的所有使用者）
const allUsersList = ref([]);
// 搜尋條件
const searchUserId = ref('');

// 快取：篩選結果的快取
const cachedFilteredUsers = ref([]);
const cachedSearchKeyword = ref('');

// 分頁資料（經過篩選和分頁後的數據）
const userList = ref([]);
const currentPage = ref(1);
const pageSize = ref(10);
const totalCount = ref(0);

/** 表格欄位定義 - 對應使用者查詢結果欄位 */
const tableColumns = [
  { key: 'index', label: '項次' },
  { key: 'userId', label: '使用者代碼' },
  { key: 'userName', label: '使用者名稱' },
  //{ key: 'ouId', label: '組織代碼' }
];

/**
 * 組件首次掛載時執行
 * - 初始化表單資料
 * - 註冊 modalCallback
 */
onMounted(async() => {
  // 開始載入
  isLoading.value = true;

  try {
    // 從 queryStore 取得搜尋參數
    const params = queryUserStore.searchParams;
    if (!params.branchCode) {
      alert.show('缺少搜尋參數,請從上一頁重新查詢', 'warning');
      return;
    }
    branchCode.value = params.branchCode;
    ouId.value = params.ouId;
    mode.value = params.mode; // 是要找使用者還是主管

    // 檢查是否有已儲存的搜尋結果
    if (queryUserStore.hasSearchedUsers && queryUserStore.searchedUsers.userId === params.userId) {
      // 還原之前的搜尋狀態
      allUsersList.value = queryUserStore.searchedUsers.list;
      searchUserId.value = queryUserStore.searchedUsers.searchKeyword;
      ouIdSelected.value = queryUserStore.searchedUsers.ouId;
      userId.value = queryUserStore.searchedUsers.userId;

      // 清除快取，確保重新計算
      cachedFilteredUsers.value = [];
      cachedSearchKeyword.value = '';

      // 重新套用篩選和分頁
      applyFilterAndPagination(1, searchUserId.value);
    } else {
      // 載入組織單位選單
      await getOuList();
      ouIdSelected.value = ouId.value; // 預設選擇傳入的 ouId
      // 載入所有使用者資料
      await loadAllUsers();
    }
  } catch {
    // 處理初始化錯誤
  } finally {
    isLoading.value = false;
  }
});

/**
 * keep-alive 恢復時執行
 * - 處理從其他頁面帶回的資料
 * - 重新註冊 modalCallback
 */
onActivated(async () => {

});

// 取得組織單位下拉選單
const getOuList = async () => {
  try {
    // 恢復選項清單
    if (systemStore.allOuIds?.length > 0) {
      ouList.value = systemStore.allOuIds;
    }
  } catch (error) {
    console.error('取得組織單位選單失敗:', error);
  }
};

const onOuChange = async () => {
  if (ouIdSelected.value) {
    searchUserId.value = ''; // 清空搜尋條件

    // 清除快取
    cachedFilteredUsers.value = [];
    cachedSearchKeyword.value = '';

    queryUserStore.clearSearchedUsers(); // 清除舊的搜尋記錄
    await loadAllUsers(); // 重新載入該組織單位的所有使用者
  }
};

// 載入使用者資料
const loadAllUsers = async () => {
  isLoading.value = true;

  console.log('載入使用者資料，參數：', {
    branchCode: branchCode.value,
    ouId: ouIdSelected.value,
    mode: mode.value
  });

  try {
    const params = {
      orgbranchCode: branchCode.value,
      branchCode: branchCode.value,
      orgOuId:  ouIdSelected.value,
      searchMethod: null,
      mode: mode.value // 是要找使用者還是主管
    };

    const response = await iamnc1060.getUsers(params);
    if (response.result && response.data && response) {
      // 保存所有使用者數據，確保包含完整欄位
      allUsersList.value = Array.isArray(response.data)
        ? response.data.map((user) => ({
          value: user.userId,
          label: `${user.userId} - ${user.userName}`, // 統一格式：userId - userName
          userName: user.userName, // 額外保存純名稱
          ouId: ouIdSelected.value // 確保有 ouId 欄位
        }))
        : [];
      // 初始化時顯示第一頁
      applyFilterAndPagination(1, '');
    } else {
      allUsersList.value = [];
      userList.value = [];
      totalCount.value = 0;
      currentPage.value = 1;
    }
  } catch (error) {
    allUsersList.value = [];
    userList.value = [];
    totalCount.value = 0;
    currentPage.value = 1;
    alert.show('載入使用者資料失敗', 'danger');
  } finally {
    isLoading.value = false;
  }
};

// 前端篩選和分頁處理（優化版：使用快取避免重複 filter）
const applyFilterAndPagination = (page = 1, searchKeyword = '') => {
  let filteredUsers;

  // 1. 檢查是否需要重新篩選（只有當搜尋關鍵字改變時才重新 filter）
  // 特別處理：如果快取是空的，也需要重新篩選
  const needsRefilter =
    searchKeyword !== cachedSearchKeyword.value || cachedFilteredUsers.value.length === 0;

  if (needsRefilter) {
    // 搜尋關鍵字改變了，需要重新篩選
    if (searchKeyword && searchKeyword.trim()) {
      const keyword = searchKeyword.toLowerCase().trim();
      filteredUsers = allUsersList.value.filter(
        (user) =>
          (user.value && user.value.toLowerCase().includes(keyword)) ||
          (user.label && user.label.toLowerCase().includes(keyword))
      );
    } else {
      // 無搜尋關鍵字，顯示全部
      filteredUsers = allUsersList.value;
    }

    // 更新快取
    cachedFilteredUsers.value = filteredUsers;
    cachedSearchKeyword.value = searchKeyword;
  } else {
    // 搜尋關鍵字沒變，直接使用快取的篩選結果
    filteredUsers = cachedFilteredUsers.value;
  }

  // 2. 計算總筆數
  totalCount.value = filteredUsers.length;

  // 3. 計算分頁
  if (totalCount.value === 0) {
    // 沒有數據
    userList.value = [];
    currentPage.value = 1;
  } else if (totalCount.value === 1) {
    // 只有一筆數據，顯示頁碼 1
    userList.value = filteredUsers;
    currentPage.value = 1;
  } else {
    // 多筆數據，進行分頁
    const start = (page - 1) * pageSize.value;
    const end = start + pageSize.value;
    userList.value = filteredUsers.slice(start, end);
    currentPage.value = page;
  }

  // 4. 儲存搜尋結果到 queryStore
  queryUserStore.setSearchedUsers({
    list: allUsersList.value,
    filteredList: [],
    userId: userId.value,
    //ouId: ouIdSelected.value
  });
};

// 清除搜尋（回到顯示全部）
const clearSearch = async () => {
  searchUserId.value = '';
  // 清除快取，強制重新篩選
  cachedFilteredUsers.value = [];
  cachedSearchKeyword.value = '';
  applyFilterAndPagination(1, '');
};

// 重新整理資料（重新從後端載入）
const refreshData = async () => {
  await loadAllUsers();
  // 如果有搜尋條件，重新套用篩選
  if (searchUserId.value.trim()) {
    applyFilterAndPagination(currentPage.value, searchUserId.value.trim());
  }
};

// 執行搜尋（前端篩選）
const performSearch = async () => {
  applyFilterAndPagination(1, searchUserId.value.trim());
};

// 分頁控制 - 前端分頁
const goToPage = async (page) => {
  if (page >= 1 && page !== currentPage.value) {
    applyFilterAndPagination(page, searchUserId.value.trim());
  }
};


// 選擇使用者功能
const clickUserId = (item) =>{
  try {
    // 1. 驗證選擇的使用者資料完整性
    if (!item.value || !item.label) {
      alert.show('選擇的使用者資料不完整', 'warning');
      return;
    }

    // 從資料結構中提取 userId 和 userName
    const userId = item.value;
    // 優先使用 userName 欄位，若不存在則從 label 解析（格式: "USER001 - 王小明"）
    const userName = item.userName || item.label.split(' - ')[1] || item.label;

    // 2. 將選擇的使用者資訊存入 queryUserStore
    // 這些資料會在返回 S01 時被 handleUserSelection 處理
    queryUserStore.setSelectionItem({
      userId, // 使用者代號
      ouId: item.ouId, // 組織代碼
      userName, // 使用者名稱
      ouName: '', // 組織名稱 (目前沒有此資料)
      // ✅ 保存所有使用者清單（完整清單）供 S01 的多人模式使用
      allUsersList: allUsersList.value,
      // 保存當前的搜尋條件和狀態
      searchKeyword: searchUserId.value,
      selectedOuId: ouIdSelected.value,
      // 選擇時間戳記
      selectedAt: new Date().toISOString(),
      // 來源頁面標記
      from: 'IAMNC1060S03',
      mode: mode.value // 是要找使用者還是主管
    });

    // 3. 額外保存到 searchedUsers（供返回 S03 時還原狀態）
    queryUserStore.setSearchedUsers({
      list: allUsersList.value,
      filteredList: cachedFilteredUsers.value,
      searchKeyword: searchUserId.value,
      userId,
      ouId: ouIdSelected.value
    });

    // 4. 返回 S01 頁面
    // router.push 會觸發 S01 的 onActivated 生命週期
    // S01 的 onActivated 會檢查 queryUserStore.hasSelectedItem()
    // 然後調用 handleUserSelection() 處理選擇的使用者
    debugger
    // if (from.value === 'IAMNC1060S01') {
    //   router.push({
    //     name: 'IAMNC1060S01',
    //     query: {
    //       action: 'userSelected',
    //       userId,
    //       from: 'S03'
    //     }
    //   });
    // } else if (from.value === 'IAMNC1061S01') {
     
    // }

     router.push({
        name: 'IAMNC1060S01',
        query: {
          action: 'userSelected',
          userId,
          from: 'S03'
        }
      });
   

    // 5. 在 S01 頁面，handleUserSelection 會執行以下動作：
    // - 更新 formData.applyerId = selectedUser.userId
    // - 更新 formData.applyerName = selectedUser.userName
    // - 更新 formData.applyerOuId = selectedUser.ouId
    // - 更新 formData.applyerOuName = selectedUser.ouName
    // - 如果勾選多人模式，可以從 selectedUser.allUsersList 取得完整使用者清單
    // - 清除 queryUserStore 中的選擇項目
    // - 顯示成功訊息給使用者
  } catch {
    alert.show('選擇使用者失敗，請重試', 'danger');
  }
};
</script>

<style lang="scss" scoped>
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

.loading-text {
  color: #00848c;
  font-size: 1rem;
  font-weight: 500;
  margin: 0;
}

.user-row {
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.user-row:hover {
  background-color: #f8f9fa !important;
}

// /* 響應式調整 */
// @media (max-width: 768px) {
//   .table-header {
//     flex-direction: column;
//     align-items: flex-start;
//     gap: 1rem;
//   }

//   .table-actions {
//     width: 100%;
//     justify-content: flex-end;
//   }

//   .pagination {
//     flex-wrap: wrap;
//     justify-content: center;
//   }

//   .pagination .page-item {
//     margin: 0.125rem;
//   }
// }
</style>
