import { defineStore } from 'pinia';
import { ref } from 'vue';

/**
 * 全域 Loading Store
 * 用於統一管理全畫面 Loading 狀態
 * 支援計數器機制，避免多重請求時 loading 被提前關閉
 */
export const useLoadingStore = defineStore('loading', () => {
  const isLoading = ref(false);
  const loadingText = ref('載入中...');

  // 計數器：追蹤同時進行的 loading 請求數量
  let counter = 0;

  /**
   * 顯示 Loading
   * @param {string} text - Loading 文字訊息
   */
  function show(text = '載入中...') {
    counter++;
    loadingText.value = text;
    isLoading.value = true;
  }

  /**
   * 隱藏 Loading
   * @param {boolean} force - 是否強制關閉（忽略計數器）
   */
  function hide(force = false) {
    if (force) {
      counter = 0;
      isLoading.value = false;
      return;
    }
    counter = Math.max(0, counter - 1);
    if (counter === 0) {
      isLoading.value = false;
    }
  }

  /**
   * 更新 Loading 文字（不影響顯示狀態）
   * @param {string} text - 新的 Loading 文字
   */
  function setText(text) {
    loadingText.value = text;
  }

  /**
   * 包裝非同步操作，自動處理 show/hide
   * @param {Function|Promise} fnOrPromise - 要執行的非同步函數或 Promise
   * @param {string} text - Loading 文字訊息
   * @returns {Promise} 非同步操作的結果
   */
  async function withLoading(fnOrPromise, text = '載入中...') {
    show(text);
    try {
      if (typeof fnOrPromise === 'function') {
        return await fnOrPromise();
      }
      return await fnOrPromise;
    } finally {
      hide();
    }
  }

  return {
    isLoading,
    loadingText,
    show,
    hide,
    setText,
    withLoading
  };
});
