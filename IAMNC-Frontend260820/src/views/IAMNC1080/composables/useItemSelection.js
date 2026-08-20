/** @typedef {import('../types').LeaveDetail} LeaveDetail */

import { useRouter } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';
import { useRequestDetail } from './useRequest';

export function useItemSelection() {
  const router = useRouter();
  const searchStore = useSearchStore();
  const alertStore = useAlertStore();
  const loadingStore = useLoadingStore();

  const { getDetail } = useRequestDetail();

  /** @type {(item: LeaveDetail) => Promise<void>} */
  async function handleSelectItem(item) {
    loadingStore.show('正在載入人員轉調離職詳細資料...');

    let selectedDetailData;

    try {
      const response = await getDetail({
        UserId: item.userId ?? '',
        LeaveDate: item.leaveDate ?? '',
        LeaveKind: item.leaveKind ?? ''
      });

      if (response != null) {
        selectedDetailData = response;
        alertStore.show('已載入人員轉調離職細資料', 'success');
      } else {
        throw new Error('查詢人員轉調離職細資料失敗');
      }
    } catch (err) {
      selectedDetailData = item;
      if (err instanceof Error) {
        alertStore.show(`${err}，使用列表資料回填`, 'warning');
      }
    } finally {
      searchStore.emitSelection(
        {
          selectedDetailData,
          isFromListPage: true,
          lastQueryArgs: searchStore.lastQueryArgs
        },
        'list'
      );
      searchStore.clearModalCallback();
      router.push({ name: 'IAMNC1080S01' });
      loadingStore.hide();
    }
  }

  return { handleSelectItem };
}
