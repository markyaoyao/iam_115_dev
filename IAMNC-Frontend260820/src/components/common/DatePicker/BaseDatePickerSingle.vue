<template>
  <div class="date_signle">
    <div class="date_item">
      <div class="item">
        <input
          :id="dateId"
          ref="inputRef"
          type="text"
          :class="['form-control', { datepicker: showPicker }]"
          :disabled="isDisabled"
          @click="onDateClick"
          @input="onDateInput"
          @blur="onDateBlur"
        />
      </div>
    </div>
    <div v-show="isError" class="error_message">
      {{ errorMessage }}
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue';
import { setZero } from '../../../helpers/format';
import { zhTWQuery } from '../../../helpers/date';

const props = defineProps({
  dateId: { type: String },
  isDisabled: { type: Boolean },
  isError: { type: Boolean },
  errorMessage: { type: String },
  customDefaultDate: { type: String, default: '' }, // 自訂預設日期,如果有值則使用該日期作為初始值
  useSystemDate: { type: Boolean, default: false }, // 是否使用系統日期作為初始值
  emitAD: { type: Boolean, default: true }, // true: 發送民國年, false: 發送西元年
  showPicker: { type: Boolean, default: false }, // true: 顯示日期選擇器, false: 純文字輸入
  dateTitle: { type: String, default: '日期' }, // 日期欄位的名稱,例如: '申請日期'、'受理日期'、'輔導日期'等
  modelValue: { type: String, default: '' } // 支援 v-model
});

const date = ref('');

// Template ref
const inputRef = ref(null);

// 標記是否正在使用 datepicker（防止 blur 事件與 changeDate 衝突）
const isUsingDatepicker = ref(false);

// 標記是否正在處理失焦事件（防止 changeDate 干擾）
const isProcessingBlur = ref(false);

// 記錄點擊前的原始值，用於判斷是否真的有修改
const originalValue = ref('');

// 輸入延遲定時器
const inputTimer = ref(null);

const emits = defineEmits(['datepickerDate', 'validateData', 'update:modelValue']);
// 暴露清除方法給父組件使用
const clearDate = () => {
  // 清空內部狀態
  date.value = '';
  originalValue.value = '';

  // 清空輸入框顯示（使用 ref）
  if (inputRef.value) {
    inputRef.value.value = '';
  }

  // 清空日期選擇器
  if (props.showPicker) {
    $(`#${props.dateId}`).datepicker('clearDates');
  }

  // 發送清空事件通知父組件
  emits('datepickerDate', '');
};

// 使用 defineExpose 暴露方法
defineExpose({
  clearDate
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
      let year = cleanDate.substring(0, 2);
      const month = cleanDate.substring(2, 4);
      const day = cleanDate.substring(4, 6);
      // 補零到 3 位數
      year = year.padStart(3, '0');
      return `${year}/${month}/${day}`;
    } else if (cleanDate.length === 7) {
      // YYYMMDD 格式
      const year = cleanDate.substring(0, 3);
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

// 通用的日期格式化函數
function formatDateFromInput(inputValue) {
  const cleanValue = inputValue.replace(/[\/\s]/g, '');
  if (!/^\d+$/.test(cleanValue)) {
    return null;
  }

  let formattedDate = '';

  if (cleanValue.length === 7) {
    // YYYMMDD 格式 -> YYY/MM/DD
    const year = cleanValue.substring(0, 3);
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
function emitDateEvent(formattedDate) {
  if (!formattedDate) {
    emits('datepickerDate', '');
    emits('update:modelValue', '');
    return;
  }

  const parts = formattedDate.split('/');
  const taiwanYear = parts[0];
  const month = parts[1];
  const day = parts[2];

  const dateValue = `${taiwanYear}/${month}/${day}`;
  emits('update:modelValue', dateValue);

  if (props.emitAD) {
    emits('datepickerDate', dateValue);
  } else {
    const adYear = (Number(taiwanYear) + 1911).toString();
    emits('datepickerDate', `${adYear}/${month}/${day}`);
  }
}

// 通用的錯誤處理函數
function handleDateError(target, errorMessage) {
  alert(errorMessage);

  // 清空狀態
  date.value = '';
  target.value = '';
  originalValue.value = '';

  // 清空選擇器
  if (props.showPicker) {
    $(`#${props.dateId}`).datepicker('clearDates');
  }

  // 強制更新 DOM
  setTimeout(() => {
    target.value = '';
  }, 0);

  // 發送清空事件
  emits('datepickerDate', '');
}

// 日期點擊事件 - 移除斜線（允許手動編輯）
const onDateClick = (e) => {
  // 如果組件被禁用，阻止所有操作
  if (props.isDisabled) {
    e.preventDefault();
    return;
  }

  // 記錄點擊前的原始值（包含斜線的格式化值）
  originalValue.value = date.value;

  // 如果有 showPicker，則不移除斜線（讓 datepicker 處理）
  // 只有純文字輸入模式才移除斜線
  if (!props.showPicker && e.target.value) {
    e.target.value = e.target.value.replace(/\//g, '');
  }
};

// 日期輸入處理函數
const onDateInput = (e) => {
  // 如果組件被禁用，阻止所有操作
  if (props.isDisabled) {
    e.preventDefault();
    return;
  }

  if (!props.showPicker) {
    return;
  } // 只在有 datepicker 時才處理

  const inputValue = e.target.value;

  // 先檢查是否為完整的日期格式 (YYY/MM/DD 或 YYYY/MM/DD)
  if (syncFormattedDateToPicker(`#${props.dateId}`, inputValue)) {
    return;
  }

  // 清除之前的定時器
  if (inputTimer.value) {
    clearTimeout(inputTimer.value);
  }

  // 檢查是否為純數字且長度足夠格式化
  const cleanValue = inputValue.replace(/[\/\s]/g, '');
  if (
    /^\d+$/.test(cleanValue) &&
    (cleanValue.length === 6 || cleanValue.length === 7 || cleanValue.length === 8)
  ) {
    // 設定延遲處理，讓使用者有時間繼續輸入
    inputTimer.value = setTimeout(() => {
      const formattedDate = formatDateFromInput(inputValue);
      if (formattedDate) {
        e.target.value = formattedDate;
        syncDatepicker(`#${props.dateId}`, formattedDate);
      }
    }, 800); // 800ms 延遲，讓使用者有足夠時間輸入
  }
};

// 日期失焦事件
const onDateBlur = (e) => {
  // 如果組件被禁用，不處理失焦事件
  if (props.isDisabled) {
    return;
  }

  // 標記正在處理失焦事件
  isProcessingBlur.value = true;

  // 如果正在使用 datepicker，則跳過手動輸入的驗證
  if (isUsingDatepicker.value) {
    isUsingDatepicker.value = false;
    isProcessingBlur.value = false;

    if (date.value) {
      e.target.value = date.value;
    }
    return;
  }

  // 處理手動輸入的情況
  if (e.target.value != null && e.target.value.trim() !== '') {
    const formattedDate = formatTaiwanDate(e.target.value);

    // 如果格式化後的日期就是點擊前的原始值，表示使用者沒有修改，直接恢復格式
    if (formattedDate === originalValue.value) {
      e.target.value = formattedDate;
      isProcessingBlur.value = false;
      return;
    }

    if (formattedDate && isValidDate(formattedDate)) {
      // 設定日期值
      date.value = formattedDate;
      originalValue.value = formattedDate;

      // 直接設定 input 的值，不觸發 datepicker 的任何事件
      e.target.value = formattedDate;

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

      // 發送事件
      emitDateEvent(formattedDate);

      // 延遲重置失焦標記，確保所有處理完成
      setTimeout(() => {
        isProcessingBlur.value = false;
      }, 300);
    } else {
      // 日期格式錯誤
      handleDateError(e.target, '日期格式錯誤,請輸入有效的日期 (格式: YYY/MM/DD)');
      isProcessingBlur.value = false;
    }
  } else {
    // 如果輸入框為空，清空對應的 date.value
    date.value = '';
    isProcessingBlur.value = false;
  }

  // 發送驗證事件
  emits('validateData', date.value);
};

const datepickerDate = () => {
  const $picker = $(`#${props.dateId}`).datepicker(zhTWQuery);

  // 如果組件是 disabled 狀態，禁用 datepicker
  if (props.isDisabled) {
    $picker.datepicker('disable');
  }

  // 如果已經有日期,設置選擇器的日期
  if (date.value) {
    const parts = date.value.split('/');
    const taiwanYear = parseInt(parts[0]);
    const month = parseInt(parts[1]) - 1; // JavaScript month 從 0 開始
    const day = parseInt(parts[2]);
    const adYear = taiwanYear + 1911;
    $picker.datepicker('setDate', new Date(adYear, month, day));
  }

  $picker.on('changeDate', (e) => {
    // 如果正在處理失焦事件，則忽略 changeDate 事件
    if (isProcessingBlur.value) {
      return;
    }

    // 如果正在使用 datepicker，則忽略
    if (isUsingDatepicker.value) {
      return;
    }

    // 只有當事件是由日期選擇器點選產生時才處理（不處理手動輸入）
    // 檢查是否有 date 屬性，且輸入框的值包含斜線
    if (!e.date) {
      isUsingDatepicker.value = false;
      return;
    }

    const inputValue = e.currentTarget.value;
    if (!inputValue || inputValue.indexOf('/') === -1) {
      // 如果沒有斜線，表示使用者正在手動輸入，還沒完成，忽略此次 changeDate 事件
      isUsingDatepicker.value = false;
      return;
    }

    // 標記正在使用 datepicker
    isUsingDatepicker.value = true;

    if (e.currentTarget.value) {
      // datepicker 回傳的格式應該是 yyyy/mm/dd (因為我們設定了 format)
      let processedValue = e.currentTarget.value;

      // 處理可能的分隔符號 (/ 或 -)
      processedValue = processedValue.replace(/-/g, '/');

      const parts = processedValue.split('/');
      if (parts.length === 3) {
        const year = parts[0];
        const month = parts[1].padStart(2, '0'); // 確保月份是兩位數
        const day = parts[2].padStart(2, '0'); // 確保日期是兩位數

        // 判斷是西元年還是民國年
        if (year.length === 4) {
          // 西元年，轉成民國年
          const adYear = parseInt(year);
          const taiwanYear = (adYear - 1911).toString().padStart(3, '0');
          date.value = `${taiwanYear}/${month}/${day}`;
        } else {
          // 民國年，確保補零到3位數
          const taiwanYear = year.padStart(3, '0');
          date.value = `${taiwanYear}/${month}/${day}`;
        }

        // 更新輸入框顯示
        e.currentTarget.value = date.value;

        // 確保前導零被保留
        const actualInput = document.getElementById(props.dateId);
        if (actualInput && actualInput.value !== date.value) {
          actualInput.value = date.value;
        }

        // 更新原始值，因為使用者已經選擇了新日期
        originalValue.value = date.value;
      }
    }

    // 發送事件
    if (date.value) {
      const parts = date.value.split('/');
      const taiwanYear = parts[0];
      const month = parts[1];
      const day = parts[2];

      if (props.emitAD) {
        emits('datepickerDate', `${taiwanYear}/${month}/${day}`);
      } else {
        const adYear = (Number(taiwanYear) + 1911).toString();
        emits('datepickerDate', `${adYear}/${month}/${day}`);
      }
    }
  });
};

// 取得初始日期 (如果有設定的話)
const getInitialDate = () => {
  // 優先使用 customDefaultDate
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

// ✅ 新增：監聽 modelValue 變化
watch(
  () => props.modelValue,
  (newValue) => {
    console.log('========================================');
    console.log('🔍 [BaseDatePickerSingle] modelValue 變化');
    console.log('========================================');
    console.log('dateId:', props.dateId);
    console.log('新值:', newValue);
    console.log('舊值:', date.value);
    console.log('========================================');

    // 如果新值與當前值相同，不做處理
    if (newValue === date.value) {
      console.log('⏭️ 值未變化，跳過更新');
      return;
    }

    // 如果 modelValue 為空，清空組件
    if (newValue === '' || newValue === null || newValue === undefined) {
      console.log('✅ modelValue 為空，清空組件');

      // 清空內部狀態
      date.value = '';
      originalValue.value = '';

      // 清空輸入框
      if (inputRef.value) {
        inputRef.value.value = '';
      }

      // 清空日期選擇器
      if (props.showPicker) {
        $(`#${props.dateId}`).datepicker('clearDates');
      }
    } else {
      // 如果 modelValue 有新值，更新組件
      console.log('✅ modelValue 更新，同步到組件');

      date.value = newValue;
      originalValue.value = newValue;

      // 更新輸入框
      if (inputRef.value) {
        inputRef.value.value = newValue;
      }

      // 更新日期選擇器
      if (props.showPicker && newValue) {
        const parts = newValue.split('/');
        if (parts.length === 3) {
          const taiwanYear = parseInt(parts[0]);
          const month = parseInt(parts[1]) - 1;
          const day = parseInt(parts[2]);
          const adYear = taiwanYear + 1911;

          console.log('📅 更新 DatePicker:', { taiwanYear, month: month + 1, day, adYear });

          // ✅ 使用 setTimeout 確保 datepicker 已經初始化
          setTimeout(() => {
            const $picker = $(`#${props.dateId}`);
            if ($picker.length > 0) {
              $picker.datepicker('setDate', new Date(adYear, month, day));
              console.log('✅ DatePicker 已更新');
            } else {
              console.warn('⚠️ DatePicker 尚未初始化，無法更新');
            }
          }, 100);
        }
      }
    }

    console.log('========================================');
  },
  { immediate: false } // ✅ 不立即執行，避免與 onMounted 衝突
);

onMounted(() => {
  // 優先使用 modelValue，否則使用初始日期
  const initialDate = props.modelValue || getInitialDate();
  if (initialDate) {
    date.value = initialDate;
    originalValue.value = initialDate;

    // 手動設定 input 的值（不使用 Vue 綁定）
    if (inputRef.value) {
      inputRef.value.value = initialDate;
    }
  }

  // 只有在 showPicker 為 true 時才初始化日期選擇器
  if (props.showPicker) {
    datepickerDate();
  }
});
</script>

<style scoped>
.date_signle {
  display: flex;
  flex-direction: column;
}

.date_item {
  display: flex;
}

.item {
  display: flex;
}

.form-control {
  width: 100%;
  padding: 8px 12px;
  /* border: 1px solid #ddd; */
  border-radius: 4px;
  font-size: 14px;
}

.form-control:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 0 2px rgba(0, 123, 255, 0.25);
}

.error_input {
  border-color: #dc3545 !important;
}

.error_message {
  color: #dc3545;
  font-size: 12px;
  margin-top: 4px;
}
</style>
