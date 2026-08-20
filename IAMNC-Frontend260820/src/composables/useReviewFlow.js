/**
 * 審查流程管理 Composable
 *
 * @description
 * 統一管理審查流程的查詢、狀態追蹤和顯示邏輯
 *
 * @usage
 * ```javascript
 * import { useReviewFlow } from '@/composables/useReviewFlow.js';
 *
 * const {
 *   reviewFlowStep,           // 審查流程步驟列表
 *   reviewFlowStepFiltered,   // 已過濾並排序的步驟
 *   firstPendingStep,         // 第一個待審步驟
 *   queryReviewFlow           // 查詢審查流程的方法
 * } = useReviewFlow(formData);
 *
 * // 查詢審查流程
 * await queryReviewFlow();
 * ```
 *
 * @param {Object} formData - 表單資料物件，必須包含 applyNo
 * @returns {Object} 審查流程相關的狀態和方法
 */

import { ref, computed } from 'vue';
import { iamnc2020 } from '../api/modules/request.js';
import { useAlertStore } from '../stores/alertStore';

export function useReviewFlow(formData) {
  // ====== 狀態管理 ======
  const reviewFlowModalRef = ref(null);
  const reviewFlowStep = ref([]);
  const isLoading = ref(false);

  const alertStore = useAlertStore();

  // ====== 計算屬性 ======

  /**
   * 已過濾並排序的審查流程步驟
   * - 過濾掉沒有 addTime 的步驟
   * - 按照 addTime 升序排序
   */
  const reviewFlowStepFiltered = computed(() => {
    return reviewFlowStep.value
      .filter((step) => step.addTime)
      .slice()
      .sort((a, b) => new Date(a.addTime) - new Date(b.addTime));
  });

  /**
   * 第一個待審核的步驟
   */
  const firstPendingStep = computed(() =>
    reviewFlowStep.value.find((item) => item.status === 'pending')
  );

  /**
   * 是否有審查流程資料
   */
  const hasReviewFlow = computed(() => reviewFlowStep.value.length > 0);

  /**
   * 當前審查階段數量
   */
  const totalSteps = computed(() => reviewFlowStep.value.length);

  /**
   * 已完成的審查步驟數量
   */
  const completedSteps = computed(
    () => reviewFlowStep.value.filter((step) => step.status === 'completed').length
  );

  /**
   * 待審核的步驟數量
   */
  const pendingSteps = computed(
    () => reviewFlowStep.value.filter((step) => step.status === 'pending').length
  );

  // ====== 方法 ======

  /**
   * 查詢審查流程
   * @throws {Error} 如果查詢失敗
   */
  const queryReviewFlow = async () => {
    if (!formData.applyNo) {
      console.warn('[useReviewFlow] queryReviewFlow: applyNo 為空');
      return;
    }

    isLoading.value = true;

    try {
      const response = await iamnc2020.queryReviewFlow(formData.applyNo);

      if (response.result && response.data) {
        reviewFlowStep.value = response.data || [];

        // eslint-disable-next-line no-console
        console.log(`[useReviewFlow] 查詢審查流程成功: ${reviewFlowStep.value.length} 筆資料`);
      } else {
        const errorMessage = getErrorMessage(response, '查詢審查流程失敗');
        alertStore.show(errorMessage, 'warning');
        reviewFlowStep.value = [];
      }
    } catch (error) {
      const errorMessage = getErrorMessage(error.response?.data || error, '查詢審查流程失敗');
      alertStore.show(errorMessage, 'danger');
      reviewFlowStep.value = [];

      // eslint-disable-next-line no-console
      console.error('[useReviewFlow] 查詢審查流程錯誤:', error);

      throw error; // 重新拋出錯誤供呼叫者處理
    } finally {
      isLoading.value = false;
    }
  };

  /**
   * 清除審查流程資料
   */
  const clearReviewFlow = () => {
    reviewFlowStep.value = [];
  };

  /**
   * 重新整理審查流程
   */
  const refreshReviewFlow = async () => {
    clearReviewFlow();
    await queryReviewFlow();
  };

  // ====== 輔助函數 ======

  /**
   * 通用錯誤訊息處理函數
   * @param {Object} response - 錯誤回應物件
   * @param {string} defaultMessage - 預設錯誤訊息
   * @returns {string} 錯誤訊息
   */
  const getErrorMessage = (response, defaultMessage = '操作失敗') => {
    // 優先使用 response.message（後端統一格式）
    if (response?.message) {
      return response.message;
    }

    // 處理 data.Message 的情況
    if (response?.data?.Message) {
      if (Array.isArray(response.data.Message)) {
        // 如果 Message 是陣列，取第一個錯誤訊息
        return response.data.Message.length > 0 ? response.data.Message[0] : defaultMessage;
      } else if (typeof response.data.Message === 'string') {
        return response.data.Message;
      }
    }

    return defaultMessage;
  };

  // ====== 回傳 ======
  return {
    // 狀態
    reviewFlowModalRef,
    reviewFlowStep,
    isLoading,

    // 計算屬性
    reviewFlowStepFiltered,
    firstPendingStep,
    hasReviewFlow,
    totalSteps,
    completedSteps,
    pendingSteps,

    // 方法
    queryReviewFlow,
    clearReviewFlow,
    refreshReviewFlow
  };
}
