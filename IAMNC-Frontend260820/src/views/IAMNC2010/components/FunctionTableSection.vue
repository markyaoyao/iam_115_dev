<template>
  <BButton class="mb-2 mx-2" :disabled="isQueryButtonDisabled" @click="$emit('query-apply-items')">
    <BSpinner v-if="isLoadingMapping || isLoadingRoles" small class="me-2" />
    申請項目查詢選取...
  </BButton>
  <BButton
    class="mb-2 mx-2"
    :disabled="mergedList.length === 0"
    v-if="props.queryStatus === 'HasData' || props.queryStatus === 'HasDatum'"
    @click="$emit('file-export')"
    >匯出</BButton
  >
  <table class="table table-bordered align-middle mx-2">
    <thead>
      <tr>
        <th style="background: #065f63">申請項目</th>
        <th style="background: #065f63">項次</th>
        <th style="background: #065f63">異動別</th>
        <th style="background: #065f63">機敏</th>
        <th style="background: #065f63">功能代號</th>
        <th style="background: #065f63">功能名稱</th>
        <th style="background: #065f63">按鈕權利</th>

        <th style="background: #065f63">權屬單位</th>
        <th style="background: #065f63">功能說明</th>
      </tr>
    </thead>

    <!-- 有資料時：依 mergedList 動態列出，包含異動狀態 -->
    <tbody v-if="hasFunctions">
      <template
        v-for="(item, idx) in mergedList"
        :key="item.functionId || item.funtionId || item.functionName || idx"
      >
        <tr :class="getRowClass(item)">
          <!-- 申請項目：顯示 roleId，僅第一列顯示並 rowspan -->
          <td v-if="idx === 0" :rowspan="mergedList.length" class="align-middle fw-bold">
            {{ roleId }}
          </td>
          <td>{{ idx + 1 }}</td>
          <!-- 異動別：只使用 txtMark，使用 icon 顯示 -->
          <td class="text-center">
            <span v-if="item.txtMark === 'A'" class="text-success" title="新增">
              <i class="bi bi-check-circle-fill" />
            </span>
            <span v-else-if="item.txtMark === 'D'" class="text-danger" title="刪除">
              <i class="bi bi-x-circle-fill" />
            </span>
            <span v-else class="text-muted"> - </span>
          </td>
          <td class="text-center">
            <span v-if="item.isSensitive" class="text-danger" title="機敏"> * </span>
          </td>
          <td>{{ item.functionId || item.funtionId }}</td>
          <td>{{ item.functionName }}</td>
          <td>
            <div
              v-if="item.permissionsList && item.permissionsList.length > 0"
              class="permissions-container"
            >
              <div
                v-for="permission in item.permissionsList"
                :key="permission.permissionsId"
                class="form-check form-check-inline"
              >
                <input
                  :disabled="permission.disabled"
                  :id="`${item.functionId || item.funtionId}_${permission.permissionsId}`"
                  v-model="permission.isChecked"
                  class="form-check-input"
                  type="checkbox"
                />
                <label
                  :for="`${item.functionId || item.funtionId}_${permission.permissionsId}`"
                  class="form-check-label"
                >
                  {{ permission.permissionsName }}
                </label>
              </div>
            </div>
            <span v-else class="text-muted">-</span>
          </td>
          <td>{{ getMgrOuDisplay(item) }}</td>
          <td>{{ item.roleDesc }}</td>
        </tr>
      </template>

      <!-- 固定附加：會審單位列 -->
      <tr>
        <th>會審單位</th>
        <td colspan="7">
          <template v-if="reviewUnits.length > 0">
            <div class="ownership-units-container">
              <span v-for="unit in reviewUnits" :key="unit" class="ownership-unit-badge other-unit">
                {{ unit }}
              </span>
            </div>
          </template>
          <template v-else> 無 </template>
        </td>
      </tr>
    </tbody>

    <!-- 無資料 / 尚未選擇條件時 -->
    <tbody v-else>
      <tr>
        <td colspan="8" class="text-center text-muted">尚無程式功能權利資料</td>
      </tr>
    </tbody>
  </table>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  /**
   * 目前所選系統代碼。
   * 用法：作為查詢/選取按鈕是否可用的條件之一（systemId 不可為空）。
   */
  systemId: {
    type: String,
    default: ''
  },
  /**
   * 申請性質/異動方式代碼（例如 A=建立、D=異動，依畫面流程定義）。
   * 用法：作為查詢/選取按鈕是否可用的條件之一（applyType 不可為空）。
   */
  applyType: {
    type: String,
    default: ''
  },
  /**
   * 目前要顯示的功能權利清單（已合併、去重、含異動狀態）。
   * 用法：
   * - 表格逐列 render 的資料來源。
   * - 權屬單位/會審單位也由此清單推導。
   * 注意：項目內需帶 txtMark/changeStatus 以顯示新增/刪除狀態；
   *       權屬單位僅使用 mgrOuList。
   */
  mergedList: {
    type: Array,
    default: () => []
  },
  /**
   * 申請項目/角色代碼（roleId）。
   * 用法：表格第一欄僅第一列顯示，並使用 rowspan 合併單元格。
   */
  roleId: {
    type: String,
    default: ''
  },
  /**
   * 是否正在載入「程式功能權利 mapping」相關資料。
   * 用法：搭配 isLoadingRoles、systemId、applyType 控制查詢按鈕 disabled，並顯示 spinner。
   */
  isLoadingMapping: {
    type: Boolean,
    default: false
  },
  /**
   * 是否正在載入「角色/申請項目」相關資料。
   * 用法：搭配 isLoadingMapping、systemId、applyType 控制查詢按鈕 disabled，並顯示 spinner。
   */
  isLoadingRoles: {
    type: Boolean,
    default: false
  },
  /**
   * 是否有可顯示的功能資料。
   * 用法：控制表格的顯示狀態：
   * - true：render mergedList + 會審單位列
   * - false：顯示「尚無程式功能權利資料」
   */
  hasFunctions: {
    type: Boolean,
    default: false
  },
  /**
   * 是否顯示除錯資訊。
   * 用法：目前僅保留相容性（本元件已移除大量 console.log），若未來需要可用來控制 debug UI。
   */
  showDebug: {
    type: Boolean,
    default: true
  },
  /**
   * 目前登入者/角色建立單位（customRoleMgrOuId / submitOuId）。
   * 用法：
   * - 會審單位(reviewUnits)一定會包含此單位。
   * - 若外部沒有傳入或為空，則會審單位只會由 mergedList 推導。
   */
  currentOuId: {
    type: String,
    default: ''
  },
  /**
   * 查詢狀態（'Init', 'HasData', 'HasDatum'）。
   * 用法：當為查詢模式（'HasData' 或 'HasDatum'）時，禁用「申請項目查詢選取」按鈕。
   */
  queryStatus: {
    type: String,
    default: 'Init'
  },
  /**
   * 會審單位完整清單（包含 ouId 和 ouName）。
   * 用法：在查詢模式下顯示完整的會審單位資訊（ouId - ouName 格式）。
   */
  jointReviewList: {
    type: Array,
    default: () => []
  }
});

defineEmits(['query-apply-items', 'file-export']);

// ==============================
// 計算屬性：按鈕禁用邏輯
// ==============================
/**
 * 判斷「申請項目查詢選取」按鈕是否應該被禁用
 * 禁用條件：
 * 1. 正在載入資料（isLoadingMapping 或 isLoadingRoles）
 * 2. 必要欄位未填寫（systemId 或 applyType 為空）
 * 3. 查詢模式（queryStatus 為 'HasData' 或 'HasDatum'）
 */
const isQueryButtonDisabled = computed(() => {
  // 基本禁用條件
  if (props.isLoadingMapping || props.isLoadingRoles) {
    return true;
  }

  if (!props.systemId || !props.applyType) {
    return true;
  }

  // ⭐ 查詢模式：禁用按鈕，不允許修改申請項目
  if (props.queryStatus === 'HasData' || props.queryStatus === 'HasDatum') {
    return true;
  }

  return false;
});

// ==============================
// Ownership unit helpers
// (Given: data only has mgrOuList)
// ==============================
function extractMgrOuIds(item) {
  if (!item || !Array.isArray(item.mgrOuList) || item.mgrOuList.length === 0) {
    return [];
  }

  const units = [];

  item.mgrOuList.forEach((u) => {
    if (!u) {
      return;
    }

    if (typeof u === 'string') {
      const v = u.trim();
      if (v) {
        units.push(v);
      }
      return;
    }

    if (typeof u === 'object') {
      const v = u.ouId || u.OUId || u.value || u.id;
      if (typeof v === 'string' && v.trim()) {
        units.push(v.trim());
      }
    }
  });

  return Array.from(new Set(units));
}

function getMgrOuDisplay(item) {
  const ids = extractMgrOuIds(item);
  return ids.length > 0 ? ids.join(', ') : '-';
}

/**
 * 會審單位清單
 * - 如果有 jointReviewList（查詢模式），優先使用並顯示 "ouId - ouName" 格式
 * - 否則從 mergedList 的 mgrOuId 中提取（僅顯示 ouId）
 */
const reviewUnits = computed(() => {
  // ⭐ 優先使用 jointReviewList（查詢模式或變更模式）
  if (props.jointReviewList && props.jointReviewList.length > 0) {
    return props.jointReviewList
      .filter((item) => item.ouId) // 過濾掉沒有 ouId 的項目
      .map((item) => {
        // 如果有 ouName，顯示 "ouId - ouName" 格式
        if (item.ouName) {
          return `${item.ouId} - ${item.ouName}`;
        }
        // 否則只顯示 ouId
        return item.ouId;
      })
      .sort();
  }

  // ⭐ 向後相容：僅從 mergedList 提取（不包含 currentOuId）
  const set = new Set();

  (props.mergedList || []).forEach((item) => {
    extractMgrOuIds(item).forEach((ou) => {
      if (ou) {
        set.add(ou);
      }
    });
  });

  return Array.from(set).sort();
});

/**
 * 根據異動狀態返回行樣式類別
 * @param {Object} item - 功能項目物件
 * @returns {string} CSS 類別名稱
 */
function getRowClass(item) {
  if (!item) {
    return '';
  }

  // 只使用 txtMark
  if (item.txtMark === 'A') {
    return 'table-success-light';
  }
  if (item.txtMark === 'D') {
    return 'table-danger-light';
  }

  return '';
}
</script>

<style scoped>
.table {
  font-size: 0.875rem;
}

.table th {
  background-color: #f8f9fa;
  font-weight: 600;
  text-align: center;
  vertical-align: middle;
  border: 1px solid #dee2e6;
  padding: 0.75rem 0.5rem;
}

.table td {
  border: 1px solid #dee2e6;
  padding: 0.5rem;
  vertical-align: middle;
}

.fw-bold {
  font-weight: 600 !important;
}

.text-danger {
  color: #dc3545 !important;
}

.text-muted {
  color: #6c757d !important;
}

.text-center {
  text-align: center !important;
}

.align-middle {
  vertical-align: middle !important;
}

.bg-light {
  background-color: #f8f9fa !important;
}

.border {
  border: 1px solid #dee2e6 !important;
}

.rounded {
  border-radius: 0.25rem !important;
}

.mb-2 {
  margin-bottom: 0.5rem !important;
}

.p-2 {
  padding: 0.5rem !important;
}

.me-2 {
  margin-right: 0.5rem !important;
}

.m-0 {
  margin: 0 !important;
}

/* 異動狀態背景色 */
.table-success-light {
  background-color: #d1f4dd !important;
}

.table-danger-light {
  background-color: #f8d7da !important;
}

.badge {
  display: inline-block;
  padding: 0.25em 0.6em;
  font-size: 0.75rem;
  font-weight: 600;
  line-height: 1;
  color: #fff;
  text-align: center;
  white-space: nowrap;
  vertical-align: baseline;
  border-radius: 0.25rem;
}

.bg-success {
  background-color: #28a745 !important;
}

.bg-danger {
  background-color: #dc3545 !important;
}

/* 權屬單位顯示容器 */
.ownership-units-container {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  align-items: center;
}

.ownership-unit-badge {
  display: inline-flex;
  align-items: center;
  padding: 0.375rem 0.75rem;
  font-size: 0.875rem;
  font-weight: 500;
  border-radius: 0.25rem;
  white-space: nowrap;
}

.ownership-unit-badge.current-unit {
  background-color: #e7f3ff;
  color: #0066cc;
  border: 1px solid #b3d9ff;
}

.ownership-unit-badge.other-unit {
  background-color: #fff3cd;
  color: #856404;
  border: 1px solid #ffc107;
  font-weight: 600;
}

.unit-label {
  margin-left: 0.25rem;
  font-size: 0.75rem;
  color: #6c757d;
  font-weight: 400;
}

/* 按鈕權利 checkbox 樣式 */
.permissions-container {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  align-items: center;
}

.form-check-inline {
  display: inline-flex;
  align-items: center;
  margin-right: 0;
}

.form-check-input {
  margin-right: 0.375rem;
  cursor: pointer;
}

.form-check-label {
  font-size: 0.875rem;
  cursor: pointer;
  margin-bottom: 0;
  user-select: none;
}
</style>
