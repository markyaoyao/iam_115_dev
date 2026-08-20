/**
 * 表單驗證 Composable
 *
 * 提供響應式的表單驗證功能
 *
 * 使用範例：
 * ```javascript
 * import { useValidation } from '@/composables/useValidation'
 *
 * const { errors, validate, validateField, clearErrors, hasErrors } = useValidation()
 *
 * // 定義驗證規則
 * const rules = {
 *   userName: [
 *     { validator: 'required', message: '使用者名稱為必填' },
 *     { validator: 'minLength', params: [3], message: '至少 3 個字元' }
 *   ],
 *   email: [
 *     { validator: 'required', message: 'Email 為必填' },
 *     { validator: 'email', message: 'Email 格式不正確' }
 *   ]
 * }
 *
 * // 驗證單一欄位
 * validateField('userName', formData.userName, rules.userName)
 *
 * // 驗證所有欄位
 * const isValid = validate(formData, rules)
 * ```
 */

import { ref, computed } from 'vue';
import * as validators from '@/helpers/validation';

export function useValidation() {
  // 儲存所有欄位的錯誤訊息
  const errors = ref({});

  /**
   * 驗證單一欄位
   * @param {string} fieldName - 欄位名稱
   * @param {*} value - 欄位值
   * @param {Array} rules - 驗證規則陣列
   * @returns {boolean} 是否通過驗證
   */
  const validateField = (fieldName, value, rules = []) => {
    if (!rules || rules.length === 0) {
      delete errors.value[fieldName];
      return true;
    }

    for (const rule of rules) {
      const { validator, params = [], message } = rule;

      // 如果是自訂函數
      if (typeof validator === 'function') {
        try {
          const result = validator(value);
          if (result !== true) {
            errors.value[fieldName] = message || result;
            return false;
          }
        } catch (error) {
          if (import.meta.env.DEV) {
            // eslint-disable-next-line no-console
            console.error(`驗證器執行錯誤 (${fieldName}):`, error);
          }
          errors.value[fieldName] = message || '驗證失敗';
          return false;
        }
        continue;
      }

      // 如果是字串（使用內建驗證器）
      if (typeof validator === 'string') {
        const validatorFn = validators[`validate${capitalize(validator)}`];

        if (!validatorFn) {
          if (import.meta.env.DEV) {
            // eslint-disable-next-line no-console
            console.warn(`找不到驗證器: ${validator}`);
          }
          continue;
        }

        try {
          let result;
          if (validator === 'required') {
            result = validatorFn(value, fieldName);
          } else {
            result = validatorFn(value, ...params);
          }

          if (result !== true) {
            errors.value[fieldName] = message || result;
            return false;
          }
        } catch (error) {
          if (import.meta.env.DEV) {
            // eslint-disable-next-line no-console
            console.error(`驗證器執行錯誤 (${fieldName}, ${validator}):`, error);
          }
          errors.value[fieldName] = message || '驗證失敗';
          return false;
        }
      }
    }

    // 驗證通過，清除錯誤
    delete errors.value[fieldName];
    return true;
  };

  /**
   * 驗證整個表單
   * @param {Object} formData - 表單數據
   * @param {Object} rules - 驗證規則 { fieldName: [rules] }
   * @returns {boolean} 是否通過驗證
   */
  const validate = (formData, rules) => {
    let isValid = true;
    errors.value = {};

    for (const [fieldName, fieldRules] of Object.entries(rules)) {
      const fieldValue = formData[fieldName];
      const fieldValid = validateField(fieldName, fieldValue, fieldRules);
      if (!fieldValid) {
        isValid = false;
      }
    }

    return isValid;
  };

  /**
   * 清除所有錯誤訊息
   */
  const clearErrors = () => {
    errors.value = {};
  };

  /**
   * 清除特定欄位的錯誤訊息
   * @param {string} fieldName - 欄位名稱
   */
  const clearError = (fieldName) => {
    delete errors.value[fieldName];
  };

  /**
   * 設定特定欄位的錯誤訊息
   * @param {string} fieldName - 欄位名稱
   * @param {string} message - 錯誤訊息
   */
  const setError = (fieldName, message) => {
    errors.value[fieldName] = message;
  };

  /**
   * 是否有錯誤
   */
  const hasErrors = computed(() => Object.keys(errors.value).length > 0);

  /**
   * 獲取特定欄位的錯誤訊息
   * @param {string} fieldName - 欄位名稱
   * @returns {string|undefined}
   */
  const getError = (fieldName) => errors.value[fieldName];

  /**
   * 批次驗證必填欄位（快捷方法）
   * @param {Object} fields - { 欄位名稱: 值 }
   * @returns {boolean} 是否全部通過
   */
  const validateRequired = (fields) => {
    let isValid = true;

    for (const [fieldName, value] of Object.entries(fields)) {
      const result = validators.validateRequired(value, fieldName);
      if (result !== true) {
        errors.value[fieldName] = result;
        isValid = false;
      }
    }

    return isValid;
  };

  return {
    errors,
    validate,
    validateField,
    validateRequired,
    clearErrors,
    clearError,
    setError,
    hasErrors,
    getError
  };
}

/**
 * 輔助函數：首字母大寫
 */
function capitalize(str) {
  return str.charAt(0).toUpperCase() + str.slice(1);
}

/**
 * 預定義的常用驗證規則
 */
export const commonRules = {
  // 必填
  required: (message) => ({
    validator: 'required',
    message: message || '此欄位為必填'
  }),

  // Email
  email: (message) => ({
    validator: 'email',
    message: message || 'Email 格式不正確'
  }),

  // 電話
  phone: (message) => ({
    validator: 'phone',
    message: message || '電話號碼格式不正確'
  }),

  // 手機
  mobile: (message) => ({
    validator: 'mobile',
    message: message || '手機號碼格式不正確'
  }),

  // 身份證
  id: (message) => ({
    validator: 'ID',
    message: message || '身份證格式不正確'
  }),

  // 最小長度
  minLength: (min, message) => ({
    validator: 'minLength',
    params: [min],
    message: message || `長度不能少於 ${min} 個字元`
  }),

  // 最大長度
  maxLength: (max, message) => ({
    validator: 'maxLength',
    params: [max],
    message: message || `長度不能超過 ${max} 個字元`
  }),

  // 長度範圍
  lengthRange: (min, max, message) => ({
    validator: 'lengthRange',
    params: [min, max],
    message: message || `長度必須在 ${min} 到 ${max} 個字元之間`
  }),

  // 數字
  number: (message) => ({
    validator: 'number',
    message: message || '必須為數字'
  }),

  // 正整數
  positiveInteger: (message) => ({
    validator: 'positiveInteger',
    message: message || '必須為正整數'
  }),

  // 數字範圍
  numberRange: (min, max, message) => ({
    validator: 'numberRange',
    params: [min, max],
    message: message || `數字必須在 ${min} 到 ${max} 之間`
  })
};
