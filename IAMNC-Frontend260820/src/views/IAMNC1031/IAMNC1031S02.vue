<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <!-- 系統選擇 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 系統 </label>
                <BaseSelect
                  v-model="formData.systemId"
                  :options="systemStore.systemOptions"
                  :disabled="uploading"
                />
              </div>
            </div>
          </BaseCol>
          <!-- 匯入種類。兩種格式的欄位不同，由使用者明示，
               不用欄位數去猜要匯入什麼 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 匯入種類 </label>
                <div class="d-flex gap-4 align-items-center flex-wrap">
                  <BFormRadioGroup
                    v-model="formData.importType"
                    :options="importTypeOptions"
                    name="importType"
                    :disabled="uploading"
                  />
                  <a :href="sampleFileUrl" :download="sampleFileName" class="small">
                    <i class="bi bi-download me-1" />下載範本
                  </a>
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- 檔案上傳 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 檔案 </label>
                <div class="d-flex gap-3 align-items-center">
                  <!-- 隱藏的文件輸入框 -->
                  <input
                    ref="fileInput"
                    type="file"
                    accept=".csv"
                    style="display: none"
                    @change="onFileChange"
                  />
                  <!-- Choose File 按鈕 -->
                  <BButton
                    variant="outline-secondary"
                    class="file-choose-btn"
                    :disabled="uploading"
                    @click="triggerFileInput"
                  >
                    <i class="bi bi-folder2-open me-1" />
                    Choose File
                  </BButton>
                  <!-- 檔案名稱顯示 -->
                  <div class="file-name-display" :class="{ 'has-file': selectedFileName }">
                    <span v-if="selectedFileName">
                      <i class="bi bi-file-earmark-text text-success me-1" />
                      <strong>{{ selectedFileName }}</strong>
                    </span>
                    <span v-else class="text-muted">
                      <i class="bi bi-info-circle me-1" />
                      No File chosen
                    </span>
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>

    <div class="d-flex justify-content-center gap-2 my-4">
      <BButton
        variant="outline-success"
        :disabled="uploading"
        @click="onConfirm"
        v-show="allowed('Confirm')"
      >
        <BSpinner small variant="light" class="me-1" v-if="uploading" />
        {{ uploading ? '上傳中...' : '確定' }}
      </BButton>
      <BButton
        variant="outline-success"
        :disabled="uploading"
        @click="onBack"
        v-show="allowed('Back')"
      >
        回前畫面
      </BButton>
    </div>

    <!-- 匯入結果 -->
    <div v-if="importResult">
      <h5 class="mb-3">匯入結果</h5>

      <div class="alert" :class="importResult.isImported ? 'alert-success' : 'alert-danger'">
        <strong>
          <span v-if="importResult.isImported">✓ 匯入成功</span>
          <span v-else>✗ 匯入未執行</span>
        </strong>
        <p class="mb-0 mt-2">{{ importResult.message }}</p>

        <div v-if="importResult.isImported" class="mt-2">
          <small class="text-muted">
            資料列 {{ importResult.totalRows }} 筆 ／
            涉及角色 {{ importResult.totalRoles }} 個 ／
            新增權限 {{ importResult.affectedRows }} 筆
          </small>
        </div>
      </div>

      <!-- 錯誤詳情。只要有一項，整份檔案都沒有寫入，
           所以這裡不區分「成功幾筆、失敗幾筆」——沒有部分成功這回事 -->
      <div v-if="importResult.errors && importResult.errors.length > 0" class="mt-3">
        <div class="d-flex justify-content-between align-items-center mb-2">
          <h6 class="mb-0">需要更正的項目</h6>
          <small class="text-muted">共 {{ importResult.errors.length }} 項</small>
        </div>
        <div class="alert alert-warning py-2">
          <small>
            匯入採全有全無：以下任何一項未更正，整份檔案都不會寫入，
            資料庫維持原狀，不會有部分匯入的情況。
          </small>
        </div>
        <div class="table-responsive">
          <table class="table table-sm table-striped table-hover">
            <thead class="table-light">
              <tr>
                <th style="width: 60px" class="text-center">#</th>
                <th>說明</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(error, index) in importResult.errors" :key="index">
                <td class="text-center text-muted">{{ index + 1 }}</td>
                <td class="text-danger">{{ error }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
/**
 * IAMNC1031S02 - 角色功能對照 CSV 匯入頁面
 *
 * 實現邏輯（參照 VB 版本 IAMI1031S01.aspx.vb）：
 * 1. 選擇系統時，載入全角色清單和全功能清單到本地（作為驗證參考資料）
 * 2. 選擇 CSV 檔案
 * 3. 點擊「確定」時：
 *    - 前端讀取 CSV 內容
 *    - 逐行驗證資料（系統、角色、功能、權限等）
 *    - 一旦發現錯誤，立即顯示並中斷
 *    - 所有驗證通過後，才送到後端執行匯入
 *
 * 驗證項目：
 * - CSV 格式（欄位數）
 * - 系統代碼（必填、正確性）
 * - 角色代碼（必填、存在性）
 * - 功能代碼（必填、存在性）
 * - 權限限制（分區/本部人員）
 * - 業務邏輯（同一角色不可同時選取 H 和 B）
 */
import { ref, computed, onMounted, onActivated } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import { authContext } from '@/stores/auth';
import { iamnc1031 } from '@/api/modules/request';
import { BButton, BFormRadioGroup } from 'bootstrap-vue-next';
import BaseSelect from '@/components/common/Form/BaseSelect.vue';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

const router = useRouter();
const route = useRoute();
const alertStore = useAlertStore();
const systemStore = useSystemStore();

// Button權限控制
const { allowed } = usePageButtonPermission();

// 狀態管理
const uploading = ref(false);
const selectedFile = ref(null);
const selectedFileName = ref('');
const fileInput = ref(null);
const importResult = ref(null);

// 參考資料（用於前端驗證，類似 VB 的 ViewState）

// 快速查詢用 Map（效能優化：將 O(n) 查詢降為 O(1)）

const formData = ref({
  systemId: '',
  // 匯入種類。預設按鈕功能設定——資料權限必須建立在既有的功能授權之上，
  // 實務上一定是先匯按鈕、再匯資料
  importType: 'BUTTON'
});

const importTypeOptions = [
  { value: 'BUTTON', text: '按鈕功能設定' },
  { value: 'DATA', text: '資料權限設定' }
];

// 範本檔放在 public/ExcelSample/，與 1020、1030 的匯入範本同一個位置
const sampleFileName = computed(() =>
  formData.value.importType === 'DATA'
    ? '1031_角色資料權限匯入.csv'
    : '1031_角色按鈕功能匯入.csv'
);

const sampleFileUrl = computed(() => `/ExcelSample/${sampleFileName.value}`);



// 初始化系統資訊
const initSystemInfo = () => {
  const params = route.query;
  formData.value.systemId = params.systemId || '';
};

// 檢查系統選項和角色清單是否已載入
const checkSystemOptions = async () => {
  try {
    // 檢查系統選項
    if (!systemStore.hasSystemOptions()) {
      alertStore.show('系統選項資料尚未載入，請先從主頁面進入', 'warning');
      await router.push({ name: 'IAMNC1031S01' });
      return false;
    }

    // 檢查角色清單（S01 初始化時應該已載入）
    // if (!systemStore. || systemStore.allRoles.length === 0) {
    //   alertStore.show('角色清單資料尚未載入，請先從主頁面進入', 'warning');
    //   await router.push({ name: 'IAMNC1031S01' });
    //   return false;
    // }

    return true;
  } catch (error) {
    alertStore.show(`系統選項檢查失敗：${error.message}`, 'danger');
    return false;
  }
};





// 觸發文件選擇對話框
const triggerFileInput = () => {
  if (fileInput.value) {
    fileInput.value.click();
  }
};

// 處理文件選擇
const onFileChange = (event) => {
  const { files } = event.target;
  if (files && files.length > 0) {
    [selectedFile.value] = files;
    selectedFileName.value = files[0].name;

    // 驗證文件類型
    if (!selectedFile.value.name.toLowerCase().endsWith('.csv')) {
      alertStore.show('請選擇 CSV 格式的檔案', 'warning');
      selectedFile.value = null;
      selectedFileName.value = '';
      if (fileInput.value) {
        fileInput.value.value = '';
      }
    }
  } else {
    selectedFile.value = null;
    selectedFileName.value = '';
  }
};



// 確定按鈕 - 送檔案給後端執行匯入
//
// 前端不再自行逐列驗證。原本前後端各有一套規則且對不起來
// （前端只看 3 欄、後端要 4 欄，格式正確的檔案會在前端過關、到後端才失敗），
// 而且驗證需要的角色與功能清單本來就在後端。改為單一來源：後端一次驗完回傳所有問題。
const onConfirm = async () => {
  if (!formData.value.systemId) {
    alertStore.show('請選擇系統', 'warning');
    return;
  }

  if (!selectedFile.value) {
    alertStore.show('請選擇CSV檔', 'warning');
    return;
  }

  uploading.value = true;
  importResult.value = null;

  try {
    const payload = new FormData();
    payload.append('SystemId', formData.value.systemId);
    payload.append('ImportType', formData.value.importType);
    payload.append('FileName', selectedFileName.value);
    payload.append('FileContent', selectedFile.value);
    payload.append('ClientIpAddr', authContext.clientIp || '');

    const response = await iamnc1031.importRolePermissions(payload);
    const data = response?.data ?? {};

    importResult.value = {
      isImported: !!data.isImported,
      message: response?.message ?? '',
      totalRows: data.totalRows ?? 0,
      totalRoles: data.totalRoles ?? 0,
      affectedRows: data.affectedRows ?? 0,
      errors: data.errors ?? []
    };

    if (importResult.value.isImported) {
      alertStore.show(response.message, 'success');
      selectedFile.value = null;
      selectedFileName.value = '';
      if (fileInput.value) {
        fileInput.value.value = '';
      }
    } else {
      alertStore.show(response?.message ?? '匯入未執行', 'danger');
    }
  } catch (error) {
    // 驗證失敗時後端回 400，攔截器會走到這裡；錯誤清單仍在回應內容裡
    const data = error?.response?.data ?? error?.data ?? {};
    const detail = data.data ?? {};

    importResult.value = {
      isImported: false,
      message: data.message ?? error?.message ?? '匯入失敗',
      totalRows: detail.totalRows ?? 0,
      totalRoles: detail.totalRoles ?? 0,
      affectedRows: 0,
      errors: detail.errors ?? []
    };

    alertStore.show(importResult.value.message, 'danger');
  } finally {
    uploading.value = false;
  }
};

const onBack = async () => {
  await router.push({
    name: 'IAMNC1031S01'
  });
};

// 組件掛載時初始化
onMounted(async () => {
  initSystemInfo();
  importResult.value = null;
  selectedFile.value = null;
  selectedFileName.value = '';
  if (fileInput.value) {
    fileInput.value.value = '';
  }

  // 檢查必要資料是否已載入（如果失敗會自動跳轉回 S01）
  const isReady = await checkSystemOptions();
  if (!isReady) {
    return;
  }
});

onActivated(() => {
  importResult.value = null;
  selectedFile.value = null;
  selectedFileName.value = '';
  if (fileInput.value) {
    fileInput.value.value = '';
  }

  // 重新從 query 中讀取 systemId（以防使用者從 S01 更換了系統）
  const params = route.query;
  if (params.systemId && params.systemId !== formData.value.systemId) {
    formData.value.systemId = params.systemId;
  }
});
</script>

<style scoped>
/* 文件選擇按鈕樣式 */
.file-choose-btn {
  flex-shrink: 0;
  font-size: 0.875rem;
  padding: 0.5rem 1rem;
  font-weight: 500;
}

.file-choose-btn:active:not(:disabled) {
  filter: brightness(0.85);
}

.file-name-display {
  font-size: 0.9rem;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  flex: 1;
  padding: 0.5rem 0.75rem;
  border-radius: 4px;
  background-color: #f8f9fa;
  transition: all 0.3s ease;
}

.file-name-display.has-file {
  background-color: #d1e7dd;
  border: 1px solid #badbcc;
}

.file-name-display i {
  vertical-align: middle;
}
</style>
