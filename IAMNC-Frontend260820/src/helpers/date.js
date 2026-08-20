import { setZero } from './format';

// 修正：移除 maxViewModel 限制，允許完整的日期選擇器功能
export const zhTWQuery = {
  language: 'zh-TW',
  autoclose: true,
  format: 'yyyy/mm/dd',
  startView: 0, // 0: 日期視圖（預設）
  minViewMode: 0, // 0: 最小視圖為日期視圖
  maxViewMode: 2, // 2: 最大視圖為年份視圖（不允許切換到十年視圖）
  immediateUpdates: false, // 禁用即時更新，只在選擇日期時才更新
  forceParse: false // 禁用強制解析，避免手動輸入時自動解析成錯誤日期
};

export const fomatDateTime = i => {
  const year = i.getFullYear();
  const month = setZero(i.getMonth() + 1);
  const date = setZero(i.getDate());
  return `${year}-${month}-${date}T${setZero(new Date().getHours())}:${setZero(new Date().getMinutes())}`;
};

export const dateFomat = i => {
  const year = i.getFullYear();
  const month = setZero(i.getMonth() + 1);
  const date = setZero(i.getDate());
  return `${year}-${month}-${date}`;
};

export const fomatTwYear = i => {
  const year = i.getFullYear() - 1911;
  return year;
};

export const fomatMonth = i => {
  const month = setZero(i.getMonth() + 1);
  return month;
};
export const fomatDate = i => {
  const date = setZero(i.getDate());
  return date;
};
// 轉民國日期
export const formatTwDate = i => {
  const d = new Date(i);
  return `${d.getFullYear() - 1911}/${setZero(d.getMonth() + 1)}/${setZero(d.getDate())}`;
};
