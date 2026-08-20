<template>
  <div>
    <DisplayTable
      :items="list"
      :totalCount="totalCount"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onRefresh="refresh"
      :onPageChange="handlePageChange"
      :isLoading="isLoading"
      :default-button-group="false"
    >
      <template #header> </template>
      <template #table-header>
        <th v-for="column in tableColumns" :key="column.key">{{ column.label }}</th>
      </template>
      <template #table-row="{ item }">
        <tr class="align-middle">
          <td class="text-center">
            <input
              class="form-check-input"
              type="radio"
              id="bulletinId"
              name="SelfApprovalMark"
              :value="item.msgSeq"
              v-model="selBulletinId"
            />
          </td>
          <td>{{ item.apId }}</td>
          <td>{{ item.apName }}</td>
          <td>{{ mapDisplayType(item.displayType) }}</td>
          <td>{{ item.subject }}</td>
          <td>{{ item.validSDate }}</td>
          <td>{{ item.validEDate }}</td>
          <td>{{ item.txtDate }}</td>
        </tr>
      </template>
      <template #custom-button>
        <div class="d-flex justify-content-center gap-2">
          <BButton variant="outline-success" @click="cmdAdd" v-show="allowed('Add')">新增</BButton>
          <BButton
            variant="outline-success"
            @click="cmdUpd(selBulletinId)"
            v-show="allowed('Change')"
            >資料維護…</BButton
          >
          <BButton variant="outline-success" @click="onBack" v-show="allowed('Back')"
            >回前畫面</BButton
          >
        </div>
      </template>
    </DisplayTable>
  </div>
</template>
<script>
export default {
  name: 'IAMNC4010S02'
};
</script>
<script setup>
import { ref, reactive } from 'vue';
import { useRouter } from 'vue-router';
import { iamnc4010 } from '../../api/modules/request';
import DisplayTable from '../../components/common/Table/DisplayTable.vue';
import { useListPage } from '../../composables/useListPage.js';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

const router = useRouter();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const loadingStore = useLoadingStore();
// Button權限控制
const { allowed } = usePageButtonPermission();

const selBulletinId = ref('');

const tableColumns = [
  { value: 'msgSeq', label: '' },
  { value: 'apID', label: '應用系統' },
  { value: 'apName', label: '系統名稱' },
  { value: 'displayType', label: '呈現方式' },
  { value: 'subject', label: '公告主旨' },
  { value: 'validSDate', label: '公告起日' },
  { value: 'validEDate', label: '公告迄日' },
  { value: 'txtDate', label: '更新日期' }
];

const queryPaload = reactive({
  typeName: 'MED3', // 系統別
  implement: '1', // 呈現方式
  validateStart: '', // 公告事項起日
  validateEnd: '', // 公告事項迄日
  displayOrder: 'A', // 排序方式
  onlyCurrentValid: false, //目前生效
  pageIndex: 1,
  pageSize: 20
});

const {
  list,
  totalCount,
  pageIndex,
  pageSize,
  isLoading,
  refresh,
  handlePageChange: originalHandlePageChange
} = useListPage(async (params) => {
  const payload = {
    typeName: params.typeName || 'MED3', // 系統別
    implement: params.implement || '1', // 呈現方式
    validateStart: params.validateStart || '', // 公告事項起日
    validateEnd: params.validateEnd || '', // 公告事項迄日
    displayOrder: params.displayOrder || 'A', // 排序方式
    onlyCurrentValid: params.onlyCurrentValid || false, //目前生效
    pageIndex: params.pageIndex || 1,
    pageSize: params.pageSize || 20
  };
  return await iamnc4010.getBulletinsList(payload);
}, queryPaload.pageSize);

const displayTypeList = ref([
  { value: '1', label: '1-公告事項' },
  { value: '2', label: '2-POPUP視窗' },
  { value: 'X', label: 'X-綜合' }
]);

const mapDisplayType = (type) => {
  return displayTypeList.value.find((e) => e.value === type).label;
};

const getBulletinList = async () => {
  try {
    const res = await iamnc4010.getBulletinsList(queryPaload);
    bulletinList.value = res.data.items;
    totalCount.value = res.data.totalCount;
  } catch (err) {
    console.log('查詢公司事項列表發生問題：', err);
  }
};

/**
 * 包裝 handlePageChange 以顯示 loading
 */
async function handlePageChange(page, size) {
  loadingStore.show();
  try {
    await originalHandlePageChange(page, size);
  } finally {
    loadingStore.hide();
  }
}

const cmdAdd = () => {
  router.push({ name: 'IAMNC4010S03' });
};
const cmdUpd = () => {
  if (selBulletinId.value === '') {
    alertStore.show('請先選擇一筆公告', 'warning');
    return;
  }

  router.push({ name: 'IAMNC4010S03', query: { msgSeq: selBulletinId.value } });
};
const onBack = () => {
  router.push({ name: 'IAMNC4010S01' });
};
</script>
