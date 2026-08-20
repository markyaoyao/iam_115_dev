<template>
  <div class="date_years_month_group">
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="dateStartId"
            ref="startInputRef"
            type="text"
            :class="['form-control', { datepicker: showPicker }]"
            :style="{ height: isStartDisabled ? '100%' : 'auto' }"
            :disabled="isStartDisabled"
            :value="currentStartDate"
            @click="onStartDateClick"
            @input="onStartDateInput"
            @blur="onStartDateBlur"
          />
        </div>
      </div>
    </div>
    <div class="symbol">~</div>
    <div class="date_signle">
      <div class="date_item">
        <div class="item">
          <input
            :id="dateEndId"
            ref="endInputRef"
            type="text"
            :class="['form-control', { datepicker: showPicker }]"
            :style="{ height: isStartDisabled ? '100%' : 'auto' }"
            :disabled="isEndDisabled"
            :value="currentEndDate"
            @click="onEndDateClick"
            @input="onEndDateInput"
            @blur="onEndDateBlur"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed, watch, watchEffect } from 'vue';

// 若傳入的是西元年（4位數，如 2026/04/21），自動轉成民國年（115/04/21）
function toRocIfAD(dateStr) {
  if (!dateStr) return '';
  const adPattern = /^(\d{4})[\/\-](\d{1,2})[\/\-](\d{1,2})$/;
  const match = dateStr.match(adPattern);
  if (match) {
    const adYear = parseInt(match[1]);
    const roc = (adYear - 1911).toString().padStart(3, '0');
    const m = match[2].padStart(2, '0');
    const d = match[3].padStart(2, '0');
    return `${roc}/${m}/${d}`;
  }
  return dateStr; // 已是民國年或其他格式，原樣返回
}
import { setZero } from '../../../helpers/format';
import { zhTWQuery } from '../../../helpers/date';
import { useAlertStore } from '@/stores/alertStore';

const alertStore = useAlertStore();

const props = defineProps({
  dateStartId: { type: String },
  dateEndId: { type: String },
  isStartDisabled: { type: Boolean },
  isEndDisabled: { type: Boolean },
  customDefaultDate: { type: String, default: '' }, // 自訂預設日期,如果有值則使用該日期作為初始值（起訖相同）
  customStartDate: { type: String, default: '' }, // 自訂起始日期預設值
  customEndDate: { type: String, default: '' }, // 自訂結束日期預設值
  useSystemDate: { type: Boolean, default: false }, // 是否使用系統日期作為初始值
  emitAD: { type: Boolean, default: true }, // true: 發送民國年, false: 發送西元年
  showPicker: { type: Boolean, default: false }, // true: 顯示日期選擇器, false: 純文字輸入
  dateTitle: { type: String, default: '日期' }, // 日期欄位的名稱,例如: '申請日期'、'受理日期'、'輔導日期'等
  dateStartTitle: { type: String, default: '' }, // 開始日期的自訂標題,例如: '開始日期'、'申請日期起'
  dateEndTitle: { type: String, default: '' }, // 結束日期的自訂標題,例如: '結束日期'、'申請日期迄'
  autoFillEnd: { type: Boolean, default: false }, // 當迄為空時，是否自動將起的值帶入迄
  validateEndDateNotBeforeToday: { type: Boolean, default: false } // 是否驗證迄日不小於系統日期(預設不驗證)
});

const date = ref({
  start: '',
  end: ''
});

// Template refs
const startInputRef = ref(null);
const endInputRef = ref(null);

// 標記是否正在使用 datepicker（防止 blur 事件與 changeDate 衝突）
const isUsingDatepicker = ref({
  start: false,
  end: false
});

// 標記是否正在處理失焦事件（防止 changeDate 干擾）
const isProcessingBlur = ref({
  start: false,
  end: false
});

// 記錄點擊前的原始值，用於判斷是否真的有修改
const originalValue = ref({
  start: '',
  end: ''
});

// 輸入延遲定時器
const inputTimer = ref({
  start: null,
  end: null
});

const emits = defineEmits(['datepickerStartDate', 'datepickerEndDate']);

// 計算開始日期的顯示標題
const computedStartTitle = computed(() => {
  return props.dateStartTitle || `${props.dateTitle}起`;
});

// 計算結束日期的顯示標題
const computedEndTitle = computed(() => {
  return props.dateEndTitle || `${props.dateTitle}迄`;
});

// 暴露清除方法給父組件使用
const clearDates = () => {
  // 清空內部狀態
  date.value.start = '';
  date.value.end = '';
  originalValue.value.start = '';
  originalValue.value.end = '';

  // 清空輸入框顯示（使用 ref）
  if (startInputRef.value) {
    startInputRef.value.value = '';
  }
  if (endInputRef.value) {
    endInputRef.value.value = '';
  }

  // 清空日期選擇器
  if (props.showPicker) {
    $(`#${props.dateStartId}`).datepicker('clearDates');
    $(`#${props.dateEndId}`).datepicker('clearDates');
  }

  // 發送清空事件通知父組件
  emits('datepickerStartDate', '');
  emits('datepickerEndDate', '');
};

// 使用 defineExpose 暴露方法
defineExpose({
  clearDates
});

// 格式化台灣日期
function formatTaiwanDate(dateStr) {
  if (!dateStr) {
    return dateStr;
  }

  // 移除所有斜線和空格
  const cleanDate = dateStr.replace(/[\/\s]/g, '');

  // 如果輸入的是純數字,嘗試格式化
  if (/^\d+$/.test(cleanDate)) {
    if (cleanDate.length === 6) {
      // YYMMDD 或 YMMDD 格式 (例如: 980510 -> 098/05/10)
      const year = cleanDate.substring(0, 2).padStart(3, '0');
      const month = cleanDate.substring(2, 4);
      const day = cleanDate.substring(4, 6);
      return `${year}/${month}/${day}`;
    } else if (cleanDate.length === 7) {
      // YYYMMDD 格式
      const year = cleanDate.substring(0, 3).padStart(3, '0');
      const month = cleanDate.substring(3, 5);
      const day = cleanDate.substring(5, 7);
      return `${year}/${month}/${day}`;
    } else if (cleanDate.length === 8) {
      // YYYYMMDD 格式,轉換為民國年
      const adYear = parseInt(cleanDate.substring(0, 4));
      const month = cleanDate.substring(4, 6);
      const day = cleanDate.substring(6, 8);
      const taiwanYear = adYear - 1911;
      return `${taiwanYear.toString().padStart(3, '0')}/${month}/${day}`;
    }
  }

  return dateStr;
}

// 驗證日期是否有效
function isValidDate(dateStr) {
  if (!dateStr) {
    return false;
  }

  const taiwanDatePattern = /^\d{3}\/\d{2}\/\d{2}$/;
  if (!taiwanDatePattern.test(dateStr)) {
    return false;
  }

  const parts = dateStr.split('/');
  const year = parseInt(parts[0]);
  const month = parseInt(parts[1]);
  const day = parseInt(parts[2]);

  // 檢查月份範圍
  if (month < 1 || month > 12) {
    return false;
  }

  // 檢查日期範圍
  if (day < 1 || day > 31) {
    return false;
  }

  // 轉換為西元年以便使用 JavaScript Date 驗證
  const adYear = year + 1911;

  // 使用 Date 物件驗證日期是否真實存在
  const date = new Date(adYear, month - 1, day);

  // 檢查 Date 物件是否有效且與輸入的值相符
  return date.getFullYear() === adYear && date.getMonth() === month - 1 && date.getDate() === day;
}

// 驗證開始日期是否大於結束日期
function validateDateRange(startDate, endDate) {
  if (!startDate || !endDate) {
    return true;
  } // 如果任一日期為空，則不驗證

  const startParts = startDate.split('/');
  const endParts = endDate.split('/');

  const startYear = parseInt(startParts[0]) + 1911;
  const startMonth = parseInt(startParts[1]);
  const startDay = parseInt(startParts[2]);

  const endYear = parseInt(endParts[0]) + 1911;
  const endMonth = parseInt(endParts[1]);
  const endDay = parseInt(endParts[2]);

  const start = new Date(startYear, startMonth - 1, startDay);
  const end = new Date(endYear, endMonth - 1, endDay);

  return start <= end;
}

// 通用的日期格式化函數
function formatDateFromInput(inputValue) {
  const cleanValue = inputValue.replace(/[\/\s]/g, '');
  if (!/^\d+$/.test(cleanValue)) {
    return null;
  }

  let formattedDate = '';

  if (cleanValue.length === 7) {
    // YYYMMDD 格式 -> YYY/MM/DD
    const year = cleanValue.substring(0, 3).padStart(3, '0');
    const month = cleanValue.substring(3, 5);
    const day = cleanValue.substring(5, 7);
    formattedDate = `${year}/${month}/${day}`;
  } else if (cleanValue.length === 6) {
    // YYMMDD 格式 -> YYY/MM/DD (補零)
    const year = cleanValue.substring(0, 2).padStart(3, '0');
    const month = cleanValue.substring(2, 4);
    const day = cleanValue.substring(4, 6);
    formattedDate = `${year}/${month}/${day}`;
  } else if (cleanValue.length === 8) {
    // YYYYMMDD 格式 -> YYY/MM/DD (轉民國年)
    const adYear = parseInt(cleanValue.substring(0, 4));
    const month = cleanValue.substring(4, 6);
    const day = cleanValue.substring(6, 8);
    const taiwanYear = (adYear - 1911).toString().padStart(3, '0');
    formattedDate = `${taiwanYear}/${month}/${day}`;
  }

  return formattedDate && isValidDate(formattedDate) ? formattedDate : null;
}

// 通用的 datepicker 同步函數
function syncDatepicker(datePickerId, formattedDate) {
  if (!formattedDate) {
    return false;
  }

  const parts = formattedDate.split('/');
  const taiwanYear = parseInt(parts[0]);
  const monthNum = parseInt(parts[1]) - 1;
  const dayNum = parseInt(parts[2]);
  const adYear = taiwanYear + 1911;
  const newDate = new Date(adYear, monthNum, dayNum);

  if (
    newDate.getFullYear() === adYear &&
    newDate.getMonth() === monthNum &&
    newDate.getDate() === dayNum
  ) {
    $(datePickerId).datepicker('setDate', newDate);
    return true;
  }
  return false;
}

// 通用的已格式化日期同步函數 (用於有斜線的完整格式)
function syncFormattedDateToPicker(datePickerId, inputValue) {
  const datePattern = /^(\d{3,4})\/(\d{2})\/(\d{2})$/;
  const match = inputValue.match(datePattern);

  if (!match) {
    return false;
  }

  const year = match[1];
  const month = match[2];
  const day = match[3];

  let adYear;
  if (year.length === 4) {
    adYear = parseInt(year);
  } else if (year.length === 3) {
    adYear = parseInt(year) + 1911;
  }

  if (adYear && !isNaN(adYear)) {
    const monthNum = parseInt(month) - 1;
    const dayNum = parseInt(day);
    const newDate = new Date(adYear, monthNum, dayNum);

    if (
      newDate.getFullYear() === adYear &&
      newDate.getMonth() === monthNum &&
      newDate.getDate() === dayNum
    ) {
      $(datePickerId).datepicker('setDate', newDate);
      return true;
    }
  }
  return false;
}

// 通用的事件發送函數
function emitDateEvent(eventName, formattedDate) {
  if (!formattedDate) {
    emits(eventName, '');
    return;
  }

  const parts = formattedDate.split('/');
  const taiwanYear = parts[0];
  const month = parts[1];
  const day = parts[2];

  if (props.emitAD) {
    emits(eventName, `${taiwanYear}/${month}/${day}`);
  } else {
    const adYear = (Number(taiwanYear) + 1911).toString();
    emits(eventName, `${adYear}/${month}/${day}`);
  }
}

// 通用的錯誤處理函數
function handleDateError(target, dateType, errorMessage) {
  // alert(errorMessage);
  alertStore.show(errorMessage, 'danger');
  // 清空狀態
  date.value[dateType] = '';
  target.value = '';
  originalValue.value[dateType] = '';

  // 清空選擇器
  if (props.showPicker) {
    const pickerId = dateType === 'start' ? props.dateStartId : props.dateEndId;
    $(`#${pickerId}`).datepicker('clearDates');
  }

  // 強制更新 DOM
  setTimeout(() => {
    target.value = '';
  }, 0);

  // 發送清空事件
  const eventName = dateType === 'start' ? 'datepickerStartDate' : 'datepickerEndDate';
  emits(eventName, '');
}

// 通用的自動填充結束日期函數
function autoFillEndDate(startDate) {
  if (!props.autoFillEnd || !startDate || date.value.end) {
    return;
  }

  const endInput = document.getElementById(props.dateEndId);
  if (!endInput || endInput.value.trim()) {
    return;
  }

  // 標記起日期和迄日期都正在使用 datepicker (防止雙向觸發)
  isUsingDatepicker.value.start = true;
  isUsingDatepicker.value.end = true;

  // 填充結束日期
  date.value.end = startDate;
  endInput.value = startDate;
  originalValue.value.end = startDate;

  // 更新迄日期選擇器的顯示日期（需要同步選擇器）
  if (props.showPicker) {
    const parts = startDate.split('/');
    const taiwanYear = parseInt(parts[0]);
    const month = parseInt(parts[1]) - 1;
    const day = parseInt(parts[2]);
    const adYear = taiwanYear + 1911;
    $(`#${props.dateEndId}`).datepicker('setDate', new Date(adYear, month, day));
  }

  // ⚠️ 關鍵：啟動監控機制，防止 datepicker 在延遲後修改 input 值
  // 與失焦處理相同，datepicker 會延遲修改 input 值
  const lockValue = startDate;
  let modificationDetected = false;

  const observer = new MutationObserver(() => {
    if (endInput.value !== lockValue && !modificationDetected) {
      modificationDetected = true;
      endInput.value = lockValue;
    }
  });

  observer.observe(endInput, {
    attributes: true,
    attributeFilter: ['value']
  });

  let checkCount = 0;
  const checkInterval = setInterval(() => {
    checkCount++;

    if (endInput.value !== lockValue) {
      modificationDetected = true;
      endInput.value = lockValue;

      if (checkCount < 45) {
        checkCount = 45;
      }
    }

    if (checkCount >= 50) {
      clearInterval(checkInterval);
      observer.disconnect();

      if (endInput.value !== lockValue) {
        endInput.value = lockValue;
      }
    }
  }, 20);

  // 發送事件
  emitDateEvent('datepickerEndDate', startDate);

  // 延遲重置標記（因為 setDate 會觸發 changeDate 事件）
  setTimeout(() => {
    isUsingDatepicker.value.start = false;
    isUsingDatepicker.value.end = false;
  }, 100);
}

// 開始日期點擊事件 - 移除斜線（允許手動編輯）
const onStartDateClick = (e) => {
  // 記錄點擊前的原始值（包含斜線的格式化值）
  originalValue.value.start = date.value.start;

  // 如果有 showPicker，則不移除斜線（讓 datepicker 處理）
  // 只有純文字輸入模式才移除斜線
  if (!props.showPicker && e.target.value) {
    e.target.value = e.target.value.replace(/\//g, '');
  }
};

// 通用日期輸入處理函數
const handleDateInput = (e, datePickerId, timerKey) => {
  if (!props.showPicker) {
    return;
  } // 只在有 datepicker 時才處理

  const inputValue = e.target.value;

  // 先檢查是否為完整的日期格式 (YYY/MM/DD 或 YYYY/MM/DD)
  if (syncFormattedDateToPicker(`#${datePickerId}`, inputValue)) {
    return;
  }

  // 清除之前的定時器
  if (inputTimer.value[timerKey]) {
    clearTimeout(inputTimer.value[timerKey]);
  }

  // 檢查是否為純數字且長度足夠格式化
  const cleanValue = inputValue.replace(/[\/\s]/g, '');
  if (
    /^\d+$/.test(cleanValue) &&
    (cleanValue.length === 6 || cleanValue.length === 7 || cleanValue.length === 8)
  ) {
    // 設定延遲處理，讓使用者有時間繼續輸入
    inputTimer.value[timerKey] = setTimeout(() => {
      const formattedDate = formatDateFromInput(inputValue);
      if (formattedDate) {
        e.target.value = formattedDate;
        syncDatepicker(`#${datePickerId}`, formattedDate);
      }
    }, 800); // 800ms 延遲，讓使用者有足夠時間輸入
  }
};

// 開始日期輸入事件
const onStartDateInput = (e) => {
  handleDateInput(e, props.dateStartId, 'start');
};

// 通用的失焦處理函數
const handleDateBlur = (e, dateType) => {
  const isStart = dateType === 'start';
  const usingDatepicker = isStart ? isUsingDatepicker.value.start : isUsingDatepicker.value.end;

  // 標記正在處理失焦事件
  if (isStart) {
    isProcessingBlur.value.start = true;
  } else {
    isProcessingBlur.value.end = true;
  }

  // 如果正在使用 datepicker，則跳過手動輸入的驗證
  if (usingDatepicker) {
    if (isStart) {
      isUsingDatepicker.value.start = false;
      isProcessingBlur.value.start = false;
    } else {
      isUsingDatepicker.value.end = false;
      isProcessingBlur.value.end = false;
    }

    const currentDate = isStart ? date.value.start : date.value.end;
    if (currentDate) {
      e.target.value = currentDate;
    }
    return;
  }

  // 處理手動輸入的情況
  if (e.target.value != null && e.target.value.trim() !== '') {
    const formattedDate = formatTaiwanDate(e.target.value);
    const originalVal = isStart ? originalValue.value.start : originalValue.value.end;

    // 如果格式化後的日期就是點擊前的原始值，表示使用者沒有修改，直接恢復格式
    if (formattedDate === originalVal) {
      e.target.value = formattedDate;
      if (isStart) {
        isProcessingBlur.value.start = false;
      } else {
        isProcessingBlur.value.end = false;
      }
      return;
    }

    if (formattedDate && isValidDate(formattedDate)) {
      // 檢查日期範圍
      const otherDate = isStart ? date.value.end : date.value.start;
      const isValidRange = isStart
        ? !otherDate || validateDateRange(formattedDate, otherDate)
        : !otherDate || validateDateRange(otherDate, formattedDate);

      if (!isValidRange) {
        const errorMsg = isStart
          ? `${computedStartTitle.value}不可大於${computedEndTitle.value}`
          : `${computedEndTitle.value}不可小於${computedStartTitle.value}`;
        handleDateError(e.target, dateType, errorMsg);
        if (isStart) {
          isProcessingBlur.value.start = false;
        } else {
          isProcessingBlur.value.end = false;
        }
        return;
      }

      // 設定日期值
      if (isStart) {
        date.value.start = formattedDate;
        originalValue.value.start = formattedDate;
      } else {
        date.value.end = formattedDate;
        originalValue.value.end = formattedDate;
      }

      // 直接設定 input 的值
      e.target.value = formattedDate;

      // 同步 datepicker 內部狀態，確保下次開啟選擇器時顯示正確日期
      // 必須在此同步，否則 datepicker 在 hide 後可能用舊日期覆蓋 input
      if (props.showPicker) {
        const pickerId = isStart ? `#${props.dateStartId}` : `#${props.dateEndId}`;
        // 暫時解綁 changeDate，避免 setDate 觸發後覆蓋剛設的值
        const changeHandler = isStart ? datepickerStartChangeDate : datepickerEndChangeDate;
        $(pickerId).off('changeDate', changeHandler);
        syncDatepicker(pickerId, formattedDate);
        setTimeout(() => {
          $(pickerId).on('changeDate', changeHandler);
        }, 800);
      }

      // ⚠️ 關鍵：啟動監控機制，防止 datepicker 在延遲後修改 input 值
      // Bootstrap Datepicker 會在失焦後約 500-600ms 執行格式化，移除前導零
      // 因此需要持續監控並強制恢復正確值
      const targetInput = e.target;
      const lockValue = formattedDate;
      let modificationDetected = false;

      // 使用 MutationObserver 監控 value 屬性變化（通常無法捕獲 property 變化，但作為備用）
      const observer = new MutationObserver(() => {
        if (targetInput.value !== lockValue && !modificationDetected) {
          modificationDetected = true;
          targetInput.value = lockValue;
        }
      });

      observer.observe(targetInput, {
        attributes: true,
        attributeFilter: ['value']
      });

      // 使用定時器定期檢查（主要監控方式，因為 value 是 property 不是 attribute）
      let checkCount = 0;
      const checkInterval = setInterval(() => {
        checkCount++;

        // 檢查值是否被修改
        if (targetInput.value !== lockValue) {
          modificationDetected = true;
          targetInput.value = lockValue;

          // 檢測到修改後，再多檢查幾次確保恢復成功
          if (checkCount < 45) {
            checkCount = 45; // 跳到接近結束，只再檢查 5 次
          }
        }

        // 檢查 50 次（50 * 20ms = 1000ms）或檢測到修改後再檢查 5 次
        if (checkCount >= 50) {
          clearInterval(checkInterval);
          observer.disconnect();

          // 最後確認一次
          if (targetInput.value !== lockValue) {
            targetInput.value = lockValue;
          }
        }
      }, 20); // 每 20ms 檢查一次

      // 自動填充結束日期 (只有開始日期才會觸發)
      if (isStart) {
        autoFillEndDate(formattedDate);
      }

      // 發送事件
      const eventName = isStart ? 'datepickerStartDate' : 'datepickerEndDate';
      emitDateEvent(eventName, formattedDate);

      // 延遲重置失焦標記，確保所有處理完成（需涵蓋 datepicker hide 週期）
      setTimeout(() => {
        if (isStart) {
          isProcessingBlur.value.start = false;
        } else {
          isProcessingBlur.value.end = false;
        }
      }, 1000);
    } else {
      // 日期格式錯誤
      handleDateError(e.target, dateType, '日期格式錯誤,請輸入有效的日期 (格式: YYY/MM/DD)');
      if (isStart) {
        isProcessingBlur.value.start = false;
      } else {
        isProcessingBlur.value.end = false;
      }
    }
  } else {
    // 如果輸入框為空，清空對應的 date.value
    if (isStart) {
      date.value.start = '';
      isProcessingBlur.value.start = false;
    } else {
      date.value.end = '';
      isProcessingBlur.value.end = false;
    }
  }
};

// 開始日期失焦事件
const onStartDateBlur = (e) => {
  handleDateBlur(e, 'start');
};

// 起日期的 changeDate 事件處理函數（抽出來方便重新綁定）
const datepickerStartChangeDate = (e) => {
  // 如果正在處理失焦事件，則忽略 changeDate 事件
  if (isProcessingBlur.value.start) {
    return;
  }

  // 如果正在使用 datepicker (例如自動填充期間)，則忽略
  if (isUsingDatepicker.value.start) {
    return;
  }

  // 只有當事件是由日期選擇器點選產生時才處理（不處理手動輸入）
  if (!e.date) {
    isUsingDatepicker.value.start = false;
    return;
  }

  const inputValue = e.currentTarget.value;
  if (!inputValue || inputValue.indexOf('/') === -1) {
    // 如果沒有斜線，表示使用者正在手動輸入，還沒完成
    isUsingDatepicker.value.start = false;
    return;
  }

  // 標記正在使用 datepicker
  isUsingDatepicker.value.start = true;

  // 記錄變更前的有效值，驗證失敗時用來還原
  const prevStart = date.value.start;

  if (e.currentTarget.value) {
    const processedValue = e.currentTarget.value.replace(/-/g, '/');

    const parts = processedValue.split('/');
    if (parts.length === 3) {
      const year = parts[0];
      const month = parts[1].padStart(2, '0');
      const day = parts[2].padStart(2, '0');

      // 判斷是西元年還是民國年
      if (year.length === 4) {
        // 西元年，轉成民國年
        const adYear = parseInt(year);
        const taiwanYear = (adYear - 1911).toString().padStart(3, '0');
        date.value.start = `${taiwanYear}/${month}/${day}`;
      } else {
        // 民國年，確保補零到3位數
        const taiwanYear = year.padStart(3, '0');
        date.value.start = `${taiwanYear}/${month}/${day}`;
      }

      // 更新輸入框顯示
      e.currentTarget.value = date.value.start;

      // 確保前導零被保留
      const actualInput = document.getElementById(props.dateStartId);
      if (actualInput && actualInput.value !== date.value.start) {
        actualInput.value = date.value.start;
      }

      // 更新原始值
      originalValue.value.start = date.value.start;
    }
  }

  // 檢查日期範圍：開始日期不可大於結束日期
  if (date.value.start && date.value.end) {
    if (!validateDateRange(date.value.start, date.value.end)) {
      alertStore.show(`${computedStartTitle.value}不可大於${computedEndTitle.value}`, 'warning');

      // 還原成變更前的有效值（而非清空）
      const restoreValue = prevStart || '';
      date.value.start = restoreValue;
      originalValue.value.start = restoreValue;
      e.currentTarget.value = restoreValue;
      const actualInput = document.getElementById(props.dateStartId);
      if (actualInput) actualInput.value = restoreValue;
      if (props.showPicker) {
        if (restoreValue) {
          syncDatepicker(`#${props.dateStartId}`, restoreValue);
        } else {
          $(`#${props.dateStartId}`).datepicker('clearDates');
        }
      }
      if (restoreValue) {
        emitDateEvent('datepickerStartDate', restoreValue);
      } else {
        emits('datepickerStartDate', '');
      }
      isUsingDatepicker.value.start = false;
      return;
    }
  }

  // 如果啟用自動填充且結束日期為空，則將起日期帶入迄日期
  if (props.autoFillEnd && date.value.start && !date.value.end) {
    const endInput = document.getElementById(props.dateEndId);

    // 檢查結束日期欄位是否有實際值
    if (endInput) {
      const endInputValue = endInput.value.trim();

      // 只有當結束日期欄位為空時才自動填充
      if (!endInputValue) {
        // 標記正在使用 datepicker (防止 changeDate 事件干擾)
        isUsingDatepicker.value.end = true;

        date.value.end = date.value.start;
        endInput.value = date.value.start;
        // 更新結束日期的原始值
        originalValue.value.end = date.value.start;

        // 更新迄日期選擇器的顯示日期
        if (props.showPicker) {
          const $endPicker = $(`#${props.dateEndId}`);
          const parts = date.value.start.split('/');
          const taiwanYear = parseInt(parts[0]);
          const month = parseInt(parts[1]) - 1;
          const day = parseInt(parts[2]);
          const adYear = taiwanYear + 1911;

          // 暫時解綁 changeDate 事件，避免它覆蓋我們的格式
          $endPicker.off('changeDate', datepickerEndChangeDate);
          $endPicker.datepicker('setDate', new Date(adYear, month, day));

          // 確保 input 值是正確的
          endInput.value = date.value.start;

          // 啟動監控機制，防止被 datepicker 覆蓋
          let checkCount = 0;
          const maxChecks = 5;
          let foundMismatch = false;

          const checkInterval = setInterval(() => {
            if (endInput && endInput.value !== date.value.start) {
              if (!foundMismatch) {
                foundMismatch = true;
                checkCount = 0;
              }
              endInput.value = date.value.start;
            }

            checkCount++;
            if (checkCount >= maxChecks) {
              clearInterval(checkInterval);
            }
          }, 50);

          // 1000ms 後清除監控，並重新綁定 changeDate 事件
          setTimeout(() => {
            clearInterval(checkInterval);
            $endPicker.on('changeDate', datepickerEndChangeDate);
            isUsingDatepicker.value.end = false;
          }, 1000);
        } else {
          // 沒有 showPicker 時直接重置標記
          isUsingDatepicker.value.end = false;
        }

        // 同時發送結束日期事件
        const parts = date.value.start.split('/');
        const taiwanYear = parts[0];
        const month = parts[1];
        const day = parts[2];

        if (props.emitAD) {
          emits('datepickerEndDate', `${taiwanYear}/${month}/${day}`);
        } else {
          const adYear = (Number(taiwanYear) + 1911).toString();
          emits('datepickerEndDate', `${adYear}/${month}/${day}`);
        }
      }
    }
  }

  // 發送事件
  if (date.value.start) {
    const parts = date.value.start.split('/');
    const taiwanYear = parts[0];
    const month = parts[1];
    const day = parts[2];

    if (props.emitAD) {
      emits('datepickerStartDate', `${taiwanYear}/${month}/${day}`);
    } else {
      const adYear = (Number(taiwanYear) + 1911).toString();
      emits('datepickerStartDate', `${adYear}/${month}/${day}`);
    }
  }
};

const datepickerStartDate = (skipSetDate = false) => {
  const $startPicker = $(`#${props.dateStartId}`).datepicker(zhTWQuery);

  // 如果已經有起日期且不跳過設定,設置選擇器的日期
  if (!skipSetDate && date.value.start) {
    const parts = date.value.start.split('/');
    const taiwanYear = parseInt(parts[0]);
    const month = parseInt(parts[1]) - 1; // JavaScript month 從 0 開始
    const day = parseInt(parts[2]);
    const adYear = taiwanYear + 1911;
    $startPicker.datepicker('setDate', new Date(adYear, month, day));
  }

  $startPicker.on('changeDate', datepickerStartChangeDate);
};

// 結束日期點擊事件 - 移除斜線（允許手動編輯）
const onEndDateClick = (e) => {
  // 記錄點擊前的原始值（包含斜線的格式化值）
  originalValue.value.end = date.value.end;

  // 如果有 showPicker，則不移除斜線（讓 datepicker 處理）
  // 只有純文字輸入模式才移除斜線
  if (!props.showPicker && e.target.value) {
    e.target.value = e.target.value.replace(/\//g, '');
  }
};

// 結束日期輸入事件
const onEndDateInput = (e) => {
  handleDateInput(e, props.dateEndId, 'end');
};

// 結束日期失焦事件
const onEndDateBlur = (e) => {
  handleDateBlur(e, 'end');
};

// 迄日期的 changeDate 事件處理函數（抽出來方便重新綁定）
const datepickerEndChangeDate = (e) => {
  // 如果正在處理失焦事件，則忽略 changeDate 事件
  if (isProcessingBlur.value.end) {
    return;
  }

  // 如果正在使用 datepicker (例如自動填充期間)，則忽略
  if (isUsingDatepicker.value.end) {
    return;
  }

  // 只有當事件是由日期選擇器點選產生時才處理（不處理手動輸入）
  if (!e.date) {
    isUsingDatepicker.value.end = false;
    return;
  }

  const inputValue = e.currentTarget.value;
  if (!inputValue || inputValue.indexOf('/') === -1) {
    // 如果沒有斜線，表示使用者正在手動輸入，還沒完成
    isUsingDatepicker.value.end = false;
    return;
  }

  // 標記正在使用 datepicker
  isUsingDatepicker.value.end = true;

  // 記錄變更前的有效值，驗證失敗時用來還原
  const prevEnd = date.value.end;

  if (e.currentTarget.value) {
    const processedValue = e.currentTarget.value.replace(/-/g, '/');

    const parts = processedValue.split('/');
    if (parts.length === 3) {
      const year = parts[0];
      const month = parts[1].padStart(2, '0');
      const day = parts[2].padStart(2, '0');

      // 判斷是西元年還是民國年
      if (year.length === 4) {
        // 西元年，轉成民國年
        const adYear = parseInt(year);
        const taiwanYear = (adYear - 1911).toString().padStart(3, '0');
        date.value.end = `${taiwanYear}/${month}/${day}`;
      } else {
        // 民國年，確保補零到3位數
        const taiwanYear = year.padStart(3, '0');
        date.value.end = `${taiwanYear}/${month}/${day}`;
      }

      // 更新輸入框顯示
      e.currentTarget.value = date.value.end;
      // 更新原始值
      originalValue.value.end = date.value.end;
    }
  }

  // 檢查日期範圍：結束日期不可小於開始日期
  if (date.value.start && date.value.end) {
    if (!validateDateRange(date.value.start, date.value.end)) {
      alertStore.show(`${computedEndTitle.value}不可小於${computedStartTitle.value}`, 'warning');

      // 還原成變更前的有效值（而非清空）
      const restoreValue = prevEnd || '';
      date.value.end = restoreValue;
      originalValue.value.end = restoreValue;
      e.currentTarget.value = restoreValue;
      const actualInput = document.getElementById(props.dateEndId);
      if (actualInput) actualInput.value = restoreValue;
      if (props.showPicker) {
        if (restoreValue) {
          syncDatepicker(`#${props.dateEndId}`, restoreValue);
        } else {
          $(`#${props.dateEndId}`).datepicker('clearDates');
        }
      }
      if (restoreValue) {
        emitDateEvent('datepickerEndDate', restoreValue);
      } else {
        emits('datepickerEndDate', '');
      }
      isUsingDatepicker.value.end = false;
      return;
    }
  }

  // 檢查結束日期不可小於系統日期（可選功能）
  if (date.value.end && props.validateEndDateNotBeforeToday) {
    const today = new Date();
    const rocYear = today.getFullYear() - 1911;
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');
    const todayRocDate = `${String(rocYear).padStart(3, '0')}/${month}/${day}`;

    if (date.value.end.padStart(10, '0') < todayRocDate.padStart(10, '0')) {
      alertStore.show(`${computedEndTitle.value}不可小於系統日期`, 'warning');

      const restoreValue = prevEnd || '';
      date.value.end = restoreValue;
      originalValue.value.end = restoreValue;
      e.currentTarget.value = restoreValue;

      // 同步實際的 input 元素
      const actualInput = document.getElementById(props.dateEndId);
      if (actualInput) {
        actualInput.value = restoreValue;
      }

      // 同步 datepicker
      if (props.showPicker) {
        if (restoreValue) {
          syncDatepicker(`#${props.dateEndId}`, restoreValue);
        } else {
          $(`#${props.dateEndId}`).datepicker('clearDates');
        }
      }

      // 發送事件
      if (restoreValue) {
        emitDateEvent('datepickerEndDate', restoreValue);
      } else {
        emits('datepickerEndDate', '');
      }

      // 重置標記
      isUsingDatepicker.value.end = false;
      return;
    }
  }

  // 發送事件
  if (date.value.end) {
    const parts = date.value.end.split('/');
    const taiwanYear = parts[0];
    const month = parts[1];
    const day = parts[2];

    if (props.emitAD) {
      emits('datepickerEndDate', `${taiwanYear}/${month}/${day}`);
    } else {
      const adYear = (Number(taiwanYear) + 1911).toString();
      emits('datepickerEndDate', `${adYear}/${month}/${day}`);
    }
  }
};

const datepickerEndDate = (skipSetDate = false) => {
  const $endPicker = $(`#${props.dateEndId}`).datepicker(zhTWQuery);

  // 如果已經有迄日期且不跳過設定,設置選擇器的日期
  if (!skipSetDate && date.value.end) {
    const parts = date.value.end.split('/');
    const taiwanYear = parseInt(parts[0]);
    const month = parseInt(parts[1]) - 1; // JavaScript month 從 0 開始
    const day = parseInt(parts[2]);
    const adYear = taiwanYear + 1911;
    $endPicker.datepicker('setDate', new Date(adYear, month, day));
  }

  $endPicker.on('changeDate', datepickerEndChangeDate);
};

// 取得起始日期預設值
const getInitialStartDate = () => {
  // 優先使用 customStartDate
  if (props.customStartDate && props.customStartDate.trim() !== '') {
    return props.customStartDate;
  }
  // 其次使用 customDefaultDate (向後相容)
  if (props.customDefaultDate && props.customDefaultDate.trim() !== '') {
    return props.customDefaultDate;
  }
  // 如果啟用 useSystemDate,返回系統日期
  if (props.useSystemDate) {
    const currentYear = new Date().getFullYear() - 1911;
    const currentMonth = setZero(new Date().getMonth() + 1);
    const currentDate = setZero(new Date().getDate());
    return `${currentYear}/${currentMonth}/${currentDate}`;
  }
  // 否則返回空字串
  return '';
};

// 取得結束日期預設值
const getInitialEndDate = () => {
  // 優先使用 customEndDate
  if (props.customEndDate && props.customEndDate.trim() !== '') {
    return props.customEndDate;
  }
  // 其次使用 customDefaultDate (向後相容)
  if (props.customDefaultDate && props.customDefaultDate.trim() !== '') {
    return props.customDefaultDate;
  }
  // 如果啟用 useSystemDate,返回系統日期
  if (props.useSystemDate) {
    const currentYear = new Date().getFullYear() - 1911;
    const currentMonth = setZero(new Date().getMonth() + 1);
    const currentDate = setZero(new Date().getDate());
    return `${currentYear}/${currentMonth}/${currentDate}`;
  }
  // 否則返回空字串
  return '';
};

// 計算屬性：當前顯示的起始日期（統一轉成民國年顯示）
const currentStartDate = computed(() => {
  return toRocIfAD(props.customStartDate || getInitialStartDate());
});

// 計算屬性：當前顯示的結束日期（統一轉成民國年顯示）
const currentEndDate = computed(() => {
  return toRocIfAD(props.customEndDate || getInitialEndDate());
});

onMounted(() => {
  // 同步內部狀態與計算屬性（統一轉民國年）
  date.value.start = toRocIfAD(currentStartDate.value);
  date.value.end = toRocIfAD(currentEndDate.value);
  originalValue.value.start = date.value.start;
  originalValue.value.end = date.value.end;

  // 只有在 showPicker 為 true 時才初始化日期選擇器
  if (props.showPicker) {
    datepickerStartDate();
    datepickerEndDate();
  }
});

// 監聽 props.customStartDate 變化，同步內部 date.value.start
// watch(
//   () => props.customStartDate,
//   (newVal) => {
//     const roc = toRocIfAD(newVal || '');
//     if (roc !== date.value.start) {
//       date.value.start = roc;
//       originalValue.value.start = roc;
//     }
//   }
// );
watchEffect(() => {
  const roc = toRocIfAD(props.customStartDate || '');
  if (roc && roc !== date.value.start) {
    // 更新內部狀態
    date.value.start = roc;
    originalValue.value.start = roc;

    // 同步到 datepicker
    if (props.showPicker && roc) {
      console.log('同步到 datepicker...');
      syncDatepicker(`#${props.dateStartId}`, roc);
    }
  }
});

// 監聽 props.customEndDate 變化，同步內部 date.value.end
// watch(
//   () => props.customEndDate,
//   (newVal) => {
//     const roc = toRocIfAD(newVal || '');
//     if (roc !== date.value.end) {
//       date.value.end = roc;
//       originalValue.value.end = roc;
//     }
//   }
// );

watchEffect(() => {
  const roc = toRocIfAD(props.customEndDate || '');
  if (roc && roc !== date.value.end) {
    // 更新內部狀態
    date.value.end = roc;
    originalValue.value.end = roc;

    // 同步到 datepicker
    if (props.showPicker && roc) {
      console.log('同步到 datepicker...');
      syncDatepicker(`#${props.dateEndId}`, roc);
    }
  }
});
</script>

<style scoped>
.date_years_month_group {
  display: flex;
  width: 100%;
}

.symbol {
  display: flex;
  margin: auto 6px;
}

.date_signle {
  display: flex;
  margin: auto 8;
}
</style>
