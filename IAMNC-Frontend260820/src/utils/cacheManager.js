/**
 * 快取管理工具
 * 用於管理 KeepAlive 的動態快取清單
 */

import { ref } from 'vue';
import { useSearchStore } from '@/stores/searchStore';
import { useSystemStore } from '@/stores/systemStore';

// 當前活躍的模組編號
let currentModule = '';

// 動態快取清單
export const cachedViews = ref([]);

/**
 * 從路由名稱提取模組編號
 * @param {string} routeName - 路由名稱（如 IAMNC1020S01）
 * @returns {string} 模組編號（如 1020）
 */
export const getModuleNumber = routeName => {
  if (!routeName) {return '';}
  const match = routeName.match(/IAMNC(\d{4})/);
  return match ? match[1] : '';
};

/**
 * 取得指定模組的所有可快取頁面
 * @param {string} moduleNumber - 模組編號
 * @param {Array} routes - 路由清單
 * @returns {Array} 可快取的路由名稱清單
 */
export const getModuleCachedPages = (moduleNumber, routes) => {
  if (import.meta.env.DEV) {
    // eslint-disable-next-line no-console
    console.log(`[CacheManager] getModuleCachedPages 檢查模組 ${moduleNumber}`, {
      totalRoutes: routes.length,
      keepAliveRoutes: routes.filter(r => r.meta?.keepAlive).map(r => ({
        name: r.name,
        keepAlive: r.meta?.keepAlive,
        moduleCode: r.meta?.moduleCode
      }))
    });
  }

  const result = routes
    .filter(r => {
      if (!r.meta?.keepAlive || !r.name) {return false;}
      const routeModule = r.meta?.moduleCode || getModuleNumber(r.name);
      return routeModule === moduleNumber;
    })
    .map(r => r.name);

  if (import.meta.env.DEV) {
    // eslint-disable-next-line no-console
    console.log(`[CacheManager] 模組 ${moduleNumber} 找到 ${result.length} 個可快取頁面:`, result);
  }

  return result;
};

/**
 * 處理模組切換時的快取清理
 * @param {string} newRouteName - 新路由名稱
 * @param {Array} allRoutes - 所有路由配置
 */
export const handleModuleSwitch = (newRouteName, allRoutes) => {
  const newModule = getModuleNumber(newRouteName);

  // 如果沒有模組編號，直接返回
  if (!newModule) {return;}

  // 模組切換時清空舊模組快取
  if (newModule !== currentModule) {
    if (import.meta.env.DEV && currentModule) {
      // eslint-disable-next-line no-console
      console.log(`[CacheManager] 模組切換: ${currentModule} -> ${newModule}`);
    }

    // 🔧 清空 searchStore 的資料，避免資料殘留到新模組
    const searchStore = useSearchStore();

    if (searchStore.hasResidualData()) {
      searchStore.clear();
    }

    // 🔧 清空 systemStore 的資料，避免舊模組的數據影響新模組
    // 確保每個模組都會重新初始化，不會因為 store 中有舊數據而跳過初始化
    const systemStore = useSystemStore();
    if (systemStore.hasBranchCodeOptions() || systemStore.allOrganizations?.length > 0) {
      systemStore.clear();
      
      if (import.meta.env.DEV) {
        // eslint-disable-next-line no-console
        console.log(`[CacheManager] 清空 systemStore 資料`);
      }
    }

    // 清空舊模組的快取
    if (currentModule) {
      const oldModulePages = getModuleCachedPages(currentModule, allRoutes);
      cachedViews.value = cachedViews.value.filter((name) => !oldModulePages.includes(name));

      if (import.meta.env.DEV) {
        // eslint-disable-next-line no-console
        console.log(`[CacheManager] 清空模組 ${currentModule} 的快取`);
      }
    }

    // 更新當前模組
    currentModule = newModule;

    // 載入新模組的可快取頁面
    const newModulePages = getModuleCachedPages(newModule, allRoutes);

    if (import.meta.env.DEV) {
      // eslint-disable-next-line no-console
      console.log(`[CacheManager] 載入模組 ${newModule} 的快取配置:`, newModulePages);
    }

    // 合併快取清單
    newModulePages.forEach((page) => {
      if (!cachedViews.value.includes(page)) {
        cachedViews.value.push(page);
      }
    });
  }

  // 確保當前頁面在快取清單中
  const currentRoute = allRoutes.find(r => r.name === newRouteName);
  if (currentRoute?.meta?.keepAlive && !cachedViews.value.includes(newRouteName)) {
    cachedViews.value.push(newRouteName);
  }
};

/**
 * 重置快取管理器
 */
export const resetCache = () => {
  currentModule = '';
  cachedViews.value = [];
};

/**
 * 手動清空指定模組的快取
 * @param {string} moduleNumber - 模組編號
 * @param {Array} allRoutes - 所有路由配置
 */
export const clearModuleCache = (moduleNumber, allRoutes) => {
  const modulePages = getModuleCachedPages(moduleNumber, allRoutes);
  cachedViews.value = cachedViews.value.filter(name => !modulePages.includes(name));

  if (import.meta.env.DEV) {
    // eslint-disable-next-line no-console
    console.log(`[CacheManager] 手動清空模組 ${moduleNumber} 的快取`);
  }
};
