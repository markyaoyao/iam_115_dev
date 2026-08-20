<template>
  <div class="fun-button-editor">
    <table v-if="modelValue.length > 0" class="table table-bordered align-middle mb-2">
      <thead>
        <tr>
          <th style="width: 30%">按鈕代號</th>
          <th style="width: 45%">按鈕名稱</th>
          <th style="width: 15%">排序</th>
          <th style="width: 10%; text-align: center">刪除</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(row, index) in modelValue" :key="index">
          <td>
            <BFormInput
              v-model="row.btnId"
              MaxLength="30"
              :disabled="disabled"
              placeholder="例：Add"
            />
          </td>
          <td>
            <BFormInput
              v-model="row.btnName"
              MaxLength="100"
              :disabled="disabled"
              placeholder="例：新增"
            />
          </td>
          <td>
            <BFormInput v-model="row.sortOrder" type="number" :disabled="disabled" />
          </td>
          <td style="text-align: center">
            <BButton
              variant="outline-danger"
              size="sm"
              :disabled="disabled"
              @click="removeRow(index)"
            >
              刪除
            </BButton>
          </td>
        </tr>
      </tbody>
    </table>

    <div class="d-flex align-items-center gap-2">
      <BButton variant="outline-success" :disabled="disabled" @click="addRow">
        ＋ 新增按鈕...
      </BButton>
      <span v-if="disabled" class="text-muted small">（請先新增並查詢帶出資料後，才可維護按鈕）</span>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'FunButtonEditor'
});

const props = defineProps({
  // 按鈕列陣列：[{ btnId, btnName, sortOrder }]
  modelValue: { type: Array, default: () => [] },
  disabled: { type: Boolean, default: false }
});

const emit = defineEmits(['update:modelValue']);

const addRow = () => {
  // 新增列不帶任何預設值（2026-08-18 Alex 指示）
  emit('update:modelValue', [...props.modelValue, { btnId: '', btnName: '', sortOrder: '' }]);
};

const removeRow = (index) => {
  const rows = [...props.modelValue];
  rows.splice(index, 1);
  emit('update:modelValue', rows);
};
</script>

<style lang="scss" scoped>
.fun-button-editor {
  width: 100%;
}
</style>
