/**
 * 統一驗證工具函數
 * 用於表單驗證、數據驗證等
 * 
 * 使用方式：
 * import { validateRequired, validatePhone, validateEmail } from '@/helpers/validation'
 */

// ==================== 必填驗證 ====================

/**
 * 驗證必填欄位
 * @param {*} value - 要驗證的值
 * @param {string} fieldName - 欄位名稱（用於錯誤訊息）
 * @returns {boolean|string} true 表示驗證通過，string 表示錯誤訊息
 */
const validateRequired = (value, fieldName = '此欄位') => {
  // 檢查 null、undefined
  if (value === null || value === undefined) {
    return `${fieldName}為必填欄位`;
  }
  
  // 檢查空字串
  if (typeof value === 'string' && value.trim() === '') {
    return `${fieldName}不能為空白`;
  }
  
  // 檢查空陣列
  if (Array.isArray(value) && value.length === 0) {
    return `${fieldName}至少需要選擇一項`;
  }
  
  // 檢查空物件
  if (typeof value === 'object' && !Array.isArray(value) && Object.keys(value).length === 0) {
    return `${fieldName}為必填欄位`;
  }
  
  return true;
};

/**
 * 批次驗證必填欄位
 * @param {Object} fields - { fieldName: value } 格式的物件
 * @returns {Object} { isValid: boolean, errors: { fieldName: errorMessage } }
 */
const validateRequiredFields = (fields) => {
  const errors = {};
  let isValid = true;
  
  Object.entries(fields).forEach(([fieldName, value]) => {
    const result = validateRequired(value, fieldName);
    if (result !== true) {
      errors[fieldName] = result;
      isValid = false;
    }
  });
  
  return { isValid, errors };
};

// ==================== 電話驗證 ====================

/**
 * 驗證市話跟手機號碼
 * @param {string} phone - 電話號碼
 * @returns {boolean}
 */
const validatePhone = (phone) => {
  if (!phone) return false;
  
  // 支援格式：
  // 市話：02-12345678, 0212345678
  // 手機：0912345678, 09-12345678
  const regex = /^((02|03|037|04|049|05|06|07|08|082|0836)\d{6,8}|09\d{8})$/;
  
  // 移除可能的連字號
  const cleanPhone = phone.replace(/-/g, '');
  
  return regex.test(cleanPhone);
};

/**
 * 驗證手機號碼（僅手機）
 * @param {string} mobile - 手機號碼
 * @returns {boolean}
 */
const validateMobile = (mobile) => {
  if (!mobile) return false;
  const cleanMobile = mobile.replace(/-/g, '');
  return /^09\d{8}$/.test(cleanMobile);
};

/**
 * 驗證市話（僅市話）
 * @param {string} tel - 市話號碼
 * @returns {boolean}
 */
const validateTel = (tel) => {
  if (!tel) return false;
  const cleanTel = tel.replace(/-/g, '');
  return /^(02|03|037|04|049|05|06|07|08|082|0836)\d{6,8}$/.test(cleanTel);
};

// ==================== Email 驗證 ====================

/**
 * 驗證 Email
 * @param {string} email - Email 地址
 * @returns {boolean}
 */
const validateEmail = (email) => {
  if (!email) return false;
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return regex.test(email);
};

/**
 * 驗證 Email（別名，保持向後兼容）
 */
const validateMail = validateEmail;

// ==================== 身份證驗證 ====================

/**
 * 驗證身份證
 * @param {string} id - 身份證字號
 * @returns {boolean}
 */
const validateID = (id) => {
  if (!id) return false;
  
  // 檢查格式：第一碼為英文字母，第二碼為 1 或 2，後面 8 碼為數字
  if (!/^[A-Z][12]\d{8}$/.test(id)) {
    return false;
  }
  
  // 英文字母對應的數字
  const letters = {
    A: 10, B: 11, C: 12, D: 13, E: 14, F: 15, G: 16, H: 17, I: 34, J: 18,
    K: 19, L: 20, M: 21, N: 22, O: 35, P: 23, Q: 24, R: 25, S: 26, T: 27,
    U: 28, V: 29, W: 32, X: 30, Y: 31, Z: 33
  };

  const firstChar = id.charAt(0).toUpperCase();
  const nums = [Math.floor(letters[firstChar] / 10), letters[firstChar] % 10];

  // 將後續數字加入陣列
  for (let i = 1; i < 10; i++) {
    nums.push(parseInt(id.charAt(i)));
  }

  // 權重
  const weights = [1, 9, 8, 7, 6, 5, 4, 3, 2, 1];
  let sum = 0;

  // 計算加權總和
  for (let i = 0; i < weights.length; i++) {
    sum += nums[i] * weights[i];
  }

  // 檢查是否能被 10 整除
  return sum % 10 === 0;
};

// ==================== 長度驗證 ====================

/**
 * 驗證欄位長度（最小或最長）
 * @param {string} str - 要驗證的字串
 * @param {number} minLength - 最小長度（預設 0）
 * @param {number} maxLength - 最大長度
 * @returns {boolean}
 */
const validateInput = (str, minLength = 0, maxLength) => {
  if (!str) return minLength === 0;
  
  const { length } = str;
  if (length < minLength || length > maxLength) {
    return false;
  }
  return true;
};

/**
 * 驗證最小長度
 * @param {string} value - 要驗證的值
 * @param {number} min - 最小長度
 * @returns {boolean}
 */
const validateMinLength = (value, min) => {
  if (!value) return false;
  return value.length >= min;
};

/**
 * 驗證最大長度
 * @param {string} value - 要驗證的值
 * @param {number} max - 最大長度
 * @returns {boolean}
 */
const validateMaxLength = (value, max) => {
  if (!value) return true;
  return value.length <= max;
};

/**
 * 驗證範圍長度
 * @param {string} value - 要驗證的值
 * @param {number} min - 最小長度
 * @param {number} max - 最大長度
 * @returns {boolean}
 */
const validateLengthRange = (value, min, max) => {
  if (!value) return min === 0;
  const length = value.length;
  return length >= min && length <= max;
};

// ==================== 數字驗證 ====================

/**
 * 驗證是否為數字
 * @param {*} value - 要驗證的值
 * @returns {boolean}
 */
const validateNumber = (value) => {
  if (value === null || value === undefined || value === '') return false;
  return !isNaN(Number(value));
};

/**
 * 驗證是否為正整數
 * @param {*} value - 要驗證的值
 * @returns {boolean}
 */
const validatePositiveInteger = (value) => {
  if (!validateNumber(value)) return false;
  const num = Number(value);
  return Number.isInteger(num) && num > 0;
};

/**
 * 驗證數字範圍
 * @param {*} value - 要驗證的值
 * @param {number} min - 最小值
 * @param {number} max - 最大值
 * @returns {boolean}
 */
const validateNumberRange = (value, min, max) => {
  if (!validateNumber(value)) return false;
  const num = Number(value);
  return num >= min && num <= max;
};

// ==================== 日期驗證 ====================

/**
 * 驗證日期格式（民國年格式 YYY/MM/DD）
 * @param {string} date - 日期字串
 * @returns {boolean}
 */
const validateRocDate = (date) => {
  if (!date) return false;
  // 格式：111/01/01 或 111-01-01
  return /^\d{2,3}[/-](0[1-9]|1[0-2])[/-](0[1-9]|[12]\d|3[01])$/.test(date);
};

/**
 * 驗證日期格式（西元年格式 YYYY/MM/DD）
 * @param {string} date - 日期字串
 * @returns {boolean}
 */
const validateDate = (date) => {
  if (!date) return false;
  // 格式：2022/01/01 或 2022-01-01
  return /^\d{4}[/-](0[1-9]|1[0-2])[/-](0[1-9]|[12]\d|3[01])$/.test(date);
};

// ==================== 特殊格式驗證 ====================

/**
 * 驗證統一編號（8碼）
 * @param {string} taxId - 統一編號
 * @returns {boolean}
 */
const validateTaxId = (taxId) => {
  if (!taxId || !/^\d{8}$/.test(taxId)) return false;
  
  const weights = [1, 2, 1, 2, 1, 2, 4, 1];
  let sum = 0;
  
  for (let i = 0; i < 8; i++) {
    let product = parseInt(taxId[i]) * weights[i];
    sum += Math.floor(product / 10) + (product % 10);
  }
  
  return sum % 10 === 0 || (taxId[6] === '7' && (sum + 1) % 10 === 0);
};

/**
 * 驗證郵遞區號（3碼或5碼）
 * @param {string} zipCode - 郵遞區號
 * @returns {boolean}
 */
const validateZipCode = (zipCode) => {
  if (!zipCode) return false;
  return /^\d{3,5}$/.test(zipCode);
};

// ==================== 組合驗證器 ====================

/**
 * 創建組合驗證器
 * @param {Array<Function>} validators - 驗證器陣列
 * @returns {Function} 組合後的驗證函數
 * 
 * @example
 * const validateUserName = combineValidators([
 *   (v) => validateRequired(v, '使用者名稱'),
 *   (v) => validateMinLength(v, 3) || '使用者名稱至少 3 個字元',
 *   (v) => validateMaxLength(v, 20) || '使用者名稱最多 20 個字元'
 * ]);
 */
const combineValidators = (validators) => {
  return (value) => {
    for (const validator of validators) {
      const result = validator(value);
      if (result !== true) {
        return result;
      }
    }
    return true;
  };
};

// ==================== 匯出 ====================

export {
  // 必填驗證
  validateRequired,
  validateRequiredFields,
  
  // 電話驗證
  validatePhone,
  validateMobile,
  validateTel,
  
  // Email 驗證
  validateEmail,
  validateMail,
  
  // 身份證驗證
  validateID,
  
  // 長度驗證
  validateInput,
  validateMinLength,
  validateMaxLength,
  validateLengthRange,
  
  // 數字驗證
  validateNumber,
  validatePositiveInteger,
  validateNumberRange,
  
  // 日期驗證
  validateDate,
  validateRocDate,
  
  // 特殊格式驗證
  validateTaxId,
  validateZipCode,
  
  // 組合驗證器
  combineValidators
};
