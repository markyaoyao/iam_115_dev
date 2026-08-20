import { iamnc1080 } from '@/api/modules/request';
import { useLoadingStore } from '@/stores/loadingStore';
import { useAlertStore } from '@/stores/alertStore';

/** @typedef {import('../types').RowId} RowId */
/** @typedef {import('../types').ApiInitDataResponse} ApiInitDataResponse */
/** @typedef {import('../types').GetDetailParams} GetDetailParams */
/** @typedef {import('../types').LeaveDetail} LeaveDetail */
/** @typedef {import('../types').SearchPaginationParams} SearchPaginationParams */
/** @typedef {import('../types').SearchResponse} SearchResponse */
/** @typedef {import('../types').CreateParams} CreateParams */
/** @typedef {import('../types').CreateResponse} CreateResponse */
/** @typedef {import('../types').UpdateParams} UpdateParams */
/** @typedef {import('../types').UpdateResponse} UpdateResponse */
/** @typedef {import('../types').UserOption} UserOption */
/** @typedef {import('../types').GetUsersFunction} GetUsersFunction */

export function useRequest() {
  const loadingStore = useLoadingStore();
  const alertStore = useAlertStore();

  /** @type {(fn: ServerApiFunction, msg: string) => Promise<any | null>} */
  async function request(fn, msg) {
    loadingStore.show();
    try {
      const { result, data, message } = await fn();

      if (result) {
        alertStore.show(`${msg}成功`, 'success');
        return data ?? result;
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

  return { request };
}

export function useRequest1080() {
  const { request } = useRequest();

  /**
   * @returns {Promise<ApiInitDataResponse | null>}
   */
  async function getInitData() {
    return request(() => iamnc1080.getInitData(), '取得初始化資料');
  }

  /**
   * @param {SearchPaginationParams} params
   * @returns {Promise<SearchResponse | null>}
   */
  async function search(params) {
    return request(() => iamnc1080.getSearchList(params), '查詢列表');
  }

  /**
   * @param {CreateParams} params
   * @returns {Promise<CreateResponse | null>}
   */
  async function create(params) {
    return request(() => iamnc1080.create(params), '新增');
  }

  /**
   * @param {RowId} rowId
   * @param {UpdateParams} params
   * @returns {Promise<UpdateResponse | null>}
   */
  async function update(rowId, params) {
    return request(() => iamnc1080.update(rowId, params), '更新');
  }

  /**
   * @param {RowId} rowId
   * @returns {Promise<boolean | null>}
   */
  async function deleteLeaveDetail(rowId) {
    return request(() => iamnc1080.delete(rowId), '刪除');
  }

  return { getInitData, search, create, update, deleteLeaveDetail };
}

export function useRequestDetail() {
  const { request } = useRequest();

  /**
   * @param {GetDetailParams} params
   * @returns {Promise<LeaveDetail | null>}
   */
  async function getDetail(params) {
    return request(() => iamnc1080.getDetail(params), '取得明細');
  }

  return { getDetail };
}
