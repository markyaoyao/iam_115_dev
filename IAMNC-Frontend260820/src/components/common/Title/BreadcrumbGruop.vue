<template>
  <div class="breadcrumb_group">
    <nav
      style="--bs-breadcrumb-divider: '>'"
      aria-label="breadcrumb"
    >
      <ol class="breadcrumb">
        <li
          v-for="(item, id) in breadcrumbLists"
          :key="id"
          class="breadcrumb-item"
          :class="{ active: item.active }"
        >
          <i
            v-show="!item.icon == ''"
            class="bi bi-house-door"
          />{{ item.title }}
        </li>
      </ol>
    </nav>
    <div class="right_btn_group">
      <a
        v-for="(item, id) in rightBtnGroup"
        :key="id"
        class="btn btn-outline-secondary"
      >
        <i :class="item.icon" /> {{ item.title }}
      </a>
    </div>
    <div class="right_tab_title">
      <a @click="sendShowFormsActive"> <i class="bi bi-search" />查詢收合 </a>
    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  sendBreadcrumbLists: { type: Object },
  sendRightBtnGroup: { type: Object }
});

const emits = defineEmits(['sendShowFormsActive']);

const sendShowFormsActive = () => {
  emits('sendShowFormsActive');
};
</script>
