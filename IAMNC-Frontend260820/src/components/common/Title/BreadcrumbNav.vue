<template>
  <nav
    style="--bs-breadcrumb-divider: '>'"
    aria-label="breadcrumb"
  >
    <ol class="breadcrumb">
      <li
        v-for="(item, id) in sendBreadcrumbLists"
        :key="id"
        class="breadcrumb-item"
        :class="{ active: item.active }"
        :style="{ cursor: cursorDisplay }"
        @click="toPagePath(item)"
      >
        <i
          v-show="item.icon !== ''"
          class="bi bi-house-door"
        />{{ item.title }}
      </li>
    </ol>
  </nav>
</template>

<script setup>
import { storeToRefs } from 'pinia';
import { useRouter } from 'vue-router';
import { useSidebarStore } from '../../../stores/sidebar';
const storeSidebar = useSidebarStore();
const { menuActive } = storeToRefs(storeSidebar);
const { toPagePath } = storeSidebar;
const router = useRouter();
const props = defineProps({
  sendBreadcrumbLists: { type: Array }
});

const cursorDisplay = item => {
  return item.href ? 'pointer' : 'default';
};
</script>

<style lang="scss" scoped>
.breadcrumb-item {
  &:nth-child(2) {
    cursor: pointer;
  }
}
</style>
