<template>
  <ul class="tree-view">
    <TreeItem
      v-for="(item, index) in treeData"
      :key="item.key || index"
      :model="item"
      :selected-key="selectedKey"
      @node-click="$emit('node-click', $event)"
    />
  </ul>
</template>

<script setup>
import TreeItem from './TreeItem.vue';

// Props 定義
defineProps({
  treeData: {
    type: Array,
    default: () => []
  },
  selectedKey: {
    type: String,
    default: ''
  }
});

// Emits 定義
defineEmits(['node-click']);
</script>

<style scoped>
.tree-view {
  list-style: none;
  padding: 0;
  margin: 0;
}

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
  background-color: #e3f2fd;
  color: #1976d2;
  font-weight: 500;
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
