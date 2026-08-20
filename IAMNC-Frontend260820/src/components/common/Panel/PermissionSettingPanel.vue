<template>
  <BaseCol :span="24">
    <div class="responsive-form double-column">
      <div class="form-pair">
        <label class="pair-label" for="systemId">系統</label>
        <BaseSelect
          :model-value="formData.systemId"
          :options="props.systemList"
          :clearable="false"
          :searchable="false"
          :disabled="controlDisabled.cmdSystemList"
          :menuWidth="'25rem'"
          required
          @update:model-value="onSystemChange"
        />
      </div>
      <div class="form-pair">
        <label class="pair-label pair-label-lg" for="multiUserMark">同單位多人申請相同權限</label>
        <input
          :id="'multiUserMark'"
          v-model="formData.multiUserMark"
          class="form-check-input"
          type="checkbox"
          :disabled="controlDisabled.cmdMutiUserMark"
          @change="onMultiUserChange"
        />
      </div>
    </div>
  </BaseCol>
  <BaseCol :span="24">
    <div class="responsive-form single-column">
      <div class="form-pair">
        <label class="pair-label" for="applyType">申請類別</label>
        <BFormRadioGroup
          id="applyType"
          :model-value="formData.applyType"
          :options="applyTypeOptions"
          name="applyType"
          @update:model-value="onApplyTypeChange"
        />
      </div>
    </div>
  </BaseCol>
</template>

<script setup>
import { computed } from 'vue';
import BaseCol from '../Row/BaseCol.vue';
import { BFormRadioGroup } from 'bootstrap-vue-next';

const emit = defineEmits(['applyTypeChange', 'multiUserChange', 'systemChange']);
const props = defineProps({
  formData: { type: Object, default: () => ({}) },
  controlDisabled: { type: Object, default: () => ({}) },
  systemList: { type: Array, default: () => [] }
});

const applyTypeOptions = computed(() => [
  {
    value: 'A',
    text: 'A-新增權限',
    id: 'applyTypeA',
    disabled: props.controlDisabled.cmdRadioApplyTypeA
  },
  {
    value: 'D',
    text: 'D-移除權限',
    id: 'applyTypeD',
    disabled: props.controlDisabled.cmdRadioApplyTypeD
  }
]);

function onApplyTypeChange(val) {
  emit('applyTypeChange', val);
}

function onMultiUserChange(evt) {
  emit('multiUserChange', evt.target.checked);
}

function onSystemChange(val) {
  emit('systemChange', val);
}
</script>
