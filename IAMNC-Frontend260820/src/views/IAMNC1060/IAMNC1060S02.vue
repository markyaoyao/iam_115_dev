<template>
  <div class="responsive-form double-column p-0">
    <div class="form-pair">
      <label class="pair-label"> 使用者代號/名稱 </label>
      <div class="d-flex gap-1">
        <BFormInput v-model="userId" disabled />
        <BFormInput v-model="userName" disabled />
      </div>
    </div>
  </div>

  <DisplayTable
    :items="list"
    :totalCount="totalCount"
    :pageIndex="pageIndex"
    :pageSize="pageSize"
    :onRefresh="refresh"
    :onSelect="handleSelectItem"
    :onPageChange="handlePageChange"
    :isLoading="isLoading"
    :stickyHeader="false"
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
        <td><!-- @vue-ignore -->{{ item.agentUserId }} - {{ item.agentUserName }}</td>
        <td><!-- @vue-ignore -->{{ item.validSDate }}</td>
        <td><!-- @vue-ignore -->{{ item.validEDate }}</td>
      </tr>
    </template>
  </DisplayTable>
</template>

<script setup>
/** @typedef {import('./types').DelegateSearchItem} SearchItem */

import { onActivated } from 'vue';
import { iamnc1060 } from '@/api/modules/request';
import { useListPage } from '@/composables/useListPage.js';
import { useRouter, useRoute } from 'vue-router';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useAuthStore } from '@/stores/auth';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

const router = useRouter();
const route = useRoute();
const searchStore = useSearchStore();
const alertStore = useAlertStore();
const authStore = useAuthStore();

const { userId, userName } = /** @type {AuthStoreUserInfo} */ (
  /** @type {unknown} */ (authStore.getUserInfo)
);

const tableColumns = [
  { key: 'select', label: '選取', style: { width: '120px' } },
  { key: 'agent', label: '代理人' },
  { key: 'startDate', label: '代理期間(起)', style: { width: '15%' } },
  { key: 'endDate', label: '代理期間(迄)', style: { width: '15%' } }
];

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  // @ts-expect-error
  (args) => iamnc1060.queryDelegateList({ ...args, Mode: 1060 }),
  10,
  { listName: 'entity', resetPageIndexBeforeRefresh: true }
);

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

    router.push({ name: 'IAMNC1060S01' });
  } catch (error) {
    /* eslint-disable no-console */
    console.error('[IAMNC1060S02] 選取錯誤:', error);
    alertStore.show('選取失敗', 'danger');
  }
}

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
