<template>
  
  <BaseForm >
    <BaseRow :gutter="20">
      <!-- 左側 -->
      <div class="col-left">
        <label class="panel-title">可選取程式功能</label>
        <div class="role-kind">
          <label class="label-secondary">首層目錄選取</label>
          <BaseSelect
            :model-value="firstFolderValue"
            :options="props.firstFolderOptions"
            :clearable="false"
            :searchable="false"
            :disabled="controlDisabled?.cmdRoleKind"
            @update:model-value="updatefirstFolder"
          />
        </div>
      </div>

      <!-- 中間間隔 -->
      <div style="width: 8%" />

      <!-- 右側 -->
      <div class="col-right">
        <label class="panel-title selected-label">已選取程式功能</label>
      </div>

      <!-- 雙欄清單元件 -->
      <BaseCol>
        <DualListBox
          v-model:available-list="functionList"
          v-model:selected-list="selectedFunctionList"
          :init-pulse="initPulse"
          :isArrowDisabled="controlDisabled?.cmdbtnArrow"
        />
      </BaseCol>
    </BaseRow>
  </BaseForm>
</template>

<script setup>
import { ref, watch } from 'vue';
import DualListBox from '../../components/common/Panel/DualListBox.vue';

// defineProps：宣告父層傳入的參數
const props = defineProps({
  initPulse: { type: Number, default: 0 },
  controlDisabled: Object,
  formData: Object,
  firstFolderOptions: { type: Array, default: () => [] }
});

// defineEmits：宣告要發送給父層的事件
const emit = defineEmits(['update:firstFolder', 'update']);

// 避免重複處理
const lastHandlePulse = ref(0);

// 第一層目錄選取值
const firstFolderValue = ref('');

const functionList = defineModel('functionList', { default: [] });
const selectedFunctionList = defineModel('selectedFunctionList', { default: [] });

// 更新第一層目錄的方法
const updatefirstFolder = value => {
  firstFolderValue.value = value;
  emit('update:firstFolder', value);
};

// ✅ 監聽父層 formData.firstFolderId 的變化，同步更新子組件的 UI
// 當角色變更時，父層會執行 formData.firstFolderId = ''，此 watch 確保子組件的首層目錄選單會同步重設
watch(
  () => props.formData?.firstFolderId,
  newValue => {
    firstFolderValue.value = newValue || '';
  },
  { immediate: true } // 立即執行，確保初始化時也能同步
);

watch(
  () => props.initPulse,
  async now => {
    if (now === lastHandlePulse.value) {return;} // 避免重複處理
    lastHandlePulse.value = now;
    // 可以在這裡處理初始化邏輯
  }
);

// 當 selectedFunctionList 改變時，通知父組件
watch(
  () => selectedFunctionList.value,
  _list => {
    // 通過 emit 事件通知父組件，而不是直接修改 props
    // emit('update:selectedFunctionList', list)
  },
  { immediate: true }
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
  padding: 0 0.5rem;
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

/* 角色類別區塊 */
.role-kind {
  display: flex;
  align-items: center;
  margin: 0.5rem 0 1rem;
}

.label-secondary {
  margin-right: 1rem;
  color: #6c757d;
  font-weight: bold;
}

.select-role-kind {
  width: 10rem;
}

/* 角色功能對照按鈕 */
.role-mapping-btn {
  margin-top: 0.5rem;
  background-color: #00848c;
  border-color: #00848c;
  color: #fff;
  padding: 0.5rem 1rem;
  border-radius: 0.375rem;
}

.role-mapping-btn:hover,
.role-mapping-btn:focus {
  background-color: #006570;
  border-color: #006570;
}

.role-mapping-btn:active {
  background-color: #004a52;
  border-color: #004a52;
}

.role-mapping-btn:disabled {
  background-color: #ccc;
  border-color: #ccc;
  color: #666;
  cursor: not-allowed;
}

/* 下方註解 */
.note {
  margin: 1rem 0;
  color: #6c757d;
}

.label-bold {
  font-weight: bold;
}
</style>
