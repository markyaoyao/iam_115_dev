<template>
  <BModal
    v-model="isVisible"
    title="角色對應人員清單"
    size="xl"
    :hide-footer="false"
    @hidden="onCancel"
  >
    <!-- 角色資訊 -->
    <div class="role-info mb-3">
      <table class="table table-sm table-borderless mb-2">
        <tbody>
          <tr>
            <td class="info-label">
              系統:
            </td>
            <td class="info-value">
              {{ apId }}{{ apId ? ' - ' + apName : '' }}
            </td>
          </tr>
          <tr>
            <td class="info-label">
              角色:
            </td>
            <td class="info-value">
              {{ roleId }}&nbsp;&nbsp;&nbsp;&nbsp;{{ roleName }}
            </td>
            <td
              v-if="divisionName"
              class="info-label text-end"
            >
              分區別:
            </td>
            <td
              v-if="divisionName"
              class="info-value"
            >
              {{ divisionName }}
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Loading 狀態 -->
    <div
      v-if="loading"
      class="text-center py-5"
    >
      <div
        class="spinner-border text-primary"
        role="status"
      >
        <span class="visually-hidden">載入中...</span>
      </div>
      <p class="mt-2">
        載入使用者資料中...
      </p>
    </div>

    <!-- 使用者清單 -->
    <div
      v-else-if="!loading && usersList.length > 0"
      class="users-table-container"
    >
      <table class="table table-bordered table-striped">
        <thead>
          <tr>
            <th style="width: 5rem; text-align: center">
              序號
            </th>
            <th style="width: 10rem; text-align: center">
              組室別
            </th>
            <th style="width: 10rem; text-align: center">
              使用者代號
            </th>
            <th style="text-align: center">
              使用者名稱
            </th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="(user, index) in usersList"
            :key="user.userId"
          >
            <td style="text-align: left">
              {{ index + 1 }}.
            </td>
            <td style="text-align: center">
              {{ user.ouId || '' }}
            </td>
            <td style="text-align: center">
              {{ user.userId }}
            </td>
            <td style="text-align: left">
              {{ user.userName }}
            </td>
          </tr>
        </tbody>
      </table>

      <!-- 統計資訊 -->
      <div class="text-end text-muted mt-2">
        <small>共 {{ usersList.length }} 位使用者</small>
      </div>
    </div>

    <!-- 無資料 -->
    <div
      v-else
      class="text-center py-5 text-muted"
    >
      <p>目前尚無對應的使用者</p>
    </div>

    <!-- Footer 按鈕 -->
    <template #footer>
      <div class="d-flex justify-content-center gap-2 w-100">
        <BButton
          variant="outline-success"
          :disabled="usersList.length === 0"
          @click="onPrint"
        >
          列印...
        </BButton>
        <BButton
          variant="outline-success"
          @click="onCancel"
        >
          取消
        </BButton>
      </div>
    </template>
  </BModal>
</template>

<script setup>
/**
 * RoleUsersModal - 角色對應人員清單彈窗
 * 顯示指定系統和角色所對應的使用者清單
 */
import { ref, watch } from 'vue';
import { useAlertStore } from '@/stores/alertStore';
import { iamnc1030 } from '@/api/modules/request';
import { BModal, BButton } from 'bootstrap-vue-next';

// Props
const props = defineProps({
  visible: {
    type: Boolean,
    default: false
  },
  apId: {
    type: String,
    required: true
  },
  apName: {
    type: String,
    default: ''
  },
  roleId: {
    type: String,
    required: true
  },
  roleName: {
    type: String,
    default: ''
  },
  divisionName: {
    type: String,
    default: ''
  }
});

// Emits
const emit = defineEmits(['update:visible', 'cancel']);

const alertStore = useAlertStore();

// 內部狀態
const isVisible = ref(false);
const loading = ref(false);
const usersList = ref([]);

// 載入使用者資料
const loadUsers = async () => {
  if (!props.apId || !props.roleId) {
    alertStore.show('系統代號或角色代號不能為空', 'warning');
    return;
  }

  loading.value = true;
  usersList.value = [];

  try {
    const response = await iamnc1030.getUsersMapping({
      apId: props.apId,
      roleId: props.roleId
    });

    if (response.result) {
      if (response.data && Array.isArray(response.data)) {
        console.log(response);
        // 轉換後端欄位名稱: id -> userId, name -> userName
        usersList.value = response.data.map(user => ({
          userId: user.id || '',
          userName: user.name || '',
          ouId: user.ouId || '',
          ouName: user.ouName || ''
        }));

        if (usersList.value.length === 0) {
          alertStore.show('查無對應的使用者資料', 'info');
        }
      } else {
        usersList.value = [];
        alertStore.show('查無對應的使用者資料', 'info');
      }
    } else {
      alertStore.show(response.message || '載入使用者資料失敗', 'danger');
      usersList.value = [];
    }
  } catch (error) {
    alertStore.show(`載入使用者資料時發生錯誤: ${error.message}`, 'danger');
    usersList.value = [];
  } finally {
    loading.value = false;
  }
};

// 列印功能
const onPrint = () => {
  if (usersList.value.length === 0) {
    alertStore.show('無資料可列印', 'warning');
    return;
  }

  // 生成表格行
  const tableRows = usersList.value
    .map(
      (user, index) => `
        <tr>
          <td class="XDLtop" style="width:60px;border-width: 1px;border-style:solid;border-color:Black;text-align:left;">${index + 1}. &nbsp;</td>
          <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;">${user.ouId || ''} &nbsp;</td>
          <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;"> &nbsp;${user.userId}</td>
          <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:left;"> &nbsp;${user.userName}</td>
        </tr>
      `
    )
    .join('');

  // 建立列印內容（參考舊系統格式）
  const printContent = `
    <html>
      <head>
        <title>角色對應人員清單</title>
        <style>
          body { 
            font-family: 'Microsoft JhengHei', Arial, sans-serif;
            margin: 20px;
          }
          table { 
            border-collapse: collapse; 
          }
          .XDLtop {
            font-size: 12pt;
          }
          @media print {
            body { margin: 1cm; }
            @page { margin: 1cm; }
          }
        </style>
      </head>
      <body>
        <div id="printMaster">
          <table cellspacing="0" style="width:760px">
            <tbody>
              <tr>
                <td colspan="${props.divisionName ? '1' : '2'}" class="XDLtop" style="width:340px;text-align:left;">
                  系統:${props.apId}${props.apName ? `-${props.apName}` : ''}
                </td>
                ${
  props.divisionName
    ? `<td class="XDLtop" style="width:340px;text-align:right;">分區別:${props.divisionName}</td>`
    : ''
}
              </tr>
              <tr>
                <td class="XDLtop" colspan="2" style="width:680px;text-align:left;">
                  角色:${props.roleId}&nbsp;&nbsp;&nbsp;&nbsp;${props.roleName}&nbsp;&nbsp;
                </td>
              </tr>
            </tbody>
          </table>
          <table cellspacing="0" style="width:760px">
            <tbody>
              <tr>
                <td class="XDLtop" style="width:60px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;">序號</td>
                <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;">組室別</td>
                <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;">使用者代號</td>
                <td class="XDLtop" style="width:140px;border-width: 1px;border-style:solid;border-color:Black;text-align:center;">使用者名稱</td>
              </tr>
              ${tableRows}
            </tbody>
          </table>
        </div>
      </body>
    </html>
  `;

  // 開啟新視窗進行列印
  const printWindow = window.open('', '_blank', 'width=800,height=600');
  if (printWindow) {
    printWindow.document.write(printContent);
    printWindow.document.close();
    printWindow.focus();
    setTimeout(() => {
      printWindow.print();
    }, 250);
  } else {
    alertStore.show('無法開啟列印視窗，請檢查瀏覽器設定', 'warning');
  }
};

// 取消按鈕處理
const onCancel = () => {
  isVisible.value = false;
  emit('update:visible', false);
  emit('cancel');
};

// 監聽 visible prop 變化
watch(
  () => props.visible,
  newVal => {
    isVisible.value = newVal;
    if (newVal) {
      // 彈窗打開時載入資料
      loadUsers();
    } else {
      // 彈窗關閉時清空資料
      usersList.value = [];
    }
  },
  { immediate: true }
);

// 監聽內部 isVisible 變化，同步到父組件
watch(isVisible, newVal => {
  if (!newVal) {
    emit('update:visible', false);
  }
});

// Expose methods for testing
defineExpose({
  loadUsers,
  onPrint
});
</script>

<style scoped>
.role-info {
  background-color: #f8f9fa;
  padding: 0.9375rem;
  border-radius: 0.5rem;
  border: 0.0625rem solid #dee2e6;
}

.info-label {
  font-weight: bold;
  width: 5rem;
  color: #495057;
}

.info-value {
  color: #212529;
}

.users-table-container {
  max-height: 31.25rem;
  overflow-y: auto;
}

.table-bordered th,
.table-bordered td {
  border: 0.0625rem solid #000;
}

.table-light th {
  background-color: #e9ecef;
  font-weight: bold;
}

/* 列印樣式 */
@media print {
  .modal-header,
  .modal-footer {
    display: none !important;
  }
}
</style>
