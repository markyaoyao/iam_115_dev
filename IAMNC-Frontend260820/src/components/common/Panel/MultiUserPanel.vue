<template>
  <div class="fieldset-legend">同單位申請者</div>
  <BaseForm>
    <BaseRow :gutter="20">
      <!-- 左側：待選取人員 -->
      <div class="col-left ps-2 text-start">
        <label class="panel-title">待選取人員</label>
      </div>

      <!-- 中間間隔 -->
      <div class="col-spacer" />

      <!-- 右側：已選取使用者 -->
      <div class="col-right">
        <label class="panel-title selected-label">已選取使用者</label>
      </div>

      <!-- 雙欄清單元件 -->
      <BaseCol :span="24">
        <DualListBox
          v-model:available-list="availableList"
          v-model:selected-list="selectedList"
          :init-pulse="initPulse"
          :isArrowDisabled="controlDisabled.cmdbtnArrow"
          :allowSelectOriginal="allowSelectOriginal"
        />
      </BaseCol>
      <!-- 使用說明 -->
      <div class="instruction-list my-4 text-start">
        <ol>
          <li>
            依上方「使用者」欄位資料，作為下方權限顯示參考對象， 且不可自「已選取使用者」移除。
          </li>
          <li>本欄僅顯示同單位人員清單。</li>
        </ol>
      </div>
    </BaseRow>
  </BaseForm>
</template>

<script setup>
import { ref, watch } from 'vue';
import DualListBox from './DualListBox.vue';

const props = defineProps({
  initPulse: { type: Number, default: 0 },
  controlDisabled: { type: Object, default: () => ({}) },
  formData: { type: Object, default: () => ({}) },
  // 是否允許選取和移除原始已選項目
  // true: 新增權限申請時，允許自由操作
  // false: 移除權限申請時，保護原始角色不被移除
  allowSelectOriginal: { type: Boolean, default: true }
});

// 避免重複處理 initPulse
const lastHandlePulse = ref(0);

const availableList = defineModel('availableList', { type: Array, default: [] });
const selectedList = defineModel('selectedList', { type: Array, default: [] });
// 同步 formData
// 當 selectedList 改變時，同步更新 formData.selectedUserList
watch(
  selectedList,
  (list) => {
    props.formData.selectedUserList = list.map((u) => u.value);
  },
  { immediate: true }
);

// initPulse 觸發時的處理邏輯
// 這個脈衝通常用於：
// 1. 通知 DualListBox 重新初始化
// 2. 重置角色選擇狀態
// 3. 重新載入角色清單
watch(
  () => props.initPulse,
  async (newPulse, oldPulse) => {
    // 確保只在 initPulse 真正變化時處理，避免重複觸發
    if (newPulse === lastHandlePulse.value || newPulse === oldPulse) {
      return;
    }
    lastHandlePulse.value = newPulse;
  },
  {
    flush: 'post' // 在 DOM 更新後執行
  }
);
</script>

<style scoped>
/* 區塊標題樣式 */
.fieldset-legend {
  position: absolute;
  top: -12px;
  left: 15px;
  background-color: #fafafa;
  padding: 0 10px;
  font-weight: bold;
  font-size: 16px;
  color: #00848c;
  border-radius: 4px;
}

/* 左右兩欄共用 */
.col-left,
.col-right {
  width: 46%;
  padding: 0 0.5rem 0.5rem;
}

/* 中間間隔欄 */
.col-spacer {
  width: 8%;
}

/* 欄位標題 */
.panel-title {
  color: #00848c;
  font-weight: bold;
}

/* 已選取角色標題 (紅色) */
.selected-label {
  color: red;
}

/* 使用說明 */
.instruction-list ol {
  margin: 0;
  padding-left: 1.2rem;
  color: #6c757d;
}

.instruction-list li + li {
  margin-top: 0.5rem;
}
</style>
