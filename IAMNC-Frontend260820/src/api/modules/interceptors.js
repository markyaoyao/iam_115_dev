// import axios from 'axios';
// import { authContext } from '@/stores/auth';

// const axiosHttpInstance = axios.create({
//   baseURL: import.meta.env.VITE_API_URL,
//   timeout: 300000 // 30 秒超時（建議值，檔案上傳等操作需要更長時間）
// });

// // 請求攔截器
// axiosHttpInstance.interceptors.request.use(
//   (config) => {
//     // 1. 添加 token（如果存在）
//     const token = localStorage.getItem('iamncToken');
//     if (token) {
//       config.headers.Authorization = `Bearer ${token}`;
//     }

//     // 2. 添加登入者資訊到 HTTP Header（對應後端 BaseApiController.GetLoginContext()）
//     if (authContext.userId) {
//       config.headers['X-User-Id'] = authContext.userId;
//     }

//     if (authContext.loginBranchCode) {
//       config.headers['X-Branch-Code'] = authContext.loginBranchCode;
//     }

//     return config;
//   },
//   (err) => Promise.reject(err)
// );

// // 回應攔截器
// axiosHttpInstance.interceptors.response.use(
//   (response) => {
//     // 成功回應直接返回
//     return response;
//   },
//   (err) => {
//     // 錯誤處理
//     if (err.response) {
//       // 有收到 HTTP 回應（包括 4xx, 5xx）
//       const { status, data } = err.response;

//       // 區分 BFF 網路錯誤和後端 API 錯誤
//       if (data && data.errorCode) {
//         // BFF 層網路錯誤（無法連線到後端）
//         // eslint-disable-next-line no-console
//         console.error(`[BFF Error] ${data.errorCode}: ${data.message}`);

//         // 根據錯誤代碼處理
//         switch (data.errorCode) {
//           case 'PROXY_SERVICE_UNAVAILABLE':
//             err.message = '後端服務暫時無法使用，請稍後再試';
//             break;
//           case 'PROXY_GATEWAY_TIMEOUT':
//           case 'PROXY_NO_RESPONSE':
//             err.message = '後端服務回應超時，請稍後再試';
//             break;
//           case 'PROXY_INTERNAL_ERROR':
//           case 'PROXY_ERROR_HANDLER_FAILED':
//             err.message = '系統異常，請聯繫管理員';
//             break;
//           default:
//             err.message = data.message || '系統錯誤';
//         }
//       } else {
//         // 後端 API 的錯誤（直接透傳）
//         // eslint-disable-next-line no-console
//         console.error(`[API Error] Status ${status}:`, data);

//         // 提取後端的錯誤訊息（根據後端 API 格式調整）
//         err.message = data.Message || data.message || data.error || `請求失敗 (${status})`;
//       }

//       // 繼續傳播錯誤，讓調用方可以捕獲
//       return Promise.reject(err);
//     } else if (err.request) {
//       // 請求已發送但沒有收到回應（網路錯誤）
//       // eslint-disable-next-line no-console
//       console.error('[Network Error] No response received:', err.message);
//       err.message = '網路連線異常，請檢查網路';
//       return Promise.reject(err);
//     } else {
//       // 請求設定錯誤
//       // eslint-disable-next-line no-console
//       console.error('[Request Error]:', err.message);
//       return Promise.reject(err);
//     }
//   }
// );

// export default axiosHttpInstance;
