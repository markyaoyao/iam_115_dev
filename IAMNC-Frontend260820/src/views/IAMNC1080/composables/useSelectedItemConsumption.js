/** @typedef {import('../types').LeaveDetail} LeaveDetail */
/** @typedef {import('../types').HandleQuerySelectionFunction} HandleQuerySelectionFunction */

import { onActivated } from 'vue';
import { useSearchStore } from '@/stores/searchStore';

/**
 * @param {HandleQuerySelectionFunction} handleQuerySelection
 */
export function useSelectedItemConsumption(handleQuerySelection) {
  const searchStore = useSearchStore();

  // 查詢結果只有一筆，不轉跳 S02，直接代入 S01
  function setupModalCallback() {
    const owner = 'IAMNC1070S01';

    // @ts-ignore
    searchStore.registerModalCallback((data) => {
      handleQuerySelection(data);
    }, owner);
  }

  // 從 S02 選取後導航回來
  function consumeQuerySelection() {
    const { selectedDetailData: selectedData } = /** @type {DetailPayload<LeaveDetail>} */ (
      /** @type {unknown} */ (searchStore.consumePendingEvent())
    );

    handleQuerySelection(selectedData);
  }

  onActivated(() => {
    // 每次激活時都重新註冊 modalCallback，確保回調函數可用
    setupModalCallback();

    // 檢查是否有從 S02 回來的資料
    const hasPendingEvent = searchStore.hasPendingEvent();
    if (hasPendingEvent) {
      consumeQuerySelection();
    }
  });
}
