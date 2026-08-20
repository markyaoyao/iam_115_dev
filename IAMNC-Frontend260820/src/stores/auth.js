import { computed, ref, reactive, readonly } from 'vue';
import { defineStore } from 'pinia';
import { useRouter } from 'vue-router';
import { usePermissionStore } from './permission';

import {
  adValidation,
  tokenLogin,
  userbyKeyIdGet,
  logoutHandler
  // getRouterInfo 不需要，登入時會一起回傳 routerInfo
} from '@/api/modules/request';

import { useMenuStore } from './menu';

// ========================================
// authContext 整合：LocalStorage 管理
// ========================================
const STORAGE_KEY = 'iamnc_auth_context';

// 精簡狀態：只保留需求欄位
const baseAuthState = () => ({
  userId: null,
  userName: null,
  loginBranchCode: null,
  branchCode: null,
  ouId: null,
  ouName: null,
  orgLevelId: null,
  token: null
});

// 從 localStorage 讀取已保存的認證資訊
function loadAuthFromStorage() {
  try {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (stored) {
      const data = JSON.parse(stored);
      return data;
    }
  } catch (error) {
    /* eslint-disable no-console */
    console.error('載入認證資訊失敗:', error);
    /* eslint-enable no-console */
  }
  return baseAuthState();
}

// 將認證資訊保存到 localStorage
function saveAuthToStorage(ctx) {
  try {
    const data = {
      userId: ctx.userId,
      userName: ctx.userName,
      loginBranchCode: ctx.loginBranchCode,
      branchCode: ctx.branchCode,
      ouId: ctx.ouId,
      ouName: ctx.ouName,
      orgLevelId: ctx.orgLevelId,
      token: ctx.token
    };
    localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
  } catch (error) {
    /* eslint-disable no-console */
    console.error('保存認證資訊失敗:', error);
    /* eslint-enable no-console */
  }
}

// 清除 localStorage 中的認證資訊
function clearAuthFromStorage() {
  try {
    localStorage.removeItem(STORAGE_KEY);
  } catch (error) {
    /* eslint-disable no-console */
    console.error('清除認證資訊失敗:', error);
    /* eslint-enable no-console */
  }
}

// 全域 authContext 單例 - 初始化時從 localStorage 讀取
export const authContext = reactive(loadAuthFromStorage());

// 向下相容：保留 branchCode 存取器
Object.defineProperty(authContext, 'branchCode', {
  enumerable: true,
  configurable: true,
  get() {
    return authContext.loginBranchCode;
  },
  set(v) {
    authContext.loginBranchCode = v;
  }
});

// 只讀版本
export const authReadonly = readonly(authContext);

// 派生值
export const isAuthenticated = computed(() => !!authContext.userId && !!authContext.token);

/** 重置 authContext - 同時清除 localStorage */
export function resetAuthContext(ctx = authContext, fields) {
  const fresh = baseAuthState();
  if (!fields || fields.length === 0) {
    // 完全重置：清空所有欄位並清除 localStorage
    Object.keys(fresh).forEach((k) => (ctx[k] = fresh[k]));
    clearAuthFromStorage();
    return;
  }
  // 部分重置：只重置指定欄位
  fields.forEach((f) => {
    if (f in fresh) {
      ctx[f] = fresh[f];
    }
  });
  // 部分重置後，同步更新 localStorage
  saveAuthToStorage(ctx);
}

/** 套用登入 payload - 同時保存到 localStorage */
export function applyAuthPayload(payload = {}, ctx = authContext) {
  const fresh = baseAuthState();
  Object.keys(fresh).forEach((k) => {
    if (payload[k] !== undefined) {
      ctx[k] = payload[k];
    }
  });
  // 相容：若外部仍傳 branchCode 也接受
  if (payload.branchCode !== undefined && ctx.loginBranchCode == null) {
    ctx.loginBranchCode = payload.branchCode;
  }
  // 保存到 localStorage
  saveAuthToStorage(ctx);
  return ctx;
}

/** 設定使用者資訊到 authContext */
export function setUserInfoToContext(userInfo, ctx = authContext) {
  if (userInfo) {
    if (userInfo.userId) {
      ctx.userId = userInfo.userId;
    }
    if (userInfo.userName) {
      ctx.userName = userInfo.userName;
    }
    // 支援多種 branchCode 欄位名稱
    if (userInfo.branchCode) {
      ctx.loginBranchCode = userInfo.branchCode;
      ctx.branchCode = userInfo.branchCode;
    } else if (userInfo.loginBranchCode) {
      ctx.loginBranchCode = userInfo.loginBranchCode;
      ctx.branchCode = userInfo.loginBranchCode;
    } else if (userInfo.orgCode) {
      ctx.loginBranchCode = userInfo.orgCode;
      ctx.branchCode = userInfo.orgCode;
    }

    // 新增：保存完整的使用者資訊
    // 支援 ouId/orgId 兩種欄位名稱
    if (userInfo.ouId) {
      ctx.ouId = userInfo.ouId;
    } else if (userInfo.orgId) {
      ctx.ouId = userInfo.orgId;
    }
    // 支援 ouName/orgName 兩種欄位名稱
    if (userInfo.ouName) {
      ctx.ouName = userInfo.ouName;
    } else if (userInfo.orgName) {
      ctx.ouName = userInfo.orgName;
    }
    if (userInfo.orgLevelId !== undefined) {
      ctx.orgLevelId = userInfo.orgLevelId;
    }

    // 保存到 localStorage
    saveAuthToStorage(ctx);
  }
}

/**
 * 從 localStorage 的 userInfo 補充缺少的資訊到 authContext
 * 用於處理刷新頁面或導航後資料不完整的情況
 */
export function ensureAuthContext() {
  try {
    const storedUserInfo = localStorage.getItem('userInfo');
    if (storedUserInfo) {
      const userInfo = JSON.parse(storedUserInfo);

      // 只在缺少資料時補充
      if (!authContext.ouId && userInfo.orgId) {
        authContext.ouId = userInfo.orgId;
      }
      if (!authContext.ouName && userInfo.orgName) {
        authContext.ouName = userInfo.orgName;
      }
      if (!authContext.userName && userInfo.userName) {
        authContext.userName = userInfo.userName;
      }
      if (!authContext.loginBranchCode && userInfo.branchCode) {
        authContext.loginBranchCode = userInfo.branchCode;
        authContext.branchCode = userInfo.branchCode;
      }
      if (authContext.orgLevelId === undefined && userInfo.orgLevelId !== undefined) {
        authContext.orgLevelId = userInfo.orgLevelId;
      }

      // 保存到 localStorage
      saveAuthToStorage(authContext);
    }
  } catch (e) {
    /* eslint-disable no-console */
    console.warn('[ensureAuthContext] 無法從 localStorage 補充 userInfo:', e);
    /* eslint-enable no-console */
  }
}

// ========================================
// Pinia Store 定義
// ========================================

export const useAuthStore = defineStore('auth', () => {
  const router = useRouter();
  const menuStore = useMenuStore();

  // ========================================
  // 狀態管理
  // ========================================
  const isValidated = ref(false);
  const userId = ref(null);
  const token = ref(null);
  const userInfo = ref(null);
  const menuInfo = ref({});

  // ========================================
  // Computed
  // ========================================
  const getToken = computed(() => token.value);
  const getUserInfo = computed(() => userInfo.value);
  const getMenuInfo = computed(() => menuInfo.value);

  // ========================================
  // Token 管理
  // ========================================
  /**
   * 將 token 保存到 localStorage 和 authContext
   */
  const setToken = (newToken) => {
    // 1. 保存到 Pinia store
    token.value = newToken;

    // 2. 保存到 localStorage（router guard 使用）
    localStorage.setItem('iamncToken', newToken);

    // 3. 同步到 authContext
    authContext.token = newToken;
    saveAuthToStorage(authContext);
  };

  /**
   * 清除 token 和用戶資訊（包含 authContext）
   */
  const clearToken = () => {
    // 1. 清除 Pinia store
    token.value = null;
    userInfo.value = null;
    menuInfo.value = {};

    // 2. 清除 localStorage
    localStorage.removeItem('iamncToken');
    localStorage.removeItem('userInfo');
    localStorage.removeItem('menuInfo');

    // 3. 清除 authContext（包含 iamnc_auth_context）
    resetAuthContext();
  };

  /**
   * 寫入 userInfo
   */
  function setUserInfo(info) {
    userInfo.value = info;
  }

  // ========================================
  // 認證流程
  // ========================================
  /**
   * 1️⃣ AD 驗證
   * 流程：
   * - AD 驗證成功後直接取得 token 並登入（已移除雙因子認證）
   */
  const adValidationApi = async (sendData) => {
    const { result, data, message } = await adValidation(sendData);
    if (result) {
      if (message === 'AD取得userid') {
        // ⭐ AD 驗證成功：直接使用 token 登入，跳過雙因子認證
        userId.value = data;

        // 直接使用 id_token 進行 tokenLogin
        const tokenResult = await tokenLogin({ tokendata: sendData.tokendata });

        if (tokenResult.result && tokenResult.data) {
          setToken(tokenResult.data);

          // 載入用戶資訊和選單，包含 Router 資訊
          const loadSuccess = await loadUserData();

          if (loadSuccess) {
            // 只有在成功取得用戶資料和 Router 資訊後才跳轉
            router.replace({ name: 'Main' });
            return { success: true, phase: 'complete', skipMFA: true };
          } else {
            return { success: false, message: '載入用戶資料或 Router 資訊失敗' };
          }
        } else {
          return { success: false, message: tokenResult.message || 'Token 登入失敗' };
        }
      } else {
        // 向下相容：如果後端直接返回 token
        setToken(data);

        // 載入用戶資訊和選單，包含 Router 資訊
        const loadSuccess = await loadUserData();

        if (loadSuccess) {
          router.replace({ name: 'Main' });
          return { success: true, phase: 'complete' };
        } else {
          return { success: false, message: '載入用戶資料或 Router 資訊失敗' };
        }
      }
    } else {
      return { success: false, message };
    }
  };

  /**
   * 雙因子登入
   * 使用 accessToken 進行登入
   */

  const tokenLoginApi = async (accessToken) => {
    const { result, data, message, error, rtnCode } = await tokenLogin({ tokendata: accessToken });

    /* eslint-disable no-console */
    if (error) {
      console.error('❌ tokenLogin 失敗:', error);
    }

    if (!result || !data) {
      console.error(
        '❌ /tokenLogin 失敗 - HTTP 狀態碼:',
        rtnCode,
        '錯誤訊息:',
        message || '未知錯誤'
      );

      // 針對 500 錯誤給出更明確的提示
      if (rtnCode === 500) {
        console.error('💡 500 錯誤建議：檢查後端 API log 或聯繫後端工程師協助排查');
      }
    }
    /* eslint-enable no-console */

    if (result) {
      setToken(data); // 統一由 setToken 同步 store + authContext + localStorage

      /* eslint-disable no-console */
      console.log('[Auth] 開始載入使用者資料...');
      /* eslint-enable no-console */

      // 載入用戶資訊和選單，包含 Router 資訊
      const loadSuccess = await loadUserData();

      if (loadSuccess) {
        // 只有在成功取得用戶資料和 Router 資訊後才跳轉
        router.replace({ name: 'Main' });
        return { success: true };
      } else {
        return { success: false, message: '載入用戶資料或 Router 資訊失敗' };
      }
    } else {
      /* eslint-disable no-console */
      console.error('[Auth] tokenLogin 失敗:', message || '未知錯誤');
      /* eslint-enable no-console */

      // 回傳更詳細的錯誤訊息
      const errorMsg =
        message || (rtnCode === 500 ? '伺服器內部錯誤，請聯繫後端工程師' : '登入失敗');

      return { success: false, message: errorMsg, rtnCode, error };
    }
  };

  /**
   * 3️⃣ 載入用戶資料和選單
   * 使用 token 從後端取得用戶資訊和選單權限
   */
  const loadUserData = async () => {
    if (!token.value) {
      return false;
    }

    try {
      // 步驟 1: 取得用戶資訊和選單
      const response = await userbyKeyIdGet(token.value);

      // 檢查 response.data 中是否有 userInfo 和 menuInfo
      if (
        response &&
        response.rtnCode === '0' &&
        response.data?.userInfo &&
        response.data?.menuInfo
      ) {
        // 設定用戶資訊
        userInfo.value = response.data.userInfo;
        menuInfo.value = response.data.menuInfo;

        // 💾 保存到 localStorage
        localStorage.setItem('userInfo', JSON.stringify(response.data.userInfo));
        localStorage.setItem('menuInfo', JSON.stringify(response.data.menuInfo));

        // 同步更新 authContext（用於全域認證狀態）- 保存完整的 userInfo
        setUserInfoToContext(response.data.userInfo);
        // 同時設置 token
        authContext.token = token.value;
        saveAuthToStorage(authContext);

        // 載入選單到 menuStore
        if (response.data.menuInfo) {
          menuStore.setRawMenuData(response.data.menuInfo);
        }

        // ⭐ 步驟 2: 處理 Router 資訊（從登入 API 回傳的 routerInfo）
        const permissionStore = usePermissionStore();

        if (response.data.routerInfo && response.data.routerInfo.length > 0) {
          /* eslint-disable no-console */
          console.log('========================================');
          console.log('📡 [Auth] 使用登入時回傳的 routerInfo');
          console.log('========================================');
          console.log('動態路由數量:', response.data.routerInfo.length);
          console.log('routerInfo 內容:', response.data.routerInfo);
          console.log('========================================');
          /* eslint-enable no-console */

          // 設定動態路由並儲存到 sessionStorage
          const userRouter = [...response.data.routerInfo];
          permissionStore.SET_DYNMIC_MENUS(userRouter);

          /* eslint-disable no-console */
          console.log('✅ [Auth] 動態路由已儲存到 sessionStorage.MENU');
          /* eslint-enable no-console */
        } else {
          /* eslint-disable no-console */
          console.warn('[Auth] 登入 API 未回傳 routerInfo，將使用空路由');
          /* eslint-enable no-console */
        }

        // 初始化路由
        await permissionStore.initAuthRoute();

        /* eslint-disable no-console */
        console.log('✅ [Auth] 動態路由已初始化');
        console.log('========================================');
        /* eslint-enable no-console */

        return true;
      } else {
        // Token 無效，清除並跳轉登入頁
        clearToken();
        router.push({ name: 'login' });
        return false;
      }
    } catch (error) {
      /* eslint-disable no-console */
      console.error('[Auth] 載入用戶資料失敗:', error);
      /* eslint-enable no-console */
      clearToken();
      router.push({ name: 'login' });
      return false;
    }
  };

  /**
   * 4️⃣ 初始化
   * 頁面載入時檢查 localStorage 中的 token 和用戶資料
   */
  const inital = async () => {
    const localToken = localStorage.getItem('iamncToken');

    if (!localToken) {
      return;
    }

    token.value = localToken;

    // 嘗試從 localStorage 讀取已保存的用戶資料和選單
    try {
      const savedUserInfo = localStorage.getItem('userInfo');
      const savedMenuInfo = localStorage.getItem('menuInfo');

      if (savedUserInfo && savedMenuInfo) {
        // 如果 localStorage 有資料，直接使用
        userInfo.value = JSON.parse(savedUserInfo);
        menuInfo.value = JSON.parse(savedMenuInfo);

        // 同步更新 authContext - 使用 setUserInfoToContext 保留完整資訊
        setUserInfoToContext(userInfo.value);
        authContext.token = token.value;
        saveAuthToStorage(authContext);

        // 載入選單到 menuStore
        if (menuInfo.value) {
          menuStore.setRawMenuData(menuInfo.value);
        }
      } else {
        // ⚠️ localStorage 沒有用戶資料
        // 不管是本機還是生產環境，都不自動呼叫 API
        // 清除 token 讓路由守衛導向登入頁
        /* eslint-disable no-console */
        console.log('ℹ️ [Auth inital] localStorage 缺少用戶資料或選單（首次訪問或已登出）');
        /* eslint-enable no-console */

        // 清除不完整的 token
        clearToken();
      }
    } catch (error) {
      // 如果讀取或解析失敗，清除資料並要求重新登入
      /* eslint-disable no-console */
      console.error('[Auth inital] 載入 localStorage 資料失敗:', error);
      console.log('ℹ️ localStorage 資料損壞，清除 token 並導向登入頁');
      /* eslint-enable no-console */

      // 清除損壞的資料
      clearToken();
    }
  };

  /**
   * 5️⃣ 登出
   * 清除所有認證資訊並跳轉登入頁
   */
  const logout = async () => {
    try {
      // 🔧 多管道取得 token 和 userId（確保不遺漏）
      const currentToken = token.value || authContext.token || localStorage.getItem('iamncToken');

      const currentUserId =
        userInfo.value?.userId ||
        authContext.userId ||
        (() => {
          try {
            const stored = localStorage.getItem('userInfo');
            return stored ? JSON.parse(stored).userId : null;
          } catch {
            return null;
          }
        })();

      // 🔧 檢查是否為 Mock Token，如果是則跳過 API 呼叫
      const isMockToken = currentToken?.startsWith('mock_token_');

      /* eslint-disable no-console */
      console.log('========================================');
      console.log('🚪 [Auth] 執行登出');
      console.log('   token:', currentToken ? `${currentToken.substring(0, 20)}...` : '(無)');
      console.log('   userId:', currentUserId || '(無)');
      console.log('   isMockToken:', isMockToken);
      console.log('========================================');
      /* eslint-enable no-console */

      // 呼叫後端登出 API（Mock Token 跳過）
      if (currentToken && currentUserId && !isMockToken) {
        /* eslint-disable no-console */
        console.log('📤 [Auth] 呼叫登出 API...');
        /* eslint-enable no-console */
        await logoutHandler({
          keyId: currentToken,
          userId: currentUserId
        });
        /* eslint-disable no-console */
        console.log('✅ [Auth] 登出 API 呼叫成功');
        /* eslint-enable no-console */
      } else if (isMockToken) {
        /* eslint-disable no-console */
        console.log('🧪 [Auth] Mock Token 登出，跳過 API 呼叫');
        /* eslint-enable no-console */
      } else {
        /* eslint-disable no-console */
        console.warn('⚠️ [Auth] 缺少 token 或 userId，跳過登出 API');
        console.warn('   token.value:', token.value);
        console.warn('   authContext.token:', authContext.token);
        console.warn('   localStorage iamncToken:', localStorage.getItem('iamncToken'));
        console.warn('   userInfo.value?.userId:', userInfo.value?.userId);
        console.warn('   authContext.userId:', authContext.userId);
        /* eslint-enable no-console */
      }

      // 清除動態router 相關
      usePermissionStore().resetPermissionStore();
    } catch (error) {
      /* eslint-disable no-console */
      console.error('[Auth] 登出 API 呼叫失敗:', error);
      /* eslint-enable no-console */
    } finally {
      // 無論 API 成功與否，都清除本地資料
      clearToken();

      // 設置登出標記（本機開發用）
      sessionStorage.setItem('hasLoggedOut', 'true');

      // 清除選單
      menuStore.clearMenus();

      // 跳轉到登入頁
      router.push({ name: 'login' }).then(() => {
        // 跳轉完成後，清除所有 localStorage
        localStorage.clear();
      });
    }
  };

  // ========================================
  // 舊程式（已註解，保留參考）
  // ========================================
  // // 載入userInfo 和選單權限
  // const getUserData = async () => {
  //   if (!token.value) {
  //     return;
  //   }
  //   const { result, data } = await initalUserData();
  //   if (result) {
  //     userInfo.value = data;

  //     // 同步更新 authContext
  //     applyAuthPayload({
  //       userId: data.userId || data.empId || data.id,
  //       loginBranchCode: data.branchCode || data.orgCode || data.unitCode,
  //       token: token.value
  //     });

  //     // 載入用戶選單權限
  //     await menuStore.loadUserMenus();
  //   }
  // };  // ========================================
  // ❌ 以下登入方式已停用（IAM 不需要）
  // ========================================

  /**
   * ❌ 公文卡 HiCOS 登入（已停用）
   */
  // const hicosLoginApi = async (sendData) => {
  //   // 已移除，IAM 不需要公文卡登入
  // };

  /**
   * ❌ Email 取得 OTP（已停用）
   */
  // const emailGetkeyApi = async () => {
  //   // 已移除，IAM 不需要 Email OTP
  // };

  /**
   * ❌ Email OTP 驗證（已停用）
   */
  // const emailVerificationApi = async (otpCode) => {
  //   // 已移除，IAM 不需要 Email OTP
  // };

  /**
   * ❌ 憑證登入（已停用）
   */
  // const cardLoginApi = async () => {
  //   // 已移除，IAM 不需要憑證登入
  // };

  // ========================================
  // 表單驗證相關（需要從原始代碼中恢復）
  // ========================================
  const errors = ref({
    user: '',
    password: '',
    verification: ''
  });

  const verificationCode = ref('');

  const validateUser = (user) => {
    if (!user) {
      errors.value.user = '請輸入使用者帳號';
    } else {
      errors.value.user = '';
    }
  };

  const validatePassword = (password) => {
    if (!password) {
      errors.value.password = '請輸入密碼';
    } else {
      errors.value.password = '';
    }
  };

  const validateVerification = (inputCode) => {
    if (!inputCode) {
      errors.value.verification = '請輸入驗證碼';
    } else if (inputCode !== verificationCode.value) {
      errors.value.verification = '驗證碼錯誤';
    } else {
      errors.value.verification = '';
    }
  };

  const generateCode = () => {
    const code = Math.random().toString(36).substring(2, 6).toUpperCase();
    verificationCode.value = code;
    return code;
  };

  /**
   * 🧪 本機測試登入（Mock Login）
   * 僅用於開發/測試環境
   * ⚠️ 不打 API，使用靜態路由和 Mock 資料
   */
  const mockLogin = async (mockData = {}) => {
    const {
      userId: mockUserId = 'TEST001',
      userName = '測試使用者',
      branchCode = '1',
      loginBranchCode = '1'
    } = mockData;

    try {
      // 生成 Mock Token
      const mockToken = `mock_token_${mockUserId}_${Date.now()}`;

      // 設定認證資訊
      userId.value = mockUserId;
      setToken(mockToken);

      // 設定使用者資訊（使用 Mock 資料）
      userInfo.value = {
        userId: mockUserId,
        userName,
        branchCode,
        loginBranchCode,
        email: `${mockUserId}@test.nhi.gov.tw`,
        ouId: 'MOCK_OU',
        ouName: '測試組織',
        orgLevelId: '1'
      };

      // 💾 保存到 localStorage
      localStorage.setItem('userInfo', JSON.stringify(userInfo.value));

      // Mock 選單資訊（✅ 名稱與 constant-route.js 的 meta.title 一致）
      const mockMenuInfo = {
        isMock: true,
        normalMenus: [],
        // ✅ 使用樹狀結構，符合 API 格式，functionName 與 constant-route.js 一致
        functionsData: [
          // 第一層：主分類（ROOT 下的子節點）
          {
            functionId: 'IAM10000',
            functionName: '基本資料管理',
            programPath: '',
            parentFunctionId: 'ROOT',
            sortOrder: '01'
          },
          {
            functionId: 'IAM20000',
            functionName: '電子化權限申請審查管理',
            programPath: '',
            parentFunctionId: 'ROOT',
            sortOrder: '02'
          },
          {
            functionId: 'IAM30000',
            functionName: '審查作業',
            programPath: '',
            parentFunctionId: 'ROOT',
            sortOrder: '03'
          },
          {
            functionId: 'IAM40000',
            functionName: '系統維護作業',
            programPath: '',
            parentFunctionId: 'ROOT',
            sortOrder: '04'
          },

          // 第二層：基本資料管理下的功能（與 constant-route.js 的 meta.title 一致）
          {
            functionId: 'IAMNC1010',
            functionName: '應用系統定義',
            programPath: '/IAMNC1010S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '01'
          },
          {
            functionId: 'IAMNC1020',
            functionName: '程式功能設定',
            programPath: '/IAMNC1020S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '02'
          },
          {
            functionId: 'IAMNC1030',
            functionName: '角色基本資料',
            programPath: '/IAMNC1030S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '03'
          },
          {
            functionId: 'IAMNC1031',
            functionName: '角色與程式功能對照',
            programPath: '/IAMNC1031S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '04'
          },
          {
            functionId: 'IAMNC1040',
            functionName: '組織基本資料',
            programPath: '/IAMNC1040S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '05'
          },
          {
            functionId: 'IAMNC1050',
            functionName: '使用者資料',
            programPath: '/IAMNC1050S01',
            parentFunctionId: 'IAM10000',
            sortOrder: '06'
          },

          // 第二層：電子化權限申請審查管理下的功能（與 constant-route.js 的 meta.title 一致）
          {
            functionId: 'IAMNC2010',
            functionName: '(自訂)角色與功能權利申請作業',
            programPath: '/IAMNC2010S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '01'
          },
          {
            functionId: 'IAMNC2020',
            functionName: '使用者權限申請作業',
            programPath: '/IAMNC2020S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '02'
          },
          {
            functionId: 'IAMNC2030',
            functionName: '使用者帳號新增異動申請作業',
            programPath: '/IAMNC2030S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '03'
          },
          {
            functionId: 'IAMNC2040',
            functionName: '人員延長使用期限申請作業',
            programPath: '/IAMNC2040S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '04'
          },
          {
            functionId: 'IAMNC2050',
            functionName: '複製他人權限申請作業',
            programPath: '/IAMNC2050S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '05'
          },
          {
            functionId: 'IAMNC2060',
            functionName: '使用者帳號申請恢復使用申請作業',
            programPath: '/IAMNC2060S01',
            parentFunctionId: 'IAM20000',
            sortOrder: '06'
          },

          // 第二層：審查作業下的功能（與 constant-route.js 的 meta.title 一致）
          {
            functionId: 'IAMNC3000',
            functionName: '電子化權限審查入口網頁',
            programPath: '/IAMNC3000S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '01'
          },
          {
            functionId: 'IAMNC3001',
            functionName: '權限申請審查案件查詢作業',
            programPath: '/IAMNC3001S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '02'
          },
          // 以下審查頁面會被 shouldHidePage 過濾掉（excludedPaths）
          {
            functionId: 'IAMNC3010',
            functionName: '權限申請審查案件查詢作業',
            programPath: '/IAMNC3010S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '03'
          },
          {
            functionId: 'IAMNC3020',
            functionName: '使用者權限審查作業',
            programPath: '/IAMNC3020S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '04'
          },
          {
            functionId: 'IAMNC3030',
            functionName: '使用者帳號新增異動審查作業',
            programPath: '/IAMNC3030S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '05'
          },
          {
            functionId: 'IAMNC3040',
            functionName: '人員延長使用期限審查作業',
            programPath: '/IAMNC3040S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '06'
          },
          {
            functionId: 'IAMNC3050',
            functionName: '複製他人權限審查作業',
            programPath: '/IAMNC3050S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '07'
          },
          {
            functionId: 'IAMNC3060',
            functionName: '使用者帳號申請恢復使用審查作業',
            programPath: '/IAMNC3060S01',
            parentFunctionId: 'IAM30000',
            sortOrder: '08'
          },

          // 第二層：系統維護作業下的功能（與 constant-route.js 的 meta.title 一致）
          {
            functionId: 'IAMNC4010',
            functionName: '公告事項管理作業',
            programPath: '/IAMNC4010S01',
            parentFunctionId: 'IAM40000',
            sortOrder: '01'
          },
          {
            functionId: 'IAMNC4020',
            functionName: '作業畫面使用規定說明設定',
            programPath: '/IAMNC4020S01',
            parentFunctionId: 'IAM40000',
            sortOrder: '02'
          },
          {
            functionId: 'IAMNC4030',
            functionName: '使用者帳戶原則',
            programPath: '/IAMNC4030S01',
            parentFunctionId: 'IAM40000',
            sortOrder: '03'
          },
          {
            functionId: 'IAMNC4040',
            functionName: 'LOG紀錄查詢作業',
            programPath: '/IAMNC4040S01',
            parentFunctionId: 'IAM40000',
            sortOrder: '04'
          }
        ],
        rolesData: ['ADMIN']
      };
      localStorage.setItem('menuInfo', JSON.stringify(mockMenuInfo));
      menuInfo.value = mockMenuInfo;

      // 應用到 authContext
      applyAuthPayload({
        userId: userInfo.value.userId,
        userName: userInfo.value.userName,
        loginBranchCode: userInfo.value.loginBranchCode,
        token: mockToken
      });

      // 載入選單到 menuStore
      menuStore.setRawMenuData(mockMenuInfo);

      // ⭐ 使用靜態路由（不呼叫 API，不使用動態路由）
      const permissionStore = usePermissionStore();

      // 清空動態路由
      permissionStore.SET_DYNMIC_MENUS([]);

      // 只使用靜態路由初始化
      await permissionStore.initAuthRoute();

      // 跳轉到首頁
      router.replace({ name: 'Main' });

      return { success: true, message: 'Mock 登入成功（靜態路由）' };
    } catch (error) {
      /* eslint-disable no-console */
      console.error('❌ [Mock Login] 失敗:', error);
      /* eslint-enable no-console */
      return { success: false, message: error.message || '登入失敗' };
    }
  };

  // ========================================
  // 對外暴露的方法和狀態
  // ========================================
  return {
    isValidated,
    userId,

    // Token 管理
    setToken,
    clearToken,

    // 認證 API
    adValidationApi,
    tokenLoginApi,
    mockLogin,

    // 狀態和資訊
    getUserInfo,
    getMenuInfo,
    getToken,
    setUserInfo,

    // 生命週期
    inital,
    logout,

    // 表單驗證
    errors,
    verificationCode,
    generateCode,
    validateUser,
    validatePassword,
    validateVerification
  };
});
