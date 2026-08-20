import { ref, computed } from 'vue';
import { defineStore } from 'pinia';
export const agentStore = defineStore('agent', () => {
  const agentInfo = ref({
    userId: '',
    branchCode: ''
  });
  const compute = computed(() => {
    return agentInfo;
  });
  const userFunc = () => {};
  return { agentInfo, compute, userFunc };
});
