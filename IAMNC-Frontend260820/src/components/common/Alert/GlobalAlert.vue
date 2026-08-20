<template>
  <!-- Global Alert Notification Component with Modal Popup Style -->
  <Teleport to="body">
    <Transition name="modal-fade">
      <div v-if="alertStore.visible" :class="['alert-modal-backdrop']" @click="handleBackdropClick">
        <!-- 已註解：阻止背景互動的邏輯 -->
        <!-- :class="['alert-modal-backdrop', { 'block-interaction': alertStore.blockInteraction }]" -->
        <!-- @click="alertStore.blockInteraction ? null : handleBackdropClick" -->
        <div class="base_message_alert" :class="getPositionClass()" @click.stop>
          <div
            class="base_message_alert_main"
            :style="{
              width: getAlertWidth(),
              'box-shadow': '0 4px 20px ' + getBoxShadowColor()
            }"
            role="alert"
            aria-live="polite"
          >
            <div class="alert_default_header" style="font-size: small">
              <a @click.stop="alertStore.hide">
                <i class="bi bi-x-lg color-gray"></i>
              </a>
            </div>

            <div class="base_message_alert_body">
              <div>
                <i :class="getIconClass()" />
                <span class="alert-message-text">{{ alertStore.message }}</span>
              </div>
            </div>

            <div class="alert_default_footer">
              <!-- 可以在這裡添加額外的按鈕，目前保持空白 -->
            </div>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { useAlertStore } from '@/stores/alertStore';

const alertStore = useAlertStore();

// 根據 store 的 position 返回對應的 CSS class
const getPositionClass = () => {
  return `alert-position-${alertStore.position}`;
};

// 根據 alert 類型返回對應的圖示 class（使用 BaseAlert 的樣式）
const getIconClass = () => {
  switch (alertStore.type) {
    case 'success':
      return 'bi-check color-green';
    case 'warning':
      return 'bi-exclamation-triangle color-yellow';
    case 'danger':
    case 'error':
      return 'bi-x-circle color-red';
    case 'info':
    default:
      return 'bi-info-circle color-blue';
  }
};

// 根據類型返回框陰影顏色（參考 BaseAlert 的邏輯）
const getBoxShadowColor = () => {
  switch (alertStore.type) {
    case 'success':
      return '#1a875454';
    case 'danger':
    case 'error':
      return '#dc354569';
    case 'warning':
      return '#ffc10754';
    case 'info':
    default:
      return '#0dcaf054';
  }
};

// 根據訊息長度動態調整寬度
const getAlertWidth = () => {
  const messageLength = alertStore.message?.length || 0;
  if (messageLength > 50) {
    return '400px';
  }
  if (messageLength > 30) {
    return '320px';
  }
  if (messageLength > 15) {
    return '250px';
  }
  return '200px';
};

// 點擊背景時關閉
const handleBackdropClick = () => {
  alertStore.hide();
};
</script>

<style scoped>
/* header 寬度變數 (調整此值可改變 close 按鈕佔用寬度) */
.base_message_alert_main {
  /* --alert-header-width: 40px; */
  --alert-header-height: 40px; /* 新增：header/footer 高度統一由此變數控制 */

  position: relative;
  display: grid;
  /* 三欄：左側彈性、內容欄、右側 header 寬度 */
  grid-template-columns: 1fr auto var(--alert-header-width);
  grid-template-rows: auto 1fr auto;
  align-items: start;
  text-align: center;
  padding-top: 0.6rem; /* 若 header 在上方，微調用 */
  margin: 0;
  background-color: white;
  border-radius: 8px;
  box-sizing: border-box;
}

/* header 放在第三欄並靠右（不占內容流寬度） */
.alert_default_header {
  grid-column: 3;
  grid-row: 1;
  justify-self: end;
  align-self: start;
  display: flex;
  justify-content: center;
  align-items: center;
  width: var(--alert-header-width); /* 固定 header 欄位寬度 */
  padding: 4px;
  box-sizing: border-box;
  position: relative; /* 取消 absolute，避免影響置中計算 */
}

/* 增大可點擊區域 */
.alert_default_header a {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 100%;
  height: 100%;
  /* padding: 4px; */
  border-radius: 4px;
  cursor: pointer;
}

/* 內容 body 放在中間欄並置中 */
.base_message_alert_body {
  grid-column: 2;
  grid-row: 2;
  display: inline-flex; /* 將 icon+文字 當作一個整體 */
  align-items: center; /* 垂直置中 */
  justify-content: center; /* 水平置中於中欄 */
  /* gap: 0.5rem; */
  /* padding: 0px 16px; */
  box-sizing: border-box;
  width: auto;
  max-width: 100%;
  margin: 0 1rem;
}

/* 內層 div (icon + text) */
.base_message_alert_body > div {
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

/* icon 與文字微調 */
.base_message_alert_body .bi {
  font-size: 1.2rem;
  line-height: 1;
}

.base_message_alert_body i {
  margin-right: 1rem !important;
}

.alert-message-text {
  display: inline-block;
  line-height: 1.2;
  max-width: 100%;
  text-align: left;
  white-space: pre-line;
}

/* footer 跟 header 一樣高且內容置中 */
.alert_default_footer {
  grid-column: 2;
  grid-row: 2;
  height: var(--alert-header-height); /* 高度同步 */
  display: flex;
  align-items: center; /* 垂直置中 footer 內容 */
  justify-content: center; /* 水平置中 footer 內容 */
  padding: 0 8px; /* 視需要調整左右內距 */
  box-sizing: border-box;
}
/* ===== Modal Backdrop & Transitions ===== */

/* Modal backdrop (半透明黑色遮罩) with smooth appearance */
.alert-modal-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: transparent; /* 預設透明，讓點擊可以穿透（若不阻擋） */
  z-index: 9998;
  display: flex;
  align-items: center;
  justify-content: center;
  pointer-events: auto; /* 確保可以接收點擊事件 */
}

/* 當 blockInteraction 為 true 時，禁止點擊穿透並阻止背景互動 */
/* 已註解：阻止背景互動的樣式 */
/*
.alert-modal-backdrop.block-interaction {
  pointer-events: auto !important;
  background-color: rgba(0, 0, 0, 0.5) !important;
  cursor: not-allowed;
}
*/

/* 確保 alert 本身仍可互動 */
/* 已註解：阻止背景互動時 alert 本身的樣式 */
/*
.alert-modal-backdrop.block-interaction .base_message_alert_main {
  cursor: default;
  pointer-events: auto;
}
*/

/* Modal fade transition with native-like popup animation */
.modal-fade-enter-active {
  transition: opacity 0.3s ease;
}

.modal-fade-leave-active {
  transition: opacity 0.25s ease;
}

.modal-fade-enter-from,
.modal-fade-leave-to {
  opacity: 0;
}

/* Alert box animation - native HTML alert style: slide down from top */
.modal-fade-enter-active .base_message_alert_main {
  animation: alert-slide-down 0.35s cubic-bezier(0.34, 1.56, 0.64, 1);
}

.modal-fade-leave-active .base_message_alert_main {
  animation: alert-dismiss 0.25s ease-out;
}

/* Default animation for all positions: slide down from top with subtle bounce */
@keyframes alert-slide-down {
  0% {
    transform: translateY(-100px);
    opacity: 0;
  }
  70% {
    transform: translateY(8px);
    opacity: 1;
  }
  100% {
    transform: translateY(0);
    opacity: 1;
  }
}

/* Dismiss animation: fade out and slide up slightly */
@keyframes alert-dismiss {
  0% {
    transform: translateY(0);
    opacity: 1;
  }
  100% {
    transform: translateY(-20px);
    opacity: 0;
  }
}

/* Top center position needs special handling to preserve translateX(-50%) */
.alert-position-top-center .base_message_alert_main {
  animation: alert-slide-down-centered 0.35s cubic-bezier(0.34, 1.56, 0.64, 1);
}

@keyframes alert-slide-down-centered {
  0% {
    transform: translateX(-50%) translateY(-100px);
    opacity: 0;
  }
  70% {
    transform: translateX(-50%) translateY(8px);
    opacity: 1;
  }
  100% {
    transform: translateX(-50%) translateY(0);
    opacity: 1;
  }
}

/* 使用 BaseAlert 的樣式系統，只添加必要的補充樣式 */

/* 文字部分的樣式調整 */
.alert-message-text {
  display: flex;
  align-items: center;
  word-break: break-word;
  line-height: 1.4;
  white-space: pre-line;
}

/* 顏色類別定義（參考 BaseAlert 的顏色邏輯） */
.color-green {
  color: #198754;
  filter: drop-shadow(0 0 3px rgba(25, 135, 84, 0.3));
}

.color-red {
  color: #dc3545;
  filter: drop-shadow(0 0 3px rgba(220, 53, 69, 0.3));
}

.color-yellow {
  color: #ffc107;
  filter: drop-shadow(0 0 3px rgba(255, 193, 7, 0.3));
}

.color-blue {
  color: #0dcaf0;
  filter: drop-shadow(0 0 3px rgba(13, 202, 240, 0.3));
}

/* Icon pulse animation for emphasis */
.base_message_alert_body .bi {
  animation: icon-appear 0.5s ease-out;
}

@keyframes icon-appear {
  0% {
    transform: scale(0);
    opacity: 0;
  }
  50% {
    transform: scale(1.2);
  }
  100% {
    transform: scale(1);
    opacity: 1;
  }
}

/* 關閉按鈕的 hover 效果 */
.alert_default_header a {
  cursor: pointer;
  opacity: 0.7;
  transition: opacity 0.2s ease;
}

.alert_default_header a:hover {
  opacity: 1;
}

/* 讓整個通知區域有點擊效果 */
.base_message_alert {
  position: relative;
  z-index: 9999;
  pointer-events: none; /* backdrop 可點擊，內容不可穿透 */
}

.base_message_alert_main {
  margin: 0;
  pointer-events: auto; /* alert 本身可以點擊 */
  background-color: white;
  border-radius: 8px;
  transition:
    transform 0.2s cubic-bezier(0.4, 0, 0.2, 1),
    box-shadow 0.2s ease;
  will-change: transform; /* 優化動畫性能 */
}

/* Subtle hover effect - lift up slightly */
.base_message_alert_main:hover {
  transform: translateY(-2px);
  box-shadow: 0 10px 35px rgba(0, 0, 0, 0.2) !important;
}

/* Active state - slight press down */
.base_message_alert_main:active {
  transform: translateY(0);
}

/* Top-center position needs to preserve translateX(-50%) in hover/active states */
.alert-position-top-center .base_message_alert_main:hover {
  transform: translateX(-50%) translateY(-2px);
}

.alert-position-top-center .base_message_alert_main:active {
  transform: translateX(-50%) translateY(0);
}

/* ===== 位置控制 CSS ===== */

/* 置中（預設位置，放在 backdrop 的 flex center 中） */
.alert-position-center .base_message_alert_main {
  position: relative;
}

/* 上方置中 */
.alert-position-top-center .base_message_alert_main {
  position: absolute;
  top: 20px;
  left: 50%;
  transform: translateX(-50%);
}

/* 右上角 */
.alert-position-top-right .base_message_alert_main {
  position: absolute;
  top: 20px;
  right: 20px;
}

/* 左上角 */
.alert-position-top-left .base_message_alert_main {
  position: absolute;
  top: 20px;
  left: 20px;
}

/* 右下角 */
.alert-position-bottom-right .base_message_alert_main {
  position: absolute;
  bottom: 20px;
  right: 20px;
}

/* 左下角 */
.alert-position-bottom-left .base_message_alert_main {
  position: absolute;
  bottom: 20px;
  left: 20px;
}

/* 響應式設計 */
@media (max-width: 576px) {
  .base_message_alert .base_message_alert_main {
    width: auto !important;
    max-width: calc(100vw - 40px);
    min-width: 200px;
  }

  /* 在小螢幕上，所有位置的 alert 都置中 */
  .alert-position-top-center .base_message_alert_main,
  .alert-position-top-right .base_message_alert_main,
  .alert-position-top-left .base_message_alert_main,
  .alert-position-bottom-right .base_message_alert_main,
  .alert-position-bottom-left .base_message_alert_main {
    position: relative;
    top: auto;
    left: auto;
    right: auto;
    bottom: auto;
    transform: none;
  }
}
</style>
