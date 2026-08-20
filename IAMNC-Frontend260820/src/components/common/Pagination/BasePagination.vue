<template>
  <div class="pagination_area">
    <nav
      class="page_nav"
      aria-label="Page navigation example"
    >
      <ul class="pagination justify-content-center">
        <li
          v-show="pageIndex != 1"
          class="page-item"
          :class="{ disabled: pageIndex === 1 }"
        >
          <a
            class="page-link"
            @click.prevent="goFirstPage"
          >
            <i class="bi bi-chevron-double-left" /></a>
        </li>
        <li
          v-show="pageIndex != 1"
          class="page-item"
          :class="{ disabled: pageIndex === 1 }"
        >
          <a
            class="page-link"
            @click="prevPage"
          >
            <i class="bi bi-chevron-left" />
          </a>
        </li>
        <li
          v-for="(n, index) in totalPages"
          v-show="index >= startPage - 1 && index < endPage"
          :key="n"
          class="page-item"
          :class="{ active: n === pageIndex }"
          @click.prevent="n !== pageIndex ? itActive(n) : null"
        >
          <a class="page-link">
            {{ n }}
          </a>
        </li>
        <li
          v-show="pageIndex != totalPages"
          class="page-item"
          :class="{ disabled: pageIndex === totalPages }"
        >
          <a
            class="page-link"
            :disabled="pageIndex === totalPages"
            @click.prevent="nextPage"
          ><i class="bi bi-chevron-right" /></a>
        </li>
        <li
          v-show="pageIndex != totalPages"
          class="page-item"
          :class="{ disabled: pageIndex === totalPages }"
        >
          <a
            class="page-link"
            :disabled="pageIndex === totalPages"
            @click.prevent="goLastPage"
          ><i class="bi bi-chevron-double-right" /></a>
        </li>
      </ul>
    </nav>
    <div class="page_detail">
      共{{ totalCount }}筆，現在是第{{ pageIndex }}頁
    </div>
  </div>
</template>

<script setup>
// eslint-disable-next-line no-unused-vars
const props = defineProps({
  pageIndex: { type: Number },
  totalPages: { type: Array },
  totalCount: { type: Number },
  endPage: { type: Number },
  startPage: { type: Number }
});

const emits = defineEmits([
  'sendPrevPage',
  'sendNextPage',
  'sendItActive',
  'sendGoFirstPage',
  'sendGoLastPage'
]);

// 回到第一頁
const goFirstPage = () => {
  emits('sendGoFirstPage');
};
// 到最後一頁
const goLastPage = () => {
  emits('sendGoLastPage');
};

// 上一頁
const prevPage = () => {
  emits('sendPrevPage');
};
// 下一頁
const nextPage = () => {
  emits('sendNextPage');
};
const itActive = n => {
  emits('sendItActive', n);
};
</script>

<style scoped>
/* 分頁組件整體樣式 - 參考 Bootstrap 與現代設計模式 */
.pagination_area {
  margin: 1rem 0;
  font-family: inherit;
}

.page_nav {
  display: flex;
  justify-content: center;
}

/* 分頁列表基礎樣式 */
.pagination {
  display: flex;
  list-style: none;
  border-radius: 0.375rem;
  margin: 0;
  padding: 0;
}

/* 分頁項目基礎樣式 */
.page-item {
  margin: 0 2px;
}

/* 分頁連結基礎樣式 - 參考系統色彩與 Bootstrap */
.page-link {
  position: relative;
  display: block;
  padding: 0.5rem 0.75rem;
  margin: 0;
  font-size: 0.875rem;
  color: #00848c; /* 使用系統主色 */
  text-decoration: none;
  background-color: #fff;
  border: 1px solid #dee2e6;
  border-radius: 0.375rem;
  cursor: pointer;
  user-select: none;
  transition: all 0.15s ease; /* 簡化過渡效果 */
  overflow: hidden;
  min-width: 2.5rem;
  text-align: center;
  line-height: 1.25;
}

/* Hover 效果 - 簡潔版本，不改變顏色 */
.page-link:hover:not(.disabled) {
  /* 保持原色，不改變背景色和邊框色，無上浮效果和陰影 */
  opacity: 0.5; /* 更明顯的透明效果作為 hover 反饋 */
}

/* Focus 效果 - 簡化版本 */
.page-link:focus {
  outline: 0;
  border-color: #00848c; /* 使用標準色邊框 */
  /* 移除藍色焦點環 */
}

/* Click 效果 - 使用標準色，取消陰影 */
.page-link:active:not(.disabled) {
  color: #fff;
  background-color: #00848c; /* 使用標準色 */
  border-color: #00848c;
  /* 移除陰影和上浮效果 */
  transition: all 0.1s ease-in; /* 點擊時快速反應 */
}

/* 移除漣漪效果 - 簡化設計 */
.page-link::before {
  /* 移除漣漪效果 */
  display: none;
}

/* 確保內容在漣漪效果上方 */
.page-link > * {
  position: relative;
  z-index: 1;
}

/* 當前頁面樣式 - 突出顯示 */
.page-item.active .page-link {
  color: #fff;
  background-color: #00848c; /* 使用標準色 */
  border-color: #00848c;
  font-weight: 700; /* 更粗的字體 */
  cursor: default; /* 當前頁無法點擊 */
  pointer-events: none; /* 禁止點擊事件 */
}

/* 當前頁不顯示hover效果 */
.page-item.active .page-link:hover {
  background-color: #00848c; /* 保持原色，不變化 */
  border-color: #00848c;
  transform: none; /* 無變化效果 */
  box-shadow: none; /* 無陰影 */
}

/* 禁用狀態 - 清楚的視覺反饋 */
.page-item.disabled .page-link {
  color: #adb5bd; /* 更明顯的灰色 */
  background-color: #f8f9fa; /* 淺灰背景 */
  border-color: #dee2e6;
  cursor: not-allowed;
  pointer-events: none;
  opacity: 0.5; /* 更明顯的透明度 */
  transform: none !important;
  box-shadow: none !important;
  position: relative;
}

/* 禁用按鈕的斜槓效果 */
.page-item.disabled .page-link::after {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  width: 80%;
  height: 1px;
  background-color: #dc3545;
  transform: translate(-50%, -50%) rotate(45deg);
  z-index: 1;
}

/* 圖標樣式 - 導航箭頭 */
.page-link i {
  font-size: 0.75rem;
  transition: transform 0.15s ease;
  vertical-align: middle;
}

.page-link:hover:not(.disabled) i {
  transform: scale(1.1);
}

.page-link:active:not(.disabled) i {
  transform: scale(0.95);
}

/* 頁碼資訊樣式 */
.page_detail {
  margin-top: 0.75rem;
  text-align: center;
  color: #6c757d;
  font-size: 0.875rem;
  font-weight: 400;
}

/* 移除載入效果 - 簡化設計 */
/* .page-link.loading 相關樣式已移除 */

/* 響應式設計 */
@media (max-width: 768px) {
  .page-link {
    padding: 0.375rem 0.5rem;
    font-size: 0.75rem;
    min-width: 2rem;
  }

  .page_detail {
    font-size: 0.75rem;
    margin-top: 0.5rem;
  }

  .page-item {
    margin: 0 1px;
  }
}

@media (max-width: 480px) {
  .page-link {
    padding: 0.25rem 0.375rem;
    min-width: 1.75rem;
  }

  .page-link i {
    font-size: 0.625rem;
  }
}

/* 高對比度模式支援 */
@media (prefers-contrast: high) {
  .page-link {
    border-width: 2px;
  }

  .page-item.active .page-link {
    border-width: 3px;
  }
}

/* 減少動畫偏好設定 */
@media (prefers-reduced-motion: reduce) {
  .page-link {
    transition: none;
  }

  .page-link::before {
    transition: none;
  }

  .page-link i {
    transition: none;
  }
}
</style>
