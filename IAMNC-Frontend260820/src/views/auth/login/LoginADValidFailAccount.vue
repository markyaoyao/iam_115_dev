<template>
  <div class="btn-login-group">
    <BButton variant="login" :disabled="isLoading" @click="startKeycloakPopupLogin">
      {{ isLoading ? '認證中...' : '雙因子認證登入' }}
    </BButton>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import { useAuthStore } from '@/stores/auth.js';
import { useKeycloakPopupAuth } from './utils/keycloakLogin';
import checkEnv from '@/composables/checkEnv';

const auth = useAuthStore();
const isLoading = ref(false);

// Keycloak IAN endpoint (用於雙因子認證)
const AUTHORIZATION_ENDPOINT = computed(() => {
  switch (checkEnv()) {
    case 'development':
      return 'https://med3keycloakdev.intra.nhi.gov.tw/realms/IAN/protocol/openid-connect/auth';
    case 'dev':
      return 'https://med3keycloakdev.intra.nhi.gov.tw/realms/IAN/protocol/openid-connect/auth';
    case 'sit':
      return 'https://med3keycloaksit.intra.nhi.gov.tw/realms/IAN/protocol/openid-connect/auth';
    case 'uat':
      return 'https://med3keycloakuat.intra.nhi.gov.tw/realms/IAN/protocol/openid-connect/auth';
    default:
      return 'https://med3keycloakt.intra.nhi.gov.tw/realms/IAN/protocol/openid-connect/auth';
  }
});

// 根據環境決定 redirect_uri 路徑前綴
const isLocalhost =
  window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1';
const pathPrefix = isLocalhost ? '' : '/iamnc0000';

const { startLogin } = useKeycloakPopupAuth({
  AUTHORIZATION_ENDPOINT: AUTHORIZATION_ENDPOINT.value,
  REDIRECT_URI: `${pathPrefix}/auth-callback.html`
});

const startKeycloakPopupLogin = async () => {
  isLoading.value = true;

  try {
    /* eslint-disable no-console */
    console.log('[Login] 開啟 Keycloak 雙因子認證視窗...');
    /* eslint-enable no-console */
    const payload = await startLogin();

    /* eslint-disable no-console */
    console.log('========================================');
    console.log('[Login] 已取得 Keycloak Token');
    console.log('========================================');
    console.log('Token 類型:', payload.token_type);
    console.log('有效期限:', payload.expires_in, '秒');
    console.log('');
    console.log('完整 Access Token (可複製給後端測試):');
    console.log(payload.access_token);
    console.log('');
    console.log('複製方式: 在上方的 token 上按右鍵 -> Copy string contents');
    console.log('或執行: copy(window.keycloakAccessToken)');
    console.log('(已自動儲存為 window.keycloakAccessToken)');
    console.log('');
    console.log('完整 Refresh Token:');
    console.log(payload.refresh_token);
    console.log('');
    console.log('完整 ID Token:');
    console.log(payload.id_token);
    console.log('========================================');

    window.keycloakAccessToken = payload.access_token;
    window.keycloakRefreshToken = payload.refresh_token;
    window.keycloakIdToken = payload.id_token;

    console.log('[Login] 呼叫 tokenLoginApi...');
    /* eslint-enable no-console */
    const result = await auth.tokenLoginApi(payload.access_token);

    if (result && result.success) {
      /* eslint-disable no-console */
      console.log('[Login] 登入成功，即將跳轉到主頁面');
      /* eslint-enable no-console */
    } else {
      /* eslint-disable no-console */
      console.error('========================================');
      console.error('[Login] 登入失敗');
      console.error('錯誤訊息:', result?.message || '未知錯誤');
      console.error('HTTP 狀態碼:', result?.rtnCode);
      console.error('========================================');
      /* eslint-enable no-console */

      let errorMessage = result?.message || '登入失敗，請稍後再試';

      if (result?.rtnCode === 500) {
        errorMessage = `伺服器錯誤 (500)\n\n${result.message || '後端服務異常'}\n\n建議：請檢查後端 /tokenLogin API`;
      } else if (result?.rtnCode === 401) {
        errorMessage = '認證失敗，請重新登入';
      } else if (result?.rtnCode === 0) {
        errorMessage = '網路連線異常，請檢查網路或後端服務是否啟動';
      }

      alert(errorMessage);
    }
  } catch (error) {
    /* eslint-disable no-console */
    console.error('[Login] 雙因子認證登入異常:', error);
    /* eslint-enable no-console */
    alert(`登入異常：${error?.message || '請稍後再試'}`);
  } finally {
    isLoading.value = false;
  }
};
</script>

<style lang="scss" scoped>
.btn-login-group {
  display: flex;
  justify-content: center;
  padding: 50px 0;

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
    max-width: 500px;
    border-radius: 30px;
    transition: all 0.3s ease;

    &:hover:not(:disabled) {
      background: linear-gradient(90deg, #018d76, #2a7b9b);
      transform: translateY(-2px);
      box-shadow: 5px 7px 20px 5px #93bbc1c9;
    }

    &:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }
  }
}
</style>
