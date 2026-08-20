<template>
  <BModal v-model="isVisible" title="角色申請" size="xl" no-footer>
    <BaseForm>
      <BaseRow :gutter="24">
        <BaseCol :span="24">
          <div class="form-pair inline-flex-group">
            <label class="pair-label">角色代號/名稱</label>
            <!--  @input="filterAvailableRoles"
              @keyup.enter="filterAvailableRoles"
              v-model="roleKeyword" -->
            <BFormInput placeholder="輸入角色代號/名稱" />
            <!-- :disabled="!roleKeyword" @click="clearRoleKeyword" -->
            <BButton variant="outline-secondary"> 清除 </BButton>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>

    <!-- 
    :total-count="filteredOptionsCount"
    :page-index="currentPage"
    :page-size="pageSize"
    :is-loading="false"
    :on-refresh="noop"
    :on-page-change="goToPage" 
    :default-button-group="false"
    -->
    <DisplayTable
      :total-count="roleList.length"
      :page-index="currentPage"
      :page-size="pageSize"
      :on-page-change="handlePageChange"
      :items="displayList"
      :defaultButtonGroup="false"
    >
      <template #table-header>
        <th class="text-center" v-for="field in tableColumns" :style="field.style" :key="field.key">
          <!--  :checked=""
            :indeterminate=""
            :disabled=""
            v-show="field.key === 'checkbox'"
            @change="" -->
          <input type="checkbox" v-show="field.key === 'checkbox'" />
          {{ field.label }}
        </th>
      </template>

      <template #table-row="{ item }">
        <tr class="user-row" style="cursor: pointer" :key="item.userId">
          <td>
            <!-- :checked="item.isAgreeChecked"  @change="handleAgreeSelect(item.applyNo)" -->
            <input type="checkbox" />
          </td>
          <td>{{ item.roleKind }}</td>
          <td>{{ item.value }}</td>
          <td>{{ item.orgId || '' }}</td>
        </tr>
      </template>

      <template #custom-button>
        <div class="d-flex justify-content-center gap-2 mt-3">
          <!-- @click="confirm" :disabled="selected === null" -->
          <BButton variant="outline-success"> 確定 </BButton>
          <!--  @click="show = false" -->
          <BButton variant="outline-success" @click="isVisible = false">取消</BButton>
        </div>
      </template>
    </DisplayTable>
  </BModal>
</template>

<script setup>
import { ref, watch, computed } from 'vue';
// import DisplayTable from '@/components/common/Table/DisplayTable.vue';

// 內部狀態
const isVisible = ref(false);
const tableList = ref([]);
const currentPage = ref(1); // 當前頁碼
const pageSize = ref(10); // 每頁顯示筆數（固定 10 筆）
// const totalCount = ref(0); // 總筆數

const tableColumns = [
  { key: 'checkbox', label: '全選', style: { width: '30px' } },
  { key: 'userId', label: '角色代號' },
  { key: 'userName', label: '角色名稱' },
  { key: 'orgId', label: '科別', style: { width: '150px' } }
];

const handlePageChange = (page) => {
  currentPage.value = page;
};

const displayList = computed(() => {
  const startIndex = (currentPage.value - 1) * pageSize.value;
  return tableList.value.slice(startIndex, startIndex + pageSize.value);
});

// const filterAvailableRoles = () => {
//   const keyword = roleKeyword.value.trim().toLowerCase();

//   if (!keyword) {
//     roleList.value = [...originalRoleList.value];
//     return;
//   }

//   roleList.value = originalRoleList.value.filter((role) => {
//     const text = `${role.value || ''} ${role.label || ''}`.toLowerCase();
//     return text.includes(keyword);
//   });
// };

// const clearRoleKeyword = () => {
//   roleKeyword.value = '';
//   roleList.value = [...originalRoleList.value];
// };

// Emits
const emit = defineEmits(['update:visible']);

// defineProps：宣告父層傳入的參數
const props = defineProps({
  visible: {
    type: Boolean,
    default: false
  },
  roleList: {
    type: Array,
    default: () => []
  }
});

// 避免重複處理 initPulse
// const lastHandlePulse = ref(0);

// const roleList = defineModel('roleList', { type: Array, default: [] });
// const selectedRoleList = defineModel('selectedRoleList', { type: Array, default: [] });

// ✅ FIXED: 移除所有 emit，避免與 v-model 雙向綁定衝突
// 原本的 emit('update:selectedRoleList') 造成響應式循環：
// 父組件 selectedRoleList 變化 → 子組件 watch → emit → 父組件再次更新 → 無限循環

// 處理角色類別變更
// const handleRoleKindChange = (value) => {
//   roleKeyword.value = '';
//   originalRoleList.value = [];

//   if (props.onRoleKindChange) {
//     props.onRoleKindChange(value);
//   }
// };

// ✅ RESTORED: 恢復 initPulse watch，但用更安全的方式
// 只監聽 initPulse 變化，不觸發其他響應式更新，避免循環
// watch(
//   () => props.initPulse,
//   async (newPulse, oldPulse) => {
//     // 確保只在 initPulse 真正變化時處理，避免重複觸發
//     if (newPulse === lastHandlePulse.value || newPulse === oldPulse) {
//       return;
//     }

//     lastHandlePulse.value = newPulse;

//     // initPulse 觸發時的處理邏輯
//     // 這個脈衝通常用於：
//     // 1. 通知 DualListBox 重新初始化
//     // 2. 重置角色選擇狀態
//     // 3. 重新載入角色清單

//     // 由於 initPulse 是透過 props 傳遞給 DualListBox，
//     // DualListBox 會自動接收到變化並執行相應邏輯
//     // 這裡不需要額外的響應式操作，避免循環更新
//   },
//   {
//     // 移除 immediate: true，避免初始化時觸發
//     flush: 'post' // 在 DOM 更新後執行，更安全
//   }
// );

// watch(
//   roleList,
//   (newList) => {
//     if (!roleKeyword.value) {
//       originalRoleList.value = [...newList];
//     }
//   },
//   { deep: true }
// );

// 監聽 visible prop 的變化
watch(
  () => props.visible,
  (newVal) => {
    isVisible.value = newVal;
  }
);

watch(
  () => props.roleList,
  (newList) => {
    tableList.value = [...newList];
  }
);

// 監聽 isVisible 的變化，同步到父組件
watch(isVisible, (newVal) => {
  emit('update:visible', newVal);
});
</script>

<style scoped></style>
