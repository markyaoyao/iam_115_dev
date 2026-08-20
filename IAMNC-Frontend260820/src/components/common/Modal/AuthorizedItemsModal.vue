<template>
  <BModal
    v-model="isVisible"
    title="已授權項目查詢"
    size="xl"
    :hide-footer="false"
    @hidden="onCancel"
  >
    <!-- 使用者資訊 -->
    <div class="user-info mb-3">
      <table class="table table-sm table-borderless mb-2">
        <tbody>
          <tr>
            <td class="info-label">分區別:</td>
            <td colspan="3" class="info-value">
              {{ userInfo.branchId }} - {{ userInfo.branchName || '' }}
            </td>
          </tr>
          <tr>
            <td class="info-label">使用者:</td>
            <td class="info-value">{{ userInfo.userId }} - {{ userInfo.userName }}</td>
            <td class="info-label">組織單位:</td>
            <td class="info-value">{{ userInfo.ouId }} - {{ userInfo.ouName || '' }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Loading 狀態 -->
    <div v-if="loading" class="text-center py-5">
      <div class="spinner-border text-primary" role="status">
        <span class="visually-hidden">載入中...</span>
      </div>
      <p class="mt-2">載入授權資料中...</p>
    </div>
    <!-- 授權項目清單 -->
    <div v-else-if="!loading && groupedData.length > 0" class="authorized-items-container">
      <!-- 按系統分組顯示 -->
      <div v-for="system in groupedData" :key="system.systemId" class="mb-4">
        <!-- 角色授權 -->
        <div v-if="system.roles.length > 0" class="mb-3">
          <table class="table table-bordered table-striped table-sm">
            <tbody>
              <tr>
                <td colspan="3">應用系統名稱: {{ system.systemName }}</td>
              </tr>
              <tr>
                <td colspan="3" style="text-align: center">授權角色</td>
              </tr>
              <tr v-for="(role, index) in system.roles" :key="role.value">
                <td style="text-align: center">
                  {{ index + 1 }}
                </td>
                <td style="text-align: left">
                  {{ role.value }}
                </td>
                <td style="text-align: left">
                  {{ role.label }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- 功能授權 -->
        <div v-if="system.functions.length > 0" class="mb-3">
          <table class="table table-bordered table-striped table-sm">
            <tbody>
              <tr>
                <td colspan="3" style="text-align: center">單一授權功能</td>
              </tr>
              <tr v-for="(func, index) in system.functions" :key="func.value">
                <td style="text-align: center">
                  {{ index + 1 }}
                </td>
                <td style="text-align: left">
                  {{ func.value }}
                </td>
                <td style="text-align: left">
                  {{ func.label }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- 無資料 -->
    <div v-else class="text-center py-5 text-muted">
      <i class="bi bi-inbox fs-1" />
      <p class="mt-2">目前尚無授權項目</p>
    </div>

    <!-- Footer 按鈕 -->
    <template #footer>
      <div class="d-flex justify-content-center gap-2 w-100">
        <BButton variant="outline-success" :disabled="groupedData.length === 0" @click="onPrint">
          <i class="bi bi-printer me-1" />列印...
        </BButton>

        <BButton variant="outline-secondary" @click="onCancel">
          <i class="bi bi-x-circle me-1" />關閉
        </BButton>
      </div>
    </template>
  </BModal>
</template>

<script setup>
/**
 * AuthorizedItemsModal - 已授權項目查詢彈窗
 * 顯示使用者已授權的角色和功能清單，按系統分類
 */
import { ref, watch, computed } from 'vue';
import { useAlertStore } from '@/stores/alertStore';

// Props
const props = defineProps({
  visible: {
    type: Boolean,
    default: false
  },
  // 授權項目資料陣列
  authorizedItems: {
    type: Array,
    default: () => []
  },
  // 使用者資訊（可選）
  userInfo: {
    type: Object,
    default: () => ({
      userId: '',
      userName: '',
      ouId: '',
      ouName: '',
      branchId: '',
      branchName: ''
    })
  },
  systemOptions: {
    type: Array,
    default: () => []
  }
});

// Emits
const emit = defineEmits(['update:visible', 'cancel']);

const alertStore = useAlertStore();

// 內部狀態
const isVisible = ref(false);
const loading = ref(false);

// 輔助函數：根據 systemId 查找系統名稱
const getSystemName = (systemId) => {
  const system = props.systemOptions.find((opt) => opt.value === systemId);
  return system ? system.label : systemId;
};

// 計算屬性：處理按系統分組的資料
const groupedData = computed(() => {
  if (!props.authorizedItems || props.authorizedItems.length === 0) {
    return [];
  }

  // 資料格式固定為: [{ systemId, roles: [], functions: [] }]
  return props.authorizedItems
    .map((system) => ({
      systemId: system.systemId,
      systemName: getSystemName(system.systemId),
      roles: system.roles || [],
      functions: system.functions || [],
      totalCount: (system.roles?.length || 0) + (system.functions?.length || 0)
    }))
    .sort((a, b) => a.systemId.localeCompare(b.systemId));
});

// 監聽 visible prop 的變化
watch(
  () => props.visible,
  (newVal) => {
    isVisible.value = newVal;
  }
);

// 監聽 isVisible 的變化，同步到父組件
watch(isVisible, (newVal) => {
  emit('update:visible', newVal);
});

// 列印功能
const onPrint = () => {
  if (groupedData.value.length === 0) {
    alertStore.show('無資料可列印', 'warning');
    return;
  }

  // 建立列印內容
  let printContent = `
    <html>
      <head>
        <title>已授權項目清單</title>
        <style>
          @media print {
            body { 
              margin: 1.25rem; 
              font-family: 'Microsoft JhengHei', Arial, sans-serif;
              font-size: 12px;
            }
            table { 
              width: 100%; 
              border-collapse: collapse; 
              margin-bottom: 0.5rem;
              page-break-inside: auto;
            }
            tr { page-break-inside: avoid; page-break-after: auto; }
            th, td { 
              border: 0.0625rem solid #000; 
              padding: 0.3rem; 
              text-align: left; 
            }
            .info-table { 
              border: none; 
              margin-bottom: 1rem; 
            }
            .info-table td { 
              border: none; 
              padding: 0.15rem 0.5rem; 
            }
            .info-label { 
              font-weight: bold; 
              width: 6rem; 
            }
            .data-table {
              border: 0.0625rem solid #000;
            }
            .data-table td {
              border: 0.0625rem solid #000;
              padding: 0.3rem 0.5rem;
            }
            .system-name-row td {
              background-color: #f0f0f0;
              font-weight: bold;
            }
            .section-header-row td {
              background-color: #f8f8f8;
              font-weight: bold;
            }
            .item-row td:first-child {
              text-align: center;
              width: 3rem;
            }
            .item-row td:nth-child(2) {
              text-align: left;
              width: 12rem;
            }
            .item-row td:last-child {
              text-align: left;
            }
          }
        </style>
      </head>
      <body>
        <h3 style="text-align: center; margin-bottom: 1rem;">已授權項目清單</h3>
        <table class="info-table">
          <tr>
            <td class="info-label">分區別:</td>
            <td colspan="3">${props.userInfo.branchId || ''} - ${props.userInfo.branchName || ''}</td>
          </tr>
          <tr>
            <td class="info-label">使用者:</td>
            <td>${props.userInfo.userId || ''} - ${props.userInfo.userName || ''}</td>
            <td class="info-label">組織單位:</td>
            <td>${props.userInfo.ouId || ''} - ${props.userInfo.ouName || ''}</td>
          </tr>
        </table>
  `;

  // 各系統資料 - 按照畫面上的格式
  groupedData.value.forEach((system) => {
    // 角色授權
    if (system.roles.length > 0) {
      printContent += `
        <table class="data-table">
          <tbody>
            <tr class="system-name-row">
              <td colspan="3">應用系統名稱: ${system.systemName}</td>
            </tr>
            <tr class="section-header-row">
              <td colspan="3" style="text-align: center">授權角色</td>
            </tr>
            ${system.roles
              .map(
                (role, index) => `
            <tr class="item-row">
              <td>${index + 1}</td>
              <td>${role.value}</td>
              <td>${role.label}</td>
            </tr>
            `
              )
              .join('')}
          </tbody>
        </table>
      `;
    }

    // 功能授權
    if (system.functions.length > 0) {
      printContent += `
        <table class="data-table">
          <tbody>
            <tr class="section-header-row">
              <td colspan="3" style="text-align: center">單一授權功能</td>
            </tr>
            ${system.functions
              .map(
                (func, index) => `
            <tr class="item-row">
              <td>${index + 1}</td>
              <td>${func.value}</td>
              <td>${func.label}</td>
            </tr>
            `
              )
              .join('')}
          </tbody>
        </table>
      `;
    }
  });

  printContent += `
      </body>
    </html>
  `;

  // 開啟新視窗進行列印
  const printWindow = window.open('', '_blank', 'width=900,height=700');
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

// 取消按鈕
const onCancel = () => {
  isVisible.value = false;
  emit('cancel');
};

// Expose methods for testing
defineExpose({
  onPrint,
  groupedData
});
</script>

<style scoped>
.user-info {
  background-color: #f8f9fa;
  padding: 0.9375rem;
  border-radius: 0.5rem;
  border: 0.0625rem solid #dee2e6;
}

.info-label {
  font-weight: bold;
  width: 6rem;
  color: #495057;
}

.info-value {
  color: #212529;
}

.authorized-items-container {
  max-height: 37.5rem;
  overflow-y: auto;
}

.system-group {
  border: 0.0625rem solid #dee2e6;
  border-radius: 0.5rem;
  overflow: hidden;
}

.system-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 0.75rem 1rem;
  font-weight: bold;
}

.system-header h5 {
  color: white;
  margin: 0;
}

.section-title {
  background-color: #f8f9fa;
  padding: 0.5rem 1rem;
  margin: 0;
  border-bottom: 0.125rem solid #dee2e6;
  color: #495057;
}

.table-bordered th,
.table-bordered td {
  border: 0.0625rem solid #dee2e6;
}

.table thead th {
  background-color: #e9ecef;
  font-weight: bold;
  vertical-align: middle;
}

.table-striped tbody tr:nth-of-type(odd) {
  background-color: rgba(0, 0, 0, 0.02);
}

.table-sm th,
.table-sm td {
  padding: 0.4rem;
}

/* 列印樣式 */
@media print {
  .modal-header,
  .modal-footer {
    display: none !important;
  }
}
</style>
