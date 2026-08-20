<template>
  <div class="mt-2">
    <div class="case_btn_group my-4">
      <BButton>確定選取</BButton>
      <BButton>取消並離開</BButton>
    </div>
  </div>
  <div class="form-section form-section--p-lg form-section--m-lg">
    <table class="table table-bordered align-middle m-0">
      <thead>
        <tr>
          <th>系統名稱</th>
          <td>dd</td>
        </tr>
        <tr>
          <th>申請性質</th>
          <td />
        </tr>
        <tr>
          <th>異動方式</th>
          <td />
        </tr>
        <tr>
          查詢可選取功能權利
          <BButton>確定選取</BButton>
          <BButton>取消並離開</BButton>
        </tr>
      </thead>
      <!-- 有資料時：依 roleFunctionMapping.functions 動態列出 -->
    </table>
    <!-- 功能權限設定區域 -->

    <div class="card-body">
      <div
        v-if="isLoading"
        class="text-center py-4"
      >
        <div
          class="spinner-border text-primary"
          role="status"
        >
          <span class="visually-hidden">載入中...</span>
        </div>
        <div class="mt-2">
          載入功能權限資料中...
        </div>
      </div>
      <!-- 功能權限表格 -->
      <table class="table table-bordered table-hover align-middle m-0">
        <thead class="table-light">
          <tr>
            <th
              width="80"
              class="text-center"
            >
              選取
            </th>
            <th
              width="100"
              class="text-center"
            >
              異動別
            </th>
            <th
              width="80"
              class="text-center"
            >
              機敏
            </th>
            <th width="150">
              功能權利代號
            </th>
            <th width="200">
              功能權利名稱
            </th>
            <th width="120">
              權屬單位
            </th>
            <th>功能權利說明</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="(permission, index) in permissionData"
            :key="`perm-${
              permission.functionId || permission.funtionId || permission.functionName || index
            }`"
            :class="{
              'table-primary': selectedPermissions.includes(
                permission.functionId || permission.funtionId,
              ),
            }"
          >
            <!-- 選取欄位 -->
            <td class="text-center">
              <input
                :id="`perm-${index}`"
                v-model="selectedPermissions"
                :value="permission.functionId || permission.funtionId"
                class="form-check-input"
                type="checkbox"
              >
            </td>

            <!-- 異動別 -->
            <td class="text-center">
              {{ permission.changeType || '-' }}
            </td>

            <!-- 機敏 -->
            <td class="text-center">
              <span
                v-if="permission.isSensitive"
                class="text-danger fw-bold"
                title="機敏"
              >*</span>
              <span v-else>-</span>
            </td>

            <!-- 功能權利代號 -->
            <td class="fw-semibold">
              {{ permission.functionId || permission.funtionId }}
            </td>

            <!-- 功能權利名稱 -->
            <td>
              {{ permission.functionName }}
            </td>

            <!-- 權屬單位 -->
            <td>
              {{ permission.manageFunctionOuId || permission.mangeeFunctionOuId || '-' }}
            </td>

            <!-- 功能權利說明 -->
            <td>
              {{ permission.roleDesc || permission.functionDesc || '-' }}
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { useAlertStore } from '../../stores/alertStore';
import { useRoleFunctionStore } from '../../stores/roleFunctionStore';
import { storeToRefs } from 'pinia';

// Router 和 Alert
const route = useRoute();
const router = useRouter();
const alert = useAlertStore();

// 使用 Pinia store 管理角色功能權限
const roleFunctionStore = useRoleFunctionStore();
const { roleFunctionMapping, hasFunctions } = storeToRefs(roleFunctionStore);

// 載入狀態
const isLoading = ref(true);

// 表單資料（從路由參數獲取）
const formData = ref({
  systemId: '',
  roleKind: '',
  roleId: '',
  roleName: '',
  applyType: '',
  branchCode: ''
});

// 權限資料 - 直接使用 Pinia store 中的資料
const permissionData = computed(() => {
  return roleFunctionMapping.value?.functions || [];
});

// 選中的權限
const selectedPermissions = ref([]);

// 全選狀態
const selectAllChecked = computed({
  get: () => {
    return (
      permissionData.value.length > 0 &&
      selectedPermissions.value.length === permissionData.value.length
    );
  },
  set: value => {
    if (value) {
      selectedPermissions.value = permissionData.value.map(p => p.functionId || p.funtionId);
    } else {
      selectedPermissions.value = [];
    }
  }
});

// 初始化資料
onMounted(async () => {
  try {
    // 從路由參數獲取基本申請資訊
    const queryParams = route.query;

    formData.value = {
      systemId: queryParams.systemId || '',
      roleKind: queryParams.roleKind || '',
      roleId: queryParams.roleId || '',
      roleName: queryParams.roleName || '',
      applyType: queryParams.applyType || '',
      branchCode: queryParams.branchCode || ''
    };

    // 檢查必要資訊是否完整
    if (!queryParams.systemId || !queryParams.roleId || !queryParams.roleKind) {
      alert.show('缺少必要的申請資訊，請重新操作', 'warning');
      await router.push({ name: 'IAMNC2010S01' });
      return;
    }

    // 檢查 Pinia store 中是否有角色功能權限資料
    if (!hasFunctions.value) {
      console.warn('[S03] Pinia store 中沒有角色功能權限資料，返回 S01');
      alert.show('沒有角色功能權限資料，請先在 S01 頁面載入資料', 'warning');
      await router.push({ name: 'IAMNC2010S01' });
      return;
    }

    // 如果路由參數中沒有 roleId/roleName，嘗試從 Pinia store 中取得
    if (!formData.value.roleId && roleFunctionMapping.value?.roleId) {
      formData.value.roleId = roleFunctionMapping.value.roleId;
    }
    if (!formData.value.roleName && roleFunctionMapping.value?.roleName) {
      formData.value.roleName = roleFunctionMapping.value.roleName;
    }

    console.log('[S03] 成功載入 Pinia store 中的角色功能權限資料:', {
      roleId: roleFunctionMapping.value?.roleId,
      functionsCount: permissionData.value.length,
      formData: formData.value
    });
  } catch (error) {
    console.error('初始化頁面失敗:', error);
    alert.show('頁面初始化失敗', 'danger');
  } finally {
    isLoading.value = false;
  }
});

// 申請類別文字轉換
const getApplyTypeText = type => {
  const typeMap = {
    A: 'A - 新增角色功能權利定義',
    D: 'D - 變更異動角色功能權利定義'
  };
  return typeMap[type] || type;
};

// 角色種類文字轉換
const getRoleKindText = kind => {
  const kindMap = {
    1: '系統預定角色',
    2: '單位自訂角色'
  };
  return kindMap[kind] || kind;
};

// 全選/全不選處理
const onSelectAllChange = () => {
  // computed property 會自動處理
};

// 返回上一頁
const onBack = () => {
  router.back();
};

// 確認選取
const onConfirmSelection = async () => {
  if (selectedPermissions.value.length === 0) {
    alert.show('請至少選取一項功能權限', 'warning');
    return;
  }

  try {
    // 準備選中的權限資料
    const selectedData = permissionData.value.filter(p =>
      selectedPermissions.value.includes(p.functionId || p.funtionId)
    );

    // 返回 S01 頁面並攜帶選中的資料
    await router.push({
      name: 'IAMNC2010S01',
      query: {
        // 攜帶選中的權限資料
        selectedPermissions: JSON.stringify(selectedData),
        // 基本申請資訊
        systemId: formData.value.systemId,
        roleKind: formData.value.roleKind,
        roleId: formData.value.roleId,
        roleName: formData.value.roleName,
        applyType: formData.value.applyType,
        branchCode: formData.value.branchCode
      }
    });

    alert.show(`已成功選取 ${selectedPermissions.value.length} 項功能權限`, 'success');
  } catch (error) {
    console.error('確認選取失敗:', error);
    alert.show('確認選取失敗', 'danger');
  }
};
</script>

<style scoped>
.page-title {
  color: #2c3e50;
  border-bottom: 2px solid #3498db;
  padding-bottom: 0.5rem;
}

/* 表格樣式 */
.table-responsive {
  max-height: 600px;
  overflow-y: auto;
}

.table th {
  background-color: #f8f9fa;
  font-weight: 600;
  border-color: #dee2e6;
  position: sticky;
  top: 0;
  z-index: 10;
}

.table td {
  border-color: #dee2e6;
  vertical-align: middle;
}

.table tbody tr:hover {
  background-color: #f5f5f5;
}

.table-primary {
  background-color: #e3f2fd !important;
}

.table-primary:hover {
  background-color: #bbdefb !important;
}

/* 選取框樣式 */
.form-check-input {
  width: 1.2em;
  height: 1.2em;
}

.form-check-input:checked {
  background-color: #007bff;
  border-color: #007bff;
}

/* 機敏標記樣式 */
.text-danger {
  font-size: 1.2em;
}

/* 響應式調整 */
@media (max-width: 768px) {
  .table-responsive {
    font-size: 0.9em;
  }

  .table th,
  .table td {
    padding: 0.5rem;
  }
}
</style>
