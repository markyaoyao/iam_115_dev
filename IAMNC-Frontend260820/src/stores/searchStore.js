import { defineStore } from 'pinia';

export const useSearchStore = defineStore('search', {
  state: () => ({
    queryResults: [],
    queryResponse: null,
    selectedItem: null,
    lastQueryArgs: null,
    dropdownData: {},
    applyItems: [], // 新增：供 ApplyItemSelectorModal 使用的申請項目清單

    // S02 / S02List → S01（會跳頁）
    pendingEvent: null,

    // QueryModal → S01（不跳頁）
    modalCallback: null,

    // 記錄哪個組件註冊了 modalCallback（防止重複註冊）
    modalCallbackOwner: null // 例如: 'IAMNC1010S01'
  }),

  actions: {
    /**
     * 統一入口：S02 / S02List / QueryModal 三種方式回填資料
     */
    emitSelection(data, source) {
      if (source === 'modal') {
        // QueryModal：不跳頁 → 直接回填
        if (this.modalCallback) {
          this.modalCallback(data);
        }
        return;
      }

      if (source === 'list') {
        // 列表頁：跳頁 → S01 需在 activated 再 consume
        this.pendingEvent = data;
        return;
      }
    },

    /**
     * S01 activated/mounted 時呼叫
     * 一次性讀取 S02/S02List 回填的資料
     */
    consumePendingEvent() {
      const ev = this.pendingEvent;
      this.pendingEvent = null;
      return ev;
    },

    /**
     * QueryModal 用的 callback
     * @param {Function} callback - 回調函數
     * @param {string} owner - 組件名稱（如 'IAMNC1030S01'）
     */
    registerModalCallback(callback, owner = 'unknown') {
      // 修正：總是允許重新註冊（keep-alive 場景下需要）
      this.modalCallback = callback;
      this.modalCallbackOwner = owner;

      if (import.meta.env.DEV) {
        // eslint-disable-next-line no-console
        console.log(`[searchStore] 註冊 ${owner} 的 modalCallback`);
      }
    },

    clearModalCallback() {
      this.modalCallback = null;
      this.modalCallbackOwner = null;
    },

    // ==========================
    // CacheManager 需要的檢查方法
    // ==========================

    hasPendingEvent() {
      return this.pendingEvent !== null;
    },

    hasModalCallback() {
      return this.modalCallback !== null;
    },

    hasResidualData() {
      return this.pendingEvent !== null || this.modalCallback !== null;
    },

    // ==========================
    // 一般狀態管理
    // ==========================

    setResults(results, response = null) {
      this.queryResults = results;
      this.queryResponse = response;
    },

    setLastQueryArgs(args) {
      this.lastQueryArgs = args;
    },

    setDropdownDataData(listData) {
      Object.assign(this.dropdownData, listData);
    },

    clearLocal() {
      this.queryResults = [];
      this.queryResponse = null;
      this.lastQueryArgs = null;
      this.dropdownData = {};
    },

    /**
     * CacheManager 切換模組時執行（只清除搜尋相關狀態）
     */
    clear() {
      this.pendingEvent = null;
      this.modalCallback = null;

      this.queryResults = [];
      this.queryResponse = null;
      this.lastQueryArgs = null;
      this.dropdownData = {};
    },

    /**
     * 完全重置（除非你要清空整個 SearchStore）
     */
    fullReset() {
      this.clear();
      this.selectedItem = null;
    },

    /**
     * for2010
     */
    setApplyItems(items = []) {
      this.applyItems = Array.isArray(items) ? items : [];
    }
  }
});
