export function normalizeSubmitterCheck(raw, _opts = {}) {
  if (!raw) {return { ok: false, reason: 'NO_RESPONSE', message: '無回應', raw };}
  const success = raw.success === true;
  const {data} = raw;
  if (!success) {return { ok: false, reason: 'API_FAIL_FLAG', message: raw.message || '失敗', raw };}
  if (!data) {return { ok: false, reason: 'SEMANTIC_NOT_FOUND', message: raw.message || '查無資料', raw };}
  return { ok: true, reason: 'OK', message: raw.message || '', raw };
}

/**
 * API 響應處理工具函數
 *
 * 後端統一返回格式：
 * {
 *   "success": true/false,
 *   "message": "操作訊息",
 *   "data": { ... },
 *   "errorCode": "ERROR_CODE" 或 null,
 *   "errors": null
 * }
 */

/**
 * 從 API 響應中提取錯誤訊息
 * @param {Object} response - API 響應對象
 * @param {string} defaultMessage - 默認錯誤訊息
 * @returns {string} 錯誤訊息
 */
export const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  // 優先使用 response.message（後端統一格式）
  if (response?.message) {
    return response.message;
  }

  // 處理後端 { Error: ["訊息"] } 格式
  if (response?.Error) {
    if (Array.isArray(response.Error) && response.Error.length > 0) {
      return response.Error[0];
    } else if (typeof response.Error === 'string') {
      return response.Error;
    }
  }

  // 向下相容：處理舊格式的 data.Message
  if (response?.data?.Message) {
    if (Array.isArray(response.data.Message)) {
      return response.data.Message.length > 0 ? response.data.Message[0] : defaultMessage;
    } else if (typeof response.data.Message === 'string') {
      return response.data.Message;
    }
  }

  // 向下相容：處理 { data: { Error: ["訊息"] } } 格式
  if (response?.data?.Error) {
    if (Array.isArray(response.data.Error) && response.data.Error.length > 0) {
      return response.data.Error[0];
    } else if (typeof response.data.Error === 'string') {
      return response.data.Error;
    }
  }

  return defaultMessage;
};

/**
 * 檢查 API 響應是否成功
 * @param {Object} response - API 響應對象
 * @returns {boolean} 是否成功
 */
export const isSuccess = response => {
  return response?.success === true;
};

/**
 * 從 API 響應中提取數據
 * @param {Object} response - API 響應對象
 * @param {*} defaultValue - 默認值
 * @returns {*} 數據
 */
export const getData = (response, defaultValue = null) => {
  return response?.data ?? defaultValue;
};

/**
 * 處理 API 響應（通用封裝）
 * @param {Object} response - API 響應對象
 * @param {Object} options - 處理選項
 * @param {string} options.successMessage - 成功訊息
 * @param {string} options.errorMessage - 失敗訊息（默認使用 response.message）
 * @param {Function} options.onSuccess - 成功回調
 * @param {Function} options.onError - 失敗回調
 * @param {Object} options.alertStore - Alert Store 實例（用於顯示提示）
 * @returns {boolean} 是否成功
 */
export const handleApiResponse = (response, options = {}) => {
  const { successMessage, errorMessage, onSuccess, onError, alertStore } = options;

  if (isSuccess(response)) {
    // 成功處理
    if (successMessage && alertStore) {
      alertStore.show(successMessage, 'success');
    }

    if (onSuccess) {
      onSuccess(getData(response));
    }

    return true;
  } else {
    // 失敗處理
    const message = errorMessage || getErrorMessage(response, '操作失敗');

    if (alertStore) {
      alertStore.show(message, 'danger');
    }

    if (onError) {
      onError(message, response);
    }

    return false;
  }
};

/**
 * 格式化查詢結果（用於列表頁）
 * @param {Object} response - API 響應對象
 * @param {Object} params - 查詢參數
 * @returns {Object} 格式化後的結果
 */
export const formatQueryResult = (response, params = {}) => {
  if (isSuccess(response)) {
    const data = getData(response);
    return {
      data: data || [],
      totalCount: response.totalCount || (data && data.length) || 0,
      params
    };
  } else {
    return {
      data: [],
      totalCount: 0,
      params,
      error: getErrorMessage(response)
    };
  }
};
