<template>
  <div>
    <!-- Loading 遮罩層 -->
    <!-- <div v-if="isLoading" class="loading-overlay">
      <div class="loading-spinner">
        <div class="spinner-border text-primary" role="status">
          <span class="visually-hidden">載入中...</span>
        </div>
        <p class="loading-text mt-3">{{ loadingText }}</p>
      </div>
    </div> -->

    <div class="welcome">
      {{ welcome }}
    </div>

    <div class="news_content">
      <div class="title">
        {{ title }}
      </div>

      <div>
        <div class="news_lists">
          <ul>
            <li
              v-for="(item, id) in paginatedItems"
              :key="id"
              :class="{ active: item.id == ActiveNewsId }"
              @click="newsActive(item)"
            >
              <div class="date">
                {{ item.date }}
              </div>
              <div class="news_subject">
                <div v-html="item.subject"></div>
                <!-- <div class="ck-content" v-html="item.subject"></div> -->
              </div>
            </li>
          </ul>
        </div>

        <!-- ✅ BasePagination 不能動：父層改成它吃得懂的 props / events -->
        <BasePagination
          :pageIndex="currentPage"
          :totalPages="totalPages"
          :totalCount="newLists.length"
          :startPage="startPage"
          :endPage="endPage"
          @sendGoFirstPage="goFirstPage"
          @sendPrevPage="prevPage"
          @sendItActive="itActive"
          @sendNextPage="nextPage"
          @sendGoLastPage="goLastPage"
        />
      </div>
    </div>

    <Teleport to="body">
      <BaseAlertContent
        :sendAlertSize="'500px'"
        :sendOpenAlert="openAlert"
        :sendContent="newItem.content"
        :sendDate="newItem.date"
        :sendImportant="newItem.important ? 'true' : 'false'"
        :sendFiles="newItem.attachmentfiles"
        @send-close-alert="closeAlert"
      />

      <BaseAlertCloseSeconds
        :sendOpenAlert="openAlertCloseSeconds"
        :sendAlertSize="'500px'"
        :sendDate="alertItem.date"
        :sendSubject="alertItem.subject"
        :sendContent="alertItem.contentHtml"
        :sendProcessUrl="alertItem.processUrl"
        :sendUrlButtonName="alertItem.urlButtonName"
        :sendautoCloseSeconds="alertItem.autoCloseSeconds"
        @sendCloseAlert="openAlertCloseSeconds = false"
      />
    </Teleport>
  </div>
</template>

<script setup>
import { ref, onMounted, onActivated, watchEffect, computed, watch } from 'vue';
import { useRoute } from 'vue-router';
import { iamnc0003 } from '../../api/modules/request';
import BaseAlertContent from '../../components/common/Alert/BaseAlertContent.vue';
import BaseAlertCloseSeconds from '../../components/common/Alert/BaseAlertCloseSeconds.vue';
import BasePagination from '../../components/common/Pagination/BasePagination.vue';
import { usePageTagAndHtmlLangStore } from '../../stores/titleTagAndHtmlLang';
// import 'ckeditor5/ckeditor5.css';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const storePageTagAndHtmlLang = usePageTagAndHtmlLangStore();
const { changeTitleTag, getPageClass } = storePageTagAndHtmlLang;

const pageClass = ref('pageNews');
localStorage.setItem('pageClass', pageClass.value);

const welcome = ref('Welcome!');
const title = ref('公告事項');
// const route = useRoute();

/* ===================== 公告資料 ===================== */

const newLists = ref([]);
const ActiveNewsItem = ref('');
const ActiveNewsId = ref('');

const newItem = ref({
  id: '',
  date: '',
  content: '',
  ActiveNewsItem: '',
  ActiveNewsId: '',
  attachmentfiles: [],
  important: false
});

const alertItem = ref({
  date: '',
  subject: '',
  contentHtml: '',
  processUrl: '',
  urlButtonName: '',
  autoCloseSeconds: 0
});

// const isLoading = ref(false);
// const loadingText = ref('');

const openAlert = ref(false);
const openAlertCloseSeconds = ref(false);

const getBullientData = async () => {
  try {
    // isLoading.value = true;
    // loadingText.value = '資料載入中...';
    loadingStore.show();
    const payload = {
      systemCode: 'MED3',
      isCurrentActive: true,
      startBullientDate: '',
      orderType: '1'
    };

    const res = await iamnc0003.getBullientData(payload);

    if (res.message === 'Success') {
      newLists.value = (res.data || [])
        .filter((e) => e.displayType === '1' || e.displayType === 'X')
        .map((e) => ({
          id: e.msgSeq,
          subject: e.subject,
          content: e.encodeContent,
          href: '',
          date: e.validStrartDate,
          attachmentfiles: e.attachmentFiles,
          important: false
        }));

      const item = (res.data || []).filter((e) => e.displayType === '2' || e.displayType === 'X');
      if (item.length !== 0) {
        newAlertCloseSeconds(item);
      }
    }
  } catch (error) {
    console.log('發生問題：', error);
  } finally {
    loadingStore.hide();
  }
};

const newsActive = (item) => {
  if (!item.content && item.attachmentfiles.length === 0) return;

  openAlert.value = true;
  newItem.value.id = item.id;
  newItem.value.important = item.important;
  newItem.value.date = item.date;
  newItem.value.content = item.content;
  newItem.value.attachmentfiles = item.attachmentfiles;
  ActiveNewsItem.value = item.subject;
  ActiveNewsId.value = item.id;
};

const newAlertCloseSeconds = (arg) => {
  const item = Array.isArray(arg) ? arg[0] : arg;
  alertItem.value.date = item.validStrartDate;
  alertItem.value.subject = item.subject;
  alertItem.value.contentHtml = item.encodeContent;
  alertItem.value.processUrl = item.processUrl;
  alertItem.value.urlButtonName = item.urlButtonName;
  alertItem.value.autoCloseSeconds = item.autoCloseSeconds;
  openAlertCloseSeconds.value = true;
};

const closeAlert = () => {
  openAlert.value = false;
};

/* ===================== 分頁（配合 BasePagination 既有 props） ===================== */

const currentPage = ref(1);
const itemsPerPage = ref(10);

// ✅ BasePagination 期待 totalPages 是 Array，才能 v-for
const totalPages = computed(() => {
  const pages = Math.ceil(newLists.value.length / itemsPerPage.value);
  const safePages = pages <= 0 ? 1 : pages;
  return Array.from({ length: safePages }, (_, i) => i + 1);
});

const paginatedItems = computed(() => {
  const startIndex = (currentPage.value - 1) * itemsPerPage.value;
  return newLists.value.slice(startIndex, startIndex + itemsPerPage.value);
});

// BasePagination 會用 startPage/endPage 控制顯示範圍（你元件內 v-show）
const startPage = computed(() => {
  const totalPageCount = totalPages.value.length;

  if (currentPage.value + 5 <= totalPageCount) return currentPage.value;
  if (currentPage.value + 5 > totalPageCount || currentPage.value === totalPageCount) {
    return Math.max(1, totalPageCount - 4);
  }
  return 1;
});

const endPage = computed(() => {
  const totalPageCount = totalPages.value.length;

  if (currentPage.value + 5 <= totalPageCount) {
    return currentPage.value + 4;
  }

  if (currentPage.value + 5 > totalPageCount || currentPage.value === totalPageCount) {
    return totalPageCount;
  }
  return totalPageCount;
});

// ✅ 事件名稱要完全對應 BasePagination emits（camelCase）
const prevPage = () => {
  if (currentPage.value > 1) {
    currentPage.value--;
  }
};

const nextPage = () => {
  if (currentPage.value < totalPages.value.length) {
    currentPage.value++;
  }
};

const itActive = (page) => {
  currentPage.value = page === null ? 1 : page;
};

const goFirstPage = () => {
  currentPage.value = 1;
};

const goLastPage = () => {
  currentPage.value = totalPages.value.length;
};

// ✅ 當資料筆數/每頁筆數變動，確保 currentPage 不會超出
watch([newLists, itemsPerPage], () => {
  const last = totalPages.value.length;
  if (currentPage.value > last) {
    currentPage.value = last;
  }
  if (currentPage.value < 1) {
    currentPage.value = 1;
  }
});

/* ===================== 初始化 ===================== */

const loadData = () => {
  getBullientData();
  changeTitleTag(title.value);
};

watchEffect(() => {
  getPageClass();
});

onActivated(() => {
  loadData();
});

onMounted(() => {
  loadData();
});
</script>

<style scoped>
/* Loading 遮罩層樣式 */
.loading-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9999;
}

.loading-spinner {
  background-color: white;
  padding: 2rem 3rem;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  display: flex;
  flex-direction: column;
  align-items: center;
}

.loading-text {
  color: #00848c;
  font-size: 1rem;
  font-weight: 500;
  margin: 0;
}
</style>
