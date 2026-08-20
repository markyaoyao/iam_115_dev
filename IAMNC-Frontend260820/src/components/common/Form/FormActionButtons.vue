<template>
  <BButton
    v-show="allowed('Add')"
    variant="outline-success"
    :disabled="computedDisabled.cmdIns || computedButtonLoading.cmdIns"
    @click.prevent="$emit('submit')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdIns" />
    {{ submitTitle ? submitTitle : '新增' }}
  </BButton>
  <BButton
    v-show="allowed('Update')"
    variant="outline-success"
    :disabled="computedDisabled.cmdUpdate || computedButtonLoading.cmdUpdate"
    @click.prevent="$emit('update')"
  >
    <BSpinner small class="me-1" v-if="computedButtonLoading.cmdUpdate" />
    更正
  </BButton>
  <BButton
    v-show="allowed('Delete')"
    variant="outline-success"
    :disabled="computedDisabled.cmdDel || computedButtonLoading.cmdDel"
    @click="$emit('delete')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdDel" />
    刪除
  </BButton>
  <BButton
    v-show="allowed('Query')"
    variant="outline-success"
    :disabled="computedDisabled.cmdQry || computedButtonLoading.cmdQry"
    @click="$emit('query')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdQry" />
    查詢...
  </BButton>
  <BButton
    v-show="allowed('Copy')"
    variant="outline-success"
    :disabled="computedDisabled.cmdCopy || computedButtonLoading.cmdCopy"
    @click="$emit('copy')"
  >
    <BSpinner small class="me-1" v-if="computedButtonLoading.cmdCopy" />
    資料複製...
  </BButton>
  <BButton
    v-show="allowed('Clear')"
    variant="outline-success"
    :disabled="computedDisabled.cmdCls || computedButtonLoading.cmdCls"
    @click="$emit('clear')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdCls" />
    清除
  </BButton>
  <BButton
    v-show="allowed('Import')"
    variant="outline-success"
    :disabled="computedDisabled.cmdImport || computedButtonLoading.cmdImport"
    @click="$emit('import')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdImport" />
    匯入...
  </BButton>
  <BButton
    v-show="allowed('RoleImport')"
    variant="outline-success"
    :disabled="computedDisabled.cmdRoleImport || computedButtonLoading.cmdRoleImport"
    @click="$emit('roleImport')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdRoleImport" />
    角色匯入...
  </BButton>
  <BButton
    v-show="allowed('Back')"
    variant="outline-success"
    :disabled="computedDisabled.cmdBack || computedButtonLoading.cmdBack"
    @click="$emit('back')"
  >
    <BSpinner small variant="light" class="me-1" v-if="computedButtonLoading.cmdBack" />
    回前畫面
  </BButton>
</template>

<script setup>
import { computed } from 'vue';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// Button權限控制
const { allowed } = usePageButtonPermission();

const props = defineProps({
  disabled: {
    type: Object,
    required: true
  },
  buttonLoading: {
    type: Object,
    default: () => ({
      cmdIns: false,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdCls: false,
      cmdImport: false,
      cmdRoleImport: false,
      cmdBack: false
    })
  },
  submitTitle: {
    type: String,
    default: ''
  }
});

// 使用 computed 確保響應性
const computedDisabled = computed(() => props.disabled);
const computedButtonLoading = computed(() => props.buttonLoading);

defineEmits(['submit', 'update', 'delete', 'query', 'copy', 'clear', 'import', 'roleImport', 'back']);
</script>
