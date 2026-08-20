<template>
  <ul
    v-for="item in sendSideLists"
    :key="item.id"
    class="list-group"
  >
    <li
      class="btn li"
      :class="{ isClick: sendMenuActive === item.id }"
      @click="sendMenuClickActive(item)"
    >
      {{ item.title }}
    </li>
    <ul
      class="list-group-child"
      :class="{ isShow: sendMenuActive == item.id, isActive: isLinkSideTitle === item.title }"
    >
      <li
        v-for="i in item.children"
        :key="i.id"
        class="list-group-child-item"
        :class="{ hasChild: i.children != null, isClick: sendMenuChildActive == i.id }"
        @click="sendMenuChildClickActive(i)"
      >
        <RouterLink
          v-show="i.href !== ''"
          :to="i.href"
        >
          <!--2 i.href-->
          {{ i.title }}
        </RouterLink>
        <div v-show="i.href == ''">
          {{ i.title }}
        </div>
        <ul
          class="list-group-grandson"
          :class="{ isShow: sendMenuChildActive == i.id }"
        >
          <li
            v-for="s in i.children"
            :key="s.id"
            class="list-group-grandson-item"
          >
            <a
              v-show="s.href !== ''"
              :href="s.href"
            >
              <!--3-->
              {{ s.title }}
            </a>
            <div v-show="s.href === ''">
              {{ s.href }}
            </div>
          </li>
        </ul>
      </li>
    </ul>
  </ul>
</template>

<script setup>
// import { storeToRefs } from 'pinia'
// import { useSidebarStore } from '../../stores/sidebar'
// const storeSidebar = useSidebarStore()
// const {  isLinkSideTitle } = storeSidebar //isLinkSideTitle
defineProps({
  sendSideLists: { type: Object, default: () => ({}) },
  sendMenuActive: { type: String, default: '' },
  sendMenuChildActive: { type: String, default: '' },
  isLinkSideTitle: { type: String, default: '' }
});
const emits = defineEmits(['sendMenuClickActive', 'sendMenuChildClickActive']);

const sendMenuClickActive = i => {
  emits('sendMenuClickActive', i);
};
const sendMenuChildClickActive = i => {
  emits('sendMenuChildClickActive', i);
};
</script>
