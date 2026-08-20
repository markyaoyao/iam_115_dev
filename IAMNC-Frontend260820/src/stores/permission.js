import { defineStore } from 'pinia';
import router from '@/router';
import { useAuthStore } from '@/stores/auth';
import constantMenus from '@/router/constant-route';

const MENU_KEY = 'MENU';

// 過濾樹
function treeFilter(tree, func) {
  return tree
    .map((node) => ({ ...node }))
    .filter((node) => {
      node.children = node.children && treeFilter(node.children, func);
      return func(node) || (node.children && node.children.length);
    });
}

// 轉換動態路由（完全使用動態路由的 meta）
function filterAsyncRouter(routerMap, constantRoutesMap = {}) {
  const accessedRouters = [];
  let fixedCount = { keepAlive: 0, moduleCode: 0 };

  routerMap.forEach((item) => {
    // ⭐ 使用動態路由的 meta，但補充缺少的欄位
    const meta = item.meta || {};

    // 🔧 補充缺少的 meta 欄位（如果後端沒有提供）
    // 1. keepAlive：預設為 true（允許快取）
    if (meta.keepAlive === undefined || meta.keepAlive === false) {
      meta.keepAlive = true;
      fixedCount.keepAlive++;
    }

    // 2. moduleCode：從路由名稱提取（如 IAMNC1010S01 -> "1010"）
    if (!meta.moduleCode || meta.moduleCode === '') {
      const match = item.name?.match(/IAMNC(\d{4})/);
      if (match) {
        meta.moduleCode = match[1];
        fixedCount.moduleCode++;
      }
    }



    // MAP轉路由對像
    const route = {
      path: item.path,
      name: item.name,
      meta,
      redirect: item.redirect,
      children: item.children ? filterAsyncRouter(item.children, constantRoutesMap) : null,
      component: loadComponent(item.component)
    };
    accessedRouters.push(route);
  });

  return accessedRouters;
}

const modules = import.meta.glob('/src/views/**/*.{vue,js,md}');
function loadComponent(component) {
  const modulesKeys = Object.keys(modules);
  if (component) {
    const index = modulesKeys.findIndex((module) => module.includes(component));
    if (index !== -1) {
      return modules[modulesKeys[index]];
    }
  }
  return () => import('@/views/errorPage/404.vue');
}

// 路由扁平化
function flatAsyncRoutes(routes, breadcrumb = []) {
  const res = [];
  routes.forEach((route) => {
    const tmp = { ...route };
    if (tmp.children) {
      const childrenBreadcrumb = [...breadcrumb];
      childrenBreadcrumb.push(route);
      const tmpRoute = { ...route };
      tmpRoute.meta.breadcrumb = childrenBreadcrumb;
      delete tmpRoute.children;
      res.push(tmpRoute);
      const childrenRoutes = flatAsyncRoutes(tmp.children, childrenBreadcrumb);
      childrenRoutes.map((item) => {
        res.push(item);
      });
    } else {
      const tmpBreadcrumb = [...breadcrumb];
      tmpBreadcrumb.push(tmp);
      tmp.meta.breadcrumb = tmpBreadcrumb;
      res.push(tmp);
    }
  });
  return res;
}

export const usePermissionStore = defineStore('permission', {
  state: () => ({
    constantMenus,
    wholeMenus: [],
    dynmicMenus: JSON.parse(sessionStorage.getItem(MENU_KEY)) ?? []
  }),
  actions: {
    SET_DYNMIC_MENUS(menus) {
      if (menus && menus.length > 0) {
        this.dynmicMenus = menus;
        const menuData = JSON.stringify(menus);
        sessionStorage.setItem(MENU_KEY, menuData);
      } else {
        this.dynmicMenus = [];
        sessionStorage.removeItem(MENU_KEY);
      }
    },
    async initAuthRoute() {
      const res = await this.getWholeMenus();

      // 檢查是否為 Mock 登入
      const token = localStorage.getItem('iamncToken');
      const isMockToken = token?.startsWith('mock_token_');

      if (!res || res.length === 0) {
        if (!isMockToken) {
          // 非 Mock 登入且沒有任何路由：登出
          /* eslint-disable no-console */
          console.error('[Permission] 沒有任何可用路由，執行登出');
          /* eslint-enable no-console */
          useAuthStore().logout();
        } else {
          // Mock 登入：這不應該發生（getWholeMenus 應該已經處理）
          /* eslint-disable no-console */
          console.warn('[Permission] Mock 登入但沒有路由，這不應該發生');
          /* eslint-enable no-console */
        }
      } else {
        await this.handleAsyncRoutes(res);
      }
    },
    async handleAsyncRoutes(routesList) {
      // 建立 constantRoutes 的 name -> route 映射表，方便快速查找
      const constantRoutesMap = {};
      const buildRoutesMap = (routes) => {
        routes.forEach(route => {
          if (route.name) {
            constantRoutesMap[route.name] = route;
          }
          if (route.children) {
            buildRoutesMap(route.children);
          }
        });
      };
      buildRoutesMap(constantMenus);

      let asyncRouter = filterAsyncRouter(routesList, constantRoutesMap);
      asyncRouter = flatAsyncRoutes(asyncRouter);
      asyncRouter.forEach((item) => {
        router.addRoute('layout', item);
      });
    },
    async getWholeMenus() {
      // 檢查是否為 Mock 登入
      const token = localStorage.getItem('iamncToken');
      const isMockToken = token?.startsWith('mock_token_');

      // Mock 登入且沒有動態路由：使用靜態路由
      if (isMockToken && this.dynmicMenus.length === 0) {
        this.wholeMenus = constantMenus;
        return constantMenus;
      }

      // ⭐ 正常模式：只使用動態路由
      const allMenus = this.dynmicMenus.length > 0 ? [...this.dynmicMenus] : [];
      this.wholeMenus = allMenus;
      return allMenus;
    },
    getDynmicMenus() {
      return JSON.parse(sessionStorage.getItem(MENU_KEY));
    },
    resetPermissionStore() {
      sessionStorage.removeItem(MENU_KEY);
      this.wholeMenus = [];
      this.dynmicMenus = [];
    }
  }
});
