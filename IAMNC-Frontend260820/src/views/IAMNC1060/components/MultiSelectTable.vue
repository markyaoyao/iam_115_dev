<script setup>
import { ref, computed } from 'vue';

/** @typedef {import('vue').PropType<OptionItem[]>} OptionArray */
/** @typedef {import('vue').Ref<OptionItem[]>} OptionListRef */

/**
 * @typedef {Object} Props
 * @property {OptionItem[]} options
 */

/** @type {Props} */
const props = defineProps({
  options: {
    type: /** @type {OptionArray} */ (Array),
    default: () => []
  }
});

/** @type {OptionListRef} */
const selectedOptions = defineModel('selectedAgentTypes', { type: Array, required: true });

const searchInput = ref('');
const currentPage = ref(1);
const pageSize = ref(7);

/** @type {(value: unknown) => string} */
function lowercase(value) {
  return (value ?? '').toString().toLowerCase();
}

const filteredOptions = computed(() => {
  const keyword = lowercase(searchInput.value ?? '').trim();
  if (keyword === '') {
    return props.options;
  }

  return props.options.filter((o) =>
    [o.label, o.value].some((i) => lowercase(i).includes(keyword))
  );
});

const filteredOptionsCount = computed(() => filteredOptions.value.length);

const currentPageFilteredOptions = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value;
  const end = start + pageSize.value;
  return filteredOptions.value.slice(start, end);
});

const allSelected = computed(() => selectedOptions.value.length === props.options.length);
// const someSelected = computed(() => !allSelected.value && selectedOptions.value.length > 0);

function resetPagination() {
  if (currentPage.value !== 1) {
    currentPage.value = 1;
  }
}

/** @type {(page: number) => void} */
function goToPage(page) {
  currentPage.value = page;
  //
}

/** @type {(item: OptionItem) => void} */
function toggleCheck(item) {
  const itemIndex = selectedOptions.value.findIndex((o) => o.value === item.value);
  if (itemIndex >= 0) {
    // 重新賦值以觸發 update:modelValue
    selectedOptions.value = selectedOptions.value.filter((_, i) => i !== itemIndex);
  } else {
    selectedOptions.value = [...selectedOptions.value, item];
  }
}

/** @type {(item: OptionItem) => boolean} */
function isSelected(item) {
  return selectedOptions.value.some((o) => o.value === item.value);
}

function toggleAll(checked = undefined) {
  selectedOptions.value = checked ? [...props.options] : [];
}

const noop = () => {};
</script>

<template>
  <div class="d-flex flex-column gap-1" style="max-width: 45rem">
    <BaseForm>
      <BaseRow :gutter="20">
        <BaseCol :span="24">
          <div class="d-flex flex-column gap-3">
            <BFormCheckbox
              :model-value="allSelected"
              @update:model-value="toggleAll"
              class="check-all"
            >
              套用所有的業務類別
            </BFormCheckbox>

            <div class="d-flex gap-1">
              <BFormInput
                id="searchUserId"
                v-model="searchInput"
                type="text"
                class="form-input"
                @input="resetPagination"
              />

              <BButton type="button" @click="noop">查詢</BButton>

              <BButton
                v-if="searchInput !== ''"
                variant="outline-secondary"
                @click="searchInput = ''"
              >
                清除
              </BButton>
            </div>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>

    <DisplayTable
      class="table"
      :items="currentPageFilteredOptions"
      :total-count="filteredOptionsCount"
      :page-index="currentPage"
      :page-size="pageSize"
      :is-loading="false"
      :on-refresh="noop"
      :on-page-change="goToPage"
      :default-button-group="false"
    >
      <template #table-header>
        <th class="text-center" style="width: 4rem">
          <!-- TODO: 全選當前分頁 -->
          <!-- <BFormCheckbox /> -->
        </th>
        <th />
      </template>

      <template #table-row="{ item }">
        <tr class="user-row" style="cursor: pointer">
          <td class="text-center">
            <BFormCheckbox
              :model-value="isSelected(item)"
              @click.stop
              @update:model-value="toggleCheck(item)"
            />
          </td>

          <td>{{ item.label }}</td>
        </tr>
      </template>
    </DisplayTable>
  </div>
</template>

<style lang="scss" scoped>
:deep(.form-check-input) {
  margin: 0;
}

.table {
  & > :deep(div) {
    margin: 0 !important;
    margin-top: 1rem !important;
  }
}

.check-all {
  padding: 0;

  :deep(.form-check-input) {
    margin-right: 0.5rem;
  }
}

:deep(form.base_form) {
  padding: 0;

  & > div > .baseCol {
    padding: 0;
  }
}
</style>
