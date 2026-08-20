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
                <BaseSelect v-model="formData.systemId" :options="systemStore.systemOptions" />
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
        v-show="allowed('Confirm')"
        variant="outline-success"
        :disabled="uploading"
        @click="onConfirm"
      >
        <BSpinner small variant="light" class="me-1" v-if="uploading" />
        {{ uploading ? '上傳中...' : '確定' }}
      </BButton>
      <BButton
        v-show="allowed('Back')"
        variant="outline-success"
        :disabled="uploading"
        @click="onBack"
      >
        回前畫面
      </BButton>
    </div>
    <!-- 匯入結果 -->
    <div v-if="importResult" style="margin: 40px; padding: 2% 0% 0px">
      <h5 class="mb-3">匯入結果</h5>

      <!-- 結果摘要 -->
      <div
        class="alert"
        :class="{
          'alert-success': importResult.success && importResult.failedRecords === 0,
          'alert-warning': importResult.success && importResult.failedRecords > 0,
          'alert-danger': !importResult.success
        }"
      >
        <div class="d-flex justify-content-between align-items-start">
          <div class="flex-grow-1">
            <strong>
              <span v-if="importResult.success && importResult.failedRecords === 0">
                ✓ 匯入成功
              </span>
              <span v-else-if="importResult.success && importResult.failedRecords > 0">
                ⚠ 資料驗證失敗
              </span>
              <span v-else> ✗ 匯入失敗 </span>
            </strong>
            <p class="mb-0 mt-2">
              {{ importResult.message }}
            </p>
          </div>

          <!-- 統計資訊 -->
          <div v-if="importResult.totalRecords > 0" class="text-end ms-3" style="min-width: 120px">
            <div class="mb-1">
              <small class="text-muted">總計：</small>
              <strong>{{ importResult.totalRecords }}</strong> 筆
            </div>
            <div v-if="importResult.successRecords > 0" class="mb-1">
              <small class="text-success">成功：</small>
              <strong class="text-success">{{ importResult.successRecords }}</strong> 筆
            </div>
            <div v-if="importResult.failedRecords > 0">
              <small class="text-danger">失敗：</small>
              <strong class="text-danger">{{ importResult.failedRecords }}</strong> 筆
            </div>
          </div>
        </div>
      </div>

      <!-- 錯誤詳情 -->
      <div v-if="importResult.errors && importResult.errors.length > 0" class="mt-3">
        <div class="d-flex justify-content-between align-items-center mb-2">
          <h6 class="mb-0">錯誤詳情</h6>
          <small class="text-muted">共 {{ importResult.errors.length }} 筆錯誤</small>
        </div>
        <div class="table-responsive">
          <table class="table table-sm table-striped table-hover">
            <thead class="table-light">
              <tr>
                <th style="width: 100px" class="text-center">資料筆數</th>
                <th>錯誤訊息</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(error, index) in importResult.errors" :key="index">
                <td class="text-center">
                  <span v-if="error.rowNumber" class="badge bg-danger"
                    >第 {{ error.rowNumber }} 筆</span
                  >
                  <span v-else class="badge bg-secondary">-</span>
                </td>
                <td class="text-danger">
                  {{ error.message }}
                </td>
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
 * FunctionImport - 程式功能 CSV 匯入頁面 (原 IAMNC1020S05)
 *
 * 後端 API 回應結構 (ApiResponseVM<CsvImportResultDto>):
 * {
 *   success: boolean,        // API 執行是否成功
 *   message: string,          // 回應訊息
 *   data: {
 *     totalRecords: number,   // 總筆數
 *     successRecords: number, // 成功筆數
 *     failedRecords: number,  // 失敗筆數
 *     errors: string[]        // 錯誤訊息字串陣列
 *                             // 格式：["第1筆系統錯誤", "第1筆父程式功能代號為必要條件", ...]
 *   }
 * }
 *
 * 後端邏輯說明：
 * 1. success=false: API 層級錯誤（檔案格式、無資料等）
 * 2. success=true, failedRecords>0: 資料驗證失敗，未執行匯入
 * 3. success=true, failedRecords=0: 匯入成功
 */
import { ref, onMounted, onActivated } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import { authContext } from '@/stores/auth';
import { iamnc1020 } from '@/api/modules/request';
import { BButton } from 'bootstrap-vue-next';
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

const formData = ref({
  systemId: ''
});

/**
 * 重置頁面狀態至初始值
 * 每次進入此頁面時呼叫，確保不會殘留上次操作結果
 */
const resetState = () => {
  uploading.value = false;
  selectedFile.value = null;
  selectedFileName.value = '';
  importResult.value = null;
  if (fileInput.value) {
    fileInput.value.value = '';
  }
};

// 解析錯誤訊息字串陣列
// 輸入格式：["第1筆系統錯誤", "第1筆父程式功能代號為必要條件", ...]
// 輸出格式：[{ rowNumber: 1, message: "系統錯誤" }, { rowNumber: 1, message: "父程式功能代號為必要條件" }, ...]
const parseErrorMessages = (errorStrings) => {
  if (!Array.isArray(errorStrings)) {
    return [];
  }

  return errorStrings.map((errorStr) => {
    // 使用正則表達式解析 "第X筆..." 格式
    const match = errorStr.match(/^第(\d+)筆(.+)$/);

    if (match) {
      return {
        rowNumber: parseInt(match[1], 10),
        message: match[2].trim()
      };
    }

    // 如果格式不符，返回原始訊息
    return {
      rowNumber: null,
      message: errorStr
    };
  });
};

// 初始化系統資訊
const initSystemInfo = () => {
  const params = route.query;
  formData.value.systemId = params.systemId || '';
};

// 檢查系統選項是否已載入
const checkSystemOptions = async () => {
  try {
    if (systemStore.hasSystemOptions()) {
      return true;
    }

    // 如果 store 中沒有資料，顯示提示並返回主頁面
    alertStore.show('系統選項資料尚未載入，請先從主頁面進入', 'warning');
    await router.push({ name: 'IAMNC1020S01' });
    return false;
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
    selectedFile.value = files[0];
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

// 確定按鈕 - 執行上傳
const onConfirm = async () => {
  if (!selectedFile.value) {
    alertStore.show('請選擇要上傳的檔案', 'warning');
    return;
  }

  if (!formData.value.systemId) {
    alertStore.show('請選擇系統', 'warning');
    return;
  }

  uploading.value = true;
  importResult.value = null;

  try {
    const formDataUpload = new FormData();
    // 使用 PascalCase 欄位名稱以符合後端 CsvImportQuery DTO
    formDataUpload.append('CsvFile', selectedFile.value);
    formDataUpload.append('SystemId', formData.value.systemId);
    // 從 authContext 取得登入資訊
    formDataUpload.append('UserId', authContext.userId || '');
    formDataUpload.append('BranchCode', authContext.loginBranchCode || '');
    // clientIpAddr 由後端從 HTTP 請求中取得
    formDataUpload.append('ClientIpAddr', '');

    const response = await iamnc1020.importCsv(formDataUpload);

    // 根據後端 ApiResponseVM<CsvImportResultDto> 結構處理回應
    // 注意：後端 errors 是字串陣列，不是物件陣列
    // 將字串陣列轉換成結構化物件陣列以便顯示
    const parsedErrors = parseErrorMessages(response.data?.errors || []);

    importResult.value = {
      success: response.result,
      message: response.message,
      totalRecords: response.data?.totalRecords || 0,
      successRecords: response.data?.successRecords || 0,
      failedRecords: response.data?.failedRecords || 0,
      errors: parsedErrors // 轉換後的結構化錯誤陣列
    };

    // 根據後端邏輯判斷顯示訊息
    if (response.result) {
      // 即使 success=true，也可能有驗證錯誤（僅驗證失敗，未執行匯入）
      if (importResult.value.failedRecords > 0) {
        alertStore.show(response.message, 'warning');
      } else {
        // 真正的匯入成功
        alertStore.show(response.message, 'success');
        // 清除選擇的檔案
        selectedFile.value = null;
        selectedFileName.value = '';
        if (fileInput.value) {
          fileInput.value.value = '';
        }
      }
    } else {
      // API 層級錯誤（例如：請選擇CSV檔、檔案格式錯誤等）
      alertStore.show(response.message, 'danger');
    }
  } catch (error) {
    // 網路錯誤或其他例外
    let errorMessage = `上傳失敗：${error.message || '未知錯誤'}`;

    // 如果後端有回應資料，嘗試解析
    if (error.response?.data) {
      const { data } = error.response;
      errorMessage = data.message || errorMessage;

      // 解析錯誤訊息
      const parsedErrors = parseErrorMessages(data.data?.errors || []);

      // 設定錯誤結果
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: data.data?.totalRecords || 0,
        successRecords: data.data?.successRecords || 0,
        failedRecords: data.data?.failedRecords || 0,
        errors: parsedErrors
      };
    } else {
      // 純網路錯誤
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 0,
        errors: []
      };
    }

    alertStore.show(errorMessage, 'danger');
  } finally {
    uploading.value = false;
  }
};

// 回前畫面按鈕
const onBack = async () => {
  await router.push({
    name: 'IAMNC1020S01'
  });
};

// 組件掛載時初始化
onMounted(async () => {
  resetState();
  initSystemInfo();
  await checkSystemOptions();
});

// KeepAlive 快取重新啟用時，也重置狀態
onActivated(() => {
  resetState();
  initSystemInfo();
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

/* 錯誤列表樣式 */
.error-list {
  background-color: #fff;
  border: 1px solid #f5c2c7;
  border-radius: 4px;
  max-height: 400px;
  overflow-y: auto;
}

.error-item {
  display: flex;
  padding: 0.75rem 1rem;
  border-bottom: 1px solid #f8d7da;
  transition: background-color 0.2s;
}

.error-item:last-child {
  border-bottom: none;
}

.error-item:hover {
  background-color: #f8d7da;
}

.error-number {
  font-weight: 600;
  color: #dc3545;
  min-width: 40px;
  flex-shrink: 0;
}

.error-message {
  color: #842029;
  line-height: 1.5;
}

/* 匯入說明樣式 */
.import-instructions {
  background-color: #f8f9fa;
  border: 1px solid #dee2e6;
  border-radius: 8px;
  padding: 1rem;
}

.import-instructions ul {
  padding-left: 1.5rem;
}

.import-instructions li {
  margin-bottom: 0.25rem;
}
</style>
