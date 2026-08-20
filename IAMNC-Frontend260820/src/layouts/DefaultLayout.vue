<template>
  <div>
    <div
      class="nav"
      :style="{
        backgroundImage: 'url(' + headerImage + ')'
      }"
    >
      <div class="logo_content">
        <a class="bar" :class="{ isOpen: isHiddenSide }" @click="leftActive">
          <span>
            <span />
          </span>
        </a>
        <h1>
          <img :src="logoImg" />
          <div>醫療權限管理系統</div>
        </h1>
      </div>

      <div class="login_right_content">
        <ul>
          <li v-for="(item, id) in userList" :key="id">
            <a>{{ item.subject }}{{ item.desc }}</a>
          </li>
        </ul>
        <BButton variant="outline-danger ms-2" @click="signOut">
          <i class="bi bi-box-arrow-in-right" />登出
        </BButton>
      </div>
    </div>
    <div class="container-fluid">
      <div
        class="sidebar"
        :class="{ openLeft: openLeft }"
        :style="{ width: sidebarWidth + 'px', height: sideHeight + 'px' }"
      >
        <!-- 使用 API 選單或傳統選單 -->
        <ApiMenu v-if="true" />
        <Side
          v-else
          :sendSideLists="sideLists"
          :sendMenuActive="menuActive"
          @send-menu-click-active="menuClickActive"
          @send-menu-child-click-active="menuChildClickActive"
        />
      </div>
      <div class="resizer" @mousedown="startDragging" />
      <div class="content" :class="{ openRight: !openRight }">
        <BaseTitleArea :pageTitle="pageTitle" :breadcrumbLists="breadcrumbLists" />
        <div class="detail-content">
          <router-view v-slot="{ Component }">
            <keep-alive :include="cachedViews">
              <component :is="Component" />
            </keep-alive>
          </router-view>
        </div>
      </div>
    </div>

    <!-- Global Alert Notification -->
    <GlobalAlert />

    <!-- Global Loading -->
    <GlobalLoading />
  </div>
</template>

<script setup>
import BaseTitleArea from '@/components/common/Title/BaseTitleArea.vue';
import GlobalAlert from '@/components/common/Alert/GlobalAlert.vue';
import GlobalLoading from '@/components/GlobalLoading.vue';
import { usePageHeader } from '@/composables/usePageHeader';
import { storeToRefs } from 'pinia';
import { ref, onMounted, onBeforeUnmount, computed } from 'vue';
import Side from './components/leftSide.vue';
import ApiMenu from './components/ApiMenu.vue';
import { useRouter } from 'vue-router';
import { setZero } from '../helpers/format';
import { useSidebarStore } from '../stores/sidebar';
import { useMenuStore } from '../stores/menu';
import { useAuthStore, authContext } from '../stores/auth';
import { cachedViews } from '../utils/cacheManager';

import pc_header from '@/assets/images/pc_header.jpg';
import logo_black from '@/assets/images/logo_black.png';

const storeSidebar = useSidebarStore();
const menuStore = useMenuStore();
const authStore = useAuthStore();
const { menuActive } = storeToRefs(storeSidebar);
const { menuClickActive } = storeSidebar;
const { pageTitle, breadcrumbLists } = usePageHeader();

const router = useRouter();

// 從 authStore 和 authContext 取得使用者資訊
// 優先順序：localStorage.userInfo > authStore.userInfo > authContext
const userInfoData = computed(() => {
  const storeInfo = authStore.getUserInfo;

  // 嘗試從 localStorage 讀取（登入後立即可用）
  let localUserInfo = null;
  try {
    const stored = localStorage.getItem('userInfo');
    if (stored) {
      localUserInfo = JSON.parse(stored);
    }
  } catch {
    // 忽略解析錯誤
  }

  // 優先使用 localStorage（最完整且最即時）
  const userId =
    localUserInfo?.userId ||
    storeInfo?.userId ||
    storeInfo?.empId ||
    authContext.userId ||
    '未登入';
  const userName =
    localUserInfo?.userName ||
    storeInfo?.userName ||
    storeInfo?.empName ||
    authContext.userName ||
    '系統登入者';
  const branchCode =
    localUserInfo?.branchCode ||
    storeInfo?.branchCode ||
    storeInfo?.orgCode ||
    authContext.loginBranchCode ||
    '未設定';
  const branchName =
    localUserInfo?.branchName ||
    localUserInfo?.orgName ||
    storeInfo?.branchName ||
    storeInfo?.orgName ||
    '未設定單位';

  return {
    userId,
    userName,
    branchCode,
    branchName,
    hostName: window.location.hostname || 'localhost'
  };
});

// 動態生成使用者資訊列表
const userList = computed(() => {
  const info = userInfoData.value;
  const now = new Date();

  return [
    {
      id: 'currentTime',
      subject: '日期：',
      desc: `${now.getFullYear() - 1911}/${setZero(now.getMonth() + 1)}/${setZero(now.getDate())}`.toString()
    },
    {
      id: '01',
      subject: '業務執行單位：',
      desc: info.branchName
    },
    {
      id: '02',
      subject: '使用者：',
      desc: info.userName
    },
    {
      id: '03',
      subject: '執行主機：',
      desc: info.hostName
    }
  ];
});
// 圖片位址
const headerImage = ref(pc_header);
const logoImg = ref(logo_black);
// 切換左邊區域伸縮
const isHiddenSide = ref(false);
const openLeft = ref(false);
const openRight = ref(true);
const leftActive = () => {
  isHiddenSide.value = !isHiddenSide.value;
  openLeft.value = !openLeft.value;
  openRight.value = !openRight.value;
  openLeft.value ? (sidebarWidth.value = 0) : (sidebarWidth.value = 350);
};

// ✅ 使用 menuStore.menuStructure（支援 API 和 Mock 選單）
const sideLists = computed(() => {
  // 如果選單還沒載入，回傳空陣列
  if (!menuStore.isMenuLoaded) {
    return [];
  }

  // 遞迴轉換選單結構為 leftSide 組件所需格式
  const convertMenuItem = (item) => {
    const result = {
      id: item.id,
      title: item.label || item.title,
      href: item.path ? `/admin${item.path}` : '',
      children: []
    };

    // 遞迴處理子項目
    if (item.children && item.children.length > 0) {
      result.children = item.children.map(convertMenuItem);
    }

    return result;
  };

  // 轉換整個選單結構
  const result = menuStore.menuStructure.map(convertMenuItem);

  return result;
});

const menuChildActive = ref('');
const menuChildClickActive = (i) => {
  menuChildActive.value = i.id;
};

/**
 * 登出處理
 * 統一由 authStore.logout() 負責：呼叫後端 API + 清除前端狀態 + 跳轉登入頁
 */
const signOut = async () => {
  try {
    await authStore.logout();
  } catch {
    // 即使發生錯誤，仍然嘗試跳轉到登入頁
    router.push({ name: 'login' });
  }
};

const sidebarWidth = ref(400); // 預設寬度
const sideHeight = ref(100); // 預設寬度
let isDragging = false;

const startDragging = () => {
  isDragging = true;
  document.addEventListener('mousemove', onDrag);
  document.addEventListener('mouseup', stopDragging);
};

const onDrag = (e) => {
  isDragging ? (sidebarWidth.value = Math.floor(e.clientX)) : (sidebarWidth.value = 400);
};

const stopDragging = () => {
  isDragging = false;
  document.removeEventListener('mousemove', onDrag);
  document.removeEventListener('mouseup', stopDragging);
};

onBeforeUnmount(() => {
  document.removeEventListener('mousemove', onDrag);
  document.removeEventListener('mouseup', stopDragging);
});

// const offsetHeightWatch =computed(()=>{
//   const mainHeight = document.querySelector('.content')
//   console.log('mainHeight',mainHeight,mainHeight.offsetHeight)
//   if(mainHeight!=undefined){
//     return mainHeight.offsetHeight
//   }

// })

onMounted(async () => {
  sideHeight.value = window.screen.height;
});
</script>

<style lang="scss" scoped>
// * {
//   border: 1px solid red;
// }

.container-fluid {
  display: flex;
  position: absolute;
  top: 130px;
  z-index: 100;
  overflow-y: scroll;
  height: auto;
  padding-bottom: 50px;

  &::-webkit-scrollbar {
    background-color: #333;
    width: 0px;
    height: 3px;
  }

  &::-webkit-scrollbar-thumb {
    background-color: #16858d;
    height: 3px;
  }

  &::-webkit-scrollbar-corner {
    background-color: #333;
    height: 3px;
  }
}
.detail-content {
  height: calc(100dvh - 220px);
  overflow-y: scroll;
  overflow-x: auto;
  padding: 10px 25px 10px 25px;

  &::-webkit-scrollbar {
    background-color: #333;
    width: 10px;
    height: 10px;
  }

  &::-webkit-scrollbar-thumb {
    background-color: #16858d;
    height: 3px;
  }

  &::-webkit-scrollbar-corner {
    background-color: #333;
    height: 3px;
  }
}

.sidebar {
  overflow-x: auto;
  height: calc(100% + 450px);
  // height: 100%;

  &::-webkit-scrollbar {
    background-color: #333;
    width: 3px;
    height: 3px;
  }

  &::-webkit-scrollbar-thumb {
    background-color: #16858d;
    height: 3px;
  }

  &::-webkit-scrollbar-corner {
    background-color: #333;
    height: 3px;
  }

  &.openLeft {
    width: 0px;
  }
}

.resizer {
  width: 1px;
  cursor: col-resize;
}

.content {
  background-repeat: no-repeat;
  background-size: cover;
  background-position-y: 150px;
  flex: 1;
  padding: 0px;
  overflow: hidden;
  height: 100dvh;
}
</style>
