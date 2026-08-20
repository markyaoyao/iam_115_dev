import { reactive } from 'vue';

export function useAgentTypeDetail() {
  const defaultAgentTypeDetail = {
    createDate: '',
    createUserId: '',
    createUserName: '',
    txtDate: '',
    txtUserId: '',
    txtUserName: ''
  };

  const agentTypeDetail = reactive(structuredClone(defaultAgentTypeDetail));

  function resetDetailData() {
    Object.assign(agentTypeDetail, defaultAgentTypeDetail);
  }

  return {
    agentTypeDetail,
    resetDetailData
  };
}
