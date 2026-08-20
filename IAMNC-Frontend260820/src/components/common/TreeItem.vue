<template>
  <li class="tree-item">
    <div
      :class="{
        'tree-node-content': true,
        folder: isFolder,
        file: !isFolder,
        selected: isSelected,
        'non-selectable': !isSelectable,
      }"
      @click="toggle"
    >
      <span class="tree-icon">
        {{ isFolder ? (open ? '📂' : '📁') : '📄' }}
      </span>
      <span class="tree-label">{{ model.label || model.name }}</span>
      <span
        v-if="isFolder"
        class="tree-toggle"
      >{{ open ? '[-]' : '[+]' }}</span>
    </div>
    <ul
      v-show="open"
      v-if="isFolder"
      class="tree-children"
    >
      <TreeItem
        v-for="(child, childIndex) in model.children"
        :key="child.key || childIndex"
        :model="child"
        :selected-key="selectedKey"
        @node-click="$emit('node-click', $event)"
      />
    </ul>
  </li>
</template>

<script setup>
import { ref, computed } from 'vue';

// Props 定義
const props = defineProps({
  model: {
    type: Object,
    required: true
  },
  selectedKey: {
    type: String,
    default: ''
  }
});

// Emits 定義
const emit = defineEmits(['node-click']);

// 狀態
const open = ref(false);

// 計算屬性
const isFolder = computed(() => {
  return props.model.children && props.model.children.length > 0;
});

const isSelected = computed(() => {
  return props.selectedKey === props.model.key;
});

const isSelectable = computed(() => {
  return props.model.isSelectable !== false;
});

const isRootNode = computed(() => {
  return props.model.functionId === 'ROOT';
});

// 方法
const toggle = () => {
  // ROOT 節點不展開，直接選擇
  if (isRootNode.value) {
    if (isSelectable.value) {
      emit('node-click', props.model);
    }
    return;
  }

  // 其他節點的正常展開/選擇邏輯
  if (isFolder.value) {
    open.value = !open.value;
  }
  // 只有可選擇的節點才觸發選擇事件
  if (isSelectable.value) {
    emit('node-click', props.model);
  }
};
</script>

<style scoped>
.tree-item {
  list-style: none;
  margin: 0;
  padding: 0;
}

.tree-node-content {
  padding: 8px 12px;
  cursor: pointer;
  border-radius: 4px;
  transition: background-color 0.2s;
  display: flex;
  align-items: center;
  user-select: none;
}

.tree-icon {
  margin-right: 8px;
  font-size: 14px;
  min-width: 20px;
}

.tree-label {
  flex: 1;
}

.tree-toggle {
  margin-left: 8px;
  font-size: 12px;
  color: #666;
}

.tree-node-content:hover {
  background-color: #f8f9fa;
}

.tree-node-content.selected {
  background-color: #d1ecf1;
  color: #0c5460;
  font-weight: 500;
  border: 1px solid #bee5eb;
}

.tree-node-content.non-selectable {
  cursor: default;
  color: #999;
  background-color: #f5f5f5;
}

.tree-node-content.non-selectable:hover {
  background-color: #f5f5f5;
}

.tree-node-content.folder {
  font-weight: 500;
}

.tree-children {
  list-style: none;
  padding-left: 20px;
  margin: 0;
}
</style>
