import { reactive, watch } from 'vue';

/**
 * 通用控制項狀態 composable
 * 控制按鈕、表單欄位、以及其他 UI 控制項的禁用/顯示狀態
 * @param {Ref<String>} statusRef   - 當前狀態 ref
 * @param {Object}		disableMap - { [status]: { controlKey: boolean, … } }
 */
export function useControlState(statusRef, disableMap) {
  const controlDisabled = reactive({});
  watch(
    statusRef,
    status => {
      // 清空舊狀態
      Object.keys(controlDisabled).forEach(k => delete controlDisabled[k]);
      // 指派新狀態 (防呆)
      const map = disableMap && typeof disableMap === 'object' ? disableMap[status] : null;
      Object.assign(controlDisabled, map || {});
    },
    { immediate: true }
  );
  return { controlDisabled };
}
