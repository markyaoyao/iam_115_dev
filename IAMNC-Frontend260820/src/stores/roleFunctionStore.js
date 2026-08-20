import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { iamnc2010 } from '../api/modules/request';

export const useRoleFunctionStore = defineStore('roleFunction', () => {
  // 狀態
  const roleFunctionMapping = ref(null);
  const isLoading = ref(false);
  const error = ref(null);

  // 當前查詢參數（用於判斷是否需要重新載入）
  const lastQueryParams = ref(null);

  // Getters
  const hasFunctions = computed(() => {
    return (
      roleFunctionMapping.value &&
      roleFunctionMapping.value.functions &&
      roleFunctionMapping.value.functions.length > 0
    );
  });

  const functionsCount = computed(() => {
    return roleFunctionMapping.value?.functions?.length || 0;
  });

  const functions = computed(() => {
    return roleFunctionMapping.value?.functions || [];
  });

  // Actions
  const loadRoleFunctionMapping = async queryParams => {
    const { systemId, roleKind, roleId } = queryParams;

    // 檢查參數是否完整
    if (!systemId || !roleKind || !roleId) {
      console.warn('[RoleFunctionStore] 參數不完整，無法載入角色功能權限對應關係');
      return null;
    }

    // 檢查是否與上次查詢參數相同，避免重複呼叫
    const currentParams = JSON.stringify(queryParams);
    if (lastQueryParams.value === currentParams && hasFunctions.value) {
      console.log('[RoleFunctionStore] 使用快取的角色功能權限資料');
      return roleFunctionMapping.value;
    }

    // 防止重複呼叫
    if (isLoading.value) {
      console.warn('[RoleFunctionStore] 正在載入中，跳過重複呼叫');
      return null;
    }

    isLoading.value = true;
    error.value = null;

    try {
      console.log('[RoleFunctionStore] 載入角色功能權限對應關係', queryParams);

      const mappingResp = await iamnc2010.currentRoleFunctionMapping(queryParams);
      console.log('[RoleFunctionStore] API 原始回傳:', mappingResp);

      const data = mappingResp?.data ?? mappingResp;
      console.log('[RoleFunctionStore] 解析後的資料:', data);
      console.log('[RoleFunctionStore] 資料結構分析:', {
        hasData: !!data,
        hasFunctions: !!(data && data.functions),
        functionsLength: data?.functions?.length || 0,
        functions: data?.functions || []
      });

      // 更新狀態
      roleFunctionMapping.value = data;
      lastQueryParams.value = currentParams;

      console.log('[RoleFunctionStore] 成功載入角色功能權限對應關係', data);
      console.log('[RoleFunctionStore] 更新後的狀態:', {
        roleFunctionMapping: roleFunctionMapping.value,
        hasFunctions: hasFunctions.value,
        functionsCount: functionsCount.value
      });

      return data;
    } catch (err) {
      console.error('[RoleFunctionStore] 載入角色功能權限對應關係失敗', err);
      error.value = err.message || '載入角色功能權限對應關係失敗';
      roleFunctionMapping.value = null;
      throw err;
    } finally {
      isLoading.value = false;
    }
  };

  // 清除狀態
  const clearRoleFunctionMapping = () => {
    console.log('[RoleFunctionStore] 清除角色功能權限資料');
    roleFunctionMapping.value = null;
    lastQueryParams.value = null;
    error.value = null;
  };

  // 設置角色功能權限資料（用於從其他來源設定資料）
  const setRoleFunctionMapping = data => {
    console.log('[RoleFunctionStore] 設置角色功能權限資料', data);
    roleFunctionMapping.value = data;
    error.value = null;
  };

  // 檢查是否需要重新載入（參數改變時）
  const shouldReload = queryParams => {
    const currentParams = JSON.stringify(queryParams);
    return lastQueryParams.value !== currentParams || !hasFunctions.value;
  };

  return {
    // 狀態
    roleFunctionMapping,
    isLoading,
    error,
    lastQueryParams,

    // Getters
    hasFunctions,
    functionsCount,
    functions,

    // Actions
    loadRoleFunctionMapping,
    clearRoleFunctionMapping,
    setRoleFunctionMapping,
    shouldReload
  };
});
