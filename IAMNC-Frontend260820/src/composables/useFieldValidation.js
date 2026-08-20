/**
 * 表單欄位驗證狀態管理 Composable
 * 
 * 提供簡化的欄位驗證狀態管理，專為即時驗證設計
 * 主要用於：失焦驗證、即時紅框提示等
 * 
 * 與 useValidation 的差別：
 * - useValidation：完整的驗證系統，包含規則定義、錯誤訊息等
 * - useFieldValidation：輕量級的欄位驗證狀態管理，只關注 true/false
 * 
 * @example
 * ```javascript
 * import { useFieldValidation } from '@/composables/useFieldValidation'
 * 
 * // 定義需要驗證的欄位
 * const fieldNames = ['userName', 'email', 'phone']
 * const { errors, validateField, clearErrors, hasErrors } = useFieldValidation(fieldNames)
 * 
 * // 失焦時驗證（自動判斷空值）
 * const onBlur = (fieldName) => {
 *   validateField(fieldName, formData[fieldName])
 * }
 * 
 * // 檢查是否有錯誤
 * if (errors.userName) {
 *   // 顯示紅框
 * }
 * ```
 */

import { reactive } from 'vue';

/**
 * 創建欄位驗證狀態管理器
 * @param {Array<string>} fieldNames - 需要驗證的欄位名稱陣列
 * @returns {Object} 驗證狀態管理器
 */
export function useFieldValidation(fieldNames = []) {
  // 初始化錯誤狀態（所有欄位預設為 false）
  const errors = reactive(
    fieldNames.reduce((acc, fieldName) => {
      acc[fieldName] = false;
      return acc;
    }, {})
  );

  /**
   * 預設驗證邏輯：檢查是否為空
   * @param {*} value - 欄位值
   * @returns {boolean} true = 有錯誤（空值）, false = 無錯誤（有值）
   */
  const defaultValidator = value => {
    // null 或 undefined
    if (value === null || value === undefined) {
      return true; // 有錯誤
    }

    // 空字串或只有空白
    if (typeof value === 'string') {
      return value.trim() === ''; // 有錯誤
    }

    // 空陣列
    if (Array.isArray(value)) {
      return value.length === 0; // 有錯誤
    }

    // 空物件
    if (typeof value === 'object') {
      return Object.keys(value).length === 0; // 有錯誤
    }

    // 其他情況（數字 0、false 等）視為有值
    return false; // 無錯誤
  };

  /**
   * 驗證單一欄位
   * @param {string} fieldName - 欄位名稱
   * @param {*} value - 欄位值
   * @param {Function} customCheck - 自訂檢查函數（選填）
   * @returns {boolean} 是否有錯誤
   */
  const validateField = (fieldName, value, customCheck = null) => {
    if (!(fieldName in errors)) {
      // eslint-disable-next-line no-console
      console.warn(`欄位 "${fieldName}" 未在驗證清單中`);
      return false;
    }

    // 使用自訂檢查函數或預設驗證器
    const hasError = customCheck ? customCheck(value) : defaultValidator(value);

    errors[fieldName] = hasError;
    return hasError;
  };

  /**
   * 驗證多個欄位
   * @param {Object} formData - 表單數據 { fieldName: value }
   * @returns {boolean} 是否有任何錯誤
   */
  const validateFields = formData => {
    let hasAnyError = false;

    Object.keys(errors).forEach(fieldName => {
      const value = formData[fieldName];
      const hasError = validateField(fieldName, value);
      if (hasError) {
        hasAnyError = true;
      }
    });

    return hasAnyError;
  };

  /**
   * 驗證多個欄位並返回統一錯誤訊息
   * @param {Object} formData - 表單數據 { fieldName: value }
   * @param {string} errorMessage - 統一的錯誤訊息（預設：「請填寫必填欄位」）
   * @returns {Object} { isValid: boolean, errorMessage: string }
   */
  const validateFieldsWithMessage = (formData, errorMessage = '請填寫必填欄位') => {
    let hasAnyError = false;

    Object.keys(errors).forEach(fieldName => {
      const value = formData[fieldName];
      const hasError = validateField(fieldName, value);
      if (hasError) {
        hasAnyError = true;
      }
    });

    return {
      isValid: !hasAnyError,
      errorMessage: hasAnyError ? errorMessage : ''
    };
  };

  /**
   * 清除所有驗證錯誤
   */
  const clearErrors = () => {
    Object.keys(errors).forEach(key => {
      errors[key] = false;
    });
  };

  /**
   * 清除特定欄位的錯誤
   * @param {string} fieldName - 欄位名稱
   */
  const clearError = fieldName => {
    if (fieldName in errors) {
      errors[fieldName] = false;
    }
  };

  /**
   * 設定特定欄位的錯誤狀態
   * @param {string} fieldName - 欄位名稱
   * @param {boolean} hasError - 是否有錯誤
   */
  const setError = (fieldName, hasError = true) => {
    if (fieldName in errors) {
      errors[fieldName] = hasError;
    }
  };

  /**
   * 檢查是否有任何錯誤
   * @returns {boolean}
   */
  const hasErrors = () => {
    return Object.values(errors).some(error => error === true);
  };

  /**
   * 取得所有錯誤的欄位名稱
   * @returns {Array<string>}
   */
  const getErrorFields = () => {
    return Object.entries(errors)
      .filter(([, hasError]) => hasError === true)
      .map(([fieldName]) => fieldName);
  };

  /**
   * 批次設定錯誤狀態
   * @param {Object} errorStates - { fieldName: boolean }
   */
  const setErrors = errorStates => {
    Object.entries(errorStates).forEach(([fieldName, hasError]) => {
      if (fieldName in errors) {
        errors[fieldName] = hasError;
      }
    });
  };

  return {
    errors, // reactive 錯誤狀態物件
    validateField, // 驗證單一欄位
    validateFields, // 驗證多個欄位
    validateFieldsWithMessage, // 驗證多個欄位並返回統一錯誤訊息
    clearErrors, // 清除所有錯誤
    clearError, // 清除特定欄位錯誤
    setError, // 設定特定欄位錯誤
    setErrors, // 批次設定錯誤
    hasErrors, // 檢查是否有錯誤
    getErrorFields // 取得所有錯誤欄位
  };
}

/**
 * 創建欄位驗證規則
 * 提供常用的驗證規則函數
 */
export const fieldValidators = {
  /**
   * 必填（不能為空）
   */
  required: value => {
    if (value === null || value === undefined) {
      return true;
    }
    if (typeof value === 'string' && value.trim() === '') {
      return true;
    }
    if (Array.isArray(value) && value.length === 0) {
      return true;
    }
    return false;
  },

  /**
   * 必填且需要修剪空白
   */
  requiredTrimmed: value => {
    return !value || !value.trim();
  },

  /**
   * 需要兩個欄位至少一個有值
   */
  requiredOneOf: (value1, value2) => {
    return !value1 && !value2;
  },

  /**
   * 陣列不能為空
   */
  requiredArray: value => {
    return !Array.isArray(value) || value.length === 0;
  },

  /**
   * 選項必選
   */
  requiredSelect: value => {
    return !value || value === '' || value === null;
  }
};
