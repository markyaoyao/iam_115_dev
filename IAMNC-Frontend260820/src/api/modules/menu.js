import * as serverApi from './serverApi';

// API 路徑前綴：localhost 需要 /iamncbff，其他環境不需要（因為環境變數已包含 /iamncbff）
const isLocalhost = import.meta.env.VITE_API_URL?.includes('localhost');
const prefix = isLocalhost ? '/iamncbff' : '';

// 取得用戶選單權限
export const getUserMenus = async () => {
  try {
    return await serverApi.Get(`${prefix}/iamnc0001n01/menu`);
  } catch (error) {
    // console.warn('getUserMenus API 調用失敗:', error);
    return { result: false, data: null, error: error.message };
  }
};