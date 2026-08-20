<template>
  <div style="margin-top: 20px; padding: 40px 30px 10px 30px">
    <div class="table-responsive mt-4 w-100">
      <table class="table table-striped table-bordered table-hover table-xl">
        <thead class="table-light">
          <tr>
            <th v-for="field in tableColumns" :key="field.key">
              {{ field.label }}
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in logRecordList" :key="index">
            <td>{{ item.FUN_ID }}</td>
            <td>{{ item.MSG_NAME }}</td>
            <td>{{ item.LOG_TIME }}</td>
            <td>{{ item.LOG_NAME }}</td>
            <td>{{ item.BRANCH_CODE }}</td>
            <td>{{ item.BATCH_SEQ_NO }}</td>
            <td>{{ item.TXT_USR_ID }}</td>
            <td>{{ item.EXT_FIELD1 }}</td>
            <td>{{ item.EXT_FIELD2 }}</td>
            <td>{{ item.EXT_FIELD3 }}</td>
            <td>{{ item.PGM_ID }}</td>
          </tr>
        </tbody>
      </table>
      <!--這邊要記得加上分頁元件-->
      <div class="d-flex justify-content-center mt-4">
        <BButton variant="outline-success">列印...</BButton>
        <BButton variant="outline-success" @click="onBack">回前畫面</BButton>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue';
import { useRouter } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

const tableColumns = [
  { value: 'FUN_ID', label: '功能代號' },
  { value: 'MSG_NAME', label: '訊息' },
  { value: 'LOG_TIME', label: '記錄時間' },
  { value: 'LOG_NAME', label: 'LOG類別' },
  { value: 'BRANCH_CODE', label: '分區別' },
  { value: 'BATCH_SEQ_NO', label: '批次紀錄識別號' },
  { value: 'TXT_USR_ID', label: '使用者代號' },
  { value: 'EXT_FIELD1', label: '擴展欄位一' },
  { value: 'EXT_FIELD2', label: '擴展欄位二' },
  { value: 'EXT_FIELD3', label: '擴展欄位三' },
  { value: 'PGM_ID', label: '來源程式代碼' }
];
onMounted(() => {
  getLogRecordList();
});

const logRecordList = ref();
const getLogRecordList = async () => {
  try {
    logRecordList.value = [
      {
        FUN_ID: 'IAMI3010', // 功能代號
        MSG_NAME: '33000-刪除成功', // 訊息
        LOG_TIME: '114/10/2 06:39:34', // 記錄時間
        LOG_NAME: '資料處理或作業執行狀態的訊息', // LOG類別
        BRANCH_CODE: '0', // 分區別
        BATCH_SEQ_NO: '20121002183906038SA00000', // 批次紀錄識別號
        TXT_USR_ID: 'SA', // 使用者代號
        EXT_FIELD1: '', // 擴展欄位一
        EXT_FIELD2: '', // 擴展欄位二
        EXT_FIELD3: '', // 擴展欄位三
        PGM_ID: 'IAMI3010S01' // 來源程式代碼
      },
      {
        FUN_ID: 'IAMI1020', // 功能代號
        MSG_NAME: '32000-修改成功', // 訊息
        LOG_TIME: '114/12/17 15:02:47', // 記錄時間
        LOG_NAME: '資料處理或作業執行狀態的訊息', // LOG類別
        BRANCH_CODE: '0', // 分區別
        BATCH_SEQ_NO: '20251217150247702A123456', // 批次紀錄識別號
        TXT_USR_ID: 'A123456', // 使用者代號
        EXT_FIELD1: 'Chrome', // 擴展欄位一
        EXT_FIELD2: 'Windows 10', // 擴展欄位二
        EXT_FIELD3: '', // 擴展欄位三
        PGM_ID: 'IAMI1020S01' // 來源程式代碼
      }
    ];
  } catch (err) {
    console.log('查詢LOG紀錄失敗：', err);
  }
};

const onBack = () => {
  window.history.back();
};
</script>

<style lang="scss" scoped></style>
