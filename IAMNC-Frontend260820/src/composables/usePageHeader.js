import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';

/**
 * Composable to generate pageTitle and breadcrumbLists based on current route
 */
export function usePageHeader() {
  const router = useRouter();
  const route = useRoute();

  // pageTitle: route name + meta.title
  const pageTitle = computed(() => `${route.name}_${route.meta.title}`);

  // groupTitleMap: mapping route prefix to group name
  const groupTitleMap = {
    IAMNC10: '基本資料管理',
    IAMNC20: '電子化權限申請審查管理',
    IAMNC30: '電子化權限申請審查管理',
    IAMNC40: '系統維護作業'
  };

  // prefix: first 7 chars of route name
  const prefix = computed(() => String(route.name || '').substring(0, 7));

  // breadcrumbLists: dynamic multi-level breadcrumbs
  const breadcrumbLists = computed(() => {
    const lists = [];
    // Home
    lists.push({ title: '首頁', href: '/main', active: false, icon: 'bi bi-house-door' });
    // Group
    lists.push({ title: groupTitleMap[prefix.value] || '', href: '', active: false, icon: '' });
    // Parent (if child route)
    const nameVal = route.name || '';
    const idx = String(nameVal).lastIndexOf('S');
    const core = idx > 0 ? String(nameVal).substring(0, idx) : '';
    const parentName = core ? `${core}S01` : '';
    if (nameVal && parentName && nameVal !== parentName) {
      const parentRoute = router.getRoutes().find(r => r.name === parentName);
      if (parentRoute) {
        const parentTitle = `${parentName}_${parentRoute.meta.title || ''}`;
        lists.push({ title: parentTitle, href: `/admin/${parentName}`, active: false, icon: '' });
      }
    }
    // Current
    lists.push({ title: pageTitle.value, href: '', active: true, icon: '' });
    // Assign ids
    return lists.map((item, i) => ({ id: (i + 1).toString().padStart(3, '0'), ...item }));
  });

  return { pageTitle, breadcrumbLists };
}
