<template>
  <!--
    BaseSelect 通用下拉選單組件（基於 BaseDropDown 結構）
    功能：
      * 支援字串 / 數字 / 簡寫陣列 或 物件陣列 options
      * 可選搜尋 (searchable)
      * 鍵盤操作：Enter 開啟/選取、Esc 關閉、↑↓ 移動
      * 對外 v-model 綁定 (modelValue)
      * 事件：
          - update:modelValue  回傳目前值
          - change             值改變
          - open / close       下拉開合
      * 額外支援父層可傳入 prop:onChange 回呼
  -->
  <div
    ref="root"
    class="dropdown select_dropdown"
    :style="{ width: effectiveWidth }"
    @keydown.stop.prevent="onKeydown"
  >
    <!-- 按鈕（使用 BaseDropDown 相同結構） -->
    <button
      type="button"
      class="btn btn_input_select_dropdown dropdown-toggle"
      :class="{
        insideStyle: true,
        'disabled-select': disabled,
      }"
      :disabled="disabled"
      :aria-expanded="open ? 'true' : 'false'"
      :aria-controls="menuId"
      @click="toggle()"
    >
      <span v-if="selectedOption">
        <i
          v-if="selectedOption.icon"
          :class="selectedOption.icon"
          class="me-2"
        />
        {{
          selectedOption.display ??
            selectedOption.label ??
            selectedOption.text ??
            selectedOption.value
        }}
        <span
          v-if="selectedOption.badge"
          class="badge ms-2"
          :class="`bg-${selectedOption.badgeVariant ?? 'secondary'}`"
        >
          {{ selectedOption.badge }}
        </span>
      </span>
      <span
        v-else
        class="text-muted"
      >{{ placeholder }}</span>
    </button>

    <!-- 下拉選單（使用自訂選單而非 Bootstrap dropdown-menu） -->
    <div
      v-show="open"
      :id="menuId"
      class="custom-dropdown-menu"
      role="listbox"
      :aria-activedescendant="activeId"
    >
      <!-- 搜尋列（可選） -->
      <div
        v-if="searchable"
        class="search-container"
      >
        <input
          ref="searchInput"
          v-model="searchKeyword"
          type="text"
          class="form-control form-control-sm"
          placeholder="輸入關鍵字過濾…"
          @keydown.stop
        >
      </div>

      <!-- 選項 -->
      <div class="options-container">
        <div
          v-for="(option, index) in filteredOptions"
          :id="optionId(index)"
          :key="optionKey(option, index)"
          class="option-item"
          :class="{
            active: index === activeIndex,
            disabled: !!option.disabled,
            'empty-option': !option.label && !option.text && !option.value,
          }"
          role="option"
          :aria-selected="isSelected(option) ? 'true' : 'false'"
          @mousemove="activeIndex = index"
          @click="onSelect(option)"
        >
          <i
            v-if="option.icon"
            :class="option.icon"
            class="me-2"
          />
          <span class="flex-grow-1">
            <span
              v-if="option.display || option.name || option.label || option.text || option.value"
            >
              {{ option.display ?? option.name ?? option.label ?? option.text ?? option.value }}
            </span>
            <span
              v-else
              class="empty-text"
            >&nbsp;</span>
          </span>
          <span
            v-if="option.badge"
            class="badge ms-2"
            :class="`bg-${option.badgeVariant ?? 'secondary'}`"
          >
            {{ option.badge }}
          </span>
        </div>

        <!-- 無資料 -->
        <div
          v-if="filteredOptions.length === 0"
          class="no-data"
        >
          NoData
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
/**
 * BaseSelect 父層可控參數 (Props) 說明
 * ------------------------------------------------------------------
 * 必填 / 選填定義：
 *  - 必填：功能正常運作所需；若為 v-model，父層需提供對應狀態。
 *  - 選填：不提供使用預設值。
 *
 * Props 一覽：
 * 1. modelValue    (Any)    必填(雙向綁定)  選中值；支援 String | Number | Boolean | Object | null。
 * 2. options       (Array)  必填(可為空)    下拉資料來源；可為純值陣列 ["A","B"] 或物件陣列 [{ value,label?,text?,icon?,badge?,badgeVariant?,disabled? }]
 * 3. placeholder   (String) 選填            無選擇時顯示文字；預設 ''。
 * 4. disabled      (Boolean)選填            是否禁用；預設 false。
 * 5. searchable    (Boolean)選填            是否啟用關鍵字過濾；預設 false。
 * 6. idPrefix      (String) 選填            多個元件於同頁時用於組合唯一 id；預設 'csel'。
 * 7. menuWidth     (String) 選填            元件寬度 (外層 style width)；預設 'auto' (自動根據選項內容計算最佳寬度)。可設定具體值如 '200px' 來覆蓋自動計算。
 * 8. onChange      (Function)選填           回呼；(value, optionObj|null, meta:{ action:'select' })。
 *
 * Emit 事件：
 *  - update:modelValue  (value)  v-model 更新
 *  - change             (value)  與原生 select 類似的變更事件
 *  - open               ()       下拉展開
 *  - close              ()       下拉關閉
 *
 */

import { ref, computed, watch, onBeforeUnmount, watchEffect } from 'vue';

const props = defineProps({
  modelValue: [String, Number, Boolean, Object, null],
  options: { type: Array, default: () => [] },
  placeholder: { type: String, default: '' },
  disabled: { type: Boolean, default: false },
  searchable: { type: Boolean, default: false },
  idPrefix: { type: String, default: 'csel' },
  menuWidth: { type: String, default: 'auto' },
  onChange: { type: Function }
});

const emit = defineEmits(['update:modelValue', 'change', 'open', 'close']);

// 狀態引用
const root = ref(null);
const open = ref(false);
const searchKeyword = ref('');
const activeIndex = ref(-1);
const searchInput = ref(null);
const uniqueId = Math.random().toString(36).slice(2);
const menuId = `${props.idPrefix}-menu-${uniqueId}`;

const normalizedOptions = computed(() => {
  // 確保 options 是陣列
  const optionsArray = Array.isArray(props.options) ? props.options : [];
  return optionsArray.map(raw => {
    if (raw && typeof raw === 'object' && 'value' in raw) {return raw;}
    return { value: raw, label: String(raw) };
  });
});

// 監聽 options 變化
watch(
  () => props.options,
  () => {
    // Options 變化處理
  },
  { deep: true }
);

// 監聽 modelValue 變化，確保 selectedOption 正確更新
watch(
  () => props.modelValue,
  () => {
    // ModelValue 變化處理
  },
  { immediate: false }
);

const filteredOptions = computed(() => {
  if (!props.searchable || !searchKeyword.value.trim()) {return normalizedOptions.value;}
  const keyword = searchKeyword.value.toLowerCase();
  return normalizedOptions.value.filter(option => {
    const text = (option.label ?? option.text ?? option.value ?? option ?? '')
      .toString()
      .toLowerCase();
    return text.includes(keyword);
  });
});

const selectedOption = computed(() => {
  return normalizedOptions.value.find(o => o.value === props.modelValue);
});

// 計算最佳寬度 - 考慮所有選項的長度和 icon，確保下拉選單能完整顯示所有文字
const computedWidth = computed(() => {
  if (!normalizedOptions.value.length) {return '150px';}

  // 找出最長的選項文字，同時考慮所有可能顯示的文字屬性
  let maxWidth = 0;
  let hasIcon = false;

  normalizedOptions.value.forEach(option => {
    // 考慮所有可能的顯示文字屬性，選擇最長的
    const possibleTexts = [
      option.display,
      option.name,
      option.label,
      option.text,
      option.value
    ].filter(text => text != null && text !== ''); // 過濾掉空值

    // 找出這個選項中最長的文字
    possibleTexts.forEach(text => {
      const textStr = String(text);
      // 更準確的寬度計算：中文字符約 14px，英文字符約 8px
      let textWidth = 0;
      for (const char of textStr) {
        // 檢查是否為中文字符（包含中文、日文、韓文等寬字符）
        if (/[\u4e00-\u9fff\u3400-\u4dbf\u3040-\u309f\u30a0-\u30ff\uf900-\ufaff]/.test(char)) {
          textWidth += 14; // 中文字符寬度
        } else {
          textWidth += 8; // 英文字符寬度
        }
      }

      if (textWidth > maxWidth) {
        maxWidth = textWidth;
      }
    });

    // 檢查是否有 icon
    if (option.icon) {
      hasIcon = true;
    }
  });

  // 基於實際字符寬度計算 + padding(32px) + 箭頭空間(32px)
  let estimatedWidth = maxWidth + 32 + 32;

  // 如果有 icon，額外增加 icon 寬度
  if (hasIcon) {
    estimatedWidth += 32; // icon + margin space
  }

  // 增加一些額外的空間以確保文字能完整顯示
  estimatedWidth += 20; // 額外的安全邊距

  // 確保最小寬度 150px，最大寬度 500px
  estimatedWidth = Math.max(150, Math.min(300, estimatedWidth));

  return `${estimatedWidth}px`;
});

// 有效寬度：優先使用自動計算，除非用戶明確設置了非 'auto' 的寬度
const effectiveWidth = computed(() => {
  // 如果用戶明確設置了寬度且不是 'auto'，使用用戶設置的寬度
  if (props.menuWidth !== 'auto') {
    return props.menuWidth;
  }
  // 否則使用自動計算的寬度
  return computedWidth.value;
});

// 監聽寬度變化並應用到 DOM
// watch(
//   effectiveWidth,
//   (newWidth) => {
//     if (root.value) {
//       console.log('321', newWidth);
//       root.value.style.setProperty('--computed-width', newWidth);
//       root.value.classList.add('auto-width');
//     }
//   },
//   { immediate: true }
// );

watchEffect(() => {
  // 自動追蹤 root.value 和 effectiveWidth.value
  if (root.value && effectiveWidth.value) {
    requestAnimationFrame(() => {
      if (!root.value) return;
      
      root.value.style.setProperty('--computed-width', effectiveWidth.value);
      root.value.classList.add('auto-width');
    });
  }
});

// 監聽 options 變化，重新計算寬度
// watch(
//   () => props.options,
//   () => {
//     // 當選項變化時，寬度會自動重新計算（透過 computedWidth 的響應性）
//     if (root.value) {
//       requestAnimationFrame(() => {
//         const newWidth = effectiveWidth.value;
//         root.value.style.setProperty('--computed-width', newWidth);
//         root.value.classList.add('auto-width');
//       });
//     }
//   },
//   { deep: true }
// );

// 工具函數定義
function optionId(index) {
  return `${props.idPrefix}-opt-${uniqueId}-${index}`;
}

function optionKey(option, index) {
  return `${String(option.value)}-${index}`;
}

function isSelected(option) {
  return option.value === props.modelValue;
}

function safeInvokeOnChange(value, optionObj, meta) {
  if (typeof props.onChange !== 'function') {return;}
  try {
    props.onChange(value, optionObj, meta);
  } catch (err) {
    // Development 環境下的錯誤警告
    if (import.meta.env.DEV) {
      // eslint-disable-next-line no-console
      console.warn('[BaseSelect] onChange error', err);
    }
  }
}

// 控制函數
function close() {
  open.value = false;
  emit('close');
  searchKeyword.value = '';
  activeIndex.value = -1;
}

function handleClickOutside(e) {
  if (!root.value) {return;}
  if (!root.value.contains(e.target)) {
    close();
    document.removeEventListener('click', handleClickOutside, true);
  }
}

function show() {
  open.value = true;
  emit('open');
  const selectedIndex = filteredOptions.value.findIndex(o => isSelected(o));
  activeIndex.value =
    selectedIndex >= 0 ? selectedIndex : filteredOptions.value.findIndex(o => !o.disabled);
  if (props.searchable) {requestAnimationFrame(() => searchInput.value?.focus());}
  document.addEventListener('click', handleClickOutside, true);
}

function toggle() {
  if (props.disabled) {return;}
  open.value ? close() : show();
}

function onSelect(option) {
  if (option.disabled) {return;}

  emit('update:modelValue', option.value);
  emit('change', option.value);
  safeInvokeOnChange(option.value, option, { action: 'select' });
  close();
}

// 計算屬性（需要在函數定義之後）
const activeId = computed(() => (activeIndex.value >= 0 ? optionId(activeIndex.value) : null));

function onKeydown(e) {
  if (props.disabled) {return;} // 禁用狀態下不響應鍵盤事件

  if (!open.value) {
    if ((e.key === 'Enter' || e.key === ' ') && !props.disabled) {show();}
    return;
  }
  const {length} = filteredOptions.value;
  if (e.key === 'ArrowDown') {
    let next = activeIndex.value;
    do {
      next = (next + 1 + length) % length;
    } while (filteredOptions.value[next]?.disabled && next !== activeIndex.value);
    activeIndex.value = next;
  } else if (e.key === 'ArrowUp') {
    let prev = activeIndex.value;
    do {
      prev = (prev - 1 + length) % length;
    } while (filteredOptions.value[prev]?.disabled && prev !== activeIndex.value);
    activeIndex.value = prev;
  } else if (e.key === 'Enter') {
    const option = filteredOptions.value[activeIndex.value];
    if (option && !option.disabled) {onSelect(option);}
  } else if (e.key === 'Escape') {
    close();
  }
}

watch(
  () => props.modelValue,
  () => {
    if (open.value) {
      const selectedIndex = filteredOptions.value.findIndex(o => isSelected(o));
      activeIndex.value = selectedIndex;
    }
  }
);

onBeforeUnmount(() => {
  document.removeEventListener('click', handleClickOutside, true);
});
</script>

<style scoped>
/*
  BaseSelect 基於 BaseDropDown 結構，主要樣式來自 forms.scss
  這裡只定義自訂的下拉選單部分
*/

/* BaseSelect 容器智能寬度調整 */
.select_dropdown {
  min-width: 150px !important;
  width: max-content !important; /* 根據內容自適應 */
  max-width: 500px !important; /* 增加最大寬度 */
  position: relative;
  display: inline-block;
}

/* 使用 JavaScript 計算最佳寬度的容器樣式 */
.select_dropdown.auto-width {
  width: var(--computed-width, max-content) !important;
  min-width: var(--computed-width, 150px) !important;
}

/* 輸入框按鈕智能寬度調整 */
.btn_input_select_dropdown {
  min-width: 150px !important; /* 設定合理的最小寬度 */
  width: 100% !important; /* 與容器寬度同步 */
  max-width: inherit;
  white-space: nowrap !important;
  overflow: hidden !important;
  text-overflow: ellipsis !important; /* 超長文字顯示省略號 */
  padding-right: 2.5rem !important;
  position: relative !important;
  display: flex !important;
  align-items: center !important;
  justify-content: space-between !important;
  text-align: left !important;
}

/* 使用 computed width 時，按鈕與選單同寬 */
.auto-width .btn_input_select_dropdown {
  width: var(--computed-width) !important;
  min-width: var(--computed-width) !important;
}

.auto-width .custom-dropdown-menu {
  width: var(--computed-width) !important;
  min-width: var(--computed-width) !important;
  max-width: var(--computed-width) !important;
}

/* 清除 Bootstrap 默認的 dropdown-toggle 樣式 */
.btn_input_select_dropdown.dropdown-toggle::before,
.btn_input_select_dropdown.dropdown-toggle::after {
  display: none !important;
}

/* 重新定義下拉箭頭 */
.btn_input_select_dropdown::after {
  content: '▼' !important;
  position: absolute !important;
  right: 0.75rem !important;
  top: 50% !important;
  transform: translateY(-50%) !important;
  color: #6c757d !important;
  font-size: 0.75rem !important;
  pointer-events: none !important;
}

/* Disabled 狀態樣式 - 完全符合 BFormInput 的 disabled 效果 */
.select_dropdown .btn_input_select_dropdown.disabled-select,
.select_dropdown .btn_input_select_dropdown:disabled {
  background-color: #e9ecef !important;
  border-color: #ced4da !important;
  color: #6c757d !important;
  cursor: not-allowed !important;
  opacity: 1 !important; /* 確保不會有額外的透明度效果 */

  /* 移除按鈕特有的樣式，使其看起來像 form-control */
  background-image: none !important;
  text-decoration: none !important;
  pointer-events: none !important; /* 完全禁用所有交互 */
}

/* Disabled 狀態下禁用所有交互效果 */
.select_dropdown .btn_input_select_dropdown.disabled-select:hover,
.select_dropdown .btn_input_select_dropdown:disabled:hover,
.select_dropdown .btn_input_select_dropdown.disabled-select:focus,
.select_dropdown .btn_input_select_dropdown:disabled:focus,
.select_dropdown .btn_input_select_dropdown.disabled-select:active,
.select_dropdown .btn_input_select_dropdown:disabled:active {
  background-color: #e9ecef !important;
  border-color: #ced4da !important;
  color: #6c757d !important;
  box-shadow: none !important;
  transform: none !important; /* 禁用可能的 transform 效果 */
  outline: none !important;
}

/* Disabled 狀態下的箭頭樣式 */
.select_dropdown .btn_input_select_dropdown.disabled-select::after,
.select_dropdown .btn_input_select_dropdown:disabled::after {
  color: #adb5bd !important; /* 箭頭顏色更淺 */
}

/* Disabled 狀態下的文字顏色 */
.select_dropdown .btn_input_select_dropdown.disabled-select .text-muted,
.select_dropdown .btn_input_select_dropdown:disabled .text-muted,
.select_dropdown .btn_input_select_dropdown.disabled-select span.text-muted,
.select_dropdown .btn_input_select_dropdown:disabled span.text-muted {
  color: #adb5bd !important;
}

/* 確保 disabled 狀態下的文字不會有額外的樣式 */
.select_dropdown .btn_input_select_dropdown.disabled-select span,
.select_dropdown .btn_input_select_dropdown:disabled span {
  color: inherit !important;
}

/* 下拉選單 */
.custom-dropdown-menu {
  position: absolute;
  z-index: 1000;
  top: 100%;
  left: 0;
  background-color: #fff;
  border: 1px solid #00848c;
  border-top: none;
  border-radius: 0 0 0.5rem 0.5rem;
  box-shadow: 0 0 0 0.25rem #1a875424;
  max-height: 300px;
  overflow-y: auto;
  overflow-x: hidden; /* 禁用橫向捲軸 */
  box-sizing: border-box;
  min-width: 100%; /* 最小寬度與按鈕一致 */
  width: max-content; /* 根據內容自動擴展寬度 */
  max-width: 500px; /* 設定最大寬度避免過寬 */
}

/* 搜尋容器 */
.search-container {
  padding: 8px;
  border-bottom: 1px solid #e9ecef;
}

/* 選項容器 */
.options-container {
  padding: 8px 0;
}

/* 選項項目 */
.option-item {
  display: flex;
  align-items: center;
  padding: 8px 16px;
  color: #333;
  cursor: pointer;
  line-height: 25px;
  transition: background-color 0.15s ease;
  white-space: nowrap; /* 選項文字不斷行 */
  min-height: 41px; /* 確保空白選項有固定高度 */
  box-sizing: border-box;
}

/* 空白文字樣式 */
.empty-text {
  display: inline-block;
  min-height: 1.25rem; /* 確保空白文字有高度 */
  line-height: 1.25rem;
}

/* 空白選項樣式 */
.option-item.empty-option {
  min-height: 41px !important; /* 強制固定高度 */
  height: 41px !important;
}

/* 確保所有選項都有相同高度 */
.option-item .flex-grow-1 {
  min-height: 1.25rem;
  display: flex;
  align-items: center;
}

.option-item:hover {
  background-color: #f8f9fa;
}

.option-item.active {
  background-color: #00848c;
  color: #fff;
}

.option-item.disabled {
  color: #6c757d;
  pointer-events: none;
  cursor: not-allowed;
}

/* 無資料狀態 */
.no-data {
  padding: 16px;
  text-align: center;
  color: #6c757d;
  font-size: 0.875rem;
  min-height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
}

/* Badge 樣式 */
.badge {
  display: inline-block;
  padding: 0.25em 0.6em;
  font-size: 0.75em;
  font-weight: 700;
  line-height: 1;
  color: #fff;
  text-align: center;
  white-space: nowrap;
  vertical-align: baseline;
  border-radius: 0.25rem;
}

.bg-secondary {
  background-color: #6c757d !important;
}

/* 文字樣式 */
.text-muted {
  color: #6c757d !important;
}

.flex-grow-1 {
  flex-grow: 1;
}
</style>
