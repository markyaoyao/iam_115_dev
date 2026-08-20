import { ref } from 'vue';

/**
 * 按鈕載入狀態 composable
 * 用於統一管理按鈕的載入狀態，防止重複點擊
 *
 * @param {Array<string>|Object} buttonNamesOrDisableMap - 按鈕名稱陣列 或 controlDisableMap 物件
 * @returns {Object} - 包含載入狀態和執行函式
 */
export function useButtonLoadingState(buttonNamesOrDisableMap = []) {
  // 建立載入狀態物件
  const loadingState = ref({});

  // 提取按鈕名稱
  let buttonNames = [];
  if (Array.isArray(buttonNamesOrDisableMap)) {
    // 如果傳入的是陣列，直接使用
    buttonNames = buttonNamesOrDisableMap;
  } else if (typeof buttonNamesOrDisableMap === 'object' && buttonNamesOrDisableMap !== null) {
    // 如果傳入的是 controlDisableMap 物件，從中提取按鈕名稱
    const allButtonNames = new Set();
    Object.values(buttonNamesOrDisableMap).forEach(stateMap => {
      if (typeof stateMap === 'object') {
        Object.keys(stateMap).forEach(key => {
          // 排除控制輸入欄位的按鈕 (通常以 cmd 開頭但不是操作按鈕)
          if (
            key.startsWith('cmd') &&
            !key.startsWith('cmdSystem') &&
            !key.startsWith('cmdRole') &&
            !key.startsWith('cmdOu') &&
            !key.startsWith('cmdFunction')
          ) {
            allButtonNames.add(key);
          }
        });
      }
    });
    buttonNames = Array.from(allButtonNames);
  }

  // 初始化所有按鈕的載入狀態為 false
  buttonNames.forEach(name => {
    loadingState.value[name] = false;
  });

  /**
   * 執行帶載入狀態的按鈕動作
   * @param {string} buttonName - 按鈕名稱
   * @param {Function} action - 要執行的動作函式
   * @param {number} minDelay - 最小載入時間 (ms)，避免閃爍
   * @returns {Promise}
   */
  const executeWithLoading = async (buttonName, action, minDelay = 200) => {
    // 如果已在載入中，直接返回
    if (loadingState.value[buttonName]) {return;}

    loadingState.value[buttonName] = true;
    const startTime = Date.now();

    try {
      await action();
    } finally {
      // 確保最小載入時間，避免 UI 閃爍
      const elapsedTime = Date.now() - startTime;
      if (elapsedTime < minDelay) {
        await new Promise(resolve => setTimeout(resolve, minDelay - elapsedTime));
      }

      loadingState.value[buttonName] = false;
    }
  };

  /**
   * 檢查特定按鈕是否在載入中
   * @param {string} buttonName - 按鈕名稱
   * @returns {boolean}
   */
  const isLoading = buttonName => {
    return loadingState.value[buttonName] || false;
  };

  /**
   * 檢查是否有任何按鈕在載入中
   * @returns {boolean}
   */
  const isAnyLoading = () => {
    return Object.values(loadingState.value).some(loading => loading);
  };

  /**
   * 手動設置按鈕載入狀態
   * @param {string} buttonName - 按鈕名稱
   * @param {boolean} loading - 載入狀態
   */
  const setLoading = (buttonName, loading) => {
    if (Object.prototype.hasOwnProperty.call(loadingState.value, buttonName)) {
      loadingState.value[buttonName] = loading;
    }
  };

  /**
   * 重置所有按鈕載入狀態
   */
  const resetAll = () => {
    Object.keys(loadingState.value).forEach(key => {
      loadingState.value[key] = false;
    });
  };

  return {
    loadingState,
    executeWithLoading,
    isLoading,
    isAnyLoading,
    setLoading,
    resetAll
  };
}
