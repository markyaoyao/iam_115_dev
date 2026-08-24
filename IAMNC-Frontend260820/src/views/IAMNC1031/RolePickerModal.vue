<template>
  <BModal v-model="isVisible" title="選擇角色" size="lg" no-footer @hidden="onCancel">
    <BaseForm>
      <BaseRow :gutter="24">
        <BaseCol :span="24">
          <div class="form-pair inline-flex-group">
            <label class="pair-label" for="rolePickerKeyword">角色代號/名稱</label>
            <BFormInput
              id="rolePickerKeyword"
              v-model="keyword"
              placeholder="請輸入代號或名稱"
              autocomplete="off"
            />
            <BButton variant="outline-secondary" :disabled="!keyword" @click="keyword = ''">
              清除
            </BButton>
          </div>
        </BaseCol>
      </BaseRow>
    </BaseForm>

    <!-- 角色清單在進入本頁時就已載入（initdata 的 permissionRoleList），
         所以關鍵字是前端即時過濾，不用再打一次 API。 -->
    <DisplayTable
      :items="pagedRoles"
      :totalCount="filteredRoles.length"
      :pageIndex="pageIndex"
      :pageSize="pageSize"
      :onPageChange="handlePageChange"
      :defaultButtonGroup="false"
    >
      <template #table-header>
        <th class="text-center" style="width: 5rem">選取</th>
        <th class="text-center">角色代號</th>
        <th class="text-center">角色名稱</th>
        <th class="text-center" style="width: 8rem">組織單位</th>
      </template>

      <template #table-row="{ item }">
        <!-- 整列可點，不必精準點到那顆小圓鈕 -->
        <tr style="cursor: pointer" @click="selectedKey = makeKey(item)">
          <td class="text-center">
            <input
              type="radio"
              name="rolePickerSelection"
              :value="makeKey(item)"
              :checked="selectedKey === makeKey(item)"
              @change="selectedKey = makeKey(item)"
              @click.stop
            />
          </td>
          <td class="text-center">{{ item.roleId }}</td>
          <td>{{ item.roleName }}</td>
          <td class="text-center">{{ item.ouId }}</td>
        </tr>
      </template>

      <template #custom-button>
        <div class="d-flex justify-content-center gap-2 mt-3">
          <BButton variant="outline-success" :disabled="!selectedRole" @click="onConfirm">
            確定
          </BButton>
          <BButton variant="outline-success" @click="onCancel"> 取消 </BButton>
        </div>
      </template>
    </DisplayTable>

    <div v-if="filteredRoles.length === 0" class="text-muted text-center py-3">
      {{ roles.length === 0 ? '沒有可選的角色' : '查無符合關鍵字的角色' }}
    </div>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'RolePickerModal'
});

import { ref, computed, watch } from 'vue';
import { BModal, BButton, BFormInput } from 'bootstrap-vue-next';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';

const props = defineProps({
  /** v-model：是否顯示 */
  modelValue: { type: Boolean, default: false },
  /** 可選的角色清單，需含 roleId / roleName / roleType / ouId */
  roles: { type: Array, default: () => [] }
});

const emit = defineEmits(['update:modelValue', 'select']);

const keyword = ref('');
const selectedKey = ref('');
const pageIndex = ref(1);
const pageSize = ref(10);

const isVisible = computed({
  get: () => props.modelValue,
  set: (v) => emit('update:modelValue', v)
});

// 角色的識別鍵是四段（AP_ID + ROLE_TYPE + OU_ID + ROLE_ID）。
// 自訂角色同一個 ROLE_ID 會存在於多個組室，只用 roleId 當 key 會撞在一起。
const makeKey = (r) => `${r.roleType}|${r.ouId}|${r.roleId}`;

const filteredRoles = computed(() => {
  const kw = keyword.value.trim().toLowerCase();
  if (!kw) return props.roles;
  return props.roles.filter(
    (r) =>
      (r.roleId ?? '').toLowerCase().includes(kw) ||
      (r.roleName ?? '').toLowerCase().includes(kw)
  );
});

const pagedRoles = computed(() => {
  const start = (pageIndex.value - 1) * pageSize.value;
  return filteredRoles.value.slice(start, start + pageSize.value);
});

const selectedRole = computed(() =>
  props.roles.find((r) => makeKey(r) === selectedKey.value)
);

const handlePageChange = (page) => {
  pageIndex.value = page;
};

// 換關鍵字要回到第一頁，否則會停在一個已經不存在的頁碼上、看起來像沒資料
watch(keyword, () => {
  pageIndex.value = 1;
});

// 每次開啟都重置，不要把上一次的關鍵字與選取帶進來
watch(
  () => props.modelValue,
  (visible) => {
    if (visible) {
      keyword.value = '';
      selectedKey.value = '';
      pageIndex.value = 1;
    }
  }
);

const onConfirm = () => {
  if (!selectedRole.value) return;
  emit('select', selectedRole.value);
  isVisible.value = false;
};

const onCancel = () => {
  isVisible.value = false;
};
</script>
