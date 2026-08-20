import { defineStore } from 'pinia';

export const queryStore = defineStore('query', {
  state: () => ({
    searchParams: {},
    selectionItem: {},
    // 為了向後兼容，添加 loginUserId 屬性
    loginUserId: null,
    // 儲存搜尋的使用者列表（IAMNC2020S03）
    searchedUsers: {
      list: [], // 所有使用者列表
      searchKeyword: '', // 搜尋關鍵字
      ouId: null, // 組織單位ID
      userId: null, // 申請人ID
      timestamp: null // 儲存時間戳
    }
  }),
  getters: {
    hasSelectedItem: (state) => {
      return Object.keys(state.selectionItem).length > 0;
    },
    // 為了向後兼容 IAMNC2010，添加 SelectionItem getter
    SelectionItem: (state) => {
      return state.selectionItem;
    },
    // 檢查是否有已儲存的搜尋使用者資料
    hasSearchedUsers: (state) => {
      return state.searchedUsers.list && state.searchedUsers.list.length > 0;
    }
  },
  actions: {
    setSearchParams(params) {
      this.searchParams = params;
    },
    setSelectionItem(item) {
      this.selectionItem = item;
      // 同時設置 loginUserId（如果存在的話）
      if (item.userId) {
        this.loginUserId = item.userId;
      }
    },
    clearSelectedItem() {
      this.selectionItem = {};
      this.loginUserId = null;
    },
    clear() {
      this.searchParams = {};
      this.selectionItem = {};
      this.loginUserId = null;
    },
    // 設置 loginUserId 的方法
    setLoginUserId(userId) {
      this.loginUserId = userId;
    },
    // 儲存搜尋的使用者列表
    setSearchedUsers(data) {
      this.searchedUsers = {
        list: data.list || [],
        searchKeyword: data.searchKeyword || '',
        ouId: data.ouId || null,
        userId: data.userId || null,
        timestamp: new Date().toISOString()
      };
    },
    // 清除搜尋的使用者列表
    clearSearchedUsers() {
      this.searchedUsers = {
        list: [],
        searchKeyword: '',
        ouId: null,
        userId: null,
        timestamp: null
      };
    }
  }
});
