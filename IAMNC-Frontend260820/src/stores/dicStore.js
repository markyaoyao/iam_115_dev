import { defineStore } from 'pinia';
import { ref, computed } from 'vue';

export const useDictStore = defineStore('dict', () => {
  const ouKindCodes = ref([]);

  const ouKindMap = computed(() => {
    const map = {};
    ouKindCodes.value.forEach(item => {
      map[item.code] = item.clist2;
    });
    return map;
  });

  const setOuKindCodes = data => {
    ouKindCodes.value = data;
  };

  return {
    ouKindCodes,
    ouKindMap,
    setOuKindCodes
  };
});
