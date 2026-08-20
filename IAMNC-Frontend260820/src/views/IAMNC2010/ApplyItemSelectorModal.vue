<template>
  <div ref="modalContainer" class="apply-item-selector">
    <!-- 按鈕區 -->
    <div class="mb-1 gap-2 d-flex justify-content-center">
      <BButton
        variant="outline-success"
        :class="'m-0'"
        :disabled="displayChangeResultItems.length === 0"
        @click="onConfirm"
      >
        確認送出
      </BButton>
      <BButton variant="outline-success" :class="'m-0'" @click="onCancel"> 取消並離開 </BButton>
    </div>

    <!-- 上方表格：可選取的項目 -->
    <div class="table-wrapper">
      <div class="table-header-wrapper">
        <table class="table table-bordered table-hover">
          <thead>
            <tr>
              <th colspan="2" class="text-end">系統名稱</th>
              <td colspan="5">
                {{ systemNameLabel }}
              </td>
            </tr>
            <tr>
              <th colspan="2" class="text-end">申請性質</th>
              <td colspan="5">
                {{ applyNatureLabel }}
              </td>
            </tr>
            <tr>
              <th colspan="2" class="text-end align-middle">異動方式</th>
              <td colspan="5" class="align-middle">
                <BFormRadioGroup
                  id="itemTxtMark"
                  v-model="itemTxtMark"
                  :options="txtMarkOptions"
                  name="itemTxtMark"
                  @change="onItemTxtMarkChange"
                />
              </td>
            </tr>
          </thead>
        </table>
        <div class="d-flex my-2 align-items-center justify-content-center w-100">
          <span>查詢可選取程式功能：</span>
          <div
            class="d-flex gap-0 align-items-center select-button-group"
            v-if="itemTxtMark === 'D'"
          >
            <BInput class="w-50" v-model="searchKeyword" />
            <BButton
              variant="outline-success"
              :disabled="selectedItems.length === 0"
              @click="addToChangeResult"
            >
              新增異動
            </BButton>
          </div>
          <div
            v-else
            class="d-flex gap-0 align-items-center select-button-group"
            style="position: relative; z-index: 10"
          >
            <BaseSelect
              v-model="selectedFirstFolderId"
              :options="firstFolderOptions"
              :disabled="loadingFirstFolders"
              :clearable="false"
              :searchable="true"
              @update:model-value="onFirstFolderChange"
            />
            <BSpinner v-if="loadingFirstFolders" small variant="primary" class="mx-2" />
            <BButton
              variant="outline-success"
              :disabled="selectedItems.length === 0"
              class="gap-2"
              @click="addToChangeResult"
            >
              新增異動
            </BButton>
          </div>
        </div>
      </div>

      <BTableSimple responsive sticky-header="200" bordered>
        <BThead>
          <BTr>
            <BTh v-for="field in tablefields" :key="'header-' + field.value" class="text-center">
              <span v-if="field.headerIcon" :title="field.headerTitle || field.label">
                <i :class="field.headerIcon" style="font-size: 1.05rem" />
              </span>
              <span v-else>{{ field.label }}</span>
            </BTh>
          </BTr>
        </BThead>
        <BTbody>
          <!-- 新增模式 (A) -->
          <template v-if="itemTxtMark === 'A'">
            <template v-if="!availableAddItems || availableAddItems.length === 0">
              <BTr>
                <BTd :colspan="tablefields.length" class="text-center text-muted p-2">
                  查無可新增的程式功能...
                </BTd>
              </BTr>
            </template>
            <template v-else>
              <BTr
                v-for="it in availableAddItems"
                :key="'add-' + (it.functionId || it.funtionId || it.id)"
                style="cursor: pointer"
              >
                <BTd>
                  <BFormCheckbox
                    class="d-flex justify-content-center"
                    :checked="isItemSelected(it)"
                    @change="toggleSelectItem(it)"
                  />
                </BTd>
                <BTd></BTd>
                <BTd class="text-center text-danger">{{
                  `${it.sensitiveMark !== 0 && it.sensitiveMark !== '' ? '*' : ''}`
                }}</BTd>
                <BTd>{{ it.funtionId }}</BTd>
                <BTd>{{ it.functionName }}</BTd>
                <BTd>{{ it.mgrOuId }}</BTd>
                <BTd>{{ it.functionDesc }}</BTd>
              </BTr>
            </template>
          </template>
          <!-- 移除模式 (D) -->
          <template v-else-if="itemTxtMark === 'D'">
            <template v-if="!availableItems || availableItems.length === 0">
              <BTr>
                <BTd :colspan="tablefields.length" class="text-center text-muted p-2">
                  此角色無已授權的程式功能...
                </BTd>
              </BTr>
            </template>
            <template v-else>
              <BTr
                v-for="it in availableItems"
                :key="'remove-' + (it.functionId || it.funtionId || it.id)"
                style="cursor: pointer"
              >
                <BTd>
                  <BFormCheckbox
                    id="chkChangePassword"
                    class="d-flex justify-content-center"
                    :checked="isItemSelected(it)"
                    @change="toggleSelectItem(it)"
                  />
                </BTd>
                <BTd></BTd>
                <BTd class="text-center text-danger">{{
                  `${it.sensitiveMark !== 0 && it.sensitiveMark !== '' ? '*' : ''}`
                }}</BTd>
                <BTd>{{ it.funtionId }}</BTd>
                <BTd>{{ it.functionName }}</BTd>
                <BTd>{{ it.mgrOuId }}</BTd>
                <BTd>{{ it.functionDesc }}</BTd>
              </BTr>
            </template>
          </template>
        </BTbody>
      </BTableSimple>
    </div>

    <!-- 下方：異動結果清單 -->
    <div>
      <div class="table-wrapper">
        <div class="d-flex my-2 align-items-center w-100">
          <span class="mx-2">申請項目選取清單：共 {{ changeResultCount }} 項異動</span>
          <BButton
            variant="outline-secondary"
            :disabled="selectedResultItems.length === 0"
            @click="clearSelectedChanges"
          >
            取消選取(移除選項)
          </BButton>
        </div>
        <BTableSimple responsive sticky-header="200" bordered>
          <BThead>
            <BTr>
              <BTh
                v-for="field in tablefields"
                :key="'result-header-' + field.value"
                class="text-center"
              >
                <span v-if="field.headerIcon" :title="field.headerTitle || field.label">
                  <i :class="field.headerIcon" style="font-size: 1.05rem" />
                </span>
                <span v-else>{{ field.label }}</span>
              </BTh>
            </BTr>
          </BThead>
          <BTbody>
            <template v-if="displayChangeResultItems.length === 0">
              <BTr>
                <BTd :colspan="tablefields.length" class="text-center text-muted p-2">
                  尚未選取任何異動項目...
                </BTd>
              </BTr>
            </template>
            <template v-else>
              <BTr
                v-for="it in displayChangeResultItems"
                :key="`result-${it._source}-${it._index}-${it.functionId || it.funtionId || it.id}`"
                style="cursor: pointer"
              >
                <BTd>
                  <BFormCheckbox
                    class="d-flex justify-content-center"
                    :checked="isResultItemSelected(it)"
                    @change="toggleResultSelectItem(it)"
                  />
                </BTd>
                <BTd class="text-center">
                  <span v-if="it.txtMark === 'A'" class="text-success">
                    <i class="bi bi-check-circle-fill"></i>
                  </span>
                  <span v-else-if="it.txtMark === 'D'" class="text-danger">
                    <i class="bi bi-x-circle-fill"></i>
                  </span>
                  <span v-else>{{ it.txtMark }}</span>
                </BTd>
                <BTd class="text-center text-danger">{{
                  `${it.sensitiveMark !== 0 && it.sensitiveMark !== '' ? '*' : ''}`
                }}</BTd>
                <BTd>{{ it.funtionId }}</BTd>
                <BTd>{{ it.functionName }}</BTd>
                <BTd>{{ it.mgrOuId }}</BTd>
                <BTd>{{ it.functionDesc }}</BTd>
              </BTr>
            </template>
          </BTbody>
        </BTableSimple>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onBeforeUnmount, nextTick } from 'vue';
import { useSearchStore } from '@/stores/searchStore';
import { useSystemStore } from '@/stores/systemStore';
import { iamnc2010 } from '@/api/modules/request';

const searchStore = useSearchStore();
const systemStore = useSystemStore();

// ==============================
// Helper Functions
// ==============================
/**
 * 將 API 給的 mgrOuList 正規化成 string[]
 * - 支援: string[] / object[] / string / null
 * - itemTxtMark='A' 時：object[] 格式 [{ value, label }] → 轉為 "value - label"
 * - itemTxtMark='D' 時：string[] 格式 → 直接使用
 */
const normalizeMgrOuList = (mgrOuList) => {
  if (!mgrOuList) return [];

  const raw = Array.isArray(mgrOuList) ? mgrOuList : [mgrOuList];
  const out = [];

  raw.forEach((u) => {
    if (!u) return;

    if (typeof u === 'string') {
      const v = u.trim();
      if (v) out.push(v);
      return;
    }

    if (typeof u === 'object') {
      // ⭐ 優先使用 value 和 label 組合（新增模式）
      const value = u.value || u.ouId || u.OUId || u.id;
      const label = u.label || u.ouName || u.OUName;

      if (typeof value === 'string' && value.trim()) {
        // 如果有 label，組合為 "value - label" 格式
        if (typeof label === 'string' && label.trim()) {
          out.push(`${value.trim()} - ${label.trim()}`);
        } else {
          // 沒有 label，只使用 value
          out.push(value.trim());
        }
      }
    }
  });

  return Array.from(new Set(out));
};

// Template refs
const modalContainer = ref(null);
const topBodyTable = ref(null);
const topTbodyContainer = ref(null);
const bottomBodyTable = ref(null);
const bottomTbodyContainer = ref(null); // 新增：整個 Modal 容器的 ref

const props = defineProps({
  formData: { type: Object, default: () => ({}) },
  visible: { type: Boolean, default: false } // 新增：彈窗顯示狀態
});

const emit = defineEmits(['select', 'close', 'applyTypeChange']);

// 異動方式標記（獨立於 localApplyType）
const itemTxtMark = ref('D'); // 預設為移除模式

const txtMarkOptions = [
  { value: 'A', text: '新增程式功能', label: '新增程式功能' },
  { value: 'D', text: '移除現有程式功能', label: '移除現有程式功能' }
];

// FirstFolder 相關狀態
const selectedFirstFolderId = ref(null);
const firstFolderOptions = ref([]);
const loadingFirstFolders = ref(false);

// 搜尋關鍵字
const searchKeyword = ref('');

// 計算屬性：系統名稱 label
const systemNameLabel = computed(() => {
  if (!props.formData.systemId) {
    return '';
  }
  const systemOptions = systemStore.systemOptions || [];
  const found = systemOptions.find((opt) => opt.value === props.formData.systemId);
  return found ? found.label : props.formData.systemId;
});

// 計算屬性：申請性質 label
const applyNatureLabel = computed(() => {
  if (props.formData.applyType === 'A') {
    return '建立角色程式功能定義';
  }
  if (props.formData.applyType === 'D') {
    return '異動角色程式功能定義';
  }
  return '';
});

// 本地資料源：兩個獨立的資料源
// 1. 可新增的功能清單（用於 itemTxtMark = 'A'）
const localAddItems = ref([]);
// 2. 角色已有的功能清單（用於 itemTxtMark = 'D'）
const authFunItems = ref([]);
// 3. 所有異動項目的獨立存儲（不受 firstFolder 切換影響）
const allChangeItems = ref([]);

/**
 * 初始化本地資料
 *
 * 資料來源說明：
 * - searchStore.applyItems: 角色原始已有功能（固定不變）
 * - formData.functionTable: 異動總表 (E)（包含異動狀態）
 *
 * 邏輯：
 * 1. 每次開啟 Modal 完全清空
 * 2. 優先從 formData.functionTable 載入異動總表 (E)
 * 3. 若無異動總表，則從 searchStore.applyItems 載入原始已有功能
 */
const initializeData = () => {
  // Step 1: Get complete function table (E)
  // Priority: props.formData.functionTable (includes change status)
  // Fallback: searchStore.applyItems (original authorized functions)
  let completeFunctionTable = [];
  let dataSource = 'empty';

  // ⭐ 優先使用 props.formData.functionTable（異動總表 E）
  if (props.formData.functionTable?.length > 0) {
    completeFunctionTable = props.formData.functionTable;
    dataSource = 'formData.functionTable';
  }
  // ⭐ 次要使用 searchStore.applyItems（原始已有功能）
  else if (searchStore.applyItems?.length > 0) {
    completeFunctionTable = searchStore.applyItems;
    dataSource = 'searchStore.applyItems';
  }
        // Step 2: Copy to authFunItems (base for remove mode)
  // ⚠️ Key fix: authFunItems only contains non-add items (txtMark !== 'A')
  // Add change items should only exist in localAddItems to avoid duplication
  authFunItems.value = JSON.parse(
    JSON.stringify(completeFunctionTable.filter((item) => item.txtMark !== 'A'))
  );

    // Step 3: Extract add change items (will be merged in loadAvailableFunctions)
  const newAddChanges = completeFunctionTable.filter((item) => item.txtMark === 'A');
  if (newAddChanges.length > 0) {
        // ⭐ 直接將新增異動項目放入 localAddItems（保留異動狀態）
    localAddItems.value = JSON.parse(JSON.stringify(newAddChanges));
  } else {
    // Step 4: 無新增異動，清空 localAddItems（等待 API 查詢）
    localAddItems.value = [];
  }

  // ⭐ Step 5: 初始化 allChangeItems（包含所有 txtMark='A' 或 'D' 的項目）
  allChangeItems.value = JSON.parse(
    JSON.stringify(
      completeFunctionTable.filter((item) => item.txtMark === 'A' || item.txtMark === 'D')
    )
  );
};

// ⚠️ 移除對 searchStore.applyItems 的監聽，避免資料來源衝突
// 改為只在彈窗開啟時重新載入資料（從 props.formData.functionTable 或 searchStore.applyItems）

// 監聽彈窗顯示狀態，每次開啟時重新載入資料（解決 keep-alive 問題）
watch(
  () => props.visible,
  (newVisible) => {
    if (newVisible) {
            // resetAllState 內部會呼叫 initializeData
      resetAllState();

      // 如果有當前選擇的 firstFolderId，載入可新增功能
      if (selectedFirstFolderId.value) {
        loadAvailableFunctions();
      }

      // 同步表格寬度與高度
      nextTick(() => {
        syncTableWidths();
        adjustModalHeight();
      });
    }
  }
);

// 獲取項目的唯一識別 key
const getItemKey = (item) => {
  return (
    item.functionId ||
    item.funtionId ||
    item.funId ||
    item.FUN_ID ||
    item.id ||
    JSON.stringify(item)
  );
};

const tablefields = [
  { value: 'selected', label: '', headerIcon: 'bi bi-square', headerTitle: '選取' },
  { value: 'txtMark', label: '異動別' }, // A-新增/D-移除
  { value: 'sensitiveMark', label: '機敏' },
  { value: 'funId', label: '程式功能代號' },
  { value: 'funName', label: '程式功能名稱' },
  { value: 'ownerUnit', label: '權屬單位' },
  { value: 'funDesc', label: '程式功能說明' }
];

// 上方表格：移除模式（itemTxtMark = 'D'）- 角色已有的功能
const availableItems = computed(() => {
  // 建立新增異動的 ID Set（用於排除）
  const addChangeIds = new Set(
    localAddItems.value
      .filter((item) => item.txtMark === 'A')
      .map((item) => item.functionId || item.funtionId || item.funId || '')
      .filter((id) => id)
  );

  // 移除模式：過濾條件
  // 1. 排除已標記為 'D' 的項目（已在下方異動清單）
  // 2. 排除 txtMark='A' 的項目（這些是新增的，不應該出現在移除清單）
  // 3. 排除在新增異動結果區的項目（避免同一功能同時有新增和移除異動）
  let result = authFunItems.value
    .filter((item) => {
      // 排除已標記為刪除的項目
      if (item.txtMark === 'D') return false;

      // 排除新增的項目（這些不是原有功能，不應該出現在移除清單）
      if (item.txtMark === 'A') return false;

      // 排除在新增異動結果區的項目
      const itemId = item.functionId || item.funtionId || item.funId || '';
      if (itemId && addChangeIds.has(itemId)) {
        return false;
      }

      return true;
    })
    .map((item) => ({ ...item })); // 深拷貝每個項目

  // 依關鍵字過濾
  if (searchKeyword.value && searchKeyword.value.trim()) {
    const keyword = searchKeyword.value.trim().toLowerCase();
    result = result.filter((item) => {
      const funId = (item.functionId || item.funtionId || item.funId || '').toLowerCase();
      const funName = (item.functionName || item.funName || '').toLowerCase();
      const funDesc = (item.functionDesc || item.funDesc || item.description || '').toLowerCase();
      const mgrOuId = (item.manageFunctionOuId || item.mgrOuId || '').toLowerCase();
      return (
        funId.includes(keyword) ||
        funName.includes(keyword) ||
        funDesc.includes(keyword) ||
        mgrOuId.includes(keyword)
      );
    });
  }

  return result;
});

// 上方表格：新增模式（itemTxtMark = 'A'）- 可新增的功能
const availableAddItems = computed(() => {
  // 建立 searchStore.applyItems 的 functionId Set，用於快速查找
  const existingFunctionIds = new Set(
    (searchStore.applyItems || [])
      .map((item) => item.functionId || item.funtionId || item.funId || '')
      .filter((id) => id) // 過濾掉空值
  );

  // 新增模式：過濾條件
  // 1. 排除已標記為 'A' 的項目
  // 2. 排除 functionId 已存在於 searchStore.applyItems 的項目（避免重複）
  let result = localAddItems.value
    .filter((item) => {
      // 排除已標記為新增的項目
      if (item.txtMark === 'A') return false;

      // 排除 functionId 已存在於 searchStore.applyItems 的項目
      const itemFunctionId = item.functionId || item.funtionId || item.funId || '';
      if (itemFunctionId && existingFunctionIds.has(itemFunctionId)) {
        return false;
      }

      return true;
    })
    .map((item) => ({ ...item })); // 深拷貝每個項目

  // 依關鍵字過濾
  if (searchKeyword.value && searchKeyword.value.trim()) {
    const keyword = searchKeyword.value.trim().toLowerCase();
    result = result.filter((item) => {
      const funId = (item.functionId || item.funtionId || item.funId || '').toLowerCase();
      const funName = (item.functionName || item.funName || '').toLowerCase();
      const funDesc = (item.functionDesc || item.funDesc || item.description || '').toLowerCase();
      const mgrOuId = (item.manageFunctionOuId || item.mgrOuId || '').toLowerCase();
      return (
        funId.includes(keyword) ||
        funName.includes(keyword) ||
        funDesc.includes(keyword) ||
        mgrOuId.includes(keyword)
      );
    });
  }

  return result;
});

// 下方異動結果清單：只顯示 txtMark = 'A' 或 'D' 的項目（合併兩個資料源）
// ⭐ 修復：不應該受 selectedFirstFolderId 影響，應該顯示所有異動項目
const displayChangeResultItems = computed(() => {
  // 使用獨立的 allChangeItems 來儲存所有異動
  // allChangeItems 在「新增異動」或「清除異動」時更新，不受 firstFolder 切換影響
  return allChangeItems.value
    .filter((item) => item.txtMark === 'A' || item.txtMark === 'D')
    .map((item, index) => ({ ...item, _source: 'change', _index: index }));
});

// 異動結果項目數量
const changeResultCount = computed(() => displayChangeResultItems.value.length);

// 上方表格：勾選的項目（暫存）
const selectedItems = ref([]);

// 下方異動結果清單：勾選的項目（暫存）
const selectedResultItems = ref([]);

// 切換選取項目（上方表格用）
const toggleSelectItem = (item) => {
  const itemKey = getItemKey(item);
  const index = selectedItems.value.findIndex((i) => getItemKey(i) === itemKey);
  if (index > -1) {
    selectedItems.value.splice(index, 1);
  } else {
    selectedItems.value.push(item);
  }
};

// 檢查項目是否已勾選（上方表格用）
const isItemSelected = (item) => {
  const itemKey = getItemKey(item);
  return selectedItems.value.some((i) => getItemKey(i) === itemKey);
};

// 切換選取項目（下方異動結果清單用）
const toggleResultSelectItem = (item) => {
  const itemKey = getItemKey(item);
  const index = selectedResultItems.value.findIndex((i) => getItemKey(i) === itemKey);
  if (index > -1) {
    selectedResultItems.value.splice(index, 1);
  } else {
    selectedResultItems.value.push(item);
  }
};

// 檢查項目是否已勾選（下方異動結果清單用）
const isResultItemSelected = (item) => {
  const itemKey = getItemKey(item);
  return selectedResultItems.value.some((i) => getItemKey(i) === itemKey);
};

// 選取加入：將勾選的項目設定 txtMark
const addToChangeResult = () => {
  if (selectedItems.value.length === 0) {
    return;
  }

  selectedItems.value.forEach((selectedItem) => {
    // 根據 itemTxtMark 判斷要在哪個資料源中找
    const itemKey = getItemKey(selectedItem);
    let targetItem = null;

    if (itemTxtMark.value === 'A') {
      // 新增模式：在 localAddItems 中找
      targetItem = localAddItems.value.find((i) => getItemKey(i) === itemKey);
    } else if (itemTxtMark.value === 'D') {
      // 移除模式：在 authFunItems 中找
      targetItem = authFunItems.value.find((i) => getItemKey(i) === itemKey);
    }

    if (targetItem) {
      // 根據 itemTxtMark 設定 txtMark
      targetItem.txtMark = itemTxtMark.value;

      // ⭐ 同步更新 allChangeItems
      const existingIndex = allChangeItems.value.findIndex((i) => getItemKey(i) === itemKey);
      if (existingIndex !== -1) {
        // 已存在，更新 txtMark
        allChangeItems.value[existingIndex].txtMark = itemTxtMark.value;
      } else {
        // 不存在，新增到 allChangeItems
        allChangeItems.value.push({ ...targetItem });
      }
    }
  });

  // 清空勾選
  selectedItems.value = [];
};

// 清除已選取的異動項目
const clearSelectedChanges = () => {
  if (selectedResultItems.value.length === 0) {
    return;
  }
  selectedResultItems.value.forEach((selectedItem) => {
    const itemKey = getItemKey(selectedItem);

    // ⭐ 從 allChangeItems 中移除
    const allChangeIndex = allChangeItems.value.findIndex((i) => getItemKey(i) === itemKey);
    if (allChangeIndex !== -1) {
      allChangeItems.value.splice(allChangeIndex, 1);
    }

    // 嘗試在 localAddItems 中找到項目（新增模式）
    const addItemIndex = localAddItems.value.findIndex((i) => getItemKey(i) === itemKey);
    if (addItemIndex !== -1) {
      const targetItem = localAddItems.value[addItemIndex];

      // 判斷：新增異動（txtMark='A'）
      if (targetItem.txtMark === 'A') {
        // 檢查該項目是否屬於當前選擇的 firstFolder
        const belongsToCurrentFolder =
          targetItem.sourceFirstFolderId === selectedFirstFolderId.value;
        if (belongsToCurrentFolder) {
          // ✅ 屬於當前 firstFolder：清除 txtMark，恢復到「可新增程式功能」清單
          targetItem.txtMark = '';
        } else {
          // ❌ 不屬於當前 firstFolder：直接移除（釋放），只有切回原 firstFolder 才會再出現
          localAddItems.value.splice(addItemIndex, 1);
        }
      } else {
        // 其他情況：直接清除 txtMark
        targetItem.txtMark = '';
      }
      return;
    }

    // 嘗試在 authFunItems 中找到項目（移除模式）
    const authItem = authFunItems.value.find((i) => getItemKey(i) === itemKey);
    if (authItem) {
      // 移除模式：直接清除 txtMark，恢復到「可移除程式功能」清單
      authItem.txtMark = '';
    }
  });

  // 清空勾選
  selectedResultItems.value = [];
};

// 異動方式變更
const onItemTxtMarkChange = async () => {
  // 當異動方式改變時，清空已選取的項目（上方表格的勾選）
  selectedItems.value = [];
  // 清空搜尋關鍵字
  searchKeyword.value = '';

  // 根據異動方式呼叫不同 API
  if (itemTxtMark.value === 'A') {
    // 新增模式：載入 FirstFolder 清單
    await loadFirstFolders();
    // 載入完成後，如果有 FirstFolder 選項且 localAddItems 是空的（未標記項目為空）
    // 自動選擇第一個 FirstFolder 並載入資料
    const unmarkedItems = localAddItems.value.filter(
      (item) => !item.txtMark || item.txtMark === ''
    );

    if (firstFolderOptions.value.length > 0 && unmarkedItems.length === 0) {
      // 如果之前有選過 FirstFolder，使用之前的選擇
      if (!selectedFirstFolderId.value) {
        // 否則自動選擇第一個
        selectedFirstFolderId.value = firstFolderOptions.value[0].value;
      }
      await loadAvailableFunctions();
    } else if (selectedFirstFolderId.value) {
      // 如果之前已經選過 FirstFolder，則自動載入功能
      await loadAvailableFunctions();
    }
  } else if (itemTxtMark.value === 'D') {
    // 移除模式：清空 FirstFolder 相關資料
    selectedFirstFolderId.value = null;
    firstFolderOptions.value = [];
    // 注意：不清空 localAddItems，保留已標記的異動結果
    // 只清空未標記的項目（txtMark === ''）
    localAddItems.value = localAddItems.value.filter(
      (item) => item.txtMark === 'A' || item.txtMark === 'D'
    );
  }

  // 可通知父元件
  emit('applyTypeChange', itemTxtMark.value);
};

// 載入 FirstFolder 清單
const loadFirstFolders = async () => {
  if (!props.formData.systemId) {
    return;
  }

  loadingFirstFolders.value = true;
  try {
    const response = await iamnc2010.getFirstFolders(props.formData.systemId);

    if (response && response.data) {
      // 轉換為 BaseSelect 的選項格式
      // 支援兩種 API 回傳格式：{ value, label } 或 { FUN_ID, FUN_NAME }
      firstFolderOptions.value = response.data.map((folder) => ({
        value: folder.value,
        label: `${folder.value} - ${folder.label}`
      }));
    }
  } catch {
    firstFolderOptions.value = [];
  } finally {
    loadingFirstFolders.value = false;
  }
};

// FirstFolder 變更處理
const onFirstFolderChange = async () => {
  if (!selectedFirstFolderId.value) {
    localAddItems.value = [];
    return;
  }

  // 當選擇 FirstFolder 後，自動載入可新增功能
  await loadAvailableFunctions();
};

/**
 * 載入可新增的功能清單（呼叫 API）
 *
 * 邏輯：
 * 1. API 查詢當前 firstFolder 的可新增功能
 * 2. 保留 localAddItems 中已有的異動項目（txtMark='A'）
 * 3. 合併 API 結果與已有異動項目
 */
const loadAvailableFunctions = async () => {
  if (!props.formData.systemId) {
    return;
  }

  // 使用 selectedFirstFolderId
  if (!selectedFirstFolderId.value) {
    localAddItems.value = [];
    return;
  }

  try {
    // ⭐ Step 1: 保留現有的異動項目（txtMark='A'）
    const existingChanges = localAddItems.value.filter((item) => item.txtMark === 'A');
    // Step 2: API 查詢
    const response = await iamnc2010.getAvailableFunctions({
      systemId: props.formData.systemId,
      firstFolderId: selectedFirstFolderId.value
    });

    if (response && response.data) {
      const apiItems = response.data || [];
      // Step 3: 將 API 回傳的資料標準化
      const newItems = apiItems.map((item) => {
        // ⭐ 只會有 mgrOuList：統一正規化為 string[]
        const mgrOuList = normalizeMgrOuList(item.mgrOuList);

        return {
          ...item,
          txtMark: '', // ✅ API 賦予，初始為空字串
          sourceFirstFolderId: selectedFirstFolderId.value, // ✅ 記錄來源 firstFolderId
          // 統一欄位名稱（API 回傳格式為 functionId, functionName 等）
          funId: item.functionId || item.funId || item.funtionId || item.FUN_ID,
          funtionId: item.functionId || item.funtionId || item.funId || item.FUN_ID, // 模板使用此欄位
          functionName: item.functionName || item.funName || item.FUN_NAME,
          functionDesc: item.functionDesc || item.funDesc || item.description || item.FUN_DESC,
          sensitiveMark: item.isSensitiveMark || item.sensitiveMark || item.SENSITIVE_MARK || '',
          // ✅ 保留給舊邏輯/搜尋用（顯示字串）
          mgrOuId: mgrOuList.join(', '),
          // ✅ 唯一資料來源
          mgrOuList
        };
      });

      // Step 4: 建立 Map（用於合併與去重）
      const itemMap = new Map();

      // 4.1 先加入 API 新項目
      newItems.forEach((item) => {
        const key = item.functionId || item.funtionId || item.funId;
        if (key) {
          itemMap.set(key, item);
        }
      });
      // Step 5: 合併現有異動項目（屬於此 firstFolderId 的）
      // ⭐ 只保留屬於當前 firstFolder 的異動
      const changesForThisFolder = existingChanges.filter(
        (item) => item.sourceFirstFolderId === selectedFirstFolderId.value
      );
      // 5.1 覆蓋異動項目（保留 txtMark='A'）
      changesForThisFolder.forEach((item) => {
        const key = item.functionId || item.funtionId || item.funId;
        if (key) {
          itemMap.set(key, { ...item }); // ⭐ 保留 txtMark='A'
        }
      });

      // ⭐ Step 6: 保留其他資料夾的異動項目（不屬於當前 firstFolder）
      const changesForOtherFolders = existingChanges.filter(
        (item) => item.sourceFirstFolderId !== selectedFirstFolderId.value
      );
      // Step 7: 合併所有項目
      localAddItems.value = [
        ...Array.from(itemMap.values()), // 當前資料夾的項目（含異動）
        ...changesForOtherFolders // 其他資料夾的異動
      ];
                }
  } catch {
    // 錯誤處理：清空列表
    localAddItems.value = [];
  }
};

// 確認選取（傳回合併後的資料，由 txtMark 標記異動狀態）
const onConfirm = () => {
  if (displayChangeResultItems.value.length === 0) {
    return;
  }
  // Step 1: 收集新增異動（只有 txtMark='A' 的）
  const addItems = localAddItems.value.filter((item) => item.txtMark === 'A');
  // Step 2: 合併異動總表 (E)
  // authFunItems = 角色已有的全部（包括 txtMark='', 'D'）
  // addItems = 新增的（txtMark='A'）
  const mergedMap = new Map();

  // 2.1 先加入 authFunItems（已有的全部）
  authFunItems.value.forEach((item) => {
    const itemKey = getItemKey(item);
    mergedMap.set(itemKey, { ...item });
  });
  // 2.2 加入 addItems（新增的，可能覆蓋重複 ID）
  addItems.forEach((item) => {
    const itemKey = getItemKey(item);
    mergedMap.set(itemKey, { ...item });
  });
  // Step 3: Convert to array (Complete Function Table E)
  const completeFunctionTable = Array.from(mergedMap.values());
        // Step 4: Return to parent component (display in functionTable)
  emit('select', completeFunctionTable);
};

// 重置所有狀態到初始值
const resetAllState = () => {
  // 清空所有勾選項目
  selectedItems.value = [];
  selectedResultItems.value = [];

  // 重置異動方式為預設值（移除模式）
  itemTxtMark.value = 'D';

  // 清空搜尋關鍵字
  searchKeyword.value = '';

  // 清空 FirstFolder 相關狀態
  selectedFirstFolderId.value = null;
  firstFolderOptions.value = [];
  loadingFirstFolders.value = false;

  // ⭐ 清空本地資料（完全初始化）
  localAddItems.value = [];
  authFunItems.value = [];
  // 重新初始化資料（從 props.formData.functionTable 或 searchStore.applyItems 載入）
  initializeData();
};

// 取消
const onCancel = () => {
  // 關閉視窗前，重置所有狀態
  resetAllState();
  emit('close');
};

// 同步表格欄位寬度（使用雙重 RAF 確保 DOM 完全渲染）
const syncTableWidths = () => {
  nextTick(() => {
    // 使用 requestAnimationFrame 確保瀏覽器已完成 layout 計算
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        // 同步上方表格的 colgroup
        syncTableColgroup(topBodyTable.value);
        // 同步下方表格的 colgroup
        syncTableColgroup(bottomBodyTable.value);
      });
    });
  });
};

// 同步單個表格的 colgroup 寬度
const syncTableColgroup = (bodyTable, retryCount = 0) => {
  const MAX_RETRIES = 3;
  const RETRY_DELAY = 100;

  if (!bodyTable) {
    return;
  }

  // 查找同一個 wrapper 中的 header table
  const wrapper = bodyTable.closest('.table-wrapper');
  if (!wrapper) {
    return;
  }

  const headerTable = wrapper.querySelector('.table-header-wrapper table');
  if (!headerTable) {
    return;
  }

  // 獲取 body table 的第一行數據（跳過 colspan 的行）
  const bodyRows = bodyTable.querySelectorAll('tbody tr');
  let bodyFirstRow = null;
  let bodyCells = [];

  // 尋找第一個有完整欄位數（不是 colspan）的行
  for (const row of bodyRows) {
    const cells = Array.from(row.querySelectorAll('td, th'));

    // 多重檢查機制
    // 1. 檢查是否有 colspan 屬性
    const hasColspan = cells.some((cell) => cell.hasAttribute('colspan'));

    // 2. 檢查實際欄位數量（應該要有多個欄位）
    const hasMultipleCells = cells.length > 1;

    // 3. 檢查至少有 2 個以上的 cell 有非零寬度（排除只有第一個 cell 有寬度的情況）
    const cellsWithWidth = cells.filter((cell) => {
      const { width } = cell.getBoundingClientRect();
      return width > 0;
    });
    const hasValidWidths = cellsWithWidth.length > 1;

    if (!hasColspan && hasMultipleCells && hasValidWidths) {
      bodyFirstRow = row;
      bodyCells = cells;
      break;
    }
  }

  if (!bodyFirstRow || bodyCells.length === 0) {
    return;
  }

    // 獲取 header table 的 colgroup
  const headerColgroup = headerTable.querySelector('colgroup');
  const bodyColgroup = bodyTable.querySelector('colgroup');

  if (!headerColgroup || !bodyColgroup) {
    return;
  }

  const headerCols = Array.from(headerColgroup.querySelectorAll('col'));
  const bodyCols = Array.from(bodyColgroup.querySelectorAll('col'));

  // 檢查是否有欄位寬度為 0
  let hasZeroWidth = false;
  const widths = [];

  // 測量每個欄位的寬度
  bodyCells.forEach((cell, index) => {
    const { width } = cell.getBoundingClientRect();
    widths.push(width);
    if (width === 0 || width < 1) {
      hasZeroWidth = true;
    }
  });

  // 如果有欄位寬度為 0，且未超過重試次數，則延遲重試
  if (hasZeroWidth && retryCount < MAX_RETRIES) {
    setTimeout(() => {
      syncTableColgroup(bodyTable, retryCount + 1);
    }, RETRY_DELAY);
    return;
  }

  // 套用寬度
  bodyCells.forEach((cell, index) => {
    const { width } = cell.getBoundingClientRect();

    if (headerCols[index]) {
      headerCols[index].style.width = `${width}px`;
    }
    if (bodyCols[index]) {
      bodyCols[index].style.width = `${width}px`;
    }
  });

  };

// 動態調整 Modal 容器的最大高度
const adjustModalHeight = () => {
  nextTick(() => {
    if (!modalContainer.value) {
      return;
    }

    // 取得視窗高度
    const viewportHeight = window.innerHeight;

    // 取得 Modal 對話框的上下邊距
    // BModal 預設會有 margin，我們需要找到實際的 modal-dialog 元素
    const modalDialog = modalContainer.value.closest('.modal-dialog');
    if (modalDialog) {
      const modalDialogRect = modalDialog.getBoundingClientRect();
      const topOffset = modalDialogRect.top;

      // 計算可用高度：視窗高度 - modal 上方距離 - 底部預留空間(50px) - Modal header(約60px)
      const availableHeight = viewportHeight - topOffset - 50 - 60;

      // 設定 Modal 容器的最大高度
      modalContainer.value.style.maxHeight = `${availableHeight}px`;
    } else {
      // 如果找不到 modal-dialog，使用保守的估算值
      modalContainer.value.style.maxHeight = `calc(100vh - 250px)`;
    }
  });
};

// 監聽資料變化，重新計算表格寬度
watch(
  [availableItems, availableAddItems, displayChangeResultItems],
  () => {
    syncTableWidths();
    adjustModalHeight(); // 同時調整 Modal 高度
  },
  { flush: 'post' }
);

// 監聽 itemTxtMark 變化
watch(
  itemTxtMark,
  () => {
    syncTableWidths();
    adjustModalHeight(); // 同時調整 Modal 高度
  },
  { flush: 'post' }
);

// ResizeObserver 實例
let resizeObserver = null;

// 組件掛載時設定
onMounted(() => {
  syncTableWidths();
  adjustModalHeight();

  // 使用 ResizeObserver 監聽表格容器大小變化
  resizeObserver = new ResizeObserver(() => {
    syncTableWidths();
  });

  if (topTbodyContainer.value) {
    resizeObserver.observe(topTbodyContainer.value);
  }
  if (bottomTbodyContainer.value) {
    resizeObserver.observe(bottomTbodyContainer.value);
  }

  // 監聽視窗大小變化
  window.addEventListener('resize', syncTableWidths);
});

// 清理事件監聽器
onBeforeUnmount(() => {
  if (resizeObserver) {
    resizeObserver.disconnect();
    resizeObserver = null;
  }
  window.removeEventListener('resize', syncTableWidths);
});
</script>

<style lang="scss" scoped>
.apply-item-selector {
  padding: 0rem 1rem 1rem;
  max-height: 75vh;
  overflow-y: auto !important;
  overflow-x: hidden !important;
  display: flex;
  flex-direction: column;
  width: 100%;
  max-width: 100%;
  box-sizing: border-box;
}

.apply-item-selector *,
.apply-item-selector *::before,
.apply-item-selector *::after {
  box-sizing: border-box;
}

/* 防止任何子元素造成水平滾動 */
.apply-item-selector .table,
.apply-item-selector table {
  width: 100% !important;
  max-width: 100% !important;
  overflow: visible !important;
}

.apply-item-selector td,
.apply-item-selector th {
  word-wrap: break-word;
  word-break: break-word;
}

/* 表格外層容器 */
.table-wrapper {
  width: 100%;
  max-width: 100%;
  overflow: visible !important; /* ⭐ 修改：允許下拉選單溢出 */
  // margin-bottom: 1rem;
  position: relative; /* ⭐ 新增：建立定位上下文 */
}

/* Header 表格容器 - 固定不滾動 */
.table-header-wrapper {
  width: 100%;
  overflow: visible !important; /* ⭐ 修改：允許下拉選單溢出 */
  position: relative; /* ⭐ 新增：建立定位上下文 */

  .table {
    margin-bottom: 0;
    border-bottom: none;
    table-layout: fixed;
    width: 100%;
    overflow: visible !important; // 確保整個 table 允許溢出
  }

  // 允許包含下拉選單的單元格正常顯示
  thead td {
    overflow: visible !important;
    white-space: normal !important;
    position: relative;
    z-index: auto; /* ⭐ 不設定 z-index，避免產生新的堆疊上下文 */
  }
  // 確保包含下拉選單的行也允許溢出
  thead tr {
    border: 1px solid #dee2e6;
    overflow: visible !important;
    position: relative;
    z-index: auto; /* ⭐ 不設定 z-index */
  }

  thead {
    // 確保整個 thead 允許溢出
    overflow: visible !important;
    position: relative;
    z-index: auto; /* ⭐ 不設定 z-index */
  }
}

// sticky header table 設定
:deep(.b-table-sticky-header) {
  // sticky-header 表格容器邊框修正
  border-bottom: 1px solid #dee2e6;

  // scrollbar 樣式
  &::-webkit-scrollbar {
    width: 5px;
    height: 5px;
  }

  table {
    // sticky-header 表格滾動時內容會超出表頭一點點的處理
    border-collapse: separate !important;
    border-spacing: 0;

    thead tr th {
      position: sticky;
      top: 0;
      background-color: #065f63 !important;
      color: #fff;
      z-index: 2;
      background-clip: padding-box;
    }

    tbody tr {
      td {
        // 解決 separate 導致格線消失的問題
        border-bottom: 1px solid #dee2e6;

        // BFormCheckbox 置中
        .form-check {
          display: flex;
          justify-content: center;
          align-items: center;
          margin: 0;
          padding: 0;
          min-height: auto;
        }
        .form-check-input {
          margin: 0;
          float: none;
        }
      }

      // 最後一列不要有底線 (會和表格容器邊框重疊看起來變粗)
      &:last-child td {
        border-right: 1px solid #dee2e6;
        border-bottom: none;
      }
    }
  }
}
</style>
