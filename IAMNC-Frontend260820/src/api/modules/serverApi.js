import axios from 'axios';

// 根據環境決定 API baseURL
const getBaseURL = () => {
  const apiUrl = import.meta.env.VITE_API_URL;

  // 如果是 localhost 開發環境
  if (apiUrl?.includes('localhost')) {
    return apiUrl;
  }

  // 其他環境直接使用環境變數
  return apiUrl || '';
};

const baseURL = getBaseURL();

const axiosApi = axios.create({
  baseURL,
  timeout: 20000,
  headers: {
    'Content-Type': 'application/json;charset=utf-8',
    Accept: 'application/json'
  }
});

// Request 攔截器
axiosApi.interceptors.request.use(
  (config) => {
    // 添加 Authorization token
    const token = localStorage.getItem('iamncToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }

    // 2. 添加使用者相關 Header（對應後端 BaseApiController.GetLoginContext()）
    // 從 localStorage 取得使用者資訊
    const userInfoStr = localStorage.getItem('userInfo');
    if (userInfoStr) {
      try {
        const userInfo = JSON.parse(userInfoStr);

        // 添加 x-user-id
        if (userInfo.userId) {
          config.headers['x-user-id'] = userInfo.userId;
        }

        // 添加 x-branch-code
        if (userInfo.branchCode) {
          config.headers['x-branch-code'] = userInfo.branchCode;
        }
      } catch (e) {
        // eslint-disable-next-line no-console
        console.warn('解析 userInfo 失敗:', e);
      }
    }

    return config;
  },
  (err) => Promise.reject(err)
);

// Response 攔截器
axiosApi.interceptors.response.use(
  (response) => {
    return response;
  },
  (err) => {
    if (err.response) {
      return err.response;
    }
    return Promise.reject(err);
  }
);

// 物件轉成 FormData
function objectToFormData(obj = {}, fd = new FormData(), parentKey = '') {
  for (const key in obj) {
    if (!Object.prototype.hasOwnProperty.call(obj, key)) {
      continue;
    }
    const value = obj[key];
    const fullKey = parentKey ? `${parentKey}[${key}]` : key;

    if (value instanceof File || value instanceof Blob) {
      fd.append(fullKey, value);
    } else if (Array.isArray(value)) {
      value.forEach((v, i) => {
        if (v instanceof File || v instanceof Blob) {
          fd.append(`${fullKey}[${i}]`, v);
        } else if (typeof v === 'object') {
          objectToFormData(v, fd, `${fullKey}[${i}]`);
        } else {
          fd.append(`${fullKey}[${i}]`, v);
        }
      });
    } else if (typeof value === 'object' && value !== null) {
      objectToFormData(value, fd, fullKey);
    } else {
      fd.append(fullKey, value);
    }
  }
  return fd;
}

// ===== 通用回應解析 =====

/**
 * 解析標準格式回應（新版 API）
 * 處理 { success, message, data } 或 { Error: ["..."] } 兩種格式
 */
const parseStandardResponse = (data) => {
  // 後端錯誤格式：{ Error: ["訊息"] }，沒有 success 欄位
  const hasError = data.Error !== undefined;
  const isSuccess = hasError ? false : (data.success ?? true);
  const message = hasError
    ? (Array.isArray(data.Error) ? data.Error[0] : data.Error)
    : data.message;
  return {
    result: isSuccess,
    data: data.data,
    message: message || data.message,
    errorCode: data.errorCode,
    errors: data.errors
  };
};

// ===== 常用方法封裝 =====

/**
 * GET 請求
 */
const Get = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.get(url, { params, ...option });
    if (
      option.responseType === 'blob' &&
      res.headers?.['content-disposition'].includes('filename=')
    ) {
      return {
        result: res.status >= 200 && res.status < 300,
        data: res.data,
        message: '',
        rtnCode: res.status,
        headers: res.headers
      };
    }
    // 處理 blob/arraybuffer 回應類型 (檔案下載)
    else if (option.responseType === 'blob' || option.responseType === 'arraybuffer') {
      return {
        result: res.status >= 200 && res.status < 300,
        data: res.data,
        message: '',
        rtnCode: res.status
      };
    }

    // JSON 回應處理（兼容多種後端格式）
    // 1. 檢查是否為 rtnCode 格式（舊版 VB API，僅登入 API 使用）
    // 2. 否則使用標準 success 格式（所有其他 API）
    const hasRtnCode = res.data.rtnCode !== undefined;

    if (hasRtnCode) {
      // rtnCode 格式（舊版 VB API）
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;

      return {
        result: isSuccess,
        data: res.data.data,
        message: res.data.rtnMsg,
        rtnCode,
        rtnMsg: res.data.rtnMsg
      };
    } else {
      // 標準格式（新版 API）
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    // 處理 blob 錯誤回應
    if (option.responseType === 'blob' && err.response?.data instanceof Blob) {
      try {
        const errorText = await err.response.data.text();
        const errorJson = JSON.parse(errorText);
        return {
          result: false,
          data: null,
          message: errorJson.rtnMsg || errorJson.message || '下載失敗',
          rtnCode: err.response.status
        };
      } catch {
        return {
          result: false,
          data: null,
          message: '下載失敗',
          rtnCode: err.response?.status || 500
        };
      }
    }

    return {
      result: false,
      data: '',
      message: err.response?.data?.rtnMsg || err.response?.data?.message || '請求失敗',
      rtnCode: err.response?.data?.rtnCode || err.response?.status
    };
  }
};

/**
 * POST 請求
 */
const Post = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.post(url, params, { ...option });

    // JSON 回應處理（兼容多種後端格式）
    // 1. 檢查是否為 rtnCode 格式（舊版 VB API，僅登入 API 使用）
    // 2. 否則使用標準 success 格式（所有其他 API）
    const hasRtnCode = res.data.rtnCode !== undefined;

    if (hasRtnCode) {
      // rtnCode 格式（舊版 VB API）
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;

      return {
        result: isSuccess,
        data: res.data.data,
        message: res.data.rtnMsg,
        rtnCode,
        rtnMsg: res.data.rtnMsg
      };
    } else {
      // 標準格式（新版 API）
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    /* eslint-disable no-console */
    console.error('========================================');
    console.error('❌ [API Error] POST', url);
    console.error('========================================');
    console.error('錯誤物件:', err);
    console.error('回應狀態:', err.response?.status);
    console.error('回應資料:', err.response?.data);
    console.error('錯誤訊息:', err.message);
    console.error('========================================');
    /* eslint-enable no-console */

    if (err.response) {
      // 伺服器有回應（4xx, 5xx）
      const errorData = err.response.data || {};
      const errorMessage =
        errorData.rtnMsg ||
        errorData.message ||
        errorData.Message ||
        errorData.error ||
        errorData.title ||
        `請求失敗 (${err.response.status})`;

      return {
        result: false,
        data: errorData.data || null,
        message: errorMessage,
        rtnCode: err.response.status,
        error: errorData // 保留完整錯誤資訊
      };
    }

    // 網路錯誤或其他錯誤
    return {
      result: false,
      data: null,
      message: err.message || '網路連線異常',
      rtnCode: 0,
      error: err
    };
  }
};

/**
 * POST 請求（使用 FormData）
 */
const PostBody = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.post(url, objectToFormData(params), { ...option });
    const hasRtnCode = res.data.rtnCode !== undefined;
    if (hasRtnCode) {
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;
      return { result: isSuccess, data: res.data.data, message: res.data.rtnMsg, rtnCode, rtnMsg: res.data.rtnMsg };
    } else {
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    return { result: false, data: '', message: err.response?.data?.message || err.response?.data?.rtnMsg || '請求失敗', errorCode: err.response?.data?.errorCode };
  }
};

/**
 * PUT 請求
 */
const Put = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.put(url, params, { ...option });
    const hasRtnCode = res.data.rtnCode !== undefined;
    if (hasRtnCode) {
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;
      return { result: isSuccess, data: res.data.data, message: res.data.rtnMsg, rtnCode, rtnMsg: res.data.rtnMsg };
    } else {
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    return { result: false, data: '', message: err.response?.data?.message || err.response?.data?.rtnMsg || '請求失敗', errorCode: err.response?.data?.errorCode };
  }
};

/**
 * PUT 請求（使用 FormData）
 */
const PutBody = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.put(url, objectToFormData(params), { ...option });
    const hasRtnCode = res.data.rtnCode !== undefined;
    if (hasRtnCode) {
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;
      return { result: isSuccess, data: res.data.data, message: res.data.rtnMsg, rtnCode, rtnMsg: res.data.rtnMsg };
    } else {
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    return { result: false, data: '', message: err.response?.data?.message || err.response?.data?.rtnMsg || '請求失敗', errorCode: err.response?.data?.errorCode };
  }
};

/**
 * DELETE 請求
 */
const Delete = async (url, params = {}, option = {}) => {
  try {
    const res = await axiosApi.delete(url, { params, ...option });
    const hasRtnCode = res.data.rtnCode !== undefined;
    if (hasRtnCode) {
      const rtnCode = res.data.rtnCode;
      const isSuccess = rtnCode === '0' || rtnCode === 0;
      return { result: isSuccess, data: res.data.data, message: res.data.rtnMsg, rtnCode, rtnMsg: res.data.rtnMsg };
    } else {
      return parseStandardResponse(res.data);
    }
  } catch (err) {
    return { result: false, data: '', message: err.response?.data?.message || err.response?.data?.rtnMsg || '請求失敗', errorCode: err.response?.data?.errorCode };
  }
};

export { Get, Post, PostBody, Put, PutBody, Delete };
