import { ref, computed } from 'vue';
import { defineStore } from 'pinia';

export const useBatchReviewStore = defineStore('batchReviewStore', () => {
  // 批次選取的申請單號清單(同意跟不同意)
  const selectedAgreeApps = ref([]);
  const selectedDisAgreeApps = ref([]);

  // 目前審查到第幾筆（索引）
  // const currentIndex = ref(0);
  // 是否為批次模式
  // const isBatchMode = ref(false);

  // 目前審查的申請單號(同意)
  const currentAgreeApplyNo = computed(() => {
    if (selectedAgreeApps.value.length === 0) return null;
    return selectedAgreeApps.value[currentIndex.value] || null;
  });

  // 目前審查的申請單號(不同意)
  const currentDisAgreeApplyNo = computed(() => {
    if (selectedDisAgreeApps.value.length === 0) return null;
    return selectedDisAgreeApps.value[currentIndex.value] || null;
  });

  // 是否還有下一筆
  // const hasNext = computed(() => {
  //   return currentIndex.value < selectedApps.value.length - 1;
  // });

  // 批次審查進度（例如：1/5）
  // const progress = computed(() => {
  //   if (selectedApps.value.length === 0) return '0/0';
  //   return `${currentIndex.value + 1}/${selectedApps.value.length}`;
  // });

  // 根據申請單號取得對應的路由名稱
  // const getRouteNameByApplyNo = (applyNo) => {
  //   if (!applyNo) return 'IAMNC3020S01';

  //   const firstChar = applyNo.charAt(0);
  //   const routeMap = {
  //     // D: 'IAMNC3010S01', // (自訂)角色與功能權利對照申請
  //     // U: 'IAMNC3020S01', // 權限申請
  //     // A: 'IAMNC3030S01', // 帳號申請
  //     // M: 'IAMNC3010S01', // 管理組織單位
  //     // E: 'IAMNC3040S01', // 人員延長使用期限
  //     // C: 'IAMNC3050S01', // 複製他人權限
  //     // R: 'IAMNC3060S01' // 帳號恢復使用
  //     A: 'IAMNC3010S01', // (自訂)角色與功能權利對照申請
  //     B: 'IAMNC3020S01', // 權限申請
  //     C: 'IAMNC3030S01', // 帳號申請
  //     D: 'IAMNC3060S01', // 人員延長使用期限
  //     E: 'IAMNC3050S01', // 複製他人權限
  //     F: 'IAMNC3060S01' // 帳號恢復使用
  //   };

  //   return routeMap[firstChar] || 'IAMNC3020S01';
  // };

  // 開始批次審查
  // const startBatchReview = (applyNos) => {
  //   if (!Array.isArray(applyNos) || applyNos.length === 0) {
  //     console.warn('批次審查清單為空');
  //     return false;
  //   }

  //   selectedApps.value = [...applyNos];
  //   currentIndex.value = 0;
  //   isBatchMode.value = true;

  //   console.log('開始批次審查:', {
  //     total: selectedApps.value.length,
  //     list: selectedApps.value
  //   });

  //   return true;
  // };

  // 完成當前審查，移動到下一筆
  // const completeCurrentAndNext = () => {
  //   if (!hasNext.value) {
  //     // 已經是最後一筆，結束批次審查
  //     endBatchReview();
  //     return null;
  //   }

  //   currentIndex.value++;
  //   const nextApplyNo = currentApplyNo.value;

  //   console.log('移動到下一筆:', {
  //     index: currentIndex.value,
  //     applyNo: nextApplyNo,
  //     progress: progress.value
  //   });

  //   return nextApplyNo;
  // };

  // 結束批次審查
  // const endBatchReview = () => {
  //   console.log('批次審查結束');
  //   selectedApps.value = [];
  //   currentIndex.value = 0;
  //   isBatchMode.value = false;
  // };

  // 新增單筆申請單號(同意)
  const addAgreeApplyNo = (applyNo) => {
    if (!selectedAgreeApps.value.includes(applyNo)) {
      selectedAgreeApps.value.push(applyNo);
    }
  };

  // 新增單筆申請單號(不同意)
  const addDisAgreeApplyNo = (applyNo) => {
    if (!selectedDisAgreeApps.value.includes(applyNo)) {
      selectedDisAgreeApps.value.push(applyNo);
    }
  };

  // 移除單筆申請單號(同意)
  const removeAgreeApplyNo = (applyNo) => {
    selectedAgreeApps.value = selectedAgreeApps.value.filter((no) => no !== applyNo);
  };

  // 移除單筆申請單號(不同意)
  const removeDisAgreeApplyNo = (applyNo) => {
    selectedDisAgreeApps.value = selectedDisAgreeApps.value.filter((no) => no !== applyNo);
  };

  // 設定批次清單(同意)
  const setAgreeApplyNos = (applyNos) => {
    selectedAgreeApps.value = [...applyNos];
  };

  // 設定批次清單(不同意)
  const setDisAgreeApplyNos = (applyNos) => {
    selectedDisAgreeApps.value = [...applyNos];
  };

  // 清空批次清單(同意)
  const clearAgreeApplyNos = () => {
    selectedAgreeApps.value = [];
  };

  // 清空批次清單(不同意)
  const clearDisAgreeApplyNos = () => {
    selectedDisAgreeApps.value = [];
  };

  // 重置 Store
  const reset = () => {
    selectedAgreeApps.value = [];
    selectedDisAgreeApps.value = [];
    // currentIndex.value = 0;
    // isBatchMode.value = false;
  };

  return {
    // State
    selectedAgreeApps,
    selectedDisAgreeApps,
    // currentIndex,
    // isBatchMode,

    // Getters
    currentAgreeApplyNo,
    currentDisAgreeApplyNo,
    // hasNext,
    // progress,
    // getRouteNameByApplyNo,

    // Actions
    addAgreeApplyNo,
    addDisAgreeApplyNo,
    removeAgreeApplyNo,
    removeDisAgreeApplyNo,
    setAgreeApplyNos,
    setDisAgreeApplyNos,
    clearAgreeApplyNos,
    clearDisAgreeApplyNos,
    reset
  };
});
