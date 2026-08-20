<template>
  <div class="api-menu">
    <!-- 首頁連結 -->
    <ul class="list-group">
      <li class="btn li">
        <RouterLink to="/main">
          首頁
        </RouterLink>
      </li>
    </ul>

    <!-- 選單項目 -->
    <ul v-for="item in rootMenuItems" :key="item.id" class="list-group">
      <li
        class="btn li"
        :class="{ isClick: menuActive === item.id }"
        @click="sendMenuClickActive(item)"
      >
        {{ item.label }}
      </li>
      <ul class="list-group-child" :class="{ isShow: menuActive === item.id }">
        <!-- 功能子項目 -->
        <li
          v-for="child in getFunctionChildren(item.id)"
          :key="child.id"
          class="list-group-child-item"
          :class="{ isClick: menuChildActive === child.id }"
          @click="sendMenuChildClickActive(child)"
        >
          <RouterLink v-if="child.path" :to="child.path">
            {{ child.label }}
          </RouterLink>
          <div v-else>
            {{ child.label }}
          </div>
        </li>
      </ul>
    </ul>

    <!-- 如果沒有選單資料，顯示載入中 -->
    <div v-if="!menuStore.isMenuLoaded">
      <p style="padding: 20px; text-align: center; color: #666">選單載入中...</p>
    </div>

    <!-- 如果選單已載入但沒有資料，顯示沒有選單 -->
    <div v-else-if="rootMenuItems.length === 0">
      <p style="padding: 20px; text-align: center; color: #666">沒有選單資料</p>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { useMenuStore } from '../../stores/menu';
import { useSidebarStore } from '../../stores/sidebar';
import { storeToRefs } from 'pinia';

const menuStore = useMenuStore();
const storeSidebar = useSidebarStore();
const { menuActive, menuChildActive } = storeToRefs(storeSidebar);
const { menuClickActive, menuChildClickActive } = storeSidebar;

// 取得主選單項目 - 使用 menuStore.menuStructure
const rootMenuItems = computed(() => {
  return menuStore.menuStructure;
});

// 取得指定父項目的子項目
const getFunctionChildren = (parentId) => {
  const parent = findMenuItem(menuStore.menuStructure, parentId);
  return parent?.children || [];
};

// 遞迴查找選單項目
const findMenuItem = (items, id) => {
  for (const item of items) {
    if (item.id === id) {
      return item;
    }
    if (item.children && item.children.length > 0) {
      const found = findMenuItem(item.children, id);
      if (found) {
        return found;
      }
    }
  }
  return null;
};

const sendMenuClickActive = (item) => {
  menuClickActive(item);
};

const sendMenuChildClickActive = (item) => {
  menuChildClickActive(item);
};
</script>
