// import { ref, computed, nextTick } from 'vue'

// /**
//  * 通用查詢彈窗 Composable
//  * @param {Object} fieldMap  定義各表單欄位的 mapping 物件
//  * @param {String} mapKey   fieldMap 裡要取哪一組欄位
//  * @param {Object} dynamicOptions   { [fieldKey]: optionsArray, … } 動態新增選項內容
//  */

// export function useQueryModalConfig(fieldMap, mapKey, dynamicOptions = {}) {
//   if (mapKey == null || mapKey === '') {
//     return { fields: ref([]), openModal: () => {}, isModalVisible: ref(false) }
//   }

//   //   const fields = ref([])
//   const isModalVisible = ref(false)
//   const initValues = ref({})

//   // 取出對應 mapKey 的 baseFields
//   const baseFields = computed(() => fieldMap[mapKey] || [])

//   const fields = computed(() =>
//     baseFields.value.map(f => {
//       // 1. 處理日期 range 欄位的預設值
//       if (f.type === 'date' && f.range && initValues.value[`${f.key}Default`] == null) {
//         const today = new Date()
//         const end   = today.toISOString().slice(0, 10)
//         const sd    = new Date(today)
//         sd.setMonth(today.getMonth() - 6)
//         initValues.value[`${f.key}Default`] = {
//           start: sd.toISOString().slice(0, 10),
//           end
//         }
//       }

//       // 2. 決定這支欄位的 options（動態下拉優先）
//       const opts = dynamicOptions[f.key] ?? f.options

//       // 3. 決定 defaultValue：initValues[keyDefault] / initValues[key] / f.defaultValue / 空
//       const pv = initValues.value[f.key]
//       const dv = initValues.value[`${f.key}Default`] != null
//         ? initValues.value[`${f.key}Default`]
//         : (pv !== undefined && !Array.isArray(pv)
//             ? pv
//             : (f.defaultValue != null
//                 ? f.defaultValue
//                 : (f.range ? { start: '', end: '' } : '')))

//       return {
//         ...f,
//         options: opts,
//         defaultValue: dv,
//         required: f.required ?? false,
//         startKey: f.startKey || `${f.key}Start`,
//         endKey:   f.endKey   || `${f.key}End`,
//       }
//     })
//   )

//   /** 開啟查詢彈窗，並根據傳入的 dynamicDefault 動態產生 fields */
// 	async function openModal(dynamicDefault = {}) {
//     console.log('openModal')
//     // // 1. 記錄外部傳進來的初始值
//     // initialValues.value = { ...dynamicDefault }

//     // // 2. 為所有 date+range 欄位補預設 6 個月區間
//     // const baseFields = fieldMap[mapKey] || []

//     // baseFields.forEach((f) => {
//     //   if (f.type === 'date' && f.range) {
//     //     const dk = `${f.key}Default`
//     //     if (initialValues.value[dk] == null) {
//     //       const today = new Date()
//     //       const end = today.toISOString().slice(0, 10)
//     //       const sd = new Date(today)
//     //       sd.setMonth(today.getMonth() - 6)
//     //       initialValues.value[dk] = { start: sd.toISOString().slice(0, 10), end }
//     //     }
//     //   }
//     // })

//     // // 3. 根據 initialValues + dynamicOptions + fieldMapConfig 組出 fields
//     // fields.value = baseFields.map((f) => {
//     //   // 動態選項優先, 否則回原本的設定
//     //   const opts = dynamicOptions[f.key] ?? f.options

//     //   // 原始值（pv）和 default-key（dk）
//     //   const pv = initialValues.value[f.key]
//     //   const dk = `${f.key}Default`

//     //   // 决定 defaultValue：先看 initialValues[dk]，再看 pv，再看 f.defaultValue，最后给空值或空區間
//     // //   const opts = Array.isArray(pv) && ['select', 'checkbox'].includes(f.type) ? pv : f.options
//     // // 設定預設值
// 	// const dv =
//     //     initialValues.value[dk] != null
//     //       ? initialValues.value[dk]
//     //       : pv !== undefined && !Array.isArray(pv)
//     //         ? pv
//     //         : f.defaultValue != null
//     //           ? f.defaultValue
//     //           : f.range
//     //             ? { start: '', end: '' }
//     //             : ''
//       // 先用 init fieldMap 裡的 defaultValue，最後才走空值
//       //   let dv
//       //   if (initialValues[dk] !== undefined) dv = initialValues[dk]
//       //   else if (pv !== undefined && !Array.isArray(pv)) dv = pv
//       //   else if (f.defaultValue !== undefined) dv = f.defaultValue
//       //   else dv = f.range ? { start: '', end: '' } : ''

//     //   return {
//     //     ...f,
//     //     options: opts,
//     //     defaultValue: dv,
//     //     required: f.required ?? false,
//     //     startKey: f.startKey || `${f.key}Start`,
//     //     endKey: f.endKey || `${f.key}End`,
//     //   }
//     // })
// 	initValues.value = { ...dynamicDefault }
//     await nextTick()   // 確保 fields 先更新
//     isModalVisible.value = true
//   }

//   return {
//     openModal,
//     fields,
//     isModalVisible,
//   }
// }

import { ref, computed, nextTick } from 'vue';
import dayjs from 'dayjs';

/**
 * 通用查詢彈窗 Composable
 * @param {Object} fieldMap         完整欄位設定 { key1: [], key2: [], … }
 * @param {String} mapKey           要用哪一組設定
 * @param {Object} dynamicOptions   動態下拉 { [fieldKey]: Option[] }
 */
export function useQueryModalConfig(fieldMap, mapKey, dynamicOptions = {}) {
  if (!mapKey) {
    const empty = ref([]);
    return { fields: empty, isModalVisible: ref(false), openModal: () => {}, closeModal: () => {} };
  }

  const isModalVisible = ref(false);
  const initValues = ref({});

  // 取出 baseFields
  const baseFields = computed(() => fieldMap[mapKey] || []);

  // 組出最終要給 QueryModal 的 fields
  const fields = computed(() =>
    baseFields.value.map((f) => {
      // ✅ FIXED: 避免在 computed 中修改響應式變數，導致遞歸更新
      // 1. 如果是 date+range，且沒傳入過 Default，就計算預設值但不修改 initValues
      const dk = `${f.key}Default`;
      let defaultDateRange = null;
      const today = dayjs().format('YYYY-MM-DD');
      if (f.type === 'date' && f.range && initValues.value[dk] == null) {
        const end = today;
        const sd = subtractMonthsEndSafe(today, 6);
        defaultDateRange = {
          start: formatTaiwanDate(sd),
          end: formatTaiwanDate(end)
        };
      } else if (f.type === 'date' && !f.range && initValues.value[dk] == null) {
        f.defaultValue = formatTaiwanDate(today);
      }

      // 2. 動態 options 優先，沒有就回 f.options
      const opts = dynamicOptions[f.key] ?? f.options;

      // 3. 計算 defaultValue：先看 initValues[dk] / initValues[f.key] / f.defaultValue / 空
      const pv = initValues.value[f.key];
      const dv =
        initValues.value[dk] != null
          ? initValues.value[dk]
          : defaultDateRange != null
            ? defaultDateRange
            : pv !== undefined && !Array.isArray(pv)
              ? pv
              : f.defaultValue != null
                ? f.defaultValue
                : f.range
                  ? { start: '', end: '' }
                  : '';

      return {
        ...f,
        options: opts,
        defaultValue: dv,
        required: f.required ?? false,
        startKey: f.startKey || `${f.key}Start`,
        endKey: f.endKey || `${f.key}End`
      };
    })
  );

  /**
   * 減去指定月數，若原本日期是月底，結果也會自動對齊到新月份的月底。
   * @param {string|Date|dayjs.Dayjs} date - 原始日期
   * @param {number} months - 要減去的月數
   * @returns {dayjs.Dayjs} 處理後的 Dayjs 物件
   */
  function subtractMonthsEndSafe(date, months) {
    const d = dayjs(date);
    const isEndOfMonth = d.date() === d.daysInMonth();
    const newDate = d.subtract(months, 'month');
    const result = isEndOfMonth ? newDate.endOf('month') : newDate;
    return result.format('YYYY-MM-DD');
  }

  // 格式化台灣日期
  function formatTaiwanDate(dateStr) {
    if (!dateStr) return dateStr;

    const rocYear = dayjs(dateStr).year() - 1911;
    return `${rocYear}/${dayjs(dateStr).format('MM/DD')}`;
  }

  // 開啟 Modal：先設定初始值，再 show
  async function openModal(dynamicDefault = {}) {
    initValues.value = { ...dynamicDefault };
    await nextTick(); // 確保 fields 重算
    isModalVisible.value = true;
  }

  function closeModal() {
    isModalVisible.value = false;
  }

  return { fields, isModalVisible, openModal, closeModal };
}
