<template>
  <div class="dual-listbox">
    <!-- 左側：可用項目清單 -->
    <div class="listbox">
      <ul class="list-group custom-scrollbar">
        <li
          v-for="item in filteredAvailableList"
          :key="item.value"
          class="list-group-item"
          :class="[
            getRoleClass(item),
            {
              selected:
                selectedAvailable.includes(item.value) &&
                !(item.authMark === true || item.authMark === 'Y')
            }
          ]"
          style="cursor: pointer"
          @click="(e) => selectAvailable(item, e)"
        >
          {{ item.label }}
        </li>
      </ul>
    </div>

    <!-- 中間：移動按鈕 -->
    <div class="listbox-controls">
      <button type="button" class="btn" :disabled="props.isArrowDisabled" @click="moveToSelected">
        <i class="bi bi-chevron-right" />
      </button>
      <button type="button" class="btn" :disabled="props.isArrowDisabled" @click="moveToAvailable">
        <i class="bi bi-chevron-left" />
      </button>
    </div>

    <!-- 右側：已選項目清單 -->
    <div class="listbox">
      <ul class="list-group custom-scrollbar">
        <li
          v-for="item in selectedList"
          :key="item.value"
          class="list-group-item"
          :class="{ selected: selectedSelected.includes(item.value) }"
          @click="(e) => selectSelected(item, e)"
        >
          {{ item.label }}
        </li>
      </ul>
    </div>
  </div>
</template>
<script setup>
import { type } from 'jquery';
import { ref, watch, computed, nextTick } from 'vue';

/**
 * ========================================
 * Props 定義
 * ========================================
 */
const props = defineProps({
  // 初始化觸發器：當此值變化時，會保存當前的 selectedList 作為「原始清單」
  initPulse: { type: Number, default: 0 },

  // 是否禁用移動按鈕（→ 和 ←）
  isArrowDisabled: { type: Boolean, default: false },

  /**
   * 是否允許選取和移除「原始已選項目」
   *
   * 設定為 true（預設）：
   * - 使用情境：IAMNC1031（角色功能維護）
   * - 行為：允許完全自由操作，包括選取和移除原始項目
   * - 用途：管理員需要完全控制功能清單的新增與移除
   *
   * 設定為 false：
   * - 使用情境 1：IAMNC2020 角色申請（刪除申請模式）
   *   · 行為：保護使用者已授權的角色不被移除
   *   · 原因：這是「申請刪除」而非「直接刪除」，需要保留原始資料供審核
   *
   * - 使用情境 2：IAMNC2020 多人申請（MultiUserPanel）
   *   · 行為：保護申請人本身不被從「已選取使用者」清單中移除
   *   · 原因：申請人本身必須包含在申請範圍內，不可移除
   *   · 說明：依上方「使用者」欄位資料作為參考對象，且不可移除
   */
  allowSelectOriginal: { type: Boolean, default: true },
  filterKeyword: {
    type: String,
    default: ''
  }
});

/**
 * ========================================
 * Model 定義（雙向綁定）
 * ========================================
 */
// 左側：可用項目清單
const availableList = defineModel('availableList', { type: Array, default: () => [] });

// 右側：已選項目清單
const selectedList = defineModel('selectedList', { type: Array, default: () => [] });

/**
 * ========================================
 * 內部狀態
 * ========================================
 */
// 保存原始的可用項目清單（用於恢復原始順序）
const originalAvailableList = ref([]);

// 保存原始的已選項目清單（用於判斷哪些是「原始項目」，哪些是「新增項目」）
const originalSelectedList = ref([]);

// 左側清單中，當前被選中的項目（存放 value 陣列）
const selectedAvailable = ref([]);

// 右側清單中，當前被選中的項目（存放 value 陣列）
const selectedSelected = ref([]);

/**
 * ========================================
 * Watch：監聽 availableList 變化
 * ========================================
 * 目的：當 availableList 從外部更新時（例如 API 回傳新資料），
 *       保存這個清單的副本，用於後續恢復原始順序。
 *
 * 注意：使用 immediate: true 讓初始載入時也會觸發
 */
// 用於防止重複處理 availableList 更新
const lastAvailableListHash = ref('');

const filteredAvailableList = computed(() => {
  const keyword = props.filterKeyword.trim().toLowerCase();

  if (!keyword) {
    return availableList.value;
  }

  return availableList.value.filter((item) => {
    return (
      String(item.value ?? '')
        .toLowerCase()
        .includes(keyword) ||
      String(item.label ?? '')
        .toLowerCase()
        .includes(keyword)
    );
  });
});

watch(
  availableList,
  (newVal) => {
    // 當有新資料時，更新原始清單的副本
    if (newVal && newVal.length > 0) {
      // ✅ 防止重複處理：使用 hash 檢查資料是否真的有變化
      const currentHash = JSON.stringify(
        newVal.map((item) => ({ value: item.value, label: item.label }))
      );
      if (currentHash === lastAvailableListHash.value) {
        return; // 資料沒有實際變化，跳過處理
      }
      lastAvailableListHash.value = currentHash;

      // 如果 originalAvailableList 還沒有資料，表示這是第一次載入
      if (originalAvailableList.value.length === 0) {
        // 保存完整的原始清單（包含後續可能被選中的項目）
        // 注意：這裡不需要排除已選項目，因為會在 initPulse 時處理
        originalAvailableList.value = JSON.parse(JSON.stringify(newVal));
      }
      // 如果已經有原始清單，維持不變（保持完整的原始順序記錄）
      // initPulse watch 會負責處理排除已選項目的邏輯
    } else {
      // ✅ 當清單被清空時，重置原始清單和選取狀態
      originalAvailableList.value = [];
      selectedAvailable.value = [];
      lastAvailableListHash.value = '';
    }
  },
  { immediate: true }
);

/**
 * ========================================
 * Watch：監聽 selectedList 變化
 * ========================================
 * 目的：當 selectedList 被清空時，自動重置選取狀態
 */
watch(
  selectedList,
  (newVal) => {
    // ✅ 當已選清單被清空時，重置選取狀態
    if (!newVal || newVal.length === 0) {
      selectedSelected.value = [];
    }
  },
  { immediate: true }
);

/**
 * ========================================
 * Watch：監聽 initPulse 變化
 * ========================================
 * 目的：當父元件觸發 initPulse（通常在 API 載入完成或重要資料變更後），
 *       保存當前的 selectedList 作為「原始已選清單」。
 *
 * 使用情境：
 * - IAMNC1031（角色功能維護）：
 *   選擇角色後，載入該角色已有的功能清單
 *
 * - IAMNC2020（角色申請 - 刪除申請模式）：
 *   載入使用者已授權的角色清單
 *
 * - IAMNC2020（多人申請 - MultiUserPanel）：
 *   勾選「多人申請」後，會將申請人本身加入到「已選取使用者」清單
 *   這個申請人就是「原始項目」，不可被移除
 *
 * ✅ CRITICAL：originalAvailableList 需要排除以上原始項目
 * 原因：原始項目不應該出現在 availableList 中，避免左移時產生重複項目
 *
 * 這個「原始清單」會用於：
 * 1. 判斷哪些項目是「原始就有的」（例如：申請人本身、已授權角色、已有功能）
 * 2. 根據 allowSelectOriginal 決定是否可以選取/移除這些原始項目
 *
 */
const lastSeenPulse = ref(0);
watch(
  () => props.initPulse,
  (now) => {
    // 避免重複處理相同的 pulse 值
    if (now === lastSeenPulse.value) {
      return;
    }
    lastSeenPulse.value = now;

    // 深拷貝當前的已選清單，作為「原始清單」的快照
    originalSelectedList.value = JSON.parse(JSON.stringify(selectedList.value));

    // ✅ FIXED: 安全地從 originalAvailableList 中排除原始已選項目
    // 使用 nextTick 確保在所有同步更新完成後再執行，避免與 availableList watch 衝突
    nextTick(() => {
      if (originalAvailableList.value.length > 0 && selectedList.value.length > 0) {
        const originalSelectedValues = new Set(selectedList.value.map((item) => item.value));

        // 過濾掉原始已選項目，只保留真正「可用」的項目
        originalAvailableList.value = originalAvailableList.value.filter(
          (item) => !originalSelectedValues.has(item.value)
        );
      }
    });
  }
);

/**
 * ========================================
 * Computed：原始項目的索引對照表
 * ========================================
 * 目的：記錄每個項目在原始清單中的位置（索引）
 *
 * 用途：當項目從左移到右再移回左時，可以恢復原始順序
 *
 * 範例：
 * originalAvailableList = [
 *   { value: 'A', label: '項目A' },  // 索引 0
 *   { value: 'B', label: '項目B' },  // 索引 1
 *   { value: 'C', label: '項目C' },  // 索引 2
 * ]
 *
 * originalIndexMap = Map {
 *   'A' => 0,
 *   'B' => 1,
 *   'C' => 2
 * }
 */
const originalIndexMap = computed(() => {
  const indexMap = new Map();
  originalAvailableList.value.forEach((item, index) => {
    indexMap.set(item.value, index);
  });
  return indexMap;
});

/**
 * ========================================
 * Computed：原始已選項目的 Set
 * ========================================
 * 目的：快速判斷某個項目是否為「原始就有的」
 *
 * 使用 Set 而非 Array 的原因：
 * - Set.has() 的時間複雜度是 O(1)
 * - Array.includes() 的時間複雜度是 O(n)
 *
 * 用途：
 * 1. 在 selectSelected 中判斷是否可以選取
 * 2. 在 moveToAvailable 中判斷是否可以移除
 */
const originalSelectedSet = computed(() => {
  return new Set(originalSelectedList.value.map((item) => item.value));
});

/**
 * ========================================
 * 共用選取邏輯
 * ========================================
 * 處理滑鼠點擊事件，支援多種選取模式
 *
 * @param {string} value - 當前點擊項目的 value
 * @param {MouseEvent} event - 滑鼠點擊事件（用於判斷是否按下修飾鍵）
 * @param {Ref<Array>} selectedRef - Vue ref，存放目前被選中的 value 陣列
 * @param {Array} list - 完整的項目陣列，用於計算區間索引
 *
 * 支援的選取模式：
 * 1. 單純點擊：單選（切換選取狀態）
 * 2. Ctrl/Cmd + 點擊：多選（加入或移除）
 * 3. Shift + 點擊：區間選取（從上次選取的項目到當前項目）
 * 4. Shift + Ctrl/Cmd + 點擊：區間加選（保留原有選取，再加上區間）
 */
function handleSelection(value, event, selectedRef, list) {
  // 取得目前已選中的項目
  const currentSelection = selectedRef.value;

  // ========== 模式 1：Shift + Ctrl/Cmd 同時按 ==========
  // 功能：區間加選（合併已有選取）
  // 範例：已選 [A, C]，按住 Shift+Ctrl 點擊 E → 結果 [A, C, D, E]
  if (event.shiftKey && (event.ctrlKey || event.metaKey) && currentSelection.length) {
    // 取得上一個選取的項目
    const lastSelectedValue = currentSelection[currentSelection.length - 1];

    // 找出上一個選取項目和當前點擊項目的索引
    const lastIndex = list.findIndex((item) => item.value === lastSelectedValue);
    const currentIndex = list.findIndex((item) => item.value === value);

    // 計算區間範圍（小索引到大索引）
    const [startIndex, endIndex] = [lastIndex, currentIndex].sort((a, b) => a - b);

    // 取得區間內的所有項目
    const rangeValues = list.slice(startIndex, endIndex + 1).map((item) => item.value);

    // 合併原本的選取和新的區間，使用 Set 去除重複
    selectedRef.value = Array.from(new Set([...currentSelection, ...rangeValues]));
  } else if (event.ctrlKey || event.metaKey) {
    // ========== 模式 2：只按 Ctrl/Cmd ==========
    // 功能：單筆多選（點就加，再點就移除）
    // 範例：已選 [A, C]，按住 Ctrl 點擊 B → 結果 [A, C, B]
    //       已選 [A, C]，按住 Ctrl 點擊 A → 結果 [C]
    const index = currentSelection.indexOf(value);
    if (index > -1) {
      // 已經被選中，移除它
      currentSelection.splice(index, 1);
    } else {
      // 尚未被選中，加入它
      currentSelection.push(value);
    }
    selectedRef.value = currentSelection;
  } else if (event.shiftKey && currentSelection.length) {
    // ========== 模式 3：只按 Shift ==========
    // 功能：區間選取（清空原先選取，只保留新區間）
    // 範例：已選 [A, C]，按住 Shift 點擊 E → 結果 [C, D, E]
    // 取得上一個選取的項目
    const lastSelectedValue = currentSelection[currentSelection.length - 1];

    // 找出上一個選取項目和當前點擊項目的索引
    const lastIndex = list.findIndex((item) => item.value === lastSelectedValue);
    const currentIndex = list.findIndex((item) => item.value === value);

    // 計算區間範圍
    const [startIndex, endIndex] = [lastIndex, currentIndex].sort((a, b) => a - b);

    // 只保留區間內的項目
    selectedRef.value = list.slice(startIndex, endIndex + 1).map((item) => item.value);
  } else {
    // ========== 模式 4：單純點擊 ==========
    // 功能：單選（點擊未選取的項目 → 選取它，點擊已選取的項目 → 取消選取）
    // 範例：未選 A，點擊 A → 結果 [A]
    //       已選 [A]，點擊 A → 結果 []
    const index = currentSelection.indexOf(value);
    selectedRef.value = index > -1 ? [] : [value];
  }
}

/**
 * ========================================
 * 左側清單的點擊事件處理
 * ========================================
 * 功能：處理「可用項目清單」的點擊選取
 *
 * 限制：
 * - 已授權的項目（authMark === 'Y'）不可選取
 *   （這些項目通常顯示為灰色背景）
 */
const selectAvailable = (item, event) => {
  // 點擊左側時，清空右側的選取狀態（左右選取互斥）
  selectedSelected.value = [];

  // 已授權的角色/功能不可選取（防止誤操作）
  if (item.authMark === true || item.authMark === 'Y') {
    return;
  }

  // 呼叫共用選取邏輯
  handleSelection(item.value, event, selectedAvailable, availableList.value);
};

/**
 * ========================================
 * 右側清單的點擊事件處理
 * ========================================
 * 功能：處理「已選項目清單」的點擊選取
 *
 * 保護機制（根據 allowSelectOriginal 決定）：
 * - allowSelectOriginal = true: 允許選取所有項目（包括原始項目）
 * - allowSelectOriginal = false: 不允許選取原始項目（保護機制）
 *
 * 使用情境：
 * - IAMNC1031（維護頁面）: allowSelectOriginal = true
 *   → 可以自由選取和移除所有功能
 *
 * - IAMNC2020（申請頁面）: allowSelectOriginal = false
 *   → 原始角色不可選取，防止在申請過程中誤刪
 */
const selectSelected = (item, event) => {
  // 保護機制：如果不允許選取原始項目，且該項目是原始項目，則阻止選取
  if (!props.allowSelectOriginal) {
    // 檢查該項目是否存在於原始清單中
    const isOriginalItem = originalSelectedSet.value.has(item.value);

    if (isOriginalItem) {
      // 靜默失敗：不選取，不顯示錯誤訊息
      return;
    }
  }

  // 點擊右側時，清空左側的選取狀態（左右選取互斥）
  selectedAvailable.value = [];

  // 呼叫共用選取邏輯
  handleSelection(item.value, event, selectedSelected, selectedList.value);
};

/**
 * ========================================
 * 移動按鈕：左 → 右（→ 按鈕）
 * ========================================
 * 功能：將左側選中的項目移動到右側已選清單
 *
 * 流程：
 * 1. 從 availableList 中找出所有被選中的項目
 * 2. 按照原始順序排序這些項目（保持一致性）
 * 3. 將這些項目加入 selectedList
 * 4. 從 availableList 中移除這些項目
 * 5. 清空選取狀態
 */
function moveToSelected() {
  // 將選中的 value 陣列轉為 Set（提高查找效率）
  const selectedValues = new Set(selectedAvailable.value);

  // ========== Step 1: 找出要移動的項目 ==========
  const itemsToMove = [];
  for (const item of availableList.value) {
    if (selectedValues.has(item.value)) {
      itemsToMove.push(item);
    }
  }

  // ========== Step 2: 按照原始順序排序 ==========
  // 目的：保持項目在清單中的相對順序一致
  itemsToMove.sort((a, b) => {
    const indexA = originalIndexMap.value.get(a.value) || 0;
    const indexB = originalIndexMap.value.get(b.value) || 0;
    return indexA - indexB;
  });

  // ========== Step 3: 加入到已選清單 ==========
  selectedList.value = [...selectedList.value, ...itemsToMove];

  // ========== Step 4: 從可用清單中移除 ==========
  const updatedAvailableList = [];
  for (const item of availableList.value) {
    if (!selectedValues.has(item.value)) {
      updatedAvailableList.push(item);
    }
  }
  availableList.value = updatedAvailableList;

  // ========== Step 5: 清空選取狀態 ==========
  selectedAvailable.value = [];
}

/**
 * ========================================
 * 移動按鈕：右 → 左（← 按鈕）
 * ========================================
 * 功能：將右側選中的項目移回左側可用清單
 *
 * 保護機制（根據 allowSelectOriginal 決定）：
 * - allowSelectOriginal = true: 允許移除所有選中的項目（包括原始項目）
 * - allowSelectOriginal = false: 只允許移除新增的項目，保護原始項目
 *
 * 流程：
 * 1. 從 selectedList 中找出「可以移除」的項目
 * 2. 將這些項目加回 availableList（恢復原始順序）
 * 3. 從 selectedList 中移除這些項目
 * 4. 清空選取狀態
 */
function moveToAvailable() {
  // 將選中的 value 陣列轉為 Set（提高查找效率）
  const selectedValues = new Set(selectedSelected.value);

  // ========== Step 1: 找出可以移除的項目 ==========
  const itemsToMove = [];
  for (const item of selectedList.value) {
    let canMove = false;

    if (props.allowSelectOriginal) {
      // 模式 A：允許移除所有選中的項目（IAMNC1031 使用）
      canMove = selectedValues.has(item.value);
    } else {
      // 模式 B：只允許移除「非原始項目」（IAMNC2020 使用）
      const isOriginalItem = originalSelectedSet.value.has(item.value);
      canMove = selectedValues.has(item.value) && !isOriginalItem;
    }

    if (canMove) {
      itemsToMove.push(item);
    }
  }

  // ========== Step 2: 將項目加回可用清單（恢復原始順序） ==========
  // 建立一個包含「目前可用項目」的 value 集合
  const currentAvailableValues = new Set(availableList.value.map((item) => item.value));

  // 建立一個包含「要移回的項目」的 value 集合
  const movingValues = new Set(itemsToMove.map((item) => item.value));

  // 目標：建立一個新的可用清單，包含原有項目 + 移回的項目，並保持原始順序
  const restoredAvailableList = [];

  // Step 2-1: 先按照原始順序加入「存在於 originalAvailableList 中」的項目
  for (const item of originalAvailableList.value) {
    // 如果項目目前在可用清單中，或是要被移回的項目，就加入
    if (currentAvailableValues.has(item.value) || movingValues.has(item.value)) {
      restoredAvailableList.push(item);
      movingValues.delete(item.value); // 標記為已處理
    }
  }

  // Step 2-2: 處理「不在 originalAvailableList 中」的項目
  // 這些項目可能是：
  // 1. 從 selectedList 移回，但原本就在 selectedList 中（初始化時就被過濾掉）
  // 2. 其他動態加入的項目
  // 將這些項目加到最後
  for (const item of itemsToMove) {
    if (movingValues.has(item.value)) {
      restoredAvailableList.push(item);
    }
  }

  availableList.value = restoredAvailableList;

  // ========== Step 3: 從已選清單中移除項目 ==========
  const updatedSelectedList = [];
  for (const item of selectedList.value) {
    let shouldKeep = false;

    if (props.allowSelectOriginal) {
      // 模式 A：保留「未被選中」的項目
      shouldKeep = !selectedValues.has(item.value);
    } else {
      // 模式 B：保留「原始項目」和「未被選中的項目」
      const isOriginalItem = originalSelectedSet.value.has(item.value);
      const isSelected = selectedValues.has(item.value);

      // 如果是原始項目，一定保留
      // 如果不是原始項目，但沒被選中，也保留
      shouldKeep = isOriginalItem || !isSelected;
    }

    if (shouldKeep) {
      updatedSelectedList.push(item);
    }
  }
  selectedList.value = updatedSelectedList;

  // ========== Step 4: 清空選取狀態 ==========
  selectedSelected.value = [];
}

/**
 * ========================================
 * 根據項目狀態回傳對應的 CSS class
 * ========================================
 * 功能：為項目添加視覺標記，用於區分不同狀態
 *
 * 狀態說明：
 * - is-authorized: 已授權的項目（灰色背景，#dcdcdc）
 * - is-restricted: 有存取限制的項目（粉紅色背景，#ffc0cb）
 * - not-restricted: 無限制的項目（淺綠色背景，#99ffcc）
 *
 * @param {Object} item - 項目物件
 * @returns {string|undefined} CSS class 名稱
 */
const getRoleClass = (item) => {
  // 已授權的角色/功能（通常不可再次選取）
  if (item.authMark === 'Y' || item.authMark === true) {
    return 'is-authorized';
  }

  // 有存取限制的項目
  if (item.isAccessRestricted === true) {
    return 'is-restricted';
  }

  // 無限制且未申請過的項目
  if (item.isAccessRestricted === false && item.applyMark === 'N') {
    return 'not-restricted';
  }

  // 沒有特殊狀態，不添加額外的 class
  return undefined;
};
</script>

<style scoped>
/* 容器：三欄排列 */
.dual-listbox {
  display: flex;
  width: 100%;
  user-select: none;
}

/* 左/右清單區塊共用樣式 */
.listbox {
  box-sizing: border-box;
  width: 46%;
  border: 1px solid #00848c;
  border-radius: 8px;
  overflow: hidden;
}

/* 中間按鈕區 */
.listbox-controls {
  width: 8%;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  gap: 2rem;
}

.listbox-controls .btn {
  width: 100%;
}

/* 清單本體 */
.list-group {
  margin: 0;
  padding: 0;
  list-style: none;
  height: 30vh;
  overflow-y: auto;
  scrollbar-color: #00848c transparent;
}
.list-group-item {
  padding: 0.5rem;
  padding-left: 1.2rem;
  cursor: pointer;
  border: 0;
}

/* 選中樣式 */
.selected {
  background-color: #00848c !important;
  color: #fff !important;
  border-radius: 0;
}

.listbox-title {
  color: #00848c;
  font-weight: bold;
  margin-bottom: 0.5rem;
  text-align: left;
}

.selected-label {
  color: red;
}

.is-required::before {
  content: '*';
  color: #dc3545;
  margin-right: 2px;
}

/* 權限標記樣式 */
.is-authorized {
  background-color: #dcdcdc;
}
.is-restricted {
  background-color: #ffc0cb;
}
.not-restricted {
  background-color: #99ffcc;
}
</style>
