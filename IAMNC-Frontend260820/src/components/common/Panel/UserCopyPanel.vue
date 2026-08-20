<template>
  <BaseForm class="dialog-role-selector">
    <!-- 上方條件區 -->
    <div class="dialog-toolbar">
      <!-- <div class="toolbar-item user-search">
        <label class="panel-title">待選取人員</label>

        <BFormInput
          type="text"
          v-model="searchUsrId"
          :disabled="controlDisabled.cmdSearchUser"
          @blur="searchUserInList"
        />

        <BButton
          type="button"
          @click="searchUserInList"
          :disabled="controlDisabled.cmdBtnSearchUser"
        >
          尋找
        </BButton>
      </div> -->

      <div class="toolbar-item">
        <label class="label-secondary">組織單位選擇</label>

        <BaseSelect
          :model-value="formData?.selOuID"
          :options="ouList"
          :clearable="false"
          :searchable="true"
          :disabled="controlDisabled.cmdCopySourceOuList"
          @update:model-value="handleRoleKindChange"
        />
      </div>

      <!-- 新增：table 篩選 -->
      <div class="toolbar-item table-filter">
        <label class="label-secondary">清單篩選</label>

        <BFormInput
          type="text"
          v-model="tableFilterKeyword"
          placeholder="請輸入工號或姓名"
          :disabled="controlDisabled.cmdSearchUser"
        />
      </div>
    </div>

    <!-- 標題列 -->
    <div class="dual-list-header">
      <div class="panel-title">待選取人員</div>
      <div></div>
      <div class="panel-title selected-label is-required">已選取人員</div>
    </div>

    <!-- 雙欄清單 -->
    <div class="dialog-list-area">
      <DualListBox
        v-model:available-list="roleList"
        v-model:selected-list="selectedRoleList"
        :init-pulse="initPulse"
        :isArrowDisabled="controlDisabled.cmdbtnArrow"
        :allowSelectOriginal="allowSelectOriginal"
        :filter-keyword="tableFilterKeyword"
      />
    </div>
  </BaseForm>
</template>

<script setup>
import { ref, watch } from 'vue';
import DualListBox from './DualListBox.vue';

const props = defineProps({
  initPulse: { type: Number, default: 0 },
  controlDisabled: { type: Object, default: () => ({}) },
  formData: { type: Object, default: () => ({}) },
  ouList: { type: Array, default: () => [] },
  showQueryRoleFunModal: { type: Function, default: () => {} },
  onRoleKindChange: { type: Function, default: () => {} },
  // 是否允許選取和移除原始已選項目
  // true: 自由操作
  // false: 保護原始已選項目不被移除
  allowSelectOriginal: { type: Boolean, default: true }
});

// 避免重複處理
const lastHandlePulse = ref(0);

const roleList = defineModel('roleList', { type: Array, default: [] });
const selectedRoleList = defineModel('selectedRoleList', { type: Array, default: [] });

// 待選取人員
// const searchUsrId = ref('');
const tableFilterKeyword = ref('');
// const tmpOrgUserList = ref([]);
// const searchUserInList = () => {
//   // 暫存 當前原始的單位人員列表
//   if (tmpOrgUserList.value.length === 0) {
//     tmpOrgUserList.value = [...roleList.value];
//   }

//   if (searchUsrId.value === '' && tmpOrgUserList.value.length > 0) {
//     if (selectedRoleList.value.length > 0) {
//       selectedRoleList.value.forEach((i) => {
//         const idx = tmpOrgUserList.value.findIndex((e) => e.value === i.value);
//         if (idx > -1) {
//           tmpOrgUserList.value.splice(idx, 1);
//         }
//       });
//     }
//     roleList.value.length = 0;
//     roleList.value = [...tmpOrgUserList.value];
//     //  清除暫存的單位人員列表
//     tmpOrgUserList.value.length = 0;
//   } else {
//     roleList.value = roleList.value.filter((e) => e.value === searchUsrId.value);
//   }
// };

// 暴露方法給父組件調用
const clearSearchInput = () => {
  tableFilterKeyword.value = '';
};

// 使用 defineExpose 暴露方法
defineExpose({
  clearSearchInput
});

// 處理角色類別變更
const handleRoleKindChange = (value) => {
  // ✅ FIXED: 只呼叫父組件的處理函數，讓父組件自行處理更新
  // 避免手動 emit，依賴 v-model 自動處理雙向綁定
  if (props.onRoleKindChange) {
    props.onRoleKindChange(value);
  }
};

// 只監聽 initPulse 變化，不觸發其他響應式更新，避免循環
watch(
  () => props.initPulse,
  async (newPulse, oldPulse) => {
    // 確保只在 initPulse 真正變化時處理，避免重複觸發
    if (newPulse === lastHandlePulse.value || newPulse === oldPulse) {
      return;
    }

    lastHandlePulse.value = newPulse;

    // initPulse 觸發時的處理邏輯
    // 1. 通知 DualListBox 重新初始化
    // 2. 重置角色選擇狀態
    // 3. 重新載入角色清單

    // 由於 initPulse 是透過 props 傳遞給 DualListBox，
    // DualListBox 會自動接收到變化並執行相應邏輯
    // 這裡不需要額外的響應式操作，避免循環更新
  },
  {
    flush: 'post' // 在 DOM 更新後執行，更安全
  }
);

// watch(
//   () => props.initPulse,
//   async now => {
//     if (now === lastHandlePulse.value) {return;} // 避免重複處理
//     lastHandlePulse.value = now;
//   }
// );

// // 當 selectedRoleList 改變時，同步更新 formData.selectedRoleList
// watch(
//   () => selectedRoleList,
//   list => {
//     if (Array.isArray(list)) {props.formData.selectedRoleList = list.map(r => r.value);}
//   },
//   { immediate: true }
// );
</script>

<style scoped>
/* 區塊標題樣式 */
.dialog-role-selector {
  width: 100%;
  max-width: 100%;
  overflow: hidden;
}

.dialog-toolbar {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 0.75rem;
  align-items: end;
  margin-bottom: 1rem;
}

.toolbar-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  min-width: 0;
}

.toolbar-item label {
  white-space: nowrap;
}

.toolbar-item :deep(input),
.toolbar-item :deep(.form-control) {
  min-width: 0;
}

.table-filter {
  display: grid;
  grid-template-columns: auto 1fr;
}

.list-header {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 3rem;
  margin-bottom: 0.5rem;
  padding: 0 0.5rem;
}

.dialog-list-area {
  width: 100%;
  max-width: 100%;
  overflow: hidden;
}

.label-secondary {
  color: #6c757d;
  font-weight: bold;
}

.dual-list-header {
  display: grid;
  grid-template-columns: 1fr 4rem 1fr;
  gap: 13.8rem;
  margin-bottom: 0.5rem;
  padding: 0 0.25rem;
}

.panel-title {
  color: #00848c;
  font-weight: bold;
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

label.is-required::before {
  content: '*';
  color: #dc3545;
  margin-right: 2px;
}
</style>
