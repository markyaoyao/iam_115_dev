<template>
  <div>
    <div id="divMenu" class="main_content">
      <slot name="header" />
    </div>
    <div class="m-2 mt-4">
      <table class="table table-bordered table-hover table-lg">
        <thead>
          <tr>
            <slot name="table-header">
              <!-- 插入表格標題 -->
            </slot>
          </tr>
        </thead>
        <tbody>
          <!-- 有資料就走 table-row slot -->
          <template v-if="items.length > 0">
            <slot v-for="item in items" name="table-row" :item="item" />
          </template>
          <!-- 沒資料就渲染一行 colspan 全欄位 -->
          <tr v-else>
            <td colspan="100%">查無資料...</td>
          </tr>
        </tbody>
      </table>
    </div>
    <div id="groupBtn" class="d-flex flex-column align-items-center p-2 gap-3">
      <slot name="actions">
        <!-- BasePagination 在上方，有資料且超過一頁時才顯示 -->
        <div v-if="items.length > 0 && shouldShowPagination" class="d-flex justify-content-center">
          <BasePagination
            :pageIndex="pageIndex"
            :totalPages="Array.from({ length: totalPages }, (_, i) => i + 1)"
            :totalCount="props.totalCount"
            :showFirstButton="showFirstButton"
            :startPage="startPage"
            :endPage="endPage"
            @send-go-first-page="goFirstPage"
            @send-prev-page="prevPage"
            @send-it-active="itActive"
            @send-next-page="nextPage"
            @send-go-last-page="goLastPage"
          />
        </div>
        <div class="d-flex justify-content-center gap-2" v-if="defaultButtonGroup">
          <BButton
            v-show="allowed('Back')"
            variant="outline-success"
            :disabled="backLoading"
            @click="back"
          >
            <BSpinner small variant="light" class="me-1" v-if="backLoading"></BSpinner>
            回前畫面
          </BButton>
          <BButton
            v-show="allowed('Refresh')"
            variant="outline-success"
            :disabled="refreshLoading || props.isLoading"
            @click="refresh"
          >
            <BSpinner
              small
              variant="light"
              class="me-1"
              v-if="refreshLoading || props.isLoading"
            ></BSpinner>
            重新整理
          </BButton>
        </div>
        <slot name="custom-button">
          <!-- 插入客制按鈕組 -->
        </slot>
      </slot>
    </div>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue';
import { useRouter } from 'vue-router';
import BasePagination from '../Pagination/BasePagination.vue';
// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// Button權限控制
const { allowed } = usePageButtonPermission();

const props = defineProps({
  items: Array,
  onRefresh: Function,
  onSelect: Function,
  totalCount: { type: Number, default: 0 }, // 後端提供的總筆數
  pageIndex: { type: Number, default: 1 }, // 後端提供的當前頁碼
  onPageChange: Function, // 分頁變更時的回調函式
  isLoading: { type: Boolean, default: false }, // 載入狀態
  pageSize: { type: Number, default: 0 }, // 每頁筆數
  defaultButtonGroup: { type: Boolean, default: true } // 預設按鈕功能組
});

const router = useRouter();

// 判斷是否需要顯示分頁控制項
const shouldShowPagination = computed(() => {
  return props.totalCount > props.pageSize;
});

// 按鈕載入狀態
const backLoading = ref(false);
const refreshLoading = ref(false);

const refresh = async () => {
  if (refreshLoading.value || props.isLoading) {
    return;
  }

  refreshLoading.value = true;
  try {
    await props.onRefresh?.();
    // 重新整理後滾動到頂部
    scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
  } finally {
    refreshLoading.value = false;
  }
};

const back = async () => {
  if (backLoading.value) {
    return;
  }

  backLoading.value = true;
  try {
    router.back();
  } finally {
    // 延遲重置，避免頁面切換時閃爍
    setTimeout(() => {
      backLoading.value = false;
    }, 300);
  }
};

const showFirstButton = ref(true);

// 當前頁面 - 從 props 同步（只讀）
const pageIndex = computed(() => props.pageIndex || 1);

// 總頁數 - 基於後端提供的總筆數和每頁筆數計算
const totalPages = computed(() => {
  if (!props.totalCount) {
    return 1;
  }
  return Math.ceil(props.totalCount / props.pageSize);
});

// 上一頁
const prevPage = () => {
  if (pageIndex.value > 1) {
    const newPage = pageIndex.value - 1;
    props.onPageChange?.(newPage);
    scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
  }
};
// 下一頁
const nextPage = () => {
  if (pageIndex.value < totalPages.value) {
    const newPage = pageIndex.value + 1;
    props.onPageChange?.(newPage);
    scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
  }
};

// 點擊獲得第幾頁塞入當前頁面
const itActive = (page) => {
  const newPage = page === null ? 1 : page;
  props.onPageChange?.(newPage);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};
// 回到第一頁
const goFirstPage = () => {
  props.onPageChange?.(1);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};
// 到最後一頁
const goLastPage = () => {
  props.onPageChange?.(totalPages.value);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};
// 開始頁 - 改進分頁顯示邏輯，讓當前頁居中顯示
const startPage = computed(() => {
  const totalPagesCount = totalPages.value;
  const currentPage = pageIndex.value;

  // 如果總頁數小於等於5頁，從第1頁開始顯示
  if (totalPagesCount <= 5) {
    return 1;
  }

  // 讓當前頁盡量居中顯示（前後各2頁）
  let start = Math.max(1, currentPage - 2);
  const end = Math.min(totalPagesCount, start + 4);

  // 如果結尾頁不足5頁，調整開始頁
  if (end - start < 4) {
    start = Math.max(1, end - 4);
  }

  return start;
});
// 結束頁 - 配合改進的開始頁邏輯
const endPage = computed(() => {
  const totalPagesCount = totalPages.value;
  const start = startPage.value;

  // 如果總頁數小於等於5頁，顯示所有頁
  if (totalPagesCount <= 5) {
    return totalPagesCount;
  }

  // 從開始頁顯示5頁
  return Math.min(totalPagesCount, start + 4);
});
</script>

<style scoped>
/* DisplayTable 基本樣式 */
</style>
