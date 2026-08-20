/**
 * 布林值轉換成字面量'Y'/'N'
 * @param {boolean} bool
 * @returns 'Y' | 'N'
 */
export function toYesNo(bool) {
  return bool ? 'Y' : 'N';
}

/**
 * 字面量'Y'/'N'轉換成布林值
 * @param {'Y' | 'N'} literal
 * @returns boolean
 */
export function toBoolean(literal) {
  return literal === 'Y';
}

/**
 * 檢查是否為數字
 * @param {unknown} val
 * @returns boolean
 */
export function isNumber(val) {
  const strVal = String(val).trim();
  return strVal !== '' && isFinite(Number(strVal));
}
