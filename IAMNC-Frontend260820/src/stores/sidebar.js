import { ref } from 'vue';
import { defineStore } from 'pinia';
export const useSidebarStore = defineStore('sidebar', () => {
  const isExpanded = ref(true);
  const menuActive = ref('');
  const menuChildActive = ref('');

  const expandClicker = () => {
    isExpanded.value = !isExpanded.value;
  };

  const menuClickActive = item => {
    // console.log('menuClickActive called with:', item);
    menuActive.value = item.id || item;
    menuChildActive.value = '';
  };

  const menuChildClickActive = item => {
    // console.log('menuChildClickActive called with:', item);
    menuChildActive.value = item.id || item;
  };

  const isLinkTitle = title => {
    return menuActive.value === title;
  };

  // 加上用來記錄 menu DOM 參照的 Map
  const menuRefs = new Map();

  function setMenuRef(id, el) {
    if (!id) {
      return;
    }
    if (el) {
      menuRefs.set(id, el);
    } else {
      menuRefs.delete(id);
    }
  }

  function getMenuRef(id) {
    return menuRefs.get(id) || null;
  }

  return {
    isExpanded,
    menuActive,
    menuChildActive,
    expandClicker,
    menuClickActive,
    menuChildClickActive,
    isLinkTitle,
    menuRefs,
    setMenuRef,
    getMenuRef
  };
});

// 為了向下相容，也匯出別名
export const sidebarStore = useSidebarStore;
