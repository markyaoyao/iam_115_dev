<template>
  <div class="role-apply-panel">
    <div class="fieldset-legend"></div>

    <BaseForm>
      <BaseRow :gutter="24">
        <BaseCol :span="24">
          <div class="role-toolbar">
            <div class="role-filter">
              <label class="label-secondary">角色類別</label>

              <BaseSelect
                :model-value="formData?.roleKind"
                :options="props.roleKindList"
                :clearable="true"
                :searchable="true"
                :disabled="controlDisabled?.cmdRoleKind"
                :menuWidth="'16rem'"
                class="role-kind-select"
                @update:model-value="handleRoleKindChange"
              />
            </div>
            <div class="role-search">
              <label class="label-secondary">角色關鍵字</label>

              <BFormInput
                v-model="roleKeyword"
                class="role-search-input"
                placeholder="輸入角色代碼或名稱"
                @input="filterAvailableRoles"
                @keyup.enter="filterAvailableRoles"
              />

              <BButton
                variant="outline-secondary"
                :disabled="!roleKeyword"
                @click="clearRoleKeyword"
              >
                清除
              </BButton>
            </div>

            <BButton
              value="RoleFunMapping"
              class="role-mapping-btn"
              :disabled="controlDisabled.cmdRoleFunMapping"
              @click="showQueryRoleFunModal"
            >
              角色與功能權利對照
            </BButton>
          </div>
        </BaseCol>

        <BaseCol :span="24">
          <div class="role-list-title-row">
            <label class="panel-title">可選取角色</label>
            <label class="panel-title selected-label">已選取角色</label>
          </div>

          <DualListBox
            v-model:available-list="roleList"
            v-model:selected-list="selectedRoleList"
            :init-pulse="initPulse"
            :isArrowDisabled="controlDisabled.cmdbtnArrow"
            :allowSelectOriginal="allowSelectOriginal"
          />
        </BaseCol>

        <BaseCol :span="24">
          <div class="note">
            <span class="label-bold">註1：*</span>
            <span> 表示該角色含有可處理機敏性資料功能，請留意授權範圍，降低資料外洩可能性! </span>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue';
import DualListBox from './DualListBox.vue';

const roleKeyword = ref('');
const originalRoleList = ref([]);

const filterAvailableRoles = () => {
  const keyword = roleKeyword.value.trim().toLowerCase();

  if (!keyword) {
    roleList.value = [...originalRoleList.value];
    return;
  }

  roleList.value = originalRoleList.value.filter((role) => {
    const text = `${role.value || ''} ${role.label || ''}`.toLowerCase();
    return text.includes(keyword);
  });
};

const clearRoleKeyword = () => {
  roleKeyword.value = '';
  roleList.value = [...originalRoleList.value];
};

// defineProps：宣告父層傳入的參數
const props = defineProps({
  initPulse: { type: Number, default: 0 },
  controlDisabled: { type: Object, default: () => ({}) },
  formData: { type: Object, default: () => ({}) },
  roleKindList: { type: Array, default: () => [] },
  showQueryRoleFunModal: { type: Function, default: () => {} },
  onRoleKindChange: { type: Function, default: () => {} },
  // 是否允許選取和移除原始已選項目
  // true: 新增權限申請時，允許自由操作
  // false: 移除權限申請時，保護原始角色不被移除
  allowSelectOriginal: { type: Boolean, default: true }
});

// 避免重複處理 initPulse
const lastHandlePulse = ref(0);

const roleList = defineModel('roleList', { type: Array, default: [] });
const selectedRoleList = defineModel('selectedRoleList', { type: Array, default: [] });

// ✅ FIXED: 移除所有 emit，避免與 v-model 雙向綁定衝突
// 原本的 emit('update:selectedRoleList') 造成響應式循環：
// 父組件 selectedRoleList 變化 → 子組件 watch → emit → 父組件再次更新 → 無限循環

// 處理角色類別變更
const handleRoleKindChange = (value) => {
  roleKeyword.value = '';
  originalRoleList.value = [];

  if (props.onRoleKindChange) {
    props.onRoleKindChange(value);
  }
};

// ✅ RESTORED: 恢復 initPulse watch，但用更安全的方式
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
    // 這個脈衝通常用於：
    // 1. 通知 DualListBox 重新初始化
    // 2. 重置角色選擇狀態
    // 3. 重新載入角色清單

    // 由於 initPulse 是透過 props 傳遞給 DualListBox，
    // DualListBox 會自動接收到變化並執行相應邏輯
    // 這裡不需要額外的響應式操作，避免循環更新
  },
  {
    // 移除 immediate: true，避免初始化時觸發
    flush: 'post' // 在 DOM 更新後執行，更安全
  }
);

watch(
  roleList,
  (newList) => {
    if (!roleKeyword.value) {
      originalRoleList.value = [...newList];
    }
  },
  { deep: true }
);
</script>

<style scoped>
.role-apply-panel {
  position: relative;
  padding: 1.5rem 1rem 1rem;
}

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

.role-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1.5rem;
  margin-bottom: 1rem;
  padding: 0.75rem 1rem;
  border: 1px solid #d9eeee;
  border-radius: 0.5rem;
  background-color: #f8fcfc;
}

.role-filter {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.role-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  margin-bottom: 1rem;
  padding: 0.75rem 1rem;
  border: 1px solid #d9eeee;
  border-radius: 0.5rem;
  background-color: #f8fcfc;
  flex-wrap: wrap;
}

.role-search {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.role-search-input {
  width: 16rem;
}

.label-secondary {
  color: #6c757d;
  font-weight: bold;
  white-space: nowrap;
}

.role-kind-select {
  width: 16rem;
}

.role-list-title-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 7.2rem;
  margin: 0.5rem 0 0.75rem;
  padding: 0 1rem;
}

.panel-title {
  color: #00848c;
  font-weight: bold;
}

.selected-label {
  color: red;
}

.role-mapping-btn {
  background-color: #00848c;
  border-color: #00848c;
  color: #fff;
  padding: 0.45rem 1rem;
  border-radius: 0.375rem;
  white-space: nowrap;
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

.note {
  margin-top: 1rem;
  color: #6c757d;
}

.label-bold {
  font-weight: bold;
}
</style>
