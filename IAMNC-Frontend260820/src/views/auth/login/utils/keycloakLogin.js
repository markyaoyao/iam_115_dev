import { ref, onMounted, onUnmounted } from 'vue';

export const useKeycloakPopupAuth = (options) => {
  const AUTHORIZATION_ENDPOINT = options.AUTHORIZATION_ENDPOINT;
  const CLIENT_ID = 'pwotp-client';
  // 建議把 redirect_uri 指到專案 public 下的 /auth-callback.html
  const localUrl = window.location.origin;
  const REDIRECT_URI = `${localUrl}${options.REDIRECT_URI}`;
  const SCOPE = 'openid';

  const tokens = ref({
    access_token: '',
    refresh_token: '',
    id_token: '',
    expires_in: 0
  });
  // console.log('tokens', tokens);
  const kcAuthStatus = ref('');

  const base64UrlEncode = (buffer) => {
    const bytes = new Uint8Array(buffer);
    let binary = '';
    for (let i = 0; i < bytes.byteLength; i++) {
      binary += String.fromCharCode(bytes[i]);
    }
    return btoa(binary).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
  };

  const sha256 = async (input) => {
    const enc = new TextEncoder();
    const data = enc.encode(input);
    const digest = await crypto.subtle.digest('SHA-256', data);
    return base64UrlEncode(digest);
  };
  const randomString = (len = 43) => {
    const array = new Uint8Array(len);
    crypto.getRandomValues(array);
    return Array.from(
      array,
      (x) => 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._~'[x % 66]
    ).join('');
  };

  const createPkcePair = async () => {
    const code_verifier = randomString(64);
    const code_challenge = await sha256(code_verifier);
    return { code_verifier, code_challenge };
  };

  // 開啟視窗
  const openCenteredPopup = (url, name, width = 480, height = 700) => {
    const dualScreenLeft = window.screenLeft !== undefined ? window.screenLeft : window.screenX;
    const dualScreenTop = window.screenTop !== undefined ? window.screenTop : window.screenY;
    const w = window.innerWidth || document.documentElement.clientWidth || screen.width;
    const h = window.innerHeight || document.documentElement.clientHeight || screen.height;
    const systemZoom = w / window.screen.availWidth;
    const left = (w - width) / 2 / systemZoom + dualScreenLeft;
    const top = (h - height) / 2 / systemZoom + dualScreenTop;
    const features = `scrollbars=yes, width=${width / systemZoom}, height=${
      height / systemZoom
    }, top=${top}, left=${left}`;
    return window.open(url, name, features);
  };

  const resolveLogin = ref(null);
  const rejectLogin = ref(null);

  const startLogin = () => {
    return new Promise(async (resolve, reject) => {
      try {
        resolveLogin.value = resolve;
        rejectLogin.value = reject;

        kcAuthStatus.value = '啟動 PKCE 流程中…';
        const state = randomString(32);
        const { code_verifier, code_challenge } = await createPkcePair();

        // 將 verifier 存在 localStorage，callback 頁面同網域可存取
        localStorage.setItem(`pkce_verifier_${state}`, code_verifier);

        const authUrl = new URL(AUTHORIZATION_ENDPOINT);
        authUrl.searchParams.set('client_id', CLIENT_ID);
        authUrl.searchParams.set('redirect_uri', REDIRECT_URI);
        authUrl.searchParams.set('response_type', 'code');
        authUrl.searchParams.set('scope', SCOPE);
        authUrl.searchParams.set('state', state);
        authUrl.searchParams.set('code_challenge', code_challenge);
        authUrl.searchParams.set('code_challenge_method', 'S256');

        const popup = openCenteredPopup(authUrl.toString(), 'kc_login_popup');
        if (!popup) {
          kcAuthStatus.value = '無法開啟彈出視窗，請允許此網站開啟新視窗/彈窗。';
          return;
        }
        kcAuthStatus.value = '已開啟 Keycloak 登入視窗，請在新視窗完成登入…';
      } catch (e) {
        reject(e);
        kcAuthStatus.value = `發生錯誤：${e?.message || e}`;
      }
    });
  };

  // 接收 callback 視窗傳回的 token
  const handleMessage = async (evt) => {
    // 僅接受同源訊息
    if (evt.origin !== window.location.origin) {
      return;
    }
    const { data } = evt;
    if (data && data.type === 'kc-auth-success') {
      kcAuthStatus.value = '登入成功，已取得 token。';
      tokens.value = data.payload;
      resolveLogin.value?.(tokens.value);
      resolveLogin.value = null;
    } else if (data && data.type === 'kc-auth-error') {
      kcAuthStatus.value = `登入失敗：${data.error}`;
      rejectLogin.value?.(data.error);
      rejectLogin.value = null;
    }
  };

  onMounted(() => {
    window.addEventListener('message', handleMessage);
  });

  onUnmounted(() => {
    window.removeEventListener('message', handleMessage);
  });

  return { startLogin, tokens, kcAuthStatus };
};
