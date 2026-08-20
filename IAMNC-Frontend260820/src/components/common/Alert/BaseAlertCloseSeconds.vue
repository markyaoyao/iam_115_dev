<template>
  <div v-if="sendOpenAlert" class="alert_default" @click.self="sendCloseAlert">
    <div class="alert_default_main" :style="{ width: sendAlertSize }">
      <!-- Header -->
      <div class="alert_default_header">
        <!-- 倒數秒數 -->
        <div v-if="countdown > 0" class="countdown-label">{{ countdown }} 秒後自動關閉</div>

        <a @click="sendCloseAlert">
          <i class="bi bi-x-lg" />
        </a>
      </div>

      <!-- Body -->
      <div class="alert_default_body">
        <!-- 日期 -->
        <!-- <div class="date">
          {{ sendDate }}
        </div> -->
        <p></p>

        <!-- 公告主旨 -->
        <h5 v-if="sendSubject" class="alert_subject">
          <b>{{ sendSubject }}</b>
        </h5>
        <hr />
        <!-- 公告內容 (HTML) -->
        <div class="ck-content" v-html="sendContent"></div>

        <!-- 功能導頁按鈕 -->
        <div v-if="sendProcessUrl && sendUrlButtonName" class="mt-3 text-start">
          <button class="process-btn" @click="goProcessUrl">
            {{ sendUrlButtonName }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, defineProps, defineEmits } from 'vue';
import { useRouter } from 'vue-router';
import 'ckeditor5/ckeditor5.css';
// router 用於相對路徑導頁
const router = useRouter();

// Props
const props = defineProps({
  sendOpenAlert: { type: Boolean },
  sendAlertSize: { type: String, default: '600px' },
  sendDate: { type: String },
  sendSubject: { type: String },
  sendProcessUrl: { type: String },
  sendUrlButtonName: { type: String },
  sendContent: { type: String },
  sendautoCloseSeconds: { type: Number, default: 30 }
});

// Emit
const emit = defineEmits(['sendCloseAlert']);

// ================== 倒數計時 ==================
const countdown = ref(props.sendautoCloseSeconds);
let timer = null;

watch(
  () => props.sendOpenAlert,
  (val) => {
    if (val) {
      startCountdown();
    } else {
      stopCountdown();
    }
  }
);

const startCountdown = () => {
  countdown.value = props.sendautoCloseSeconds;
  stopCountdown();

  timer = setInterval(() => {
    if (countdown.value > 1) {
      countdown.value--;
    } else {
      stopCountdown();
      sendCloseAlert();
    }
  }, 1000);
};

const stopCountdown = () => {
  if (timer) {
    clearInterval(timer);
    timer = null;
  }
};

const sendCloseAlert = () => {
  stopCountdown();
  emit('sendCloseAlert');
};

// ================== 功能導頁 ==================
const goProcessUrl = () => {
  if (!props.sendProcessUrl) {
    return;
  }

  let url = props.sendProcessUrl;

  // 自動補上 "/"，避免 router.push 失敗
  if (!url.startsWith('/')) {
    url = `/${url}`;
  }
  sendCloseAlert();
  router.push(url);
};
</script>

<style scoped>
/* Header */
.alert_default_header {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  position: relative;
}

/* 倒數秒數 */
.countdown-label {
  position: absolute;
  left: 0;
  top: 2px;
  color: #d60000;
  font-size: 13px;
}

/* 公告主旨 */
.alert_subject {
  font-size: 20px;
  margin-bottom: 2px;
}

/* 公告內容 HTML */
.alert_default_body div {
  line-height: 1.6;
  font-size: 15px;
}

/* 導頁按鈕 */
.process-btn {
  background-color: #0d6efd;
  color: #fff;
  border: none;
  border-radius: 6px;
  padding: 6px 16px;
  cursor: pointer;
}

.process-btn:hover {
  background-color: #0b5ed7;
}
</style>
