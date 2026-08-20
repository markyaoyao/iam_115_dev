<template>
  <Transition name="loading-fade">
    <div
      v-if="loadingStore.isLoading"
      class="global-loading-overlay"
    >
      <div class="loading-spinner-box">
        <div
          class="spinner-border text-primary"
          role="status"
        >
          <span class="visually-hidden">載入中...</span>
        </div>
        <p class="loading-text mt-3">
          {{ loadingStore.loadingText }}
        </p>
      </div>
    </div>
  </Transition>
</template>

<script setup>
import { useLoadingStore } from '@/stores/loadingStore';

const loadingStore = useLoadingStore();
</script>

<style scoped>
.global-loading-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9999;
  pointer-events: all;
}

.loading-spinner-box {
  background: white;
  padding: 2rem 3rem;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  align-items: center;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.loading-text {
  color: #333;
  font-size: 1rem;
  font-weight: 500;
  margin: 0;
}

.spinner-border {
  width: 3rem;
  height: 3rem;
  border-width: 0.3rem;
}

/* Transition 動畫 */
.loading-fade-enter-active,
.loading-fade-leave-active {
  transition: opacity 0.2s ease;
}

.loading-fade-enter-from,
.loading-fade-leave-to {
  opacity: 0;
}
</style>
