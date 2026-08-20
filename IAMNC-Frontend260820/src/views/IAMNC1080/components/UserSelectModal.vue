<script setup>
/** @typedef {import('../types').UserOption} UserOption */
/** @typedef {import('vue').Ref<boolean>} BooleanRef */
/** @typedef {import('vue').PropType<OptionItem[]>} OptionArray */

/**
 * @typedef {Object} Props
 * @property {OptionItem[]} ouOptions
 */

import { ref, nextTick } from 'vue';
import { iamnc1080 } from '@/api/modules/request';
import { useAuthStore } from '@/stores/auth';
import { useListPage } from '@/composables/useListPage.js';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

const authStore = useAuthStore();
const { orgId: currentOuId } = /** @type {AuthStoreUserInfo} */ (
  /** @type {unknown} */ (authStore.getUserInfo)
);

/** @type {Props} */
const props = defineProps({
  ouOptions: {
    type: /** @type {OptionArray} */ (Array),
    default: () => []
  }
});

/** @type {BooleanRef} */
const show = defineModel('show', { type: Boolean, default: false });

const emit = defineEmits(['selectUser']);

const selectedUser = ref(/** @type {UserOption | null} */ (null));
const searchInput = ref('');

const selectedOuId = ref(currentOuId);

const tableColumns = [
  { key: 'select', label: '選擇', style: { width: '30px' } },
  { key: 'userId', label: '使用者代碼' },
  { key: 'userName', label: '使用者名稱' },
  { key: 'orgId', label: '組織代碼', style: { width: '150px' } }
];

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  // @ts-expect-error
  (args) =>
    iamnc1080.getUsers({
      ...args,
      OuId: selectedOuId.value,
      ...(searchInput.value !== '' ? { UserId: searchInput.value } : {})
    }),
  10,
  { listName: 'entity', resetPageIndexBeforeRefresh: true }
);

function confirm() {
  emit('selectUser', selectedUser.value);
  show.value = false;
}

function handleCleanSearch() {
  searchInput.value = '';
  refresh();
}
</script>

<template>
  <BModal v-model="show" size="xl" no-footer>
    <div class="mb-3">
      <BaseForm>
        <BaseRow :gutter="20" class="mb-2">
          <BaseCol :span="24">
            <div class="form-pair inline-flex-group">
              <label class="pair-label">組織名稱</label>
              <BaseSelect
                v-model="selectedOuId"
                :options="props.ouOptions"
                @update:modelValue="nextTick().then(refresh)"
              />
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
                @click="handleCleanSearch"
              >
                清除
              </BButton>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <DisplayTable
      class="table"
      :items="list"
      :total-count="totalCount"
      :page-index="pageIndex"
      :page-size="pageSize"
      :is-loading="isLoading"
      :on-refresh="refresh"
      :on-page-change="handlePageChange"
      :default-button-group="false"
    >
      <template #table-header>
        <th class="text-center" v-for="field in tableColumns" :style="field.style" :key="field.key">
          {{ field.label }}
        </th>
      </template>

      <template #table-row="{ item }">
        <!-- @vue-ignore -->
        <tr class="user-row" style="cursor: pointer" :key="item.userId">
          <td class="text-center">
            <!-- @vue-ignore -->
            <BFormRadio v-model="selectedUser" name="agent-radios" :value="item" />
          </td>
          <td><!-- @vue-ignore -->{{ item.userId }}</td>
          <td><!-- @vue-ignore -->{{ item.userName }}</td>
          <td><!-- @vue-ignore -->{{ item.ouId }}</td>
        </tr>
      </template>

      <template #custom-button>
        <div class="d-flex justify-content-center gap-2 mt-3">
          <BButton variant="outline-success" @click="confirm" :disabled="selectedUser === null">
            確定
          </BButton>
          <BButton variant="outline-success" @click="show = false">取消</BButton>
        </div>
      </template>
    </DisplayTable>
  </BModal>
</template>

<style lang="scss" scoped>
.user-row {
  :deep(.form-check-input) {
    margin: 0;
  }
}

:deep(form.base_form) {
  padding: 0;

  & > div > .baseCol {
    padding: 0;
  }
}

.table {
  & > :deep(div) {
    margin: 0 !important;
    margin-top: 1rem !important;
  }
}
</style>
