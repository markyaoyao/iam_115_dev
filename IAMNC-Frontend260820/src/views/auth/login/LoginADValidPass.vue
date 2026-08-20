<template>
  <form class="loginForm">
    <div class="ad-validation-container">
      <div class="welcome-section">
        <div class="col d-flex flex-row align-items-center">
          <h4><i class="bi bi-check-circle-fill text-success" /> AD 驗證成功</h4>
        </div>
        <div class="col d-flex flex-row align-items-center mt-2">
          <p>
            使用者：<strong>{{ auth.userId || '載入中...' }}</strong>
          </p>
        </div>
        <div class="alert alert-info mt-3">
          <i class="bi bi-info-circle" /> 請選擇以下方式完成雙因子認證
        </div>
      </div>

      <!-- ========== 選項 1: 公文卡 PIN 碼登入 ========== -->
      <div class="card-section mt-4">
        <h5><i class="bi bi-credit-card-2-front" /> 公文卡 PIN 碼登入</h5>

        <div v-if="isInit" class="card-info">
          <div class="success-message">
            <i class="bi bi-check-circle text-success" /> 取得卡片及讀卡機成功!
          </div>
          <div class="card-details">
            <p>
              讀卡機：<code>{{ model.slotDescription }}</code>
            </p>
            <p>
              卡片號碼：<code>{{ model.serialNumber }}</code>
            </p>
          </div>
        </div>
        <div v-else class="alert alert-warning">
          <i class="bi bi-exclamation-triangle" /> 未偵測到卡片，請插入公文憑證!
        </div>

        <div class="col d-flex align-items-center mt-3">
          <label for="PIN" class="col-sm-3 col-form-label">公文卡 PIN</label>
          <div class="col">
            <input
              id="PIN"
              v-model="loginForms.pin"
              type="password"
              placeholder="請輸入公文卡 PIN 碼"
              :class="{ 'form-control': true, 'form-control-lg': true, error: errorPin }"
              @input="() => (touched.pin = true)"
              @blur="() => (touched.pin = true)"
            />
            <div v-show="errorPin" class="err_message text-danger mt-1">
              <i class="bi bi-x-circle" /> {{ errorPin }}
            </div>
          </div>
        </div>

        <div class="d-flex align-items-center mt-3">
          <button type="button" class="btn btn-primary btn-login" @click="submitPin">
            <i class="bi bi-key-fill" /> 公文卡 PIN 登入
          </button>
          <button type="button" class="btn btn-secondary btn-login ms-2" @click="initHiCOS">
            <i class="bi bi-arrow-clockwise" /> 讀卡機重新檢測
          </button>
        </div>
      </div>

      <!-- ========== 選項 2: Email OTP 一日登入碼 ========== -->
      <div class="email-section mt-4">
        <h5><i class="bi bi-envelope-fill"></i> Email OTP 一日登入碼</h5>
        <p class="text-muted">按下「取得 Email」，系統將發送一日登入碼到您的信箱</p>

        <div class="col d-flex align-items-center mt-3">
          <div class="col">
            <div class="input-group">
              <input
                id="emailVerificationCode"
                v-model="loginForms.emailVerify"
                type="text"
                class="form-control form-control-lg"
                :disabled="isEmailVerificationCodeDisabled"
                placeholder="請輸入 Email 驗證碼"
                maxlength="6"
              />
              <button
                v-if="!isEmailVerificationCodeDisabled"
                class="btn btn-outline-secondary"
                type="button"
                @click="emailGetkey"
              >
                <i class="bi bi-arrow-repeat"></i> 重發驗證信
              </button>
            </div>
            <div v-show="errorEmail" class="err_message text-danger mt-1">
              <i class="bi bi-x-circle"></i> {{ errorEmail }}
            </div>
          </div>
        </div>

        <div class="d-flex align-items-center mt-3">
          <button
            v-if="isEmailVerificationCodeDisabled"
            type="button"
            class="btn btn-primary btn-login"
            @click="emailGetkey"
          >
            <i class="bi bi-envelope-at"></i> 取得 Email 一日登入碼
          </button>
          <button
            v-else
            type="button"
            class="btn btn-success btn-login"
            @click="submitEmailVerificationCode"
          >
            <i class="bi bi-shield-check"></i> 輸入 OTP 一日登入碼
          </button>
          <a class="btn btn-outline-info btn-login ms-2" href="#" target="_blank">
            <i class="bi bi-question-circle"></i> 雙因子認證使用者手冊
          </a>
        </div>
      </div>

      <!-- ========== 安全提示 ========== -->
      <div class="security-notice mt-4">
        <div class="alert alert-danger">
          <i class="bi bi-shield-exclamation"></i> <strong>個資維護你我有責，嚴禁違規查詢</strong>
        </div>
        <div class="alert alert-warning">
          <i class="bi bi-info-circle"></i> 有公文憑證者須以憑證登入，無公文憑證者請使用 Email
          一日認證碼登入
        </div>
      </div>
    </div>
  </form>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { Base64Encode } from '@/composables/encode/Base64Encode';

const auth = useAuthStore();

// ========================================
// 登入表單狀態
// ========================================
const loginForms = ref({
  pin: '',
  emailVerify: ''
});

const touched = ref({
  pin: false,
  emailVerify: false
});

// ========================================
// 表單驗證
// ========================================
const errorPin = computed(() => {
  if (touched.value.pin && !loginForms.value.pin) {
    return 'PIN 為必填';
  } else {
    return '';
  }
});

const errorEmail = computed(() => {
  if (touched.value.emailVerify && !loginForms.value.emailVerify) {
    return '登入碼為必填';
  } else {
    return '';
  }
});

// ========================================
// 公文卡相關
// ========================================
const model = ref({
  serialNumber: '',
  slotDescription: '',
  email: ''
});

const isInit = ref(false);

/**
 * 初始化 HiCOS 讀卡機
 */
const initHiCOS = async () => {
  try {
    // TODO: 整合實際的 HiCOS 讀卡機 API
    // 這裡需要根據實際的 hicosServerAction 實作來調整
    // const hicosServerAction = await import('@/api/modules/hicos/hicosServerAction.js');
    // const result = await hicosServerAction.default.init();

    // 暫時模擬成功
    isInit.value = true;
    model.value.slotDescription = '智慧卡讀卡機 0';
    model.value.serialNumber = 'MOCK-CARD-12345678';

    console.log('[HiCOS] 讀卡機初始化成功');
  } catch (error) {
    isInit.value = false;
    console.error('[HiCOS] 讀卡機初始化失敗:', error);
    alert('讀卡機初始化失敗，請確認是否已插入公文卡');
  }
};

/**
 * 提交 PIN 碼登入
 */
const submitPin = async () => {
  touched.value.pin = true;
  if (errorPin.value) {
    return;
  }

  if (!isInit.value) {
    alert('請先初始化讀卡機');
    return;
  }

  try {
    // TODO: 整合實際的 HiCOS 讀卡機 API
    // const hicosServerAction = await import('@/api/modules/hicos/hicosServerAction.js');
    // model.value.email = await hicosServerAction.default.requestCert(loginForms.value.pin);

    // 呼叫後端 HiCOS 登入 API
    await auth.hicosLoginApi({
      userId: auth.userId,
      pin: Base64Encode(loginForms.value.pin),
      CSN: model.value.serialNumber,
      slotDescription: model.value.slotDescription
    });
  } catch (error) {
    console.error('[Login] 公文卡登入失敗:', error);
    alert('公文卡登入失敗，請檢查 PIN 碼是否正確');
  }
};

// ========================================
// Email OTP 相關
// ========================================
const eMailKey = ref(null);
const isEmailVerificationCodeDisabled = ref(true);

/**
 * 取得 Email OTP
 */
const emailGetkey = async () => {
  try {
    const response = await auth.emailGetkeyApi();

    isEmailVerificationCodeDisabled.value = false;

    if (response && response.data) {
      eMailKey.value = response.data;
      alert('驗證碼已發送到您的 Email，請查收');
    }
  } catch (error) {
    console.error('[Login] Email OTP 取得失敗:', error);
    alert('Email OTP 取得失敗，請稍後再試');
  }
};

/**
 * 提交 Email OTP 驗證
 */
const submitEmailVerificationCode = async () => {
  touched.value.emailVerify = true;
  if (errorEmail.value) {
    return;
  }

  try {
    await auth.emailVerificationApi(loginForms.value.emailVerify);
  } catch (error) {
    console.error('[Login] Email OTP 驗證失敗:', error);
    alert('Email OTP 驗證失敗，請檢查驗證碼是否正確');
  }
};

// ========================================
// 生命週期
// ========================================
onMounted(async () => {
  // 自動初始化讀卡機
  await initHiCOS();
});
</script>

<style lang="scss" scoped>
.loginForm {
  max-width: 600px;
  margin: 0 auto;
  padding: 20px;
}

.ad-validation-container {
  background: #fff;
  padding: 30px;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.welcome-section {
  text-align: center;
  margin-bottom: 30px;

  h4 {
    color: #28a745;
    font-weight: bold;
  }

  p {
    margin: 10px 0;
    font-size: 1.1rem;
  }
}

.card-section,
.email-section {
  background: #f8f9fa;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;

  h5 {
    color: #007bff;
    margin-bottom: 15px;
    font-weight: bold;
  }
}

.card-info {
  background: #e7f3ff;
  padding: 15px;
  border-radius: 5px;
  margin-bottom: 15px;

  .success-message {
    color: #28a745;
    font-weight: bold;
    margin-bottom: 10px;
  }

  .card-details {
    p {
      margin: 5px 0;

      code {
        background: #fff;
        padding: 2px 8px;
        border-radius: 3px;
        color: #d63384;
      }
    }
  }
}

.btn-login {
  min-width: 180px;
  padding: 10px 20px;
  font-weight: bold;
  letter-spacing: 1px;
}

.err_message {
  font-size: 0.9rem;
}

.security-notice {
  margin-top: 30px;

  .alert {
    margin-bottom: 10px;
  }
}

.form-control.error {
  border-color: #dc3545;
}
</style>
