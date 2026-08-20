import { defineStore } from 'pinia';
import { ref } from 'vue';

export const useAlertStore = defineStore('alert', () => {
  const DEFAULT_POSITION = 'top-center'; // 預設置中
  const DEFAULT_TIMEOUT = 3000; // 預設 3 秒自動消失，設為 0 表示不自動消失
  const ALLOWED_POSITIONS = [
    'top-right',
    'top-center',
    'center',
    'top-left',
    'bottom-right',
    'bottom-left'
  ];

  const visible = ref(false);
  const message = ref('');
  const type = ref('info');

  // 新增：位置與 timeout
  const position = ref(DEFAULT_POSITION); // default
  const timeout = ref(DEFAULT_TIMEOUT);
  const blockInteraction = ref(false); // 是否阻止背景互動

  let hideTimer = null;
  let _prevPosition = null;
  let _restorePositionAfterHide = false;

  /**
   * Show alert with options
   * @param {string} msg - Alert message
   * @param {string} msgType - Alert type: 'info', 'success', 'warning', 'danger', 'error'
   * @param {object} options - Options object
   * @param {string} options.position - Alert position (top-right, top-center, center, etc.)
   * @param {number} options.timeout - Auto-dismiss timeout in ms (0 = no auto-dismiss)
   *                                    Default: 3000ms for info/success/warning, 0 for danger/error
   * @param {boolean} options.blockInteraction - Block background interaction
   *                                              Default: false for info/success/warning, true for danger/error
   * @param {boolean} options.restorePosition - Restore previous position after hide
   */
  const show = (msg, msgType = 'info', options = {}) => {
    if (typeof options === 'number') {
      options = { timeout: Number(options) };
    }

    if (hideTimer) {
      clearTimeout(hideTimer);
      hideTimer = null;
    }

    message.value = msg;
    type.value = msgType;
    visible.value = true;

    // position handling with whitelist
    if (options.position && ALLOWED_POSITIONS.includes(options.position)) {
      // support restoring previous position after hide
      if (options.restorePosition) {
        _prevPosition = position.value;
        _restorePositionAfterHide = true;
      } else {
        _prevPosition = null;
        _restorePositionAfterHide = false;
      }
      position.value = options.position;
    } else {
      // 如果沒有傳入 position，預設不變（避免沿用上次意外值）
      if (options.position === undefined) {
        // do nothing
      } else {
        // 如果傳入但不合法，忽略
      }
    }

    // timeout handling: if provided use it, otherwise reset to default
    // 特殊規則：danger/error 類型預設不自動關閉（除非明確指定 timeout）
    if (options.timeout !== undefined) {
      timeout.value = options.timeout;
    } else if (msgType === 'danger' || msgType === 'error') {
      timeout.value = 0; // danger/error 預設不自動關閉
    } else {
      timeout.value = DEFAULT_TIMEOUT;
    }

    // blockInteraction handling: 是否阻止背景互動
    // 特殊規則：danger/error 類型預設鎖住背景（除非明確指定 blockInteraction）
    if (options.blockInteraction !== undefined) {
      blockInteraction.value = options.blockInteraction;
    } else if (msgType === 'danger' || msgType === 'error') {
      blockInteraction.value = true; // danger/error 預設鎖住背景
    } else {
      blockInteraction.value = false;
    }

    const t = timeout.value ?? 0;
    if (t > 0) {
      hideTimer = setTimeout(() => {
        hide();
      }, t);
    }
  };

  const hide = () => {
    visible.value = false;
    message.value = '';
    // keep type? we reset to default to avoid stale types
    type.value = 'info';

    if (hideTimer) {
      clearTimeout(hideTimer);
      hideTimer = null;
    }

    // restore previous position if requested
    if (_restorePositionAfterHide && _prevPosition) {
      position.value = _prevPosition;
    }
    _prevPosition = null;
    _restorePositionAfterHide = false;

    // reset timeout to default to avoid carrying over a custom value
    timeout.value = DEFAULT_TIMEOUT;

    // reset blockInteraction
    blockInteraction.value = false;
  };

  const setPosition = (pos) => {
    if (ALLOWED_POSITIONS.includes(pos)) {
      position.value = pos;
    }
  };

  const setTimeoutValue = (ms) => {
    timeout.value = Number.isFinite(ms) ? ms : DEFAULT_TIMEOUT;
  };

  // convenience helpers
  const success = (msg, options = {}) => show(msg, 'success', options);
  const error = (msg, options = {}) => show(msg, 'danger', options);
  const info = (msg, options = {}) => show(msg, 'info', options);

  return {
    visible,
    message,
    type,
    position,
    timeout,
    blockInteraction,
    show,
    hide,
    setPosition,
    setTimeoutValue,
    success,
    error,
    info
  };
});
