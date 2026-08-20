<template>
  <div
    class="error_page"
    :style="{
      backgroundImage: 'url(' + errBgImg + ')'
    }"
  >
    <div class="title">
      {{ title }}
    </div>
    <button class="btn btn-outline-success" @click="$router.push('/main')">回首頁</button>
    <div class="time_group" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
// import BaseDateTimeGroup from '../../components/common/BaseDateTimeGroup.vue';
const title = ref('404');
const errBgImg = ref(import.meta.env.VITE_API_ERR_BG);
onMounted(() => {});
</script>
<style lang="scss" scoped>
.error_page {
  //  background-image: url('../../../public/@/assets/images/login_pc_bg.jpg');
  background-size: cover;
  background-repeat: no-repeat;
  display: flex;
  height: 100vh;
  width: 100%;
  justify-content: center;
  .title {
    display: flex;
    font-weight: bolder;
    line-height: 45px;
    margin: 150px 10px auto;
  }
  .btn-outline-success {
    height: 45px;
    width: 120px;
    margin-top: 150px;
  }
}
</style>
