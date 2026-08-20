import * as serverApi from './serverApi';

// 取得 PxxtCode
export const getAllPxxtCode = async ({ subSys }) => {
  try {
    return await serverApi.Get(`/api/ims/getAllPxxtCode/${subSys}`, {}, { usePrefix: false });
  } catch {
    return { result: false, data: null };
  }
};

// 登入api (備用，主要使用 request.js 中的 login 函數)
export const loginApi = async (params) => {
  try {
    return await serverApi.Post('/api/loginHandler', params, { usePrefix: false });
  } catch {
    return { result: false, data: null };
  }
};

// 取得初始化userInfo
export const initialUserData = async () => {
  try {
    return await serverApi.Post('/api/initalUserData', {}, { usePrefix: false });
  } catch {
    return { result: false, data: null };
  }
};

// 保持向後兼容性
export const initalUserData = initialUserData;
