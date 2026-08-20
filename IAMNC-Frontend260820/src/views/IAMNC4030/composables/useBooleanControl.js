import { computed, nextTick, ref } from 'vue';

/**
 * 當表單欄位獲得焦點，保持 checkbox/radio 原來的布林值，直到欄位失去焦點
 * @param {() => boolean} getter
 * @param {(val: boolean) => void} setter
 */
export function useBooleanControl(getter, setter) {
  const getterRef = computed(getter);

  const isFocused = ref(false);
  let snapshot = /** @type {boolean} */ (false);

  const booleanController = computed({
    get() {
      return isFocused.value ? snapshot : getterRef.value;
    },
    set(val) {
      setter(val);
    }
  });

  function onFocus() {
    snapshot = booleanController.value;
    isFocused.value = true;
  }

  /** @type {(callback?: (...args: any[]) => void) => Promise<void>} */
  async function onBlur(callback) {
    isFocused.value = false;
    if (callback != null) {
      await nextTick();
      callback();
    }
  }

  return { booleanController, onFocus, onBlur };
}
