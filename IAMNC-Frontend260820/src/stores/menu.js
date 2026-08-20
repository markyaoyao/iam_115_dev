import { ref, computed } from 'vue';
import { defineStore } from 'pinia';
import { getUserMenus } from '../api/modules/menu';
import router from '../router';

export const useMenuStore = defineStore('menu', () => {
  // 原始選單資料
  const rawMenuData = ref(null);

  // 用戶選單權限資料 (扁平化後的功能列表)
  const userMenus = ref([]);

  // 是否已載入選單
  const isMenuLoaded = ref(false);

  // 扁平化選單樹狀結構，提取所有功能
  const flattenMenus = (menuItems) => {
    const result = [];

    const traverse = (items) => {
      items.forEach((item) => {
        // 如果是功能節點 (nodeType: 'function')，加入結果
        if (item.nodeType === 'function') {
          result.push({
            id: item.id,
            funId: item.metaData?.funId || item.id,
            label: item.label,
            path: item.path,
            busCode: item.metaData?.busCode,
            parentId: item.parentId
          });
        }

        // 如果有子項目，遞迴處理
        if (item.children && item.children.length > 0) {
          traverse(item.children);
        }
      });
    };

    traverse(menuItems);
    return result;
  };

  // 根據用戶權限產生的選單結構 (用於左側選單顯示)
  const menuStructure = computed(() => {
    if (!rawMenuData.value) {
      return [];
    }

    // 從路由配置中查找對應的 meta 資訊
    const getRouteMeta = (routeName) => {
      const routes = router.getRoutes();
      const route = routes.find((r) => r.name === routeName);
      return route?.meta || {};
    };

    // ✅ 情況1: 使用 API 返回的 functionsData 組成選單
    if (rawMenuData.value.functionsData && rawMenuData.value.functionsData.length > 0) {
      const functionsData = rawMenuData.value.functionsData;

      // 🚫 不顯示在選單中的頁面規則
      const shouldHidePage = (func) => {
        if (!func.programPath) return false;

        const path = func.programPath;
        const functionId = func.functionId;

        // 1. 審查相關頁面明確排除（即使是 S01）
        const excludedPaths = [
          '/IAMNC3010S01', // 角色與功能權利審查作業
          '/IAMNC3020S01', // 使用者權限審查作業
          '/IAMNC3030S01', // 使用者帳號新增異動審查作業
          '/IAMNC3040S01', // 人員延長使用期限審查作業
          '/IAMNC3050S01', // 複製他人權限審查作業
          '/IAMNC3060S01', // 使用者帳號申請恢復使用審查作業
          '/IAMNC3070S01' // 程式功能稽核與權責審查作業
        ];

        if (excludedPaths.includes(path)) {
          return true;
        }

        // 2. 只保留 S01 結尾的頁面，其他都排除
        // 例如：IAMNC1010S01 保留，IAMNC1010S02、IAMNC1010S03 等排除
        if (functionId && functionId.match(/IAMNC\d{4}S\d{2}/)) {
          // 如果不是 S01 結尾，就排除
          if (!functionId.endsWith('S01')) {
            return true;
          }
        }

        return false;
      };

      // 建立樹狀結構（API 模式不依賴 router meta）
      const buildTree = (parentId, level = 0) => {
        const children = functionsData
          .filter((func) => {
            // 過濾掉父節點不符合的
            if (func.parentFunctionId !== parentId) return false;

            // 過濾掉應該隱藏的頁面
            if (shouldHidePage(func)) {
              return false;
            }

            return true;
          })
          // 調整錯誤處理邏輯
          // .sort((a, b) => a.sortOrder.localeCompare(b.sortOrder))
          .sort((a, b) => {
            const aOrder = a.sortOrder ?? '';
            const bOrder = b.sortOrder ?? '';
            return String(aOrder).localeCompare(String(bOrder));
          })
          .map((func) => {
            const item = {
              id: func.functionId,
              label: func.functionName,
              title: func.functionName,
              path: func.programPath,
              nodeType: func.programPath ? 'function' : 'folder',
              children: buildTree(func.functionId, level + 1)
            };

            return item;
          });

        return children;
      };

      // 從 ROOT 開始建立樹狀結構
      const tree = buildTree('ROOT', 0);

      // 如果只有一個根節點，返回其子項目
      if (tree.length === 1 && tree[0].children) {
        return tree[0].children;
      }

      return tree;
    }

    // ✅ 情況2: 使用 normalMenus（本機開發用）
    if (rawMenuData.value.normalMenus) {
      // 遞迴過濾隱藏的選單項目
      const filterHiddenMenus = (items) => {
        return items
          .filter((item) => {
            // 從路由配置中查找 hideInMenu 屬性
            const routeMeta = getRouteMeta(item.id);
            const hideInMenu = routeMeta.hideInMenu || false;

            // 也檢查 API 返回的資料中的 hidden 屬性
            const isHidden =
              hideInMenu ||
              item.metaData?.hidden ||
              item.metaData?.hideInMenu ||
              item.hidden ||
              item.hideInMenu;

            return !isHidden;
          })
          .map((item) => ({
            id: item.id,
            label: item.label,
            title: item.label,
            icon: item.icon,
            nodeType: item.nodeType,
            path: item.path,
            metaData: item.metaData,
            // 遞迴處理子項目
            children:
              item.children && item.children.length > 0 ? filterHiddenMenus(item.children) : []
          }));
      };

      // 找到 ROOT 層級下的第一層項目（通常是 "權限管理系統"）
      const rootLevel = rawMenuData.value.normalMenus;

      // 如果 ROOT 層級只有一個項目，直接返回它的子項目作為主選單
      if (rootLevel.length === 1 && rootLevel[0].children) {
        return filterHiddenMenus(rootLevel[0].children);
      }

      // 否則直接返回 ROOT 層級的項目
      return filterHiddenMenus(rootLevel);
    }

    return [];
  });

  // 對應現有路由的選單群組 (與 Vue Router 整合)
  const routeMenuGroups = computed(() => {
    if (!isMenuLoaded.value) {
      return [];
    }

    // 根據實際的選單資料建立對應的路由群組
    return [
      {
        id: 'IAM10000',
        title: '基本資料管理',
        prefix: ['IAMNC10'],
        menuId: 'IAM10000'
      },
      {
        id: 'IAM20000_21000_22000',
        title: '電子化權限申請審查管理',
        prefix: ['IAMNC20', 'IAMNC30'],
        menuId: ['IAM20000', 'IAM21000', 'IAM22000']
      },
      {
        id: 'IAM40000',
        title: '系統維護作業',
        prefix: ['IAMNC40'],
        menuId: 'IAM40000'
      },
      {
        id: 'IAM50000',
        title: '權限管理作業',
        prefix: ['IAMNC50'],
        menuId: ['IAM51000', 'IAM52000', 'IAM53000']
      }
    ];
  });

  // 設定原始選單資料
  const setRawMenuData = (data) => {
    rawMenuData.value = data;

    // ✅ 根據資料來源扁平化功能列表
    if (data && data.functionsData && data.functionsData.length > 0) {
      // API 模式：扁平化 functionsData
      userMenus.value = data.functionsData
        .filter((func) => func.programPath) // 只保留有路徑的功能項目
        .map((func) => ({
          id: func.functionId,
          funId: func.functionId,
          label: func.functionName,
          path: func.programPath,
          parentId: func.parentFunctionId
        }));
    } else if (data && data.normalMenus) {
      // 本機開發模式：扁平化 normalMenus
      userMenus.value = flattenMenus(data.normalMenus);
    }

    isMenuLoaded.value = true;
  };

  // 檢查用戶是否有特定功能的權限
  const hasPermission = (funId) => {
    if (!funId) {
      return true;
    }

    // ✅ Mock 模式：使用 Route 組成選單，跳過 API 權限檢查
    if (rawMenuData.value?.isMock === true) {
      return true;
    }

    return userMenus.value.some(
      (menu) =>
        menu.funId === funId || menu.id === funId || funId.startsWith(menu.funId.substring(0, 7)) // 支援模組代碼比對 (如 IAMNC10)
    );
  };

  // 檢查用戶是否有選單群組的權限
  const hasMenuGroupPermission = (menuIds) => {
    if (!menuIds) {
      return true;
    }
    const ids = Array.isArray(menuIds) ? menuIds : [menuIds];
    return ids.some((id) => userMenus.value.some((menu) => menu.parentId === id));
  };

  // 清除選單資料
  const clearMenus = () => {
    rawMenuData.value = null;
    userMenus.value = [];
    isMenuLoaded.value = false;
  };

  // 從 API 載入用戶選單權限
  const loadUserMenus = async () => {
    try {
      const { result, data } = await getUserMenus();

      if (result && data) {
        setRawMenuData(data);
        return { result: true, data };
      }

      return { result: false, data: null };
    } catch {
      return { result: false, data: null };
    }
  };

  return {
    rawMenuData,
    userMenus,
    isMenuLoaded,
    menuStructure,
    routeMenuGroups,
    setRawMenuData,
    hasPermission,
    hasMenuGroupPermission,
    clearMenus,
    loadUserMenus
  };
});
