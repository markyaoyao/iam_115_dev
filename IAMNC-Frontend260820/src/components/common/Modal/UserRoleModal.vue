<template>
  <BModal
    v-model:visible="localVisible"
    :title="title"
    size="lg"
    :backdrop="'static'"
    :keyboard="false"
    @hidden="closeModal"
  >
    <div class="pe-5">
      <BaseForm>
        <BaseRow>
          <BaseCol class="px-3 h-550">
            <table class="table table-bordered align-middle">
              <thead class="sticky-header">
                <tr>
                  <th v-for="column in tableColumns" :key="column.key" :style="column.style">
                    {{ column.title }}
                  </th>
                </tr>
              </thead>
              <tbody v-if="userRoleList.length > 0">
                <tr v-for="userRole in userRoleList" :key="userRole.label">
                  <td style="text-align: center">{{ userRole.value }}</td>
                  <td style="text-align: center">{{ userRole.label }}</td>
                </tr>
              </tbody>
              <tbody v-else>
                <tr>
                  <td :colspan="tableColumns.length" style="text-align: center">查無資料</td>
                </tr>
              </tbody>
            </table>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 底部操作列 -->
    <template #footer>
      <div class="w-100 d-flex justify-content-center gap-2">
        <BButton variant="outline-success" @click="onClose"> 關閉 </BButton>
      </div>
    </template>
  </BModal>
</template>

<script setup>
import { ref, watch, computed } from 'vue';
import BaseRow from '../Row/BaseRow.vue';
import BaseForm from '../Form/BaseForm.vue';
import BaseCol from '../Row/BaseCol.vue';
import { iamnc1050 } from '../../../api/modules/request';

const props = defineProps({
  visible: { type: Boolean, default: false },
  userId: String,
  branchCode: String,
  title: String
});

// localVisible: 由 props.visible 同步，控制 BModal 顯示
// 初次開啟初始化表單並快照，後續開啟恢復初始快照
const localVisible = ref(props.visible);

// 使用者角色清單
const userRoleList = ref([]);

// ===========================
// 權限對照表（使用 Map）
// ===========================
const PERMISSION_MAP = new Map([
  ['Clear', '清除'],
  ['Update', '更正'],
  ['Delete', '刪除'],
  ['Query', '查詢'],
  ['Add', '新增/送出'],
  ['Cancel', '取消'],
  ['Confirm', '確認'],
  ['Import', '匯入'],
  ['Approve', '同意'],
  ['Reject', '不同意'],
  ['Change', '資料維護'],
  ['Copy', '資料複製'],
  ['Back', '回前畫面'],
  ['Refresh', '重新整理'],
  ['RoleImport', '權責匯入'],
  ['PowerImport', 'PowerImport']
]);

// ===========================
// 權限轉換函式
// ===========================
// const translatePermission = (permissionId) => {
//   return PERMISSION_MAP.get(permissionId) || permissionId;  // ⚡ O(1) 查找
// };

// ===========================
// 批次轉換權限陣列
// ===========================
// const translatePermissions = (permissions) => {
//   return permissions.map(p => translatePermission(p));
// };

// const translatedUserRoleList = computed(() => {
//   return userRoleList.value.map(role => ({
//     ...role,
//     meta: {
//       ...role.meta,
//       // ⚡ 只在顯示時轉換，不修改原始資料
//       permissionsInfo: translatePermissions(role.meta.permissionsInfo || [])
//     }
//   }));
// });

const emit = defineEmits(['update:visible', 'close', 'modal-init', 'save']);

// 表格欄位定義
const tableColumns = [
  {
    key: 'sysCode',
    title: '應用系統',
    style: { width: '50%', textAlign: 'center' }
  },
  {
    key: 'roleCode',
    title: '角色代號',
    style: { width: '50%', textAlign: 'center' }
  }
];

// ----- 取得使用者的角色 -----
const getUserRole = async () => {
  const queryParams = {
    busCode: '',
    userId: props.userId,
    branchCode: props.branchCode
  };

  try {
    const response = await iamnc1050.getUserRoleInfo(queryParams);
    userRoleList.value = response.data;
  } catch (err) {
    console.warn('取得使用者角色資料失敗', err);
  }
};

// ---------------- 關閉流程 ----------------
// closeModal: 隱藏 Modal, 清空子元件實例, emit close
function closeModal() {
  localVisible.value = false;
  emit('close');
}

const onClose = () => {
  closeModal();
};

// 依據父層數值更新跳窗顯示狀態
watch(
  () => props.visible,
  (newVal) => {
    localVisible.value = newVal;
    if (newVal) {
      getUserRole();
    }
  }
);

// 更新父層數值
watch(localVisible, (newVal) => {
  emit('update:visible', newVal);
});
</script>

<style lang="scss" scoped>
.h-550 {
  height: 550px;
  overflow-y: auto;
}

table {
  border-collapse: separate;
  border-spacing: 0;
  border-left: 1px solid #dee2e6;
  border-top: 1px solid #dee2e6;
}

tr td {
  box-shadow: inset 0px -1px #dee2e6;
}

.sticky-header {
  position: sticky;
  top: 0;
  left: 0;
}
</style>
