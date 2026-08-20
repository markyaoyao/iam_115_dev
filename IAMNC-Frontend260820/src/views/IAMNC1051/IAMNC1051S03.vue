<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow>
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 分區別 </label>
                <div class="d-flex gap-3 align-items-center">
                  <BaseSelect
                    id="cboBranchCode"
                    v-model="formData.branchCode"
                    :options="systemStore.allBranchCodeOptions"
                    :disabled="true"
                    @blur="validateField('branchCode')"
                  />
                </div>
              </div>
            </div>
          </BaseCol> -->
          <!-- 檔案上傳 -->
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 使用者資料檔案 </label>
                <div class="d-flex gap-3 align-items-center">
                  <!-- 隱藏的文件輸入框 -->
                  <input
                    ref="fileUserDataInput"
                    type="file"
                    accept=".csv"
                    style="display: none"
                    @change="onUserDataFileChange"
                  />
                  <!-- Choose File 按鈕 -->
                  <BButton
                    variant="outline-secondary"
                    class="file-choose-btn"
                    :disabled="uploading"
                    @click="triggerDataFileInput"
                  >
                    <i class="bi bi-folder2-open me-1" />
                    選擇檔案
                  </BButton>
                  <!-- 檔案名稱顯示 -->
                  <div class="file-name-display" :class="{ 'has-file': selectedUserDataFileName }">
                    <span v-if="selectedUserDataFileName">
                      <i class="bi bi-file-earmark-text text-success me-1" />
                      <strong>{{ selectedUserDataFileName }}</strong>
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
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required"> 使用者應用系統檔案 </label>
                <div class="d-flex gap-3 align-items-center">
                  <!-- 隱藏的文件輸入框 -->
                  <input
                    ref="fileUserAppInput"
                    type="file"
                    accept=".csv"
                    style="display: none"
                    @change="onUserAppFileChange"
                  />
                  <!-- Choose File 按鈕 -->
                  <BButton
                    variant="outline-secondary"
                    class="file-choose-btn"
                    :disabled="uploading"
                    @click="triggerAppFileInput"
                  >
                    <i class="bi bi-folder2-open me-1" />
                    選擇檔案
                  </BButton>
                  <!-- 檔案名稱顯示 -->
                  <div class="file-name-display" :class="{ 'has-file': selectedUserAppFileName }">
                    <span v-if="selectedUserAppFileName">
                      <i class="bi bi-file-earmark-text text-success me-1" />
                      <strong>{{ selectedUserAppFileName }}</strong>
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
    <div v-if="importResult">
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
 * IAMNC1051S02 - 使用者資料 CSV 匯入頁面
 *
 * 實現邏輯：
 * 1. 選擇 CSV 檔案
 * 2. 點擊「確定」時：
 *    - 前端讀取 CSV 內容
 *    - 基本格式驗證
 *    - 送到後端執行匯入
 *
 * CSV 格式應包含：
 * - 分區別, 使用者代號, 使用者名稱, 身分別, 密碼, 組織單位, 主管代號, 員工編號, 描述, 生效起日, 生效迄日, 是否白名單, 白名單起日, 白名單迄日
 */
import { ref, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAlertStore } from '@/stores/alertStore';
import { authContext } from '@/stores/auth';
import { iamnc1050 } from '@/api/modules/request';
import { BButton } from 'bootstrap-vue-next';
import { useSystemStore } from '@/stores/systemStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

const router = useRouter();
const route = useRoute();

const alertStore = useAlertStore();
const systemStore = useSystemStore();
// Button權限控制
const { allowed } = usePageButtonPermission();

// 狀態管理
const uploading = ref(false);
const importResult = ref(null);
const selectedUserDataFile = ref(null);
const selectedUserAppFile = ref(null);
const selectedUserDataFileName = ref('');
const selectedUserAppFileName = ref('');
const fileUserDataInput = ref(null);
const fileUserAppInput = ref(null);

// 解析錯誤訊息字串陣列
// 輸入格式：["第1筆使用者代號錯誤", "第1筆使用者名稱為必要欄位", ...]
// 輸出格式：[{ rowNumber: 1, message: "使用者代號錯誤" }, { rowNumber: 1, message: "使用者名稱為必要欄位" }, ...]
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

// 讀取檔案內容為文字
const readFileAsText = (file) => {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = (e) => resolve(e.target.result);
    reader.onerror = (e) => reject(e);
    reader.readAsText(file, 'UTF-8');
  });
};

// 觸發文件選擇對話框
const triggerDataFileInput = () => {
  if (fileUserDataInput.value) {
    fileUserDataInput.value.click();
  }
};

const triggerAppFileInput = () => {
  if (fileUserAppInput.value) {
    fileUserAppInput.value.click();
  }
};

// 處理文件選擇
const onUserDataFileChange = (event) => {
  const { files } = event.target;
  if (files && files.length > 0) {
    selectedUserDataFile.value = files[0];
    selectedUserDataFileName.value = files[0].name;

    // 驗證文件類型
    if (!selectedUserDataFile.value.name.toLowerCase().endsWith('.csv')) {
      alertStore.show('匯入檔案副檔名不是csv，更正後再重新執行匯入處理', 'warning');
      selectedUserDataFile.value = null;
      selectedUserDataFileName.value = '';
      if (fileUserDataInput.value) {
        fileUserDataInput.value.value = '';
      }
    }
  } else {
    selectedUserDataFile.value = null;
    selectedUserDataFileName.value = '';
  }
};

const onUserAppFileChange = (event) => {
  const { files } = event.target;
  if (files && files.length > 0) {
    selectedUserAppFile.value = files[0];
    selectedUserAppFileName.value = files[0].name;

    // 驗證文件類型
    if (!selectedUserAppFile.value.name.toLowerCase().endsWith('.csv')) {
      alertStore.show('匯入檔案副檔名不是csv，更正後再重新執行匯入處理', 'warning');
      selectedUserAppFile.value = null;
      selectedUserAppFileName.value = '';
      if (fileUserAppInput.value) {
        fileUserAppInput.value.value = '';
      }
    }
  } else {
    selectedUserAppFile.value = null;
    selectedUserAppFileName.value = '';
  }
};

// 前端驗證 CSV 資料
const validateCsvData = async (csvText) => {
  const lines = csvText.split('\n').filter((line) => line.trim());

  if (lines.length === 0) {
    return { valid: false, error: 'CSV 檔案無資料' };
  }

  // 檢查標題行
  const header = lines[0].split(',');
  if (header.length < 5) {
    return {
      valid: false,
      error:
        'CSV檔格式錯誤，格式應為分區別，使用者代號，使用者名稱，使用者身分別，隸屬組織，主管代號，使用者說明'
    };
  }

  // 簡單驗證資料行數量
  // for (let i = 1; i < lines.length; i++) {
  //   const rowNumber = i;
  //   const cells = lines[i].split(',').map((cell) => cell.trim());

  //   if (cells.length < 5) {
  //     return { valid: false, error: `第${rowNumber}筆欄位數不足` };
  //   }

  //   const [branchCode, userId, userName, userKind, password] = cells;

  //   // 基本必填欄位檢查
  //   if (!branchCode) {
  //     return { valid: false, error: `第${rowNumber}筆分區別為必要條件` };
  //   }
  //   if (!userId) {
  //     return { valid: false, error: `第${rowNumber}筆使用者代號為必要條件` };
  //   }
  //   if (!userName) {
  //     return { valid: false, error: `第${rowNumber}筆使用者名稱為必要條件` };
  //   }
  //   if (!userKind) {
  //     return { valid: false, error: `第${rowNumber}筆身分別為必要條件` };
  //   }
  //   if (!password) {
  //     return { valid: false, error: `第${rowNumber}筆密碼為必要條件` };
  //   }
  // }

  return { valid: true };
};

const handleUserDataUpload = async () => {
  console.log('========================================');
  console.log('📤 [handleUserDataUpload] 開始上傳使用者資料');
  console.log('========================================');

  try {
    // 1. 讀取 CSV 檔案內容
    const csvDataText = await readFileAsText(selectedUserDataFile.value);
    console.log('✅ CSV 檔案已讀取');

    // 2. 前端基本驗證
    const validationData = await validateCsvData(csvDataText);

    if (!validationData.valid) {
      console.error('❌ CSV 驗證失敗:', validationData.error);
      alertStore.show(validationData.error, 'danger');

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: validationData.error,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 1,
        errors: [{ rowNumber: null, message: validationData.error }]
      };
      return;
    }

    console.log('✅ CSV 驗證通過');

    // 3. 驗證通過，上傳到後端執行匯入
    const formDataUpload = new FormData();
    formDataUpload.append('CsvFile', selectedUserDataFile.value);
    formDataUpload.append('UserId', '');

    console.log('📡 發送請求到後端...');
    const response = await iamnc1050.importUsers(formDataUpload);

    console.log('✅ 後端回應:', response);

    if (response && response.result) {
      console.log('✅ 使用者資料匯入成功');

      // 清除選擇的檔案
      selectedUserDataFile.value = null;
      selectedUserDataFileName.value = '';

      if (fileUserDataInput.value) {
        fileUserDataInput.value.value = '';
      }

      // ✅ 設定成功結果
      importResult.value = {
        success: true,
        message: response.message || '使用者資料匯入成功',
        totalRecords: response.data?.totalRecords || 0,
        successRecords: response.data?.successRecords || 0,
        failedRecords: response.data?.failedRecords || 0,
        errors: response.data?.errors || []
      };
    } else {
      console.error('❌ 使用者資料匯入失敗:', response.message);
      alertStore.show(response.message, 'danger');

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: response.message || '使用者資料匯入失敗',
        totalRecords: response.data?.totalRecords || 0,
        successRecords: response.data?.successRecords || 0,
        failedRecords: response.data?.failedRecords || 0,
        errors: response.data?.errors || []
      };
    }
  } catch (error) {
    console.error('❌ 上傳失敗:', error);

    let errorMessage = `上傳失敗：${error.message || '未知錯誤'}`;

    // 如果後端有回應資料，嘗試解析
    if (error.response?.data) {
      const { data } = error.response;
      errorMessage = data.message || errorMessage;

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: data.data?.totalRecords || 0,
        successRecords: data.data?.successRecords || 0,
        failedRecords: data.data?.failedRecords || 0,
        errors: data.data?.errors || []
      };
    } else {
      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 0,
        errors: [{ rowNumber: null, message: errorMessage }]
      };
    }

    alertStore.show(errorMessage, 'danger');
  } finally {
    console.log('========================================');
  }
};

const handleUserAppUpload = async () => {
  console.log('========================================');
  console.log('📤 [handleUserAppUpload] 開始上傳使用者應用系統資料');
  console.log('========================================');

  try {
    // 1. 讀取 CSV 檔案內容
    const csvAppText = await readFileAsText(selectedUserAppFile.value);
    console.log('✅ CSV 檔案已讀取');

    // 2. 前端基本驗證
    const validationApp = await validateCsvData(csvAppText);

    if (!validationApp.valid) {
      console.error('❌ CSV 驗證失敗:', validationApp.error);
      alertStore.show(validationApp.error, 'danger');

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: validationApp.error,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 1,
        errors: [{ rowNumber: null, message: validationApp.error }]
      };
      return;
    }

    console.log('✅ CSV 驗證通過');

    // 3. 驗證通過，上傳到後端執行匯入
    const formDataUpload = new FormData();
    formDataUpload.append('CsvFile', selectedUserAppFile.value);
    formDataUpload.append('UserId', '');

    console.log('📡 發送請求到後端...');
    const response = await iamnc1050.importApps(formDataUpload);

    console.log('✅ 後端回應:', response);

    if (response && response.result) {
      console.log('✅ 使用者應用系統資料匯入成功');

      // 清除選擇的檔案
      selectedUserAppFile.value = null;
      selectedUserAppFileName.value = '';

      if (fileUserAppInput.value) {
        fileUserAppInput.value.value = '';
      }

      // ✅ 設定成功結果
      importResult.value = {
        success: true,
        message: response.message || '使用者應用系統資料匯入成功',
        totalRecords: response.data?.totalRecords || 0,
        successRecords: response.data?.successRecords || 0,
        failedRecords: response.data?.failedRecords || 0,
        errors: response.data?.errors || []
      };
    } else {
      console.error('❌ 使用者應用系統資料匯入失敗:', response.message);
      alertStore.show(response.message, 'danger');

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: response.message || '使用者應用系統資料匯入失敗',
        totalRecords: response.data?.totalRecords || 0,
        successRecords: response.data?.successRecords || 0,
        failedRecords: response.data?.failedRecords || 0,
        errors: response.data?.errors || []
      };
    }
  } catch (error) {
    console.error('❌ 上傳失敗:', error);

    let errorMessage = `上傳失敗：${error.message || '未知錯誤'}`;

    // 如果後端有回應資料，嘗試解析
    if (error.response?.data) {
      const { data } = error.response;
      errorMessage = data.message || errorMessage;

      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: data.data?.totalRecords || 0,
        successRecords: data.data?.successRecords || 0,
        failedRecords: data.data?.failedRecords || 0,
        errors: data.data?.errors || []
      };
    } else {
      // ✅ 設定失敗結果
      importResult.value = {
        success: false,
        message: errorMessage,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 0,
        errors: [{ rowNumber: null, message: errorMessage }]
      };
    }

    alertStore.show(errorMessage, 'danger');
  } finally {
    console.log('========================================');
  }
};

// 確定按鈕處理
const onConfirm = async () => {
  console.log('========================================');
  console.log('📤 [onConfirm] 開始上傳');
  console.log('========================================');

  // 1. 檢查兩個檔案是否都已選擇
  if (!selectedUserDataFile.value) {
    alertStore.show('請選擇使用者資料檔案', 'warning');
    return;
  }

  if (!selectedUserAppFile.value) {
    alertStore.show('請選擇使用者應用系統檔案', 'warning');
    return;
  }

  uploading.value = true;
  importResult.value = null;

  try {
    // 2. ✅ 先上傳使用者資料
    console.log('📋 步驟 1：上傳使用者資料...');
    await handleUserDataUpload();

    // 3. 檢查使用者資料上傳是否成功
    if (!importResult.value || !importResult.value.success) {
      console.error('❌ 使用者資料上傳失敗，停止後續上傳');
      alertStore.show('使用者資料上傳失敗，請修正後重試', 'danger');
      return;
    }

    console.log('✅ 使用者資料上傳成功');

    // 4. ✅ 再上傳使用者應用系統資料
    console.log('📋 步驟 2：上傳使用者應用系統資料...');
    await handleUserAppUpload();

    // 5. 檢查應用系統資料上傳是否成功
    if (!importResult.value || !importResult.value.success) {
      console.error('❌ 使用者應用系統資料上傳失敗');
      alertStore.show('使用者應用系統資料上傳失敗，但使用者資料已成功匯入', 'warning');
      return;
    }

    console.log('✅ 使用者應用系統資料上傳成功');

    // 6. 兩個都成功，顯示成功訊息
    alertStore.show('使用者資料與應用系統資料匯入成功', 'success');

    console.log('========================================');
    console.log('✅ 所有檔案上傳完成');
    console.log('========================================');
  } catch (error) {
    console.error('========================================');
    console.error('❌ [onConfirm] 上傳過程發生錯誤');
    console.error('========================================');
    console.error(error);
    alertStore.show(`上傳失敗：${error.message}`, 'danger');
  } finally {
    uploading.value = false;
  }
};

// 回前畫面
const onBack = async () => {
  try {
    await router.push({
      name: 'IAMNC1051S01',
      query: { fromImport: 'true' }
    });
  } catch {}
};

const formData = ref({
  branchCode: ''
});

// 初始化分區別資訊
const initBranchCode = () => {
  const params = route.query;
  formData.value.branchCode = params.branchCode || '';
};

// 檢查分區別選項是否已載入
const checkBranchCodeOptions = async () => {
  try {
    if (systemStore.hasBranchCodeOptions()) {
      return true;
    }

    // 如果 store 中沒有資料，顯示提示並返回主頁面
    alertStore.show('分區別資料尚未載入，請先從主頁面進入', 'warning');
    await router.push({ name: 'IAMNC1020S01' });
    return false;
  } catch (error) {
    alertStore.show(`分區別資料載入失敗：${error.message}`, 'danger');
    return false;
  }
};
// 組件掛載
onMounted(() => {
  initBranchCode();
  checkBranchCodeOptions();
});
</script>

<style lang="scss" scoped>
/* 文件選擇按鈕樣式 */
.file-choose-btn {
  flex-shrink: 0;
  font-size: 0.875rem;
  padding: 0.5rem 1rem;
  font-weight: 500;

  &:active:not(:disabled) {
    filter: brightness(0.85);
  }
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

  &.has-file {
    background-color: #d1e7dd;
    border: 1px solid #badbcc;
  }

  i {
    vertical-align: middle;
  }
}
</style>
