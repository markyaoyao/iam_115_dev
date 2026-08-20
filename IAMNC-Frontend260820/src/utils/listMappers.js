/**
 * List mapping utilities
 *
 * mapBranchCodeList: Normalize branch code list coming from various back-end field namings.
 * Supported input item field aliases:
 *  - code | branchCode | value -> value
 *  - label | branchName | name -> name
 * Returns enriched objects:
 *  - value: canonical code value
 *  - name: pure display name (no code prefix)
 *  - label: `${value}-${name}` combined display
 *
 * mapSystemList: (extracted from useCommonInit) normalize system list.
 * Current backend format already mostly: { value, label }. We enrich with:
 *  - display: `${value}-${label}`
 * 先不調整後端格式；若日後統一，可改成加 name 等欄位，此 mapper 可向後兼容。
 *
 * Safe for empty / undefined input.
 * Pure & side-effect free — ideal for unit testing.
 *
 * @param {Array<Object>} raw Original list items
 * @returns {Array<Object>} normalized list
 */
export function mapBranchCodeList(raw = []) {
  if (!Array.isArray(raw)) {return [];}
  return raw.map(b => {
    const value = b?.value ?? b?.branchCode ?? b?.code ?? '';
    const name = b?.label ?? b?.branchName ?? b?.name ?? '';
    return {
      ...b,
      value,
      name, // pure name only
      label: value && name ? `${value}-${name}` : value || name || ''
    };
  });
}

// 新增：systemList 正規化（僅搬移，不改既有邏輯）
export function mapSystemList(raw = []) {
  if (!Array.isArray(raw)) {return [];}
  return raw.map(item => {
    const value = item?.value ?? '';
    const label = item?.label ?? '';
    const display = value && label ? `${value}-${label}` : value || label || '';
    return {
      ...item,
      value,
      label,
      display
    };
  });
}

// Optional aggregator export (add new mappers here later)
export default {
  mapBranchCodeList,
  mapSystemList
};
