import { ref, onMounted, onActivated } from 'vue';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';

/**
 * useListPage composable 用法詳解：
 *
 * useListPage 是一個分頁列表管理的 composable，參數說明：
 *
 * @param {Function} queryFn     傳入API列表查詢函式
 * @param {Number}   defaultPageSize 預設每頁顯示筆數（預設為 10）
 *
 * 回傳值說明：
 * - list: 當前頁面的資料陣列
 * - totalCount: 總記錄數（用於分頁計算）
 * - pageIndex: 當前頁碼
 * - pageSize: 每頁顯示筆數
 * - isLoading: 載入狀態布林值
 * - refresh: 重新整理當前頁面的函數
 * - handlePageChange: 分頁變更處理函數
 *
 * 執行流程：
 * 1. 組件載入時自動呼叫查詢函式取得第一頁資料
 * 2. 如果是從 BaseQueryModal 跳轉過來，會使用 searchStore 中的查詢結果
 * 3. 列表項目的選擇處理應在各頁面自行實現 handleSelectItem 函數
 */
export function useListPage(
  queryFn,
  defaultPageSize = 10,
  { listName = 'items', resetPageIndexBeforeRefresh = false } = {}
) {
  const search = useSearchStore();
  const alert = useAlertStore();

  // 分頁狀態
  const list = ref([]);
  const totalCount = ref(0);
  const pageIndex = ref(1);
  const pageSize = ref(defaultPageSize);
  const isLoading = ref(false); // 添加載入狀態

  // 獲取分頁資料
  async function fetchPageData(page = 1, customPageSize) {
    const args = search.lastQueryArgs || {};

    isLoading.value = true; // 開始載入
    try {
      // 支援大小寫不同的 pageSize 參數名稱
      const argsPageSize = args.pageSize || args.PageSize;
      const effectivePageSize = customPageSize || argsPageSize || pageSize.value;
      
      // 更新當前的 pageSize 值
      pageSize.value = parseInt(effectivePageSize, 10) || defaultPageSize;
      
      // 構建查詢參數，確保 pageIndex 和 pageSize 總是存在且為字串
      const queryParams = {
        pageIndex: page.toString(),
        pageSize: pageSize.value.toString()
      };

      // 只添加有值的查詢條件，但排除舊的分頁參數
      if (args && typeof args === 'object') {
        Object.keys(args).forEach((key) => {
          // 排除所有分頁相關的參數（大小寫都排除）
          const isPageParam = key.toLowerCase() === 'pageindex' || key.toLowerCase() === 'pagesize';
          if (!isPageParam && args[key] != null && args[key] !== '') {
            queryParams[key] = args[key];
          }
        });
      }

      const response = await queryFn(queryParams);

      if (response.success !== false && response) {
        // ✅ 修正：處理 data 為 null 的情況
        if (response.data === null || response.data === undefined) {
          list.value = [];
          totalCount.value = 0;
          pageIndex.value = page;
          return; // data 為 null 代表呼叫端主動略過查詢，直接結束不顯示警告
        } else if (Array.isArray(response.data[listName])) {
          // data.items 存在且為陣列
          list.value = response.data[listName];
          totalCount.value = response.data.totalCount || response.totalCount || 0;
        } else if (Array.isArray(response.data)) {
          // data 本身是陣列
          list.value = response.data;
          totalCount.value = response.totalCount || 0;
        } else {
          // 其他情況：空陣列
          list.value = [];
          totalCount.value = 0;
        }
        
        pageIndex.value = page;

        if (list.value.length === 0) {
          alert.show('查無資料', 'warning');
        }
      } else {
        // API 失敗時，維持空列表狀態並顯示錯誤訊息
        list.value = [];
        totalCount.value = 0;
        alert.show('查詢失敗', 'danger');
      }
    } catch {
      // 網路或其他錯誤時，維持空列表狀態
      list.value = [];
      totalCount.value = 0;
      alert.show('資料讀取失敗', 'danger');
    } finally {
      isLoading.value = false; // 結束載入
    }
  }

  // 處理分頁變更
  async function handlePageChange(newPage) {
    // 清除 store 中的靜態資料，改為動態查詢
    search.setResults([], null);
    await fetchPageData(newPage);
  }

  // 重新整理
  async function refresh() {
    if (resetPageIndexBeforeRefresh) {
      pageIndex.value = 1;
    }
    await fetchPageData(pageIndex.value, pageSize.value);
  }

  // 防止重複初始化的標記
  let initializationPromise = null;

  // 初始化資料載入邏輯（支援 keep-alive）
  const initializeData = () => {
    // 如果已經在初始化中，返回同一個 promise
    if (initializationPromise) {
      return initializationPromise;
    }

    // 檢查 searchStore 中是否有查詢結果（來自 BaseQueryModal）
    if (search.queryResults !== null && search.queryResults !== undefined) {
      // ✅ 修正：從 lastQueryArgs 同步 pageSize（如果存在）
      const argsPageSize = search.lastQueryArgs?.pageSize || search.lastQueryArgs?.PageSize;
      if (argsPageSize) {
        pageSize.value = parseInt(argsPageSize, 10) || defaultPageSize;
      }
      
      // 使用 store 中的最新資料，避免重複查詢
      list.value = search.queryResults;

      // ✅ 修正：優先從 queryResponse 取得正確的 totalCount
      if (search.queryResponse) {
        // 嘗試多種可能的 totalCount 位置
        totalCount.value =
          search.queryResponse.data?.totalCount ||
          search.queryResponse.totalCount ||
          0; // 如果都找不到，設為 0
        
        // ✅ 修正：totalCount 為 0 是正常情況（查無資料），不需要重新查詢
        // 只有在資料結構完全異常（queryResponse 不存在）時才重新查詢
      } else {
        // 沒有 queryResponse，無法確定總筆數，需要重新查詢
        search.setResults([], null);
        initializationPromise = fetchPageData(1).finally(() => {
          initializationPromise = null;
        });
        return initializationPromise;
      }

      pageIndex.value = 1;
      isLoading.value = false;
      return Promise.resolve();
    } else {
      // 沒有 store 資料時才重新查詢
      initializationPromise = fetchPageData(1).finally(() => {
        // 查詢完成後重置 promise，允許後續的手動重新整理
        initializationPromise = null;
      });
      return initializationPromise;
    }
  };

  // 組件掛載時執行（第一次進入）
  onMounted(() => {
    initializeData();
  });

  // keep-alive 環境下重新激活時執行
  onActivated(() => {
    // 只有在沒有正在進行的初始化時才重新初始化
    if (!initializationPromise) {
      // 檢查是否有新的查詢結果（包含空陣列的情況）
      // 只要有 queryResponse 就表示有新的查詢結果需要處理
      if (search.queryResponse !== null) {
        initializeData();
      }
    }
  });

  return {
    list,
    totalCount,
    pageIndex,
    pageSize, // 添加 pageSize 到返回值
    isLoading, // 添加到回傳值
    refresh,
    handlePageChange
  };
}
