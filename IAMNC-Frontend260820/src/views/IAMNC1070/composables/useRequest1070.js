import { iamnc1070 } from '@/api/modules/request';
import { useLoadingStore } from '@/stores/loadingStore';
import { useAlertStore } from '@/stores/alertStore';

/** @typedef {import('../types').TypeId} TypeId */
/** @typedef {import('../types').AgentTypeDetailParams} AgentTypeDetailParams */
/** @typedef {import('../types').AgentTypeSearchParams} AgentTypeSearchParams */
/** @typedef {import('../types').AgentTypeSearchResponse} AgentTypeSearchResponse */
/** @typedef {import('../types').AgentTypeMutateParams} AgentTypeMutateParams */
/** @typedef {import('../types').AgentTypeCreateResponse} AgentTypeCreateResponse */
/** @typedef {import('../types').AgentTypeUpdateResponse} AgentTypeUpdateResponse */

export function useRequest1070() {
  const loadingStore = useLoadingStore();
  const alertStore = useAlertStore();

  /** @type {(fn: ServerApiFunction, msg: string) => Promise<any | null>} */
  async function request(fn, msg) {
    loadingStore.show();
    try {
      const { result, data, message } = await fn();

      if (result) {
        alertStore.show(`${msg}成功`, 'success');
        return data;
      } else {
        throw new Error(message);
      }
    } catch (err) {
      if (err instanceof Error) {
        alertStore.show(`${msg}失敗: ${err.message || '未知錯誤'}`, 'danger');
      }
      return null;
    } finally {
      loadingStore.hide();
    }
  }

  /**
   * @param {AgentTypeSearchParams} params
   * @returns {Promise<AgentTypeSearchResponse | null>}
   */
  async function getList(params) {
    return request(() => iamnc1070.getAgentTypeList(params), '取得代理人業務類別列表');
  }

  /**
   * @param {AgentTypeDetailParams} params
   * @returns {Promise<AgentTypeSearchResponse | null>}
   */
  async function getDetail(params) {
    return request(() => iamnc1070.getAgentTypeDetail(params), '取得代理人業務類別詳細資料');
  }

  /**
   * @param {AgentTypeMutateParams} params
   * @returns {Promise<AgentTypeCreateResponse | null>}
   */
  async function create(params) {
    return request(() => iamnc1070.create(params), '新增代理人業務類別');
  }

  /**
   * @param {AgentTypeMutateParams} params
   * @returns {Promise<AgentTypeUpdateResponse | null>}
   */
  async function update(params) {
    return request(() => iamnc1070.update(params), '更新代理人業務類別');
  }

  /**
   * @param {TypeId} params
   * @returns {Promise<number | null>}
   */
  async function deleteAgentType(params) {
    return request(() => iamnc1070.delete(params), '刪除代理人業務類別');
  }

  return { getList, getDetail, create, update, deleteAgentType };
}
