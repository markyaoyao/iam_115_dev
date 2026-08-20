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
import { ref, onMounted, onActivated, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAlertStore } from '@/stores/alertStore';
import { useSystemStore } from '@/stores/systemStore';
import { authContext } from '@/stores/auth';
import { iamnc1031 } from '@/api/modules/request';
import { BButton } from 'bootstrap-vue-next';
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
const roleList = ref([]); // 全角色清單
const functionList = ref([]); // 全功能清單

// 快速查詢用 Map（效能優化：將 O(n) 查詢降為 O(1)）
const roleMap = ref(new Map());
const functionMap = ref(new Map());

const formData = ref({
  systemId: ''
});

// 解析錯誤訊息字串陣列
// 輸入格式：["第1筆角色代碼錯誤", "第1筆功能代碼為必要欄位", ...]
// 輸出格式：[{ rowNumber: 1, message: "角色代碼錯誤" }, { rowNumber: 1, message: "功能代碼為必要欄位" }, ...]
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

// 載入參考資料（功能清單，用於前端驗證）
// 類似 VB 的 getImportViewState()
const loadReferenceData = async () => {
  try {
    if (!formData.value.systemId) {
      return;
    }

    uploading.value = true;

    // // 1. 從 systemStore 讀取預設角色清單（S01 初始化時已載入）
    if (systemStore.defaultRoles && systemStore.defaultRoles.length > 0) {
      roleList.value = systemStore.defaultRoles;
    } else {
      // 如果 store 沒有角色清單，提示使用者從主頁面進入
      alertStore.show('預設角色清單尚未載入，請先從主頁面進入', 'warning');
      await router.push({ name: 'IAMNC1031S01' });
      return;
    }

    // 2. 載入全功能清單
    // 檢查 systemStore 是否已有此系統的功能清單
    if (
      systemStore.allFunctions &&
      systemStore.allFunctions.length > 0 &&
      systemStore.currentSystemId === formData.value.systemId
    ) {
      // 從 systemStore 讀取快取資料（避免重複 API 呼叫）
      functionList.value = systemStore.allFunctions;
    } else {
      // 呼叫 getImportInitData API 取得全功能清單
      const response = await iamnc1031.getImportInitData({
        systemId: formData.value.systemId
      });

      if (response && response.result !== false) {
        let functionsArray = [];

        // 處理 API 回應格式
        if (Array.isArray(response.data)) {
          // data 直接是陣列
          functionsArray = response.data;
        } else {
          // 格式不符
          alertStore.show('API 回應格式錯誤', 'danger');
          return;
        }

        // 處理功能清單（全功能，包含 TARGET_USER_MARK）
        if (functionsArray.length > 0) {
          functionList.value = functionsArray.map((item) => ({
            value: item.functionId || item.id, // 功能代碼
            label: item.functionName || item.name, // 功能名稱
            targetUserMark: item.targetUserMark || '' // 使用對象標記 (H/B/空白)
          }));

          // 存入 systemStore（供下次使用）
          systemStore.setAllFunctions(functionList.value);
          systemStore.currentSystemId = formData.value.systemId;
        } else {
          alertStore.show('功能清單為空，請確認系統是否有功能資料', 'warning');
          return;
        }
      } else {
        // API 回應失敗
        const errorMsg = response?.message || '載入功能清單失敗';
        alertStore.show(errorMsg, 'danger');
        return;
      }
    }

    // 3. 檢查是否成功載入所有必要資料
    if (roleList.value.length > 0 && functionList.value.length > 0) {
      // 建立快速查詢 Map（效能優化）
      roleMap.value = new Map(roleList.value.map((r) => [r.value, r]));
      functionMap.value = new Map(functionList.value.map((f) => [f.value, f]));
      console.log(functionList.value);
      alertStore.show(
        `已載入 ${roleList.value.length} 個角色及 ${functionList.value.length} 個功能供驗證使用`,
        'success'
      );
    }
  } catch (error) {
    alertStore.show(`載入參考資料失敗：${error.message}`, 'danger');
  } finally {
    uploading.value = false;
  }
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

// 前端驗證 CSV 資料（類似 VB 的 cmdOKS02_Click 邏輯）
const validateCsvData = async (csvText) => {
  const lines = csvText.split('\n').filter((line) => line.trim());

  if (lines.length === 0) {
    return { valid: false, error: 'CSV 檔案無資料' };
  }

  // 檢查標題行
  const header = lines[0].split(',');
  if (header.length < 3) {
    return { valid: false, error: 'CSV檔格式錯誤,格式應為系統,角色代號,程式功能代號' };
  }

  // 驗證資料行
  const validatedData = [];
  const roleStatusMap = new Map(); // 用於檢查同一角色的 H/B 衝突

  for (let i = 1; i < lines.length; i++) {
    const rowNumber = i;
    const cells = lines[i].split(',').map((cell) => cell.trim());

    if (cells.length < 3) {
      return { valid: false, error: `第${rowNumber}筆欄位數不足` };
    }

    const [systemId, roleId, functionId] = cells;

    // 驗證系統
    if (!systemId) {
      return { valid: false, error: `第${rowNumber}筆系統為必要條件` };
    }
    if (systemId !== formData.value.systemId) {
      return { valid: false, error: `第${rowNumber}筆系統錯誤` };
    }

    // 驗證角色代號（使用 Map 快速查詢，O(1) 時間複雜度）
    if (!roleId) {
      return { valid: false, error: `第${rowNumber}筆角色代號為必要條件` };
    }
    const role = roleMap.value.get(roleId);
    if (!role) {
      return { valid: false, error: `第${rowNumber}筆角色代號錯誤` };
    }

    // 驗證程式功能代號（使用 Map 快速查詢，O(1) 時間複雜度）
    if (!functionId) {
      return { valid: false, error: `第${rowNumber}筆程式功能代號為必要條件` };
    }
    const func = functionMap.value.get(functionId);
    if (!func) {
      return { valid: false, error: `第${rowNumber}筆程式功能代號錯誤` };
    }

    // 檢查權限限制（分區人員不可設定 H 標記的功能）
    console.log(authContext.loginBranchCode);
    const targetUserMark = func.targetUserMark || '';
    if (targetUserMark === 'H' && authContext.loginBranchCode !== '0') {
      return {
        valid: false,
        error: `第${rowNumber}筆已有程式功能設定為本局人員使用，禁止分區人員設定，請查明後再處理。`
      };
    }

    // 檢查同一角色不可同時選取 H 和 B
    const roleKey = roleId;
    if (!roleStatusMap.has(roleKey)) {
      roleStatusMap.set(roleKey, new Set());
    }
    const statusSet = roleStatusMap.get(roleKey);

    if (targetUserMark === 'H') {
      if (statusSet.has('B')) {
        return {
          valid: false,
          error: `第${rowNumber}筆同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能`
        };
      }
      statusSet.add('H');
    } else if (targetUserMark === 'B') {
      if (statusSet.has('H')) {
        return {
          valid: false,
          error: `第${rowNumber}筆同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能`
        };
      }
      statusSet.add('B');
    }

    validatedData.push({
      systemId,
      roleId,
      functionId
    });
  }

  return { valid: true, data: validatedData };
};

// 確定按鈕 - 執行驗證 + 上傳
const onConfirm = async () => {
  if (!selectedFile.value) {
    alertStore.show('請選擇CSV檔', 'warning');
    return;
  }

  if (!formData.value.systemId) {
    alertStore.show('請選擇系統', 'warning');
    return;
  }

  // 確保參考資料已載入
  if (roleList.value.length === 0 || functionList.value.length === 0) {
    alertStore.show('參考資料尚未載入，請稍後再試', 'warning');
    await loadReferenceData();
    return;
  }

  uploading.value = true;
  importResult.value = null;

  try {
    // 1. 讀取 CSV 檔案內容
    const csvText = await readFileAsText(selectedFile.value);

    // 2. 前端驗證（類似 VB 的逐行驗證邏輯）
    const validation = await validateCsvData(csvText);

    if (!validation.valid) {
      // 驗證失敗，顯示錯誤訊息
      alertStore.show(validation.error, 'danger');
      importResult.value = {
        success: false,
        message: validation.error,
        totalRecords: 0,
        successRecords: 0,
        failedRecords: 1,
        errors: [{ rowNumber: null, message: validation.error }]
      };
      return;
    }

    // 3. 驗證通過，上傳到後端執行匯入
    const payload = new FormData();
    payload.append('SystemId', formData.value.systemId);
    payload.append('FileName', selectedFileName.value);
    payload.append('FileContent', selectedFile.value);
    payload.append('ClientIpAddr', authContext.clientIp || '');

    const response = await iamnc1031.importRoleFunctionCsv(payload);

    // 根據後端 ApiResponseVM<CsvImportResultDto> 結構處理回應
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
    name: 'IAMNC1031S01'
  });
};

// 監聽系統選擇變更，自動載入參考資料（類似 VB 的 cboApListS02_SelectedIndexChanged）
watch(
  () => formData.value.systemId,
  async (newSystemId) => {
    if (newSystemId) {
      await loadReferenceData();
    }
  }
);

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

  // 初始載入參考資料
  if (formData.value.systemId) {
    await loadReferenceData();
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
