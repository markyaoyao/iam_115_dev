<template>
  <div class="card-login-container">
    <div class="btn-login-group">
      <a class="btn btn-login" @click="startCardLogin"> 憑證登入 </a>
    </div>
    <p class="mt-3 text-muted">請插入公文卡並點擊「憑證登入」按鈕</p>
  </div>
</template>

<script setup>
import { useAuthStore } from '@/stores/auth';

const auth = useAuthStore();

/**
 * 開始憑證登入流程
 */
const startCardLogin = async () => {
  try {
    // TODO: 整合實際的憑證登入流程
    // 這裡需要根據實際需求實作憑證登入
    /* eslint-disable no-console */
    console.log('[Login] 開始憑證登入流程');
    /* eslint-enable no-console */

    // 呼叫 auth store 的憑證登入方法
    await auth.cardLoginApi();
  } catch (error) {
    /* eslint-disable no-console */
    console.error('[Login] 憑證登入失敗:', error);
    /* eslint-enable no-console */
    alert('憑證登入失敗，請稍後再試');
  }
};
</script>

<style lang="scss" scoped>
.card-login-container {
  text-align: center;
  padding: 40px 0;
}

.btn-login-group {
  display: flex;
  justify-content: center;
  padding: 20px 0;

  .btn-login {
    background: linear-gradient(90deg, #2a7b9b, #018d76);
    border: 2px solid #fff;
    box-shadow: 5px 5px 15px 3px #93bbc1c9;
    font-size: 1.2rem;
    height: 60px;
    line-height: 45px;
    letter-spacing: 2px;
    color: #fff;
    width: 300px;
    border-radius: 30px;
    cursor: pointer;

    &:hover {
      background: linear-gradient(90deg, #018d76, #2a7b9b);
      transform: translateY(-2px);
      box-shadow: 5px 7px 20px 5px #93bbc1c9;
    }
  }
}
</style>
