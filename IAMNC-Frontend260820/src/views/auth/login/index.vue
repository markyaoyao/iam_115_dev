<template>
  <div class="loginContainer">
    <div class="titleContent">
      <img :src="logoBlack" />
      <div class="title">
        {{ title }}
      </div>
    </div>
    <div class="content">
      <template v-if="!isInital">
        <!-- 初始畫面：僅提供 AD 驗證 -->
        <div class="adLogin">
          <BButton class="btn-login" @click="start"> AD驗證 </BButton>

          <!-- 本機測試登入區域（僅開發環境顯示） -->
          <div v-if="isDevelopment" class="mock-login-section">
            <!-- API 登入（快速選擇 + 手動輸入） -->
            <div class="quick-select">
              <div class="user-buttons">
                <BButton
                  v-for="user in quickUsers"
                  :key="user.userId"
                  class="btn-user"
                  size="sm"
                  variant="outline-primary"
                  @click="handleApiLogin(user.userId, user.loginBranchCode)"
                >
                  {{ user.userId }}
                </BButton>
              </div>
              <div class="input-group mt-2">
                <input
                  v-model="apiUserId"
                  type="text"
                  class="form-control"
                  placeholder="輸入 User ID (例: B150441)"
                  @keyup.enter="handleApiLoginFromInput"
                />
                <select v-model="apiBranchCode" class="form-control small">
                  <option disabled value="">請選擇分區別</option>
                  <option v-for="n in 7" :key="n - 1" :value="String(n - 1)">
                    {{ n - 1 }}
                  </option>
                </select>
                <BButton variant="success" @click="handleApiLoginFromInput"> API登入 </BButton>
              </div>
            </div>

            <!-- 假登入（Mock，不打 API） -->
            <BButton
              size="sm"
              variant="outline-secondary"
              class="mt-3"
              @click="showMockLogin = !showMockLogin"
            >
              {{ showMockLogin ? '隱藏MockLogin' : '顯示MockLogin' }}
            </BButton>
            <div v-show="showMockLogin" class="custom-input">
              <div class="input-group">
                <input
                  v-model="customUserId"
                  type="text"
                  class="form-control"
                  placeholder="輸入 User ID (例: B150441)"
                  @keyup.enter="handleCustomLogin"
                />
                <select v-model="customBranchCode" class="form-control small">
                  <option disabled value="">請選擇分區別</option>
                  <option v-for="n in 7" :key="n - 1" :value="String(n - 1)">
                    {{ n - 1 }}
                  </option>
                </select>
                <BButton variant="primary" @click="handleCustomLogin"> 登入 </BButton>
              </div>
            </div>
          </div>
        </div>
      </template>
      <template v-else>
        <!-- ⭐ AD 驗證成功：直接登入，不顯示雙因子認證畫面 -->
        <div class="ad-validation-success">
          <div class="alert alert-success">
            <i class="bi bi-check-circle-fill"></i>
            <strong>AD 驗證成功！</strong>
            <p>正在登入系統，請稍候...</p>
          </div>
        </div>
      </template>
    </div>
  </div>

  <footer>
    <div class="login_footer">
      <div class="logo_content">
        <div class="copyright" date-test="target">版權所有 非經授權禁止轉載</div>
      </div>
      <ul>
        <li v-for="(item, id) in footerLists" :key="id">
          <router-link :to="item.href">
            {{ item.subject }}
          </router-link>
        </li>
      </ul>
    </div>
  </footer>

  <!-- 登入頁面的全域 Alert（因為不在 DefaultLayout 內，需要獨立掛載） -->
  <GlobalAlert />

  <!-- Loading 遮罩 -->
  <Teleport to="body">
    <Transition name="fade">
      <div v-if="isLoading" class="loading-overlay">
        <div class="loading-content">
          <div class="loading-spinner"></div>
          <p class="loading-text">{{ loadingText }}</p>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { useKeycloakPopupAuth } from './utils/keycloakLogin';
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import logoBlack from '@/assets/images/logo_black.png';
import { useAuthStore, applyAuthPayload } from '@/stores/auth';
import { useMenuStore } from '@/stores/menu';
import { usePermissionStore } from '@/stores/permission';
import { useAlertStore } from '@/stores/alertStore';
import GlobalAlert from '@/components/common/Alert/GlobalAlert.vue';
import checkEnv from '@/composables/checkEnv';

const auth = useAuthStore();
const menuStore = useMenuStore();
const permissionStore = usePermissionStore();
const alertStore = useAlertStore();

// 檢查是否為開發環境（包含 localhost）
const isDevelopment = computed(() => {
  const env = checkEnv();
  const isLocal = window.location.hostname === 'localhost';
  const shouldShow = env === 'sit' || env === 'development' || env === 'localhost' || env === 'dev' || isLocal;

  // 除錯訊息
  /* eslint-disable no-console */
  // console.log('🔍 [登入頁面] 環境檢查:', {
  //   env,
  //   hostname: window.location.hostname,
  //   isLocal,
  //   shouldShowQuickLogin: shouldShow
  // });
  /* eslint-enable no-console */

  return shouldShow;
});

// 快速選擇使用者列表
const quickUsers = import.meta.env.DEV
  ? [
      { userId: 'B150441', loginBranchCode: '1', userName: '使用者1' },
      { userId: 'B110858', loginBranchCode: '1', userName: '使用者2' },
      { userId: 'B110805', loginBranchCode: '1', userName: '使用者3' },
      { userId: 'B111276', loginBranchCode: '1', userName: '使用者4' },
      { userId: 'B111523', loginBranchCode: '1', userName: '使用者5' }
    ]
  : [];

// 自訂使用者輸入
const customUserId = ref('');
const customBranchCode = ref('');
const showMockLogin = ref(false);

// API 登入輸入
const apiUserId = ref('');
const apiBranchCode = ref('');

const AUTHORIZATION_ENDPOINT = computed(() => {
  switch (checkEnv()) {
    case 'development':
      return 'https://med3keycloakdev.intra.nhi.gov.tw/realms/KAD/protocol/openid-connect/auth';
    case 'dev':
      return 'https://med3keycloakdev.intra.nhi.gov.tw/realms/KAD/protocol/openid-connect/auth';
    case 'sit':
      return 'https://med3keycloaksit.intra.nhi.gov.tw/realms/KAD/protocol/openid-connect/auth';
    case 'uat':
      return 'https://m3keycloakuat.intra.nhi.gov.tw/realms/KAD/protocol/openid-connect/auth';
    default:
      return 'https://med3keycloakt.intra.nhi.gov.tw/realms/KAD/protocol/openid-connect/auth';
  }
});

// 根據環境決定 redirect_uri 路徑前綴
const isLocalhost =
  window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1';
const pathPrefix = isLocalhost ? '' : '/iamnc0000';

const { startLogin } = useKeycloakPopupAuth({
  AUTHORIZATION_ENDPOINT: AUTHORIZATION_ENDPOINT.value,
  REDIRECT_URI: `${pathPrefix}/kad-callback.html`
});

const router = useRouter();

// Title 抬頭與主旨
const title = ref('醫療權限管理系統');

// PageClass 頁面樣式
const pageClass = ref('pageLogin');

// Footer 登入頁尾
const footerLists = ref([
  { id: '001', subject: '隱私權政策', href: '' },
  { id: '002', subject: '資訊安全政策', href: '' },
  { id: '003', subject: '政府網站資料開放宣告', href: '' }
]);

// AD 驗證流程狀態
const isInital = ref(false);

// Loading 狀態
const isLoading = ref(false);
const loadingText = ref('登入中，請稍候...');

/**
 * 開始 AD 驗證流程
 * ⭐ 已移除雙因子認證，AD 驗證成功後直接登入
 */
const start = async () => {
  /* eslint-disable no-console */
  console.log('========================================');
  console.log('🔐 [登入頁] 開始 AD 驗證流程');
  console.log('========================================');
  /* eslint-enable no-console */

  const payload = await startLogin();

  /* eslint-disable no-console */
  console.log('========================================');
  console.log('✅ [登入頁] 收到 KAD Callback 回傳');
  console.log('========================================');
  // console.log('完整 payload:', payload);
  console.log('');
  console.log('Token 資訊:');
  // console.log('  - access_token 長度:', payload.access_token?.length || 0);
  // console.log('  - refresh_token 長度:', payload.refresh_token?.length || 0);
  // console.log('  - id_token 長度:', payload.id_token?.length || 0);
  // console.log('  - token_type:', payload.token_type);
  // console.log('  - expires_in:', payload.expires_in);
  console.log('');
  // console.log('📋 完整 ID Token:');
  // console.log(payload.id_token);
  console.log('');

  // 儲存到 window 供測試
  // window.kadLoginPayload = payload;
  // console.log('💾 已儲存到 window.kadLoginPayload');
  console.log('========================================');
  /* eslint-enable no-console */

  if (payload.id_token) {
    /* eslint-disable no-console */
    console.log('');
    console.log('📡 [登入頁] 準備呼叫 adValidation API（跳過雙因子認證）...');
    // console.log('傳送參數:', { tokendata: payload.id_token.substring(0, 50) + '...' });
    /* eslint-enable no-console */

    // ⭐ 顯示 AD 驗證成功畫面（登入會在背景自動完成）
    isInital.value = true;
    isLoading.value = true;
    loadingText.value = 'AD 驗證中，請稍候...';

    // 執行 AD 驗證（會自動完成登入並跳轉）
    const result = await auth.adValidationApi({ tokendata: payload.id_token });

    if (!result.success) {
      // 如果登入失敗，重置狀態並顯示錯誤訊息
      isInital.value = false;
      isLoading.value = false;
      alertStore.error(result.message || 'AD 驗證失敗，請重試');
    }
    // 成功的話會自動跳轉到 Main 頁面
  }
};

/**
 * 🔧 API 登入（統一入口）
 * 快速按鈕與手動輸入共用此函式
 * @param {string} userId - 使用者帳號
 * @param {string} branchCode - 分區別
 */
const handleApiLogin = async (userId, branchCode = '1') => {
  try {
    isLoading.value = true;
    loadingText.value = `登入中，請稍候...`;

    /* eslint-disable no-console */
    console.log('========================================');
    // console.log('🔧 [API 登入] userId:', userId, ', branchCode:', branchCode);
    console.log('========================================');
    /* eslint-enable no-console */

    const params = {
      userId,
      branchCode,
      busCode: 'IAM',
      systemCode: 'MED3'
    };

    const { login } = await import('@/api/modules/request');
    const response = await login(params);

    /* eslint-disable no-console */
    // console.log('📥 API 回應:', response);
    /* eslint-enable no-console */

    // ── 1. 檢查 API 回傳狀態 ──
    if (response.rtnCode !== '0') {
      alertStore.error(`登入失敗\n ${response.rtnMsg}`);
      return;
    }

    // ── 2. 檢查 token (data) ──
    const idKey = response.data;
    if (!idKey) {
      alertStore.error('登入失敗：API 未回傳 Token (idKey)');
      return;
    }

    // ── 3. 檢查 userInfo ──
    const userInfo = response.userInfo?.data?.userInfo;
    if (!userInfo || !userInfo.userId || !userInfo.branchCode) {
      /* eslint-disable no-console */
      console.error('❌ userInfo 不完整:', response.userInfo);
      /* eslint-enable no-console */
      alertStore.error('登入失敗：使用者資訊不完整，請聯繫系統管理員');
      return;
    }

    // ── 4. 檢查 menuInfo ──
    const menuInfo = response.userInfo?.data?.menuInfo;
    if (!menuInfo || !menuInfo.functionsData || menuInfo.functionsData.length === 0) {
      /* eslint-disable no-console */
      console.error('❌ menuInfo 不完整:', menuInfo);
      /* eslint-enable no-console */
      alertStore.error('登入失敗：您未被授權IAM功能權限，請聯繫系統管理員');
      return;
    }

    // ── 5. 檢查 routerInfo ──
    const routerData = response.routerInfo?.data;
    if (!routerData || routerData.length === 0) {
      /* eslint-disable no-console */
      console.error('❌ routerInfo 為空:', response.routerInfo);
      /* eslint-enable no-console */
      alertStore.error('登入失敗：無法取得路由權限資訊 (routerInfo)，請聯繫系統管理員');
      return;
    }

    // ── 所有檢查通過 — 保存登入狀態 ──
    /* eslint-disable no-console */
    // console.log('✅ 驗證通過:');
    // console.log('   🔑 token:', `${idKey.substring(0, 12)}...`);
    // console.log('   👤 userInfo:', userInfo.userId, userInfo.userName);
    // console.log(
    //   '   📋 menuInfo: functionsData ×',
    //   menuInfo.functionsData.length,
    //   ', rolesData ×',
    //   menuInfo.rolesData?.length || 0
    // );
    // console.log('   🗺️ routerInfo:', routerData ? `${routerData.length} 筆路由` : '(無)');
    /* eslint-enable no-console */

    // 補充 branchName（API 回傳 orgName 但 DefaultLayout 讀取 branchName）
    if (!userInfo.branchName && userInfo.orgName) {
      userInfo.branchName = userInfo.orgName;
    }

    // 統一由 setToken 同步 store + authContext + localStorage
    auth.setToken(idKey);

    // API 回傳的 userInfo 寫入 store
    auth.setUserInfo(userInfo);

    // 更新 authContext
    applyAuthPayload({
      userId: userInfo.userId,
      userName: userInfo.userName,
      ouId: userInfo.orgId,
      loginBranchCode: userInfo.branchCode,
      token: idKey
    });

    // 保存到 localStorage
    localStorage.setItem('userInfo', JSON.stringify(userInfo));
    localStorage.setItem('menuInfo', JSON.stringify(menuInfo));

    // 保存選單到 menuStore
    menuStore.setRawMenuData(menuInfo);

    // 設定動態 Router（routerInfo 包含完整的 meta.permissionsInfo）
    permissionStore.SET_DYNMIC_MENUS([...routerData]);
    await permissionStore.initAuthRoute();

    // 跳轉到首頁
    await router.push({ name: 'Main' });

    /* eslint-disable no-console */
    console.log('✅ 登入完成，已跳轉至首頁');
    /* eslint-enable no-console */
  } catch (error) {
    /* eslint-disable no-console */
    console.error('❌ API 登入錯誤:', error);
    /* eslint-enable no-console */
    alertStore.error(`Login API 發生錯誤：${error.message}`);
  } finally {
    isLoading.value = false;
  }
};

/**
 * 🔧 手動輸入 API 登入
 */
const handleApiLoginFromInput = () => {
  if (!apiUserId.value.trim()) {
    alertStore.info('請輸入 User ID');
    return;
  }
  handleApiLogin(apiUserId.value.trim(), apiBranchCode.value || '1');
};

/**
 * 🧪 自訂使用者登入
 */
const handleCustomLogin = async () => {
  if (!customUserId.value.trim()) {
    alertStore.info('請輸入 User ID');
    return;
  }

  try {
    const result = await auth.mockLogin({
      userId: customUserId.value.trim(),
      userName: `使用者 ${customUserId.value}`,
      branchCode: customBranchCode.value || '1',
      loginBranchCode: customBranchCode.value || '1'
    });

    if (result.success) {
      /* eslint-disable no-console */
      // console.log(`✅ 自訂登入成功: ${customUserId.value}`);
      /* eslint-enable no-console */
      // 清空輸入框
      customUserId.value = '';
      customBranchCode.value = '1';
    } else {
      alertStore.error(`使用者 ${customUserId.value} 登入失敗`);
    }
  } catch (error) {
    /* eslint-disable no-console */
    console.error('❌ 自訂登入錯誤:', error);
    /* eslint-enable no-console */
    alertStore.error('自訂登入發生錯誤');
  }
};

onMounted(async () => {
  localStorage.setItem('pageClass', pageClass.value);
  if (auth.getToken) {
    router.push({ name: 'Main' });
  }
});
</script>

<style lang="scss" scoped>
.loginContainer {
  position: relative;
  width: 100%;
  min-height: 100vh;
  background-image: url('@/assets/images/login_pc_bg_c.jpg');
  background-size: cover;
  padding: 30px;
  .titleContent {
    img {
      width: 310px;
    }
    .title {
      color: #106c75;
      font-size: 2.5rem;
      font-weight: bolder;
      margin-left: 78px;
    }
  }
  .content {
    width: 1000px;
    margin: 0 auto;
    .adLogin {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      height: 400px;
      .btn-login {
        background: linear-gradient(90deg, #2a7b9b, #018d76);
        border: 2px solid #fff;
        box-shadow: 5px 5px 15px 3px #93bbc1c9;
        font-size: 1.2rem;
        height: 60px;
        line-height: 45px;
        letter-spacing: 2px;
        color: #fff;
        width: 100%;
        border-radius: 30px;
        margin-bottom: 10px;

        &.btn-mock {
          background: linear-gradient(90deg, #ff9800, #f44336);
          border: 2px solid #fff;
          box-shadow: 5px 5px 15px 3px rgba(255, 152, 0, 0.3);
          font-size: 1rem;
          margin-top: 20px;
          opacity: 0.9;

          &:hover {
            opacity: 1;
            box-shadow: 5px 5px 20px 5px rgba(255, 152, 0, 0.5);
          }
        }

        // 開發測試功能區域
        .mock-login-section {
          margin-top: 40px;
          padding: 30px;
          background: rgba(255, 255, 255, 0.05);
          border-radius: 10px;
          border: 2px dashed rgba(255, 152, 0, 0.3);

          .divider {
            font-size: 0.9rem;
            color: #ff9800;
            text-align: center;
            margin-bottom: 20px;
            font-weight: bold;
            letter-spacing: 2px;
          }

          .quick-select {
            margin-bottom: 25px;

            label {
              display: block;
              color: #fff;
              font-size: 0.9rem;
              margin-bottom: 10px;
              font-weight: 500;
            }

            .user-buttons {
              display: flex;
              gap: 10px;
              flex-wrap: wrap;

              .btn-user {
                min-width: 100px;
                padding: 8px 16px;
                font-size: 0.85rem;
                border-radius: 6px;
                transition: all 0.3s ease;

                &:hover {
                  transform: translateY(-2px);
                  box-shadow: 0 4px 8px rgba(36, 148, 209, 0.3);
                }
              }
            }
          }

          .custom-input {
            margin-bottom: 25px;

            label {
              display: block;
              color: #fff;
              font-size: 0.9rem;
              margin-bottom: 10px;
              font-weight: 500;
            }

            .input-group {
              display: flex;
              gap: 10px;

              .form-control {
                flex: 1;
                padding: 10px 15px;
                border: 2px solid rgba(255, 255, 255, 0.3);
                border-radius: 6px;
                background: rgba(255, 255, 255, 0.1);
                color: #fff;
                font-size: 0.9rem;
                transition: all 0.3s ease;

                &.small {
                  flex: 0 0 120px;
                }

                &::placeholder {
                  color: rgba(255, 255, 255, 0.5);
                }

                &:focus {
                  outline: none;
                  border-color: #2494d1;
                  background: rgba(255, 255, 255, 0.15);
                }
              }

              .btn {
                padding: 10px 30px;
                border-radius: 6px;
              }
            }
          }
        }
      }
    }
    .card_content {
      margin: 0 auto;
      width: 850px;
      .btn_group {
        display: flex;
        margin: 0 -6px 30px -6px;
        .defult_btn {
          border: 2px solid #2494d1;
          border-top-left-radius: 0.35rem;
          border-top-right-radius: 0.35rem;
          border-bottom-left-radius: 0;
          border-bottom-right-radius: 0;
          height: 50px;
          width: 50%;
          border: 2px solid #2494d1;
          color: #2494d1;
          background-color: transparent;
          &:hover,
          &:focus {
            background-color: #0c547b;
            color: #fff;
          }
          &.active {
            background-color: #0c547b;
            color: #fff;
          }
        }
      }
    }
  }
}

@media screen and (width<=980px) {
  .card_content {
    width: 90%;
  }
}

// footer
footer {
  align-items: center;
  background-color: #00848c;
  bottom: 0px;
  display: flex;
  height: 80px;
  position: fixed;
  width: 100%;
  .login_footer {
    align-items: center;
    display: flex;
    color: white;
    margin: auto;
    justify-content: space-between;
    width: 95%;
    .logo_content {
      align-items: center;
      display: flex;

      img {
        display: flex;
        width: 50px;
        height: 50px;
      }
      .copyright {
        align-items: center;
        display: flex;
        margin-left: 10px;
      }
    }
    ul {
      display: flex;
      list-style-type: none;
      margin-bottom: 0rem;
      li {
        align-items: center;
        display: flex;
        list-style-type: none;
        margin: auto 10px;
        a {
          color: white;
          text-decoration: none;
        }
      }
    }
  }
}

.ad-validation-success {
  padding: 2rem;
  text-align: center;

  .alert {
    padding: 2rem;
    border-radius: 0.5rem;
    animation: fadeIn 0.5s ease-in;

    i {
      font-size: 3rem;
      margin-bottom: 1rem;
      display: block;
    }

    strong {
      display: block;
      font-size: 1.5rem;
      margin-bottom: 0.5rem;
    }

    p {
      margin: 0;
      font-size: 1rem;
      color: #155724;
    }
  }

  @keyframes fadeIn {
    from {
      opacity: 0;
      transform: translateY(-10px);
    }
    to {
      opacity: 1;
      transform: translateY(0);
    }
  }
}

// Loading 遮罩（使用 Teleport 到 body，不受 scoped 限制，改用 :global）
:global(.loading-overlay) {
  position: fixed;
  inset: 0;
  z-index: 9999;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(0, 0, 0, 0.45);
  backdrop-filter: blur(4px);
}

:global(.loading-content) {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 20px;
}

:global(.loading-spinner) {
  width: 48px;
  height: 48px;
  border: 4px solid rgba(255, 255, 255, 0.3);
  border-top-color: #fff;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

:global(.loading-text) {
  color: #fff;
  font-size: 1.1rem;
  letter-spacing: 1px;
  margin: 0;
}

// Transition
:global(.fade-enter-active),
:global(.fade-leave-active) {
  transition: opacity 0.3s ease;
}

:global(.fade-enter-from),
:global(.fade-leave-to) {
  opacity: 0;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
