<template>
  <div class="mb-3">
    <BaseForm>
      <BaseRow :gutter="20" class="mb-2">
        <BaseCol :span="24">
          <div class="form-pair inline-flex-group">
            <label class="pair-label">組織名稱</label>
            <BaseSelect v-model="selectedOuId" :options="ouOptions" />
            <BButton
              v-if="selectedOuId !== ''"
              variant="outline-secondary"
              @click="selectedOuId = ''"
            >
              清除
            </BButton>
          </div>
        </BaseCol>
      </BaseRow>

      <BaseRow :gutter="20">
        <BaseCol :span="24">
          <div class="form-pair inline-flex-group">
            <label class="pair-label">使用者代碼</label>
            <BFormInput id="searchUserId" v-model="searchInput" type="text" class="form-input" />
            <BButton type="button" @click="refresh">查詢</BButton>
            <BButton
              v-if="searchInput !== ''"
              variant="outline-secondary"
              @click="cleanSearchInput"
            >
              清除
            </BButton>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>
  </div>
  <DisplayTable
    :items="list"
    :total-count="totalCount"
    :page-index="pageIndex"
    :page-size="pageSize"
    :is-loading="isLoading"
    :on-select="handleSelectItem"
    :on-refresh="refresh"
    :on-page-change="handlePageChange"
  >
    <template #table-header>
      <th
        v-for="column in tableColumns"
        :key="column.key"
        :style="column.style"
        class="text-center"
      >
        {{ column.label }}
      </th>
    </template>
    <template #table-row="{ item }">
      <!-- @vue-ignore -->
      <tr :key="item.row_Id" class="align-middle">
        <!-- @vue-ignore -->
        <td style="cursor: pointer" class="text-center" @click="handleSelectItem(item)">
          <BButton class="btn-standard-outline" size="sm">
            <i class="bi bi-search" />
            選取
          </BButton>
        </td>
        <td><!-- @vue-ignore -->{{ item.reviewUserId }} - {{ item.reviewUserName }}</td>
        <td><!-- @vue-ignore -->{{ item.ouId }} - {{ item.ouName }}</td>
        <td><!-- @vue-ignore -->{{ item.agentUserId }} - {{ item.agentUserName }}</td>
        <td><!-- @vue-ignore -->{{ item.validSDate }}</td>
        <td><!-- @vue-ignore -->{{ item.validEDate }}</td>
      </tr>
    </template>
  </DisplayTable>
</template>

<script setup>
/** @typedef {import('./types').DelegateSearchItem} SearchItem */
/** @typedef {import('./types').DelegateDetail} DelegateDetail */

import { ref, watch, onMounted, onActivated } from 'vue';
import { iamnc1060 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter, useRoute } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

const router = useRouter();
const route = useRoute();
const searchStore = useSearchStore();
const alertStore = useAlertStore();

const selectedOuId = ref('');

const searchInput = ref('');

const ouOptions = ref(/** @type {OptionItem[]} */ ([]));

const tableColumns = [
  { key: 'select', label: '選取', style: { width: '120px' } },
  { key: 'userName', label: '使用者命名' },
  { key: 'orgName', label: '組織名稱' },
  { key: 'agent', label: '代理人' },
  { key: 'startDate', label: '代理期間(起)', style: { width: '15%' } },
  { key: 'endDate', label: '代理期間(迄)', style: { width: '15%' } }
];

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  // @ts-expect-error
  (args) =>
    iamnc1060.queryDelegateList({
      ...args,
      Mode: 1061,
      ...(selectedOuId.value !== '' ? { OuId: selectedOuId.value } : {}),
      ...(searchInput.value !== '' ? { ReviewUserId: searchInput.value } : {})
    }),
  10,
  { listName: 'entity', resetPageIndexBeforeRefresh: true }
);

function cleanSearchInput() {
  searchInput.value = '';
  refresh();
}

watch(selectedOuId, () => {
  searchInput.value = '';
  refresh();
});

/**
 * 列表頁（S02）點擊「選取」時的核心流程
 *
 * 流程邏輯：
 * 1. 呼叫 API 取得詳細資料（若失敗則 fallback）
 * 2. 使用 searchStore.emitSelection(data, 'list')
 *    → 這一步會把資料放進 pendingEvent
 * 3. 導航回 S01
 * 4. S01 在 onActivated 消費 pendingEvent
 * @param {SearchItem} item
 */
async function handleSelectItem(item) {
  const delegateId = item.row_Id;
  if (!delegateId) {
    alertStore.show('缺少必要參數，無法查詢代理人詳細資料', 'error');
    return;
  }

  try {
    const { result, data } = await iamnc1060.getDelegateDetail({ RowId: delegateId });

    if (result) {
      alertStore.show('已載入代理人詳細資料', 'success');
    } else {
      alertStore.show('查詢代理人詳細資料失敗，使用列表資料回填', 'warning');
    }

    // ★★★ S02 → S01 正確傳遞方式（使用 pendingEvent）
    searchStore.emitSelection(
      {
        selectedDetailData: result ? data : item,
        isFromListPage: true,
        lastQueryArgs: searchStore.lastQueryArgs
      },
      'list'
    );

    // ★★★ 最重要：清掉可能殘留的 modal callback（避免污染）
    searchStore.clearModalCallback();

    router.push({ name: 'IAMNC1061S01' });
  } catch (error) {
    /* eslint-disable no-console */
    console.error('[IAMNC1061S02] 選取錯誤:', error);
    alertStore.show('選取失敗', 'danger');
  }
}

async function getInitData() {
  const { result, data } = await iamnc1060.initData();
  const apiData = /** @type {import('./types').InitData} */ (data);
  if (result) {
    ouOptions.value = apiData.ouIdList;
  }
}

onMounted(() => {
  // TODO: 用 composable 共享科別清單，而不是請求 initData
  getInitData();
});

let isFirstActivation = true;

onActivated(() => {
  if (isFirstActivation) {
    isFirstActivation = false;
    return;
  }
  if (route.query.refresh === 'true') {
    refresh();
  }
});
</script>

<style lang="scss" scoped></style>
