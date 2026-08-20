<template>
  <!-- ✅ 移除 :key 和外層 keep-alive，讓內層 DefaultLayout 的 keep-alive 正常運作 -->
  <!-- 外層只負責渲染頂層路由（login 或 DefaultLayout） -->
  <!-- 內層 DefaultLayout 才負責緩存子頁面（IAMNC1031S01 等） -->
  <router-view />
</template>

<script setup>
import { onMounted } from 'vue';
import { useLogStore } from '@/stores/log.js';
import { useAuthStore } from '@/stores/auth.js';

const auth = useAuthStore();
const logStore = useLogStore();
const { browser, getOS } = logStore; // clientIpGet 已註解

onMounted(async () => {
  await auth.inital();
  browser();
  getOS();
  // clientIpGet(); // ⚠️ 暫時註解，外部 API 連線逾時
});
</script>
