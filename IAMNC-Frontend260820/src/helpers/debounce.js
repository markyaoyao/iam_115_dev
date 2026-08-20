// ========================================
// ✅ 自己實作 debounce 函數
// ========================================

/**
 * 防抖函數
 * @param {Function} func 要執行的函數
 * @param {Number} delay 延遲時間（毫秒）
 * @returns {Function} 防抖後的函數
 */
export function debounce(func, delay = 300) {
  let timeoutId = null;

  return function (...args) {
    // 清除之前的計時器
    if (timeoutId) {
      clearTimeout(timeoutId);
    }

    // 設定新的計時器
    timeoutId = setTimeout(() => {
      func.apply(this, args);
      timeoutId = null;
    }, delay);
  };
}
