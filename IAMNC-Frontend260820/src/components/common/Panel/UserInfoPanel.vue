<template>
  <BaseCol :span="24">
    <div class="responsive-form single-column">
      <div class="form-pair">
        <label
          class="pair-label"
          for="applyer"
        >使用者</label>
        <div
          class="inline-flex-group"
          style="width: 40%"
        >
          <BFormInput
            id="applyerId"
            v-model="formData.applyerId"
            type="text"
            class="user-input"
            style="width: 60%"
            :disabled="true"
          />
          <BFormInput
            id="applyerName"
            v-model="formData.applyerName"
            type="text"
            class="user-input"
            :disabled="true"
          />
          <BButton
            :disabled="controlDisabled.cmdSearchUser"
            :hidden="btnHidden"
            @click="doUserSearch"
          >
            尋找...
          </BButton>
          <BButton
            :disabled="controlDisabled.cmdAuthorizedSearch"
            @click="doAuthorizedSearch"
          >
            已授權查詢
          </BButton>
        </div>
      </div>
    </div>
  </BaseCol>
</template>

<script setup>

defineProps({
  formData: Object,
  controlDisabled: Object,
  onUserSearch: Function,
  onAuthorizedSearch: Function,
  btnHidden: { type: Boolean, default: false }
});

const emit = defineEmits(['userSearch', 'authorizedSearch']);

function doUserSearch() {
  emit('userSearch');
}

function doAuthorizedSearch() {
  emit('authorizedSearch');
}

</script>

<style scoped>
/* 通用的響應式表單容器 */
.responsive-form {
  --form-columns: 1fr; /* CSS 變數控制列數 */
  display: grid;
  grid-template-columns: var(--form-columns);
  margin-bottom: 1rem;
  padding: 0.75rem;
  gap: 1rem;
}

/* 單列佈局 */
.single-column {
  --form-columns: 1fr;
}

/* 雙列佈局 */
.double-column {
  --form-columns: 1fr 1fr;
}

/* 三列佈局（可擴展） */
.triple-column {
  --form-columns: 1fr 1fr 1fr;
}

/* 通用的 form-pair 樣式 */
.form-pair {
  display: grid;
  grid-template-columns: auto 1fr;
  align-items: center;
  gap: 1rem;
}

.pair-label {
  font-weight: bold;
  color: #16858d;
  white-space: nowrap;
  text-align: right;
  width: 12rem;
  min-width: 12rem;
  overflow: hidden;
  text-overflow: ellipsis;
}

.inline-flex-group {
  display: flex !important;
  align-items: center !important;
  gap: 8px !important;
  flex: 1;
}

/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}
</style>
