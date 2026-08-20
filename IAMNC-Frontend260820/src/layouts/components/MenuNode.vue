<template>
  <div class="menu-node">
    <!-- 選單項目 -->
    <div
      class="menu-item"
      :class="{
        'menu-folder': node.nodeType === 'menu',
        'menu-function': node.nodeType === 'function',
        'is-open': isOpen,
        [`level-${level}`]: true
      }"
      @click="toggleNode"
    >
      <!-- 資料夾圖示或功能圖示 -->
      <i
        v-if="node.nodeType === 'menu'"
        class="folder-icon bi"
        :class="isOpen ? 'bi-folder2-open' : 'bi-folder2'"
      />
      <i
        v-else-if="node.nodeType === 'function'"
        class="function-icon bi bi-file-earmark-text"
      />

      <!-- 選單標題 -->
      <RouterLink
        v-if="node.nodeType === 'function' && node.path && isVueRoute"
        :to="getVueRoutePath()"
        class="menu-link function-link"
      >
        {{ node.label || node.title }}
      </RouterLink>

      <a
        v-else-if="node.nodeType === 'function' && node.path"
        :href="node.path"
        class="menu-link function-link external-link"
        target="_blank"
      >
        {{ node.label || node.title }}
        <i class="bi bi-box-arrow-up-right external-icon" />
      </a>

      <span
        v-else
        class="menu-label"
      >
        {{ node.label || node.title }}
      </span>

      <!-- 展開/收合箭頭 -->
      <i
        v-if="hasChildren"
        class="expand-icon bi"
        :class="isOpen ? 'bi-chevron-down' : 'bi-chevron-right'"
      />
    </div>

    <!-- 子選單 -->
    <transition name="slide">
      <div
        v-if="hasChildren && isOpen"
        class="children-container"
      >
        <MenuNode
          v-for="child in node.children"
          :key="child.id"
          :node="child"
          :level="level + 1"
        />
      </div>
    </transition>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';

const props = defineProps({
  node: {
    type: Object,
    required: true
  },
  level: {
    type: Number,
    default: 0
  }
});

const isOpen = ref(false);

const hasChildren = computed(() => {
  return props.node.children && props.node.children.length > 0;
});

// 檢查是否為 Vue 路由 (判斷是否符合 IAMNC 開頭的格式)
const isVueRoute = computed(() => {
  if (!props.node.path) {
    return false;
  }
  // 檢查路徑中是否包含 IAMNC 格式 (表示是新的 Vue 頁面)
  return /IAMNC\d{4}S\d{2}/i.test(props.node.path);
});

// 轉換為 Vue 路由路徑
const getVueRoutePath = () => {
  if (!props.node.path) {
    return '/';
  }

  // 從路徑中提取 IAMNC 部分
  const match = props.node.path.match(/IAMNC\d{4}S\d{2}/i);
  if (match) {
    return `/admin/${match[0]}`;
  }
  return '/';
};

const toggleNode = () => {
  if (hasChildren.value) {
    isOpen.value = !isOpen.value;
  } else if (props.node.nodeType === 'function' && props.node.path) {
    // 如果是功能且有路徑，但不是 Vue 路由，則在新視窗開啟
    if (!isVueRoute.value) {
      window.open(props.node.path, '_blank');
    }
  }
};
</script>

<style scoped>
.menu-node {
  margin: 2px 0;
}

.menu-item {
  display: flex;
  align-items: center;
  padding: 8px 12px;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.2s ease;
  user-select: none;
}

/* 層級縮排 */
.level-1 {
  margin-left: 15px;
}
.level-2 {
  margin-left: 30px;
}
.level-3 {
  margin-left: 45px;
}

/* 資料夾樣式 */
.menu-folder {
  background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
  color: white;
  font-weight: 600;
}

.menu-folder:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(240, 147, 251, 0.3);
}

/* 功能樣式 */
.menu-function {
  background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
  color: white;
}

.menu-function:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(79, 172, 254, 0.3);
}

/* 圖示樣式 */
.folder-icon,
.function-icon {
  margin-right: 8px;
  font-size: 14px;
  min-width: 16px;
}

.expand-icon {
  margin-left: auto;
  font-size: 12px;
  transition: transform 0.2s ease;
}

.menu-item.is-open .expand-icon {
  transform: rotate(90deg);
}

/* 連結樣式 */
.menu-link {
  color: inherit;
  text-decoration: none;
  flex: 1;
  display: flex;
  align-items: center;
}

.external-icon {
  margin-left: 5px;
  font-size: 10px;
  opacity: 0.7;
}

.menu-label {
  flex: 1;
}

/* 子選單容器 */
.children-container {
  margin-left: 10px;
  border-left: 2px solid rgba(255, 255, 255, 0.2);
  padding-left: 5px;
}

/* 展開收合動畫 */
.slide-enter-active,
.slide-leave-active {
  transition: all 0.3s ease;
  overflow: hidden;
}

.slide-enter-from,
.slide-leave-to {
  max-height: 0;
  opacity: 0;
  transform: translateY(-10px);
}

.slide-enter-to,
.slide-leave-from {
  max-height: 500px;
  opacity: 1;
  transform: translateY(0);
}
</style>
