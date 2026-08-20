<template>
  <div
    class="time_picker"
    @click="getStartHour"
  >
    <input
      type="text"
      class="picker time_picker"
      data-bs-toggle="dropdown"
      aria-expanded="false"
    >
    <ul class="dropdown-menu dropdown-menu-end">
      <div>
        <button
          type="button"
          class="btn btn-primary"
        >
          上午
        </button>
        <button
          type="button"
          class="btn btn-danger ms-1"
        >
          下午
        </button>
      </div>

      <li
        v-for="n in 12"
        :key="n"
      >
        <button
          class="dropdown-item"
          type="button"
        >
          {{ n }}
        </button>
      </li>
    </ul>
  </div>
</template>

<script setup>
const props = defineProps({
  sendPleaseSelect: { type: String },
  sendGroup: { type: Object }
});
const emits = defineEmits(['sendSelectGroup']);
const sendSelectGroup = item => {
  emits('sendSelectGroup', item);
};
</script>
