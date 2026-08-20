<template>
  <!-- 父功能選擇彈窗 -->
  <BModal
    id="parentFunctionSelectModal"
    :model-value="visible"
    title="選擇父功能"
    size="xl"
    hide-footer
    hide-header-close
    no-close-on-backdrop
    no-close-on-esc
    @update:model-value="$emit('update:visible', $event)"
    @hide="onCancel"
  >
    <template #modal-footer>
      <!-- 完全空的 footer -->
    </template>
    <div class="modal-content-wrapper">
      <BaseForm>
        <BaseRow>
          <!-- 首層目錄選擇 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label">首層目錄</label>
                <BaseSelect
                  v-model="selectedFirstFolder"
                  :options="firstFolderOptions"
                  @change="onFirstFolderChange"
                />
              </div>
            </div>
          </BaseCol>
          <!-- 功能樹狀結構 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label">功能結構</label>
                <div class="tree-container">
                  <BSpinner v-if="loading" variant="primary" />
                  <div v-else-if="treeData.length == 0" class="text-center text-muted">
                    <div class="mb-2">
                      <i class="fas fa-folder-open" />
                    </div>
                    <div>該系統目前無功能選項</div>
                    <BButton
                      size="sm"
                      variant="outline-primary"
                      :disabled="loading"
                      @click="onRetryLoad"
                    >
                      <i class="fas fa-redo" /> 重新載入
                    </BButton>
                  </div>
                  <TreeView
                    v-else
                    :tree-data="treeData"
                    :selected-key="selectedNode?.key"
                    class="function-tree"
                    @node-click="onNodeClick"
                  />
                </div>
              </div>
            </div>
          </BaseCol>
          <!-- 按鈕區 -->
          <BaseCol :span="24">
            <div class="d-flex justify-content-center gap-2 mt-3">
              <BButton variant="outline-success" :disabled="!selectedNode" @click="onConfirm">
                確定
              </BButton>
              <BButton variant="outline-success" @click="onClear"> 清除 </BButton>
              <BButton variant="outline-success" @click="onCancel"> 取消 </BButton>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>
  </BModal>
</template>

<script setup>
import { ref, computed, watch } from 'vue';
import { useAlertStore } from '@/stores/alertStore';
import { iamnc1020 } from '@/api/modules/request'; // 啟用真實 API 調用
import { BSpinner, BModal, BButton } from 'bootstrap-vue-next';
import TreeView from '@/components/common/TreeView.vue';

// Props 定義
const props = defineProps({
  visible: {
    type: Boolean,
    default: false
  },
  systemId: {
    type: String,
    default: '' // 改為可選，並提供預設值
  },
  systemName: {
    type: String,
    default: '' // 改為可選，並提供預設值
  }
});

// Emits 定義
const emit = defineEmits(['update:visible', 'confirm', 'cancel']);

const alertStore = useAlertStore();

// 狀態管理
const loading = ref(false);
const treeData = ref([]);
const selectedNode = ref(null);
const firstFolderOptions = ref([]); // 首層目錄選項
const selectedFirstFolder = ref(''); // 選中的首層目錄
const parentFunctionData = ref(null); // 從 API 取得的完整父功能資料

// 使用 props 中的系統資訊
const systemId = computed(() => props.systemId);

// 建構樹狀資料結構
const buildTreeData = (data, level = 0, isSelectable = true) => {
  // 檢查 data 是否為 null 或 undefined
  if (!data || !Array.isArray(data)) {
    return [];
  }

  return data.map((item) => {
    const node = {
      key: `${item.systemId}-${item.functionId}`,
      label: `${item.functionName} (${item.functionId})`,
      functionId: item.functionId,
      functionName: item.functionName,
      systemId: item.systemId,
      level,
      isSelectable,
      children: item.children ? buildTreeData(item.children, level + 1, isSelectable) : null
    };
    return node;
  });
};

// 建構單一根節點的樹狀資料
const buildRootNodeData = (rootNode, isSelectable = false) => {
  if (!rootNode) {
    return [];
  }

  return [
    {
      key: `${rootNode.systemId || systemId.value}-${rootNode.functionId}`,
      label: rootNode.text || `${rootNode.functionName} (${rootNode.functionId})`,
      functionId: rootNode.functionId,
      functionName: rootNode.functionName,
      systemId: rootNode.systemId || systemId.value,
      level: 0,
      isSelectable,
      children: rootNode.children ? buildTreeData(rootNode.children, 1, true) : null
    }
  ];
};

// 載入父功能初始資料
const loadParentFunctionData = async () => {
  loading.value = true;

  try {
    // API 呼叫：GET api/iam/functions/parent-functions/{systemId}
    const response = await iamnc1020.getParentFunctions(systemId.value);

    if (response.result && response.data) {
      // 設置首層目錄選項，添加回到根目錄的選項（使用系統名稱）
      const systemDisplayName = props.systemName || `${props.systemId} - 系統`;
      const rootOption = { value: 'ROOT', label: systemDisplayName };
      firstFolderOptions.value = [rootOption, ...(response.data.parentOptions || [])];

      // 預設選中根目錄
      selectedFirstFolder.value = 'ROOT';

      // 設置初始樹狀資料（ROOT 節點，可選擇）
      if (response.data.rootNode) {
        treeData.value = buildRootNodeData(response.data.rootNode, true);
      } else {
        treeData.value = [];
      }

      parentFunctionData.value = response.data;
    } else {
      firstFolderOptions.value = [{ value: '', label: '' }];
      treeData.value = [];
      alertStore.show(response.message || '載入父功能資料失敗', 'danger');
    }
  } catch (error) {
    firstFolderOptions.value = [{ value: '', label: '' }];
    treeData.value = [];
    alertStore.show(`載入父功能資料失敗：${error.message}`, 'danger');
  } finally {
    loading.value = false;
  }
};

// 首層目錄變更處理
const onFirstFolderChange = async () => {
  if (!selectedFirstFolder.value || selectedFirstFolder.value === 'ROOT') {
    // 如果選擇空白或 ROOT，回到初始狀態（顯示 ROOT 節點，可選擇）
    if (parentFunctionData.value && parentFunctionData.value.rootNode) {
      treeData.value = buildRootNodeData(parentFunctionData.value.rootNode, true);
    } else {
      treeData.value = [];
    }
    return;
  }

  loading.value = true;

  try {
    // API 呼叫：GET tree-view?firstFolderId={選中的ID}
    const response = await iamnc1020.getFunctionTreeView(systemId.value, selectedFirstFolder.value);

    if (response.result && response.data && response.data.rootNode) {
      // 建構可選擇的功能樹
      treeData.value = buildRootNodeData(response.data.rootNode, true);
    } else {
      treeData.value = [];
      alertStore.show(response.message || '載入樹狀資料失敗', 'danger');
    }
  } catch (error) {
    treeData.value = [];
    alertStore.show(`載入樹狀資料失敗：${error.message}`, 'danger');
  } finally {
    loading.value = false;
  }
};

// 重新載入資料
const onRetryLoad = async () => {
  try {
    await loadParentFunctionData();
  } catch (error) {
    alertStore.show(`重新載入失敗：${error.message}`, 'danger');
  }
};

// 節點點擊處理
const onNodeClick = (node) => {
  selectedNode.value = node;
};

// 確定選擇
const onConfirm = () => {
  if (selectedNode.value) {
    let result;

    // 如果選擇的是 ROOT 節點，使用特殊處理
    if (selectedNode.value.functionId === 'ROOT') {
      result = {
        functionId: 'ROOT',
        functionName: props.systemName || `${props.systemId} - 系統`
      };
    } else {
      result = {
        functionId: selectedNode.value.functionId,
        functionName: selectedNode.value.functionName
      };
    }

    emit('confirm', result);
    emit('update:visible', false);
  } else {
    alertStore.show('請選擇一個功能項目', 'warning');
  }
};

// 清除選擇
const onClear = () => {
  selectedNode.value = null;
};

// 取消選擇
const onCancel = () => {
  emit('cancel');
  emit('update:visible', false);
};

// 監聽彈窗打開，重置狀態並載入資料
watch(
  () => props.visible,
  async (newVisible) => {
    if (newVisible) {
      // 重置狀態
      selectedNode.value = null;
      selectedFirstFolder.value = 'ROOT'; // 預設選中根目錄
      treeData.value = [];
      firstFolderOptions.value = [];

      try {
        // 載入父功能初始資料
        await loadParentFunctionData();
      } catch (error) {
        // eslint-disable-next-line no-console
        console.error('載入父功能資料時發生錯誤:', error);
      }
    }
  }
);
</script>

<style>
/* 全局樣式 - 針對特定 Modal 強制隱藏底部 */
#parentFunctionSelectModal .modal-footer {
  display: none !important;
  visibility: hidden !important;
  height: 0 !important;
  padding: 0 !important;
  margin: 0 !important;
  border: none !important;
}
</style>

<style scoped>
/* Modal 相關樣式 */
:deep(.modal-header .btn-close) {
  display: none !important;
}

:deep(.modal-dialog) {
  max-width: 90%;
}

/* Modal 內容包裝器 */
.modal-content-wrapper {
  padding: 0;
}

/* 無資料顯示樣式 */
.tree-container .text-center {
  padding: 40px 20px;
}

.tree-container .text-center .fas {
  font-size: 2rem;
  color: #6c757d;
}

.tree-container .text-center small {
  color: #6c757d;
}

/* 樹狀結構容器 */
.tree-container {
  border: 1px solid #ddd;
  border-radius: 4px;
  padding: 10px;
  max-height: 300px;
  overflow-y: auto;
  background-color: #fff;
}

.function-tree {
  width: 100%;
}

/* 按鈕區樣式 */
.gap-2 {
  gap: 0.5rem !important;
}

.gap-2 > * + * {
  margin-left: 0.5rem;
}

/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }

  .pair-label {
    width: 8rem;
    min-width: 8rem;
  }
}
</style>
