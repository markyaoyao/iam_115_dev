<script setup>
const props = defineProps({
  title: String,
  accordionId: String,
  index: Number,
  icon: String
});
</script>
<template>
  <div
    :id="accordionId"
    class="accordion accordion-flush"
  >
    <div class="accordion-item">
      <h2 class="accordion-header">
        <button
          class="accordion-button collapsed"
          type="button"
          data-bs-toggle="collapse"
          :data-bs-target="`#${accordionId}${index}`"
          aria-expanded="true"
          :aria-controls="`${accordionId}${index}`"
        >
          <i :class="icon" />{{ title }}
        </button>
      </h2>
      <div
        :id="`${accordionId}${index}`"
        class="accordion-collapse collapse"
      >
        <div class="accordion-body">
          <slot />
        </div>
      </div>
    </div>
  </div>
</template>
<style scoped>
button {
  font-size: small;
}
li {
  font-size: small;
}
</style>
