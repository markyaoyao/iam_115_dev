import { ref } from 'vue';
// NOTE: Migrate from deprecated apiClient IAMCommon to unified request module iamCommon
import { iamnc2020 } from '../api/modules/request';

/**
 * 取得申請原因片語的共用 Composable (新版統一)
 * - 改用 /api/iam/pharseCode 統一路徑 (iamCommon.getApplReasonPhrases)
 * - 新增 loading / error 狀態與簡易快取 (依 applyType 區分)
 * - 統一使用 showApplReasonPhrases 觸發 (原 openPhrasesModal 保留為別名，待移除)
 * @param {Object} formData - reactive form model (需包含 applyType, applyDesc)
 * @returns composable api
 */
export function usePhraseTable(formData) {
  // 控制片語彈窗顯示
  const isPhraseVisible = ref(false);
  // 片語資料
  const applReasonPhrases = ref([]);
  // 請求狀態
  const phrasesLoading = ref(false);
  const phrasesError = ref(null);
  // 簡易快取: key = applyType
  const cache = new Map();

  const tableColumns = [
    { key: 'no', label: '項次' },
    { key: 'value', label: '代碼' },
    { key: 'label', label: '片語' }
  ];

  function handlePhrasesModalSelect(item) {
    formData.applyDesc = item.label;
    isPhraseVisible.value = false;
  }
  function handlePhrasesModalCancel() {
    isPhraseVisible.value = false;
  }

  /**
   * 取得並顯示申請原因片語
   * @param {boolean} autoSelectIfSingle - 若只有一筆是否直接帶入 (預設 true)
   * @param {boolean} forceModal - 即使只有一筆也強制顯示彈窗 (預設 false)
   */
  async function showApplReasonPhrases(autoSelectIfSingle = true, forceModal = false) {
    phrasesError.value = null;
    const applyType = formData.applyType ?? 'A';
    // 若快取命中直接使用
    if (cache.has(applyType)) {
      processPhraseResult(cache.get(applyType), { autoSelectIfSingle, forceModal });
      return;
    }
    phrasesLoading.value = true;
    try {
      const params = { formType: 'U', applyType, isSingleQuery: !!autoSelectIfSingle };
      const response = await iamnc2020.getPhraseList(params);
      cache.set(applyType, response);
      processPhraseResult(response, { autoSelectIfSingle, forceModal });
    } catch (e) {
      console.error('讀取片語錯誤', e);
      phrasesError.value = e;
    } finally {
      phrasesLoading.value = false;
    }
  }

  function processPhraseResult(response, { autoSelectIfSingle, forceModal }) {
    if (!response || !response.result) {
      console.error('getApplReasonPhrases:', result?.message);
      return;
    }
    const list = Array.isArray(response.data) ? response.data : [];
    if (list.length === 1 && autoSelectIfSingle && !forceModal) {
      formData.applyDesc = list[0].label;
      return;
    }
    applReasonPhrases.value = list.map((item, i) => ({
      no: i + 1,
      value: item.value,
      label: item.label
    }));
    isPhraseVisible.value = true;
  }

  // Deprecated: 舊名稱，改為呼叫新函式 (保留相容，用於尚未改版頁面)
  function openPhrasesModal(isSingleQuery = false) {
    // 舊版語意: 傳 true 表示想要「單筆自動帶入」，因此 forceModal=false
    showApplReasonPhrases(true, false);
  }

  return {
    isPhraseVisible,
    applReasonPhrases,
    tableColumns,
    handlePhrasesModalSelect,
    handlePhrasesModalCancel,
    showApplReasonPhrases,
    openPhrasesModal, // TODO: 待所有頁面完成改名後移除此別名
    phrasesLoading,
    phrasesError
  };
}
