/** @typedef {import('vue').Ref<OptionItem[]>} OptionListRef */
/** @typedef {import('../types').ApiInitDataResponse} ApiInitDataResponse */

import { ref, onMounted } from 'vue';

/**
 * @param {() => Promise<ApiInitDataResponse | null>} getInitData
 */
export function useOptionsList(getInitData) {
  /** @type {OptionListRef} */
  const leaveKindOptions = ref([]);

  /** @type {OptionListRef} */
  const ouIdOptions = ref([]);

  async function setOptionsList() {
    const res = await getInitData();
    leaveKindOptions.value = res?.leaveKindList ?? [];
    ouIdOptions.value = res?.ouIdList ?? [];
  }

  onMounted(() => {
    setOptionsList();
  });

  return { leaveKindOptions, ouIdOptions };
}
