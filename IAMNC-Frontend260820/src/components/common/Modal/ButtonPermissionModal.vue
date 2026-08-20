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
                    <div class="d-flex flex-row justify-content-center">
                      <BFormCheckbox
                        :checked="isAllChecked && buttonPermissionInfo.length > 0"
                        :indeterminate="isIndeterminate"
                        :disabled="buttonPermissionInfo.length === 0"
                        v-show="column.key === 'select'"
                        @change="handleSelectAllApps"
                      />
                      {{ column.title }}
                    </div>
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="permission in buttonPermissionInfo" :key="permission.permissionsId">
                  <td style="text-align: center">
                    <BFormCheckbox
                      :disabled="permission.disabled"
                      :id="permission.permissionsId"
                      v-model="permission.isChecked"
                    />
                  </td>
                  <td style="text-align: center">
                    {{ permission.permissionsName }}
                  </td>
                  <td style="text-align: center">
                    {{ permission.permissionsId }}
                  </td>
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
        <BButton variant="outline-success" @click="onSave"> 確定 </BButton>
        <BButton variant="outline-success" @click="onClear"> 清除 </BButton>
        <BButton variant="outline-success" @click="onClose"> 取消 </BButton>
      </div>
    </template>
  </BModal>
</template>

<script setup>
import { ref, watch, computed } from 'vue';
import BaseRow from '../Row/BaseRow.vue';
import BaseForm from '../Form/BaseForm.vue';
import BaseCol from '../Row/BaseCol.vue';

const props = defineProps({
  visible: { type: Boolean, default: false },
  title: String,
  buttonRoles: String
});

// 按鈕權限陣列
const buttonPermissionInfo = ref([
  { isChecked: false, disabled: false, permissionsId: 'Clear', permissionsName: '清除' },
  { isChecked: false, disabled: false, permissionsId: 'Update', permissionsName: '更正' },
  { isChecked: false, disabled: false, permissionsId: 'Delete', permissionsName: '刪除' },
  { isChecked: false, disabled: false, permissionsId: 'Query', permissionsName: '查詢' },
  { isChecked: false, disabled: false, permissionsId: 'Add', permissionsName: '新增/送出' },
  { isChecked: false, disabled: false, permissionsId: 'Cancel', permissionsName: '取消' },
  { isChecked: false, disabled: false, permissionsId: 'Confirm', permissionsName: '確認' },
  { isChecked: false, disabled: false, permissionsId: 'Import', permissionsName: '匯入' },
  { isChecked: false, disabled: false, permissionsId: 'Approve', permissionsName: '同意' },
  { isChecked: false, disabled: false, permissionsId: 'Reject', permissionsName: '不同意' },
  { isChecked: false, disabled: false, permissionsId: 'Change', permissionsName: '資料維護' },
  { isChecked: false, disabled: false, permissionsId: 'Copy', permissionsName: '資料複製' },
  { isChecked: false, disabled: false, permissionsId: 'Back', permissionsName: '回前畫面' },
  { isChecked: false, disabled: false, permissionsId: 'Refresh', permissionsName: '重新整理' },
  {
    isChecked: false,
    disabled: false,
    permissionsId: 'RoleImport',
    permissionsName: '權責匯入'
  },
  {
    isChecked: false,
    disabled: false,
    permissionsId: 'PowerImport',
    permissionsName: 'PowerImport'
  }
  // {
  //   isChecked: false,
  //   disabled: false,
  //   permissionsId: 'DropA',
  //   permissionsName: 'DropA'
  // },
  // {
  //   isChecked: false,
  //   disabled: false,
  //   permissionsId: 'DropB',
  //   permissionsName: 'DropB'
  // }
]);

// localVisible: 由 props.visible 同步，控制 BModal 顯示
// 初次開啟初始化表單並快照，後續開啟恢復初始快照
const localVisible = ref(props.visible);

const emit = defineEmits(['update:visible', 'close', 'modal-init', 'save']);

// 表格欄位定義
const tableColumns = [
  {
    key: 'select',
    title: '選取',
    style: { width: '10%', textAlign: 'center' }
  },
  {
    key: 'permissionCH',
    title: '中文',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'permissionEN',
    title: '英文',
    style: { width: '20%', textAlign: 'center' }
  }
];

// ----- 寫入使用者所擁有的權限 -----
const getUsersPermissions = () => {
  const rolesArr = props.buttonRoles.split(' | ');

  buttonPermissionInfo.value.map((permission) => {
    if (rolesArr.includes(permission.permissionsId)) {
      permission.isChecked = true;
    }
  });
};

// 全選狀態
const isAllChecked = computed(() => {
  return buttonPermissionInfo.value.every((p) => p.isChecked === true);
});

// 半選狀態(至少有選一個但非全選)
const isIndeterminate = computed(() => {
  return buttonPermissionInfo.value.some((p) => p.isChecked === true) && !isAllChecked.value;
});

// 全選 & 取消全選
const handleSelectAllApps = () => {
  if (isAllChecked.value) {
    // ✅ 取消全選
    buttonPermissionInfo.value.forEach((p) => {
      p.isChecked = false;
    });
  } else {
    // ✅ 全選
    buttonPermissionInfo.value.forEach((p) => {
      p.isChecked = true;
    });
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

const onSave = () => {
  // 整理更新後的字串，並傳回父層顯示
  const updateENString = buttonPermissionInfo.value
    .filter((p) => p.isChecked)
    .map((p) => p.permissionsId)
    .join(' | ');

  const updateCHString = buttonPermissionInfo.value
    .filter((p) => p.isChecked)
    .map((p) => p.permissionsName)
    .join(' | ');

  emit('save', updateENString, updateCHString);

  closeModal();
};

const onClear = () => {
  // 清除已勾選項目
  buttonPermissionInfo.value.forEach((permission) => {
    permission.isChecked = false;
  });
};

// 依據父層數值更新跳窗顯示狀態
watch(
  () => props.visible,
  (newVal) => {
    onClear();
    localVisible.value = newVal;
    getUsersPermissions();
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
  overflow-y: scroll;
}

.sticky-header {
  position: sticky;
  top: 0;
  left: 0;
}
</style>
