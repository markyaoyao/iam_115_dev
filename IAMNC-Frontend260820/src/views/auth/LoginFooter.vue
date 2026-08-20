<template>
  <footer>
    <div class="login_footer">
      <div class="logo_content">
        <div
          class="copyright"
          date-test="target"
        >
          {{ sendCopyright }}
        </div>
      </div>
      <ul>
        <li
          v-for="(item, id) in sendFooterLists"
          :key="id"
        >
          <router-link :to="item.href">
            {{ item.subject }}
          </router-link>
        </li>
      </ul>
    </div>
  </footer>
</template>

<script setup>
const props = defineProps({
  sendCopyright: { type: String },
  sendFooterLists: { type: Array }
});
</script>
