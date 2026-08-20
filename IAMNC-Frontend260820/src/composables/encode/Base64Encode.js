/**
 * Base64 編碼工具
 * 用於將資料進行 Base64 去識別化編碼
 *
 * @param {any} input - 要編碼的資料（會先轉為 JSON 字串）
 * @returns {string} Base64 編碼後的字串
 *
 * @example
 * const encoded = Base64Encode({ pin: '1234' });
 * // 返回: "eyJwaW4iOiIxMjM0In0="
 */
export function Base64Encode(input) {
  return btoa(unescape(encodeURIComponent(JSON.stringify(input))));
}

/**
 * Base64 解碼工具
 * 用於將 Base64 編碼的資料還原
 *
 * @param {string} encoded - Base64 編碼的字串
 * @returns {any} 解碼後的資料
 *
 * @example
 * const decoded = Base64Decode("eyJwaW4iOiIxMjM0In0=");
 * // 返回: { pin: '1234' }
 */
export function Base64Decode(encoded) {
  return JSON.parse(decodeURIComponent(escape(atob(encoded))));
}
