<template>
  <table class="table" style="table-layout: fixed">
    <tbody>
      <tr>
        <th>申請表單編號</th>
        <td>{{ formData.applyNo }}</td>
      </tr>
      <tr>
        <th>系統別</th>
        <td>{{ systemLabel }}</td>
      </tr>
      <tr>
        <th>申請類別</th>
        <td>
          {{ formData.applyType }} - {{ formData.applyType === 'A' ? '新增權限' : '移除權限' }}
        </td>
      </tr>
      <tr>
        <th>顯示選擇</th>
        <td>
          <input
            id="FunPermission"
            v-model="formData.showRoleFunType"
            class="form-check-input"
            type="radio"
            name="radioShowOptions"
            value="FunPermission"
            @change="onRadioShowRoleFunChange"
          />
          <label class="form-check-label fs-6 mx-2" for="FunPermission">僅顯示申請功能權利</label>

          <input
            id="RoleFun"
            v-model="formData.showRoleFunType"
            class="form-check-input"
            type="radio"
            name="radioShowOptions"
            value="RoleFun"
            @change="onRadioShowRoleFunChange"
          />
          <label class="form-check-label mx-2 fs-6" for="RoleFun">顯示申請角色與權利對照</label>
        </td>
      </tr>
    </tbody>
  </table>
  <div class="table-responsive scrollable-table">
    <table class="table table-bordered align-middle fs-6">
      <thead>
        <tr v-if="formData.showRoleFunType === 'RoleFun'">
          <th style="width: 8%">項次</th>
          <th style="width: 18%">角色名稱</th>
          <th style="width: 8%">機敏</th>
          <th style="width: 66%">功能權利名稱</th>
        </tr>
        <tr v-else>
          <th style="width: 8%">項次</th>
          <th style="width: 8%">機敏</th>
          <th style="width: 84%">功能權利名稱</th>
        </tr>
      </thead>
      <tbody>
        <template v-if="formData.showRoleFunType === 'RoleFun'">
          <template v-for="(role, index) in roleFunList" :key="role.roleId">
            <tr v-for="(fun, funIdx) in role.functions" :key="fun.functionName">
              <td
                v-if="funIdx === 0"
                :rowspan="role.functions.length"
                class="text-center align-middle"
              >
                {{ index + 1 }}
              </td>
              <td
                v-if="funIdx === 0"
                :rowspan="role.functions.length"
                class="text-center align-middle"
              >
                {{ role.roleId }}
              </td>
              <td class="text-center">
                <i v-if="fun.isSensitive" class="bi bi-asterisk text-danger" title="機敏" />
              </td>
              <td>{{ fun.functionName }}</td>
            </tr>
          </template>
        </template>
        <template v-else>
          <tr v-for="(fun, index) in roleFunList" :key="fun.functionName">
            <td>{{ index + 1 }}</td>
            <td>
              <i v-if="fun.isSensitive" class="bi bi-asterisk text-danger" title="機敏" />
            </td>
            <td>{{ fun.functionName }}</td>
          </tr>
        </template>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { computed } from 'vue';

/**
 * Props 定義
 * @property {Object} formData - 表單資料物件，包含申請單號、系統別、申請類別等
 * @property {Array} systemList - 系統列表選項
 * @property {Array} roleFunList - 角色與功能權限列表
 * @property {Function} onRadioShowRoleFunChange - 顯示選項變更時的回調函數
 */
const props = defineProps({
  formData: {
    type: Object,
    default: () => ({
      applyNo: '',
      systemId: '',
      applyType: '',
      showRoleFunType: 'FunPermission'
    })
  },
  systemList: {
    type: Array,
    default: () => []
  },
  roleFunList: {
    type: Array,
    default: () => []
  },
  onRadioShowRoleFunChange: {
    type: Function,
    default: () => {}
  }
});

/**
 * 計算系統名稱標籤
 * 根據 formData.systemId 從 systemList 中查找對應的 label
 */
const systemLabel = computed(() => {
  const item = props.systemList?.find((s) => s.value === props.formData.systemId);
  return item?.label ?? '';
});
</script>
<style>
.table tbody th {
  width: 20%;
  color: #065f63;
  white-space: nowrap;
}
/* 滾動區高度、垂直滾動條 */
.scrollable-table {
  max-height: 50vh;
  overflow-y: auto;
}

/* 如果想讓表頭固定在頂部，可以加： */
.scrollable-table thead {
  position: sticky;
  top: 0;
  background: #fff;
  z-index: 1;
}

/* 加上這段可以確保所有 th/td 裡的文字不會自動換行 */
.scrollable-table table th,
.scrollable-table table td {
  white-space: nowrap;
}
</style>
