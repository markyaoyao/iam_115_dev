import { createRouter, createWebHistory } from 'vue-router';
// import DefaultLayout from '../layouts/DefaultLayout.vue';
import sysRouter from './system-router';
import { handleModuleSwitch } from '../utils/cacheManager';
import { useLogStore } from '@/stores/log';
import { usePermissionStore } from '@/stores/permission';

// 根據環境決定基礎路徑
const baseUrl =
  import.meta.env.MODE === 'localhost' ? '/' : import.meta.env.VITE_BUILD_REMOTE_URL || '/';

const routes = sysRouter;

const router = createRouter({
  history: createWebHistory(baseUrl),
  routes
});

let startTime = Date.now();

router.beforeEach(async (to, from, next) => {
  const log = useLogStore();
  const endTime = Date.now();
  if (from.name) {
    const staryTime = endTime - startTime;
    log.systemLog(startTime, endTime, staryTime, from);
  }

  // 先處理模組快取邏輯
  if (to.name) {
    const allRoutes = router.getRoutes();
    
    // Debug: 檢查是否有 IAMNC1010S01 路由
    if (import.meta.env.DEV && to.name.startsWith('IAMNC1010')) {
      const route1010S01 = allRoutes.find(r => r.name === 'IAMNC1010S01');
      // eslint-disable-next-line no-console
      console.log('[Router Debug] IAMNC1010S01 路由:', {
        name: route1010S01?.name,
        keepAlive: route1010S01?.meta?.keepAlive,
        moduleCode: route1010S01?.meta?.moduleCode,
        fullMeta: route1010S01?.meta
      });
      
      // eslint-disable-next-line no-console
      console.log('[Router Debug] 當前路由 meta:', {
        name: to.name,
        keepAlive: to.meta?.keepAlive,
        moduleCode: to.meta?.moduleCode,
        fullMeta: to.meta
      });
      
      // 檢查所有 keepAlive 路由
      const keepAliveRoutes = allRoutes.filter(r => r.meta?.keepAlive);
      // eslint-disable-next-line no-console
      console.log('[Router Debug] 所有 keepAlive 路由:', keepAliveRoutes.map(r => ({
        name: r.name,
        keepAlive: r.meta?.keepAlive,
        moduleCode: r.meta?.moduleCode
      })));
    }
    
    handleModuleSwitch(to.name, allRoutes);
  }

  // ✅ 登入頁和登入失敗頁直接通過
  if (to.name === 'login' || to.name === 'LoginViewPinFail') {
    // console.log('登入頁和登入失敗頁直接通過');
    // 刪除路由
    router.addRoute(routes[0]);
    next();
    return;
  }
  
  // ✅ 檢查 token 是否存在（使用 iamncToken，與 auth store 一致）
  const token = localStorage.getItem('iamncToken');

  if (!token) {
    // 沒有 token，導向登入頁
    next({ name: 'login' });
    return;
  }

  // 如果Router 內容被清空的時候, 重新init
  if (usePermissionStore().wholeMenus.length === 0) {
    try {
      await usePermissionStore().initAuthRoute();

      if (to.name === 'not-found') {
        router.replace(to.fullPath);
      }
    } catch {
      // eslint-disable-next-line no-console
      console.log('init permission route fail');
    }
  }
  // ✅ 有 token，允許訪問
  if (to.meta.title) {
    document.title = `醫療資訊系統 | ${to.meta.title}`;
  }

  next();
});
router.afterEach(() => {
  startTime = Date.now();
});

export default router;
