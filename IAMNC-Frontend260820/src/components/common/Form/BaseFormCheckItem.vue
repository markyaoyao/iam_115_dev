<template>
  <div
    class="d-flex align-items-center"
    :style="{ marginBottom: labelBottom }"
  >
    <label
      class="col-form-label me-2"
      :style="{ width: labelWidth, textAlign: labelPossition }"
      :for="id"
    >{{ label }}</label>
    <div class="form_check_area">
      <slot />

      <div
        v-show="isErr"
        class="error_message"
      >
        {{ errorMessage }}
      </div>
    </div>
  </div>
</template>
<script setup>
import { ref, inject, computed, watch } from 'vue';
const props = defineProps({
  id: {
    type: Number,
    default: null
  },
  label: {
    type: String,
    default: null
  },
  prop: {
    type: String,
    default: null
  }
});

const labelWidth = inject('labelWidth');
const labelPossition = inject('labelPossition');
const labelBottom = inject('labelBottom');
const rules = inject('rules');
const model = inject('model');

const errorMessage = ref();
const isErr = ref(false);

const itemRules = rules && rules.length > 0 && rules[props.prop] ? rules[props.prop] : null;
const itemModel = computed(() => {
  return model[props.prop] ? model[props.prop] : null;
});

const callbackFun = err => {
  if (err instanceof Error) {
    isErr.value = true;
    errorMessage.value = err.message;
  } else {
    isErr.value = false;
    errorMessage.value = null;
  }
};

const vaildate = () => {
  isErr.value = false;
  errorMessage.value = null;

  for (const i of itemRules) {
    if (i['required'] && (!itemModel.value || !itemModel.value.length)) {
      isErr.value = true;
      errorMessage.value = i['message'] ? i['message'] : null;

      return;
    }

    if (i['validator']) {
      i.validator(i, itemModel.value, callbackFun);
    }
  }
};

watch(itemModel, () => {
  vaildate();
});
</script>
<style lang="scss" scoped>
.col {
  margin-bottom: 0;
}

.error_message {
  position: absolute;
  left: 0;
}
</style>
