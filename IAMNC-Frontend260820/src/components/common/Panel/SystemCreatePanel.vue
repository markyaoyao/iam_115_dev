<script setup>
/** @typedef {import('./types').PropsSystemInfo} Props */
/** @typedef {import('./types').SystemInfoObject} SystemInfoObject */

/** @type {Props} */
const props = defineProps({
  systemInfo: {
    type: /** @type {SystemInfoObject} */ (Object),
    required: true
  }
});
</script>

<template>
  <!-- XX建立資訊 -->
  <BaseCol :span="24">
    <div class="responsive-form single-column">
      <div
        style="
          display: flex;
          align-items: center;
          padding: 0 0.5rem;
          gap: 0.5rem;
          color: #00848c;
          font-weight: 600;
          font-size: 1rem;
          justify-content: center;
        "
      >
        <i class="bi bi-info-circle-fill" />
        <span>表單建立資訊</span>
        <div style="border-bottom: 1px solid #00848c; width: 80%"></div>
      </div>
    </div>
  </BaseCol>

  <BaseCol :span="24">
    <div class="responsive-form double-column">
      <div class="form-pair">
        <label class="pair-label">建立日期</label>
        <label class="ms-3">{{ props.systemInfo.createDate }}</label>
      </div>

      <div class="form-pair inline-flex-group">
        <label class="pair-label">建立人員</label>
        <label class="ms-3">
          {{ props.systemInfo.createUserId }}
        </label>
      </div>
    </div>
  </BaseCol>

  <BaseCol :span="24">
    <div class="responsive-form double-column">
      <div class="form-pair">
        <label class="pair-label">異動日期</label>
        <label class="ms-3">{{ props.systemInfo.modifyDate }}</label>
      </div>

      <div class="form-pair inline-flex-group">
        <label class="pair-label">異動人員</label>
        <label v-if="props.systemInfo.modifyUserId" class="ms-3">
          {{ props.systemInfo.modifyUserId }}
        </label>
      </div>
    </div>
  </BaseCol>

  <!-- <BaseCol :span="8" class="d-flex align-items-center">
    <label class="pair-label">建立人員</label>
    <label class="ms-3">
      {{ props.creatorInfo.createUserId }} - {{ props.creatorInfo.createUserName }}
    </label>
  </BaseCol> -->

  <!-- <BaseCol :span="8" class="d-flex align-items-center">
    <label class="pair-label">建立管理單位</label>
    <label class="ms-3">
      {{ props.creatorInfo.mgrOuId }} - {{ props.creatorInfo.mgrOuName }}
    </label>
  </BaseCol> -->
  <!-- 
  <BaseCol :span="8" class="my-4 d-flex align-items-center">
    <label class="pair-label">異動人員</label>
    <label v-if="props.modifierInfo.modifyUserId" class="ms-3">
      {{ props.modifierInfo.modifyUserId }} - {{ props.modifierInfo.modifyUserName }}
    </label>
  </BaseCol> -->
  <!-- 
  <BaseCol :span="8" class="my-4 d-flex align-items-center">
    <label class="pair-label">異動日期</label>
    <label class="ms-3">{{ props.modifierInfo.modifyDate }}</label>
  </BaseCol> -->
</template>

<style lang="scss" scoped></style>
