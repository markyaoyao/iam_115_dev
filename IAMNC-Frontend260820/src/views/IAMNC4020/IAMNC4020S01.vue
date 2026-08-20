<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :col="24">
            <div class="responsive-form form-grid double-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="systemId">系統代號</label>
                <div class="inline-flex-group">
                  <BaseSelect
                    v-model="formData.systemCode"
                    :options="systemCodeList"
                    @update:model-value="resetProcCodeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    :disabled="controlDisabled.selSystemCode"
                  />
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="featureId">作業畫面代碼</label>
                <div class="">
                  <BaseSelect
                    v-model="formData.procCode"
                    :options="procCodeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    :disabled="controlDisabled.selProcCode"
                    @update:model-value="validateField('procCode')"
                    :class="{ 'is-invalid': validationErrors.procCode }"
                  />
                  <div class="invalid-msg" v-if="validateMeg.procCode !== ''">
                    {{ validateMeg.procCode }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
          <!-- <BaseCol :col="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="featureId">作業畫面代碼</label>
                <div class="">
                  <BaseSelect
                    v-model="formData.procCode"
                    :options="procCodeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    :disabled="controlDisabled.selProcCode"
                    @update:model-value="validateField('procCode')"
                    :class="{ 'is-invalid': validationErrors.procCode }"
                  />
                  <div class="invalid-msg" v-if="validateMeg.procCode !== ''">
                    {{ validateMeg.procCode }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol> -->
          <BaseCol :col="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="applyDesc">作業說明</label>
                <div class="d-flex align-items-end flex-column">
                  <BFormTextarea
                    id="description"
                    v-model="formData.procDesc"
                    rows="3"
                    type="text"
                    @blur="validateField('procDesc')"
                    :class="{ 'is-invalid': validationErrors.procDesc }"
                  />
                  <div class="invalid-msg" v-if="validateMeg.procDesc !== ''">
                    {{ validateMeg.procDesc }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="file">說明附件</label>
                <div class="inline-flex-group">
                  <div class="d-flex flex-column">
                    <BFormGroup class="bvn-fix">
                      <BFormFile
                        :model-value="formData.files"
                        placeholder="未選擇任何檔案"
                        accept=".txt,.doc,.docx,.csv,.pdf"
                        no-button
                        @change="handleFilesChange"
                        :class="{ 'is-invalid': validationErrors.files }"
                      />
                    </BFormGroup>
                    <div class="invalid-msg" v-if="validateMeg.files !== ''">
                      {{ validateMeg.files }}
                    </div>
                  </div>
                  <span class="text-danger"> 僅能上傳.txt .doc .docx .csv .pdf文件</span>
                </div>
                <label class="pair-label" for="attachFiles"></label>
                <div>
                  <div class="flex-column" v-if="formData.fileName !== ''">
                    {{ formData.fileName }}
                    <button class="border-0 bg-transparent" @click.prevent="removeFile">
                      <i class="bi bi-trash3 text-danger"></i>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>
    <div class="case_btn_group my-4">
      <BButton
        v-show="allowed('Add')"
        variant="outline-success"
        @click="onInsert"
        :disabled="controlDisabled.cmdIns || buttonLoading.cmdIns"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdIns"></BSpinner>
        新增
      </BButton>
      <BButton
        v-show="allowed('Update')"
        variant="outline-success"
        @click="onUpdate"
        :disabled="controlDisabled.cmdUpdate || buttonLoading.cmdUpdate"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdUpdate"></BSpinner>
        更正
      </BButton>
      <BButton
        v-show="allowed('Delete')"
        variant="outline-success"
        @click="onDelete"
        :disabled="controlDisabled.cmdDel || buttonLoading.cmdDel"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdDel"></BSpinner>
        刪除
      </BButton>
      <BButton
        v-show="allowed('Query')"
        variant="outline-success"
        @click="openModal"
        :disabled="controlDisabled.cmdQry || buttonLoading.cmdQry"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdQry"></BSpinner>
        查詢…
      </BButton>
      <BButton
        v-show="allowed('Clear')"
        variant="outline-success"
        @click="onClear"
        :disabled="controlDisabled.cmdCls || buttonLoading.cmdCls"
      >
        <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdCls"></BSpinner>
        清除
      </BButton>
      <BButton
        v-show="allowed('Back')"
        variant="outline-success"
        @click="$router.back()"
        :disabled="controlDisabled.cmdBack || buttonLoading.cmdBack"
        >回前畫面</BButton
      >
    </div>
  </div>
  <!-- 查詢彈窗 -->
  <BaseQueryModal
    v-model:visible="isModalVisible"
    :title="'作業畫面使用規定說明查詢'"
    :fields="fields"
    :query="query"
    @select="handleSelectQuery"
    :on-field-change="handleSelectChange"
    url="IAMNC4020S02"
  />
  <!-- 刪除確認對話框 -->
  <BModal
    id="deleteConfirmModal"
    ref="deleteConfirmModal"
    title="確認刪除"
    @ok="confirmDelete"
    ok-title="確認"
    cancel-title="取消"
    ok-variant="danger"
  >
    <p>系統代號: {{ formData.systemCode }} - {{ formData.systemName }}</p>
    <p>作業畫面代碼: {{ formData.procCode }} - {{ formData.procName }}</p>
    <p>確定要刪除此筆資料嗎？此動作無法復原。</p>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC4020S01'
});
import { ref, reactive, onMounted, onActivated, onUnmounted } from 'vue';
import { useRouter } from 'vue-router';
import BaseSelect from '@/components/common/Form/BaseSelect.vue';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';
import { authContext } from '@/stores/auth';
import { iamnc4020 } from '../../api/modules/request';
// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { controlDisableMaps } from '@/views/IAMNC4020/composables/controlDisableMaps.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

//查詢彈窗
import BaseQueryModal from '@/components/common/Modal/BaseQueryModal.vue';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';
import { fieldMap } from '../../config/fieldMap.js';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

const router = useRouter();
const alertStore = useAlertStore();
const searchStore = useSearchStore();
const loadingStore = useLoadingStore();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC4020);
// Button權限控制
const { allowed } = usePageButtonPermission();
// 按鈕載入狀態管理 (直接從 controlDisableMaps 提取按鈕名稱)
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC4020
);

// 刪除確認對話框
const deleteConfirmModal = ref(null);

const defaultData = {
  systemCode: 'IAM', // 系統代號
  systemName: '', // 系統代號名稱
  procCode: '', // 作業畫面代碼
  procName: '', // 作業畫面代碼名稱
  procDesc: '', // 作業說明
  files: null, // 說明附件
  fileName: '', // 說明附件檔案名稱
  objectKey: ''
};

const formData = reactive({ ...defaultData });

const systemCodeList = ref([]);
const procCodeList = ref([]);

// 查詢彈窗控制
const dynamicOptions = reactive({
  systemCode: [],
  procCode: []
});

const { fields, isModalVisible, openModal } = useQueryModalConfig(
  fieldMap,
  'IAMNC4020S01',
  dynamicOptions
);

// 取得醫療子系統列表
const getSysCodeList = async () => {
  try {
    controlDisabled.selProcCode = true;
    const res = await iamnc4020.getSysCodeList();
    if (res.result) {
      systemCodeList.value = res.data.map((e) => {
        return { value: e.value, label: `${e.value}-${e.label}` };
      });
      dynamicOptions.systemCode = systemCodeList.value;
      controlDisabled.selProcCode = false;
    }
  } catch (error) {
    console.log('取得醫療子系統列表發生問題：', error);
  }
};

// 取得作業畫面代碼列表
const getProcCodeList = async (sysCode) => {
  try {
    const payload = {
      systemCode: sysCode
    };
    const res = await iamnc4020.getProcCodeList(payload);
    if (res.result) {
      procCodeList.value = res.data.map((e) => {
        return { value: e.value, label: `${e.value}-${e.label}` };
      });
      dynamicOptions.procCode = procCodeList.value;
    }
  } catch (error) {
    console.log('取得作業畫面代碼列表發生問題：', error);
  }
};
// 重新取得作業畫面代碼選單 By SystemCode change
const resetProcCodeList = (value) => {
  formData.procCode = '';
  getProcCodeList(value);
};
// BaseQueryModal 系統代號 DDL 聯動 作業畫面代碼 DDL
const handleSelectChange = (fieldKey, newValue, field, form) => {
  if (fieldKey === 'systemCode') {
    getProcCodeList(newValue);
  }
};

// --- 檔案上傳與檢核相關 ---
const fileRules = reactive({
  accept: [
    'text/plain',
    'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
    'application/msword',
    'text/csv',
    'application/pdf'
  ],
  maxSize: 20
});

const handleFilesChange = (file) => {
  let inputFile = file.target.files.length > 0 ? file.target.files[0] : null;
  if (inputFile !== null) {
    // 檢核是否已經有檔案，目前只能上傳一個附件
    if (formData.files !== null || formData.objectKey !== '') {
      validationErrors.files = true;
      file.target.value = '';
      validateMeg.files = '超過可上傳檔案數量！';
      return;
    }
    // 檢查檔案格式及大小
    let maxfileSize = fileRules.maxSize * 1024 * 1024;
    const typeCheck = fileRules.accept.includes(inputFile.type);
    const sizeCheck = inputFile.size <= maxfileSize;

    if (!typeCheck || !sizeCheck) {
      validationErrors.files = true;
      validateMeg.files = '檔案格式或檔案大小不符合！';
      inputFile = null;
    } else {
      validationErrors.files = false;
      validateMeg.files = '';

      formData.files = inputFile;
      formData.fileName = inputFile.name;
      formData.objectKey = '';
      file.target.value = '';
    }
  } else {
    validationErrors.files = false;
    validateMeg.files = '';
  }
};
const removeFile = () => {
  formData.files = null;
  formData.fileName = '';
  formData.objectKey = '';

  validationErrors.files = false;
  validateMeg.files = '';
};
// --- 表單驗證相關 ---
// 表單驗證狀態
const validationErrors = reactive({
  systemCode: false,
  procCode: false,
  procDesc: false,
  files: false
});
const validateMeg = reactive({
  systemCode: '',
  procCode: '',
  procDesc: '',
  files: ''
});
// 驗證函數
const validateField = (fieldName) => {
  switch (fieldName) {
    case 'systemCode':
      validationErrors.systemCode = formData.systemCode === '';
      validateMeg.systemCode = validationErrors.systemCode ? '請選擇系統代號' : '';
      break;
    case 'procCode':
      validationErrors.procCode = formData.procCode === '';
      validateMeg.procCode = validationErrors.procCode ? '請選擇作業畫面代碼' : '';
      break;
    case 'procDesc':
      validationErrors.procDesc =
        formData.procDesc.trim().length > 200 || formData.procDesc.trim().length === 0;
      validateMeg.procDesc =
        validationErrors.procDesc && formData.procDesc.trim().length > 200
          ? '超過字數上限!字數上限200字!'
          : validationErrors.procDesc && formData.procDesc.trim().length === 0
            ? '請輸入作業說明'
            : '';
      break;
    case 'files':
      validationErrors.files = formData.files === null && formData.objectKey === '';
      validateMeg.files = validationErrors.files ? '請上傳說明附件' : '';
  }
};
const validateAll = () => {
  validateField('systemCode');
  validateField('procDesc');
  validateField('procCode');
  validateField('files');
  return !validationErrors.systemCode && !validationErrors.procCode && !validationErrors.procDesc && !validationErrors.files;
};
// 清除驗證錯誤
const clearValidationErrors = () => {
  validationErrors.systemCode = false;
  validationErrors.procDesc = false;
  validationErrors.procCode = false;
  validationErrors.files = false;

  validateMeg.systemCode = '';
  validateMeg.procDesc = '';
  validateMeg.procCode = '';
  validateMeg.files = '';
};

// --- 表單驗證相關 ---

// ====== 編碼處理工具函數 ======

/**
 * 修復 UTF-8 亂碼（Latin-1 誤判問題）
 * 例如：æ°å¢è§è² → 新增角色
 */
const fixUTF8Encoding = corruptedText => {
  if (!corruptedText) {
    return '';
  }
  
  // 檢查是否包含亂碼特徵字元
  const hasCorruption = /[æåèç°¢]/.test(corruptedText);
  if (!hasCorruption) {
    return corruptedText;
  }
  
  try {
    // 將字串轉為 Latin-1 位元組陣列
    const latin1Bytes = new Uint8Array(
      [...corruptedText].map(char => char.charCodeAt(0) & 0xFF)
    );
    
    // 使用 UTF-8 解碼器重新解碼
    const decoder = new TextDecoder('utf-8');
    return decoder.decode(latin1Bytes);
  } catch {
    return corruptedText;
  }
};

/**
 * 清理 Unicode 跳脫字元並修復編碼
 * 例如：æ\u009c¬æ©\u009fbuild image.txt → 本機build image.txt
 */
const cleanAndFixEncoding = text => {
  if (!text) {
    return '';
  }
  
  try {
    // 1. 先處理 Unicode 跳脫序列（\uXXXX）
    let cleaned = text.replace(/\\u([0-9a-fA-F]{4})/g, (match, hex) => {
      return String.fromCharCode(parseInt(hex, 16));
    });
    
    // 2. 再修復 UTF-8 亂碼
    cleaned = fixUTF8Encoding(cleaned);
    
    return cleaned;
  } catch {
    return text;
  }
};

/**
 * 智能解碼檔案名稱（查詢回填時處理）
 * 處理 URL 編碼、UTF-8 亂碼、Unicode 跳脫序列等情況
 */
const decodeFileName = fileName => {
  if (!fileName) {
    return '';
  }
  
  try {
    // 1. 檢查是否包含 Unicode 跳脫序列
    if (fileName.includes('\\u')) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC4020S01] 偵測到 Unicode 跳脫序列:', fileName);
      return cleanAndFixEncoding(fileName);
    }
    
    // 2. 檢查是否為 URL 編碼（包含 %）
    if (fileName.includes('%')) {
      return decodeURIComponent(fileName);
    }
    
    // 3. 檢查是否為 UTF-8 亂碼
    if (/[æåèç°¢]/.test(fileName)) {
      return fixUTF8Encoding(fileName);
    }
    
    // 4. 正常情況，直接返回
    return fileName;
  } catch {
    return fileName;
  }
};

/**
 * 安全編碼檔案名稱（上傳前處理）
 * 將中文和特殊字元轉換為 URL 編碼格式
 */
const encodeFileName = fileName => {
  if (!fileName) {
    return '';
  }
  
  try {
    return encodeURIComponent(fileName);
  } catch {
    return fileName;
  }
};

// ====== 編碼處理工具函數結束 ======

// -------- 查詢回填 --------
const handleSelectQuery = async (raw) => {
  if (!raw) {
    return; // 靜默返回
  }

  // eslint-disable-next-line no-console
  console.log('[IAMNC4020S01] handleSelectQuery 收到資料:', raw);

  let payload = null;

  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
    queryStatus.value = 'HasData';
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] 來源: S02 列表頁', payload);
  }
  // --- 2. BaseQueryModal 回來 ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] 來源: QueryModal', payload);
  }
  // --- 3. 直接傳入單筆資料（兼容性處理）---
  else if (raw.procCode) {
    payload = raw;
    queryStatus.value = 'HasDatum';
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] 來源: 直接資料', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.warn('[IAMNC4020S01] 無法解析資料結構:', raw);
    return; // 沒有可用資料，靜默返回
  }
  try {
    loadingStore.show();
    // 先清空，避免舊資料殘留（重點：防止 form data 汙染）
    Object.assign(formData, { ...defaultData });

    formData.systemCode = payload.systemCode;
    formData.systemName = payload.systemName;
    formData.procCode = payload.procCode;
    formData.procName = payload.procName;
    formData.procDesc = payload.procDesc;
    formData.files = null;
    
    // ✅ 修正：解碼檔案名稱
    const originalFileName = payload.fileName || '';
    const decodedFileName = decodeFileName(originalFileName);
    
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] 查詢回填 - 原始檔名:', originalFileName);
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] 查詢回填 - 解碼後:', decodedFileName);
    
    formData.fileName = decodedFileName;
    formData.objectKey = payload.objectKey;
  } catch {
    alertStore.show('查詢回填發生錯誤', 'danger');
  } finally {
    loadingStore.hide();
  }
};

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage) => {
  if (!response) {
    return defaultMessage;
  }

  // 優先處理 Error 陣列（後端驗證錯誤）
  // 檢查直接在 response 中的 Error 屬性
  if (response.Error) {
    if (Array.isArray(response.Error)) {
      return response.Error.length > 0 ? response.Error.join(', ') : defaultMessage;
    } else if (typeof response.Error === 'string') {
      return response.Error;
    }
  }

  // 處理 data.Error 的情況（嵌套在 data 中）
  if (response.data && response.data.Error) {
    if (Array.isArray(response.data.Error)) {
      return response.data.Error.length > 0 ? response.data.Error.join(', ') : defaultMessage;
    } else if (typeof response.data.Error === 'string') {
      return response.data.Error;
    }
  }

  // 處理 response.message
  if (response.message) {
    return response.message;
  }

  // 處理 data.Message 的情況
  if (response.data && response.data.Message) {
    if (Array.isArray(response.data.Message)) {
      return response.data.Message.length > 0 ? response.data.Message.join(', ') : defaultMessage;
    } else if (typeof response.data.Message === 'string') {
      return response.data.Message;
    }
  }

  return defaultMessage;
};

// 新增
const onInsert = () => {
  if (!validateAll()) {
    return;
  }
  return executeWithLoading('cmdIns', async () => {
    try {
      const payload = new FormData();
      payload.append('systemCode', formData.systemCode);
      payload.append('procCode', formData.procCode);
      payload.append('procDesc', formData.procDesc);
      payload.append('loginUserId', authContext.userId);
      const encodedFileName = encodeFileName(formData.fileName);
      payload.append('fileName', encodedFileName);
      payload.append('files', formData.files);

      const res = await iamnc4020.insertPprocDesc(payload);
      if (res.result) {
        queryStatus.value = 'successAdd';
        formData.objectKey = res.data?.objectKey ?? '';
        alertStore.show('新增作業畫面使用規定說明成功!', 'success');
      } else {
        const errorMessage = getErrorMessage(res, '新增失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        alertStore.show(getErrorMessage(error.response.data, '新增過程中發生錯誤'), 'danger');
      } else {
        alertStore.show(error.message || '新增過程中發生錯誤', 'danger');
      }
    }
  });
};

// 更正
const onUpdate = () =>
  executeWithLoading('cmdUpdate', async () => {
    try {
      const payload = new FormData();
      payload.append('systemCode', formData.systemCode);
      payload.append('procCode', formData.procCode);
      payload.append('procDesc', formData.procDesc);
      payload.append('loginUserId', authContext.userId);
      payload.append('objectKey', formData.objectKey);
      const encodedFileName = encodeFileName(formData.fileName);
      payload.append('fileName', encodedFileName);
      if (formData.files !== null) {
        payload.append('files', formData.files);
      }

      const res = await iamnc4020.updatePprocDesc(payload);
      if (res.result) {
        alertStore.show('更正成功', 'success');
        // Object.assign(formData, defaultData);
        queryStatus.value = 'Init';
        clearValidationErrors();
      } else {
        const errorMessage = getErrorMessage(res, '更正失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        alertStore.show(getErrorMessage(error.response.data, '更正過程中發生錯誤'), 'danger');
      } else {
        alertStore.show(error.message || '更正過程中發生錯誤', 'danger');
      }
    }
  });
// 查詢-作業畫面使用規定說明
const query = async queryParams => {
  const params = {
    systemCode: queryParams.systemCode,
    procCode: queryParams.procCode,
    pageIndex: 1,
    pageSize: 10
  };

  const res = await iamnc4020.getProcDescList(params);

  return {
    data: res.data.items,
    params,
    totalCount: res.data.length !== 0 ? res.data.totalCount : 0
  };
};
// 刪除
const onDelete = () => {
  // 刪除前的資料驗證
  if (!formData.procCode) {
    alertStore.show('請先查詢要刪除的作業畫面使用規定說明設定', 'warning');
    return;
  }

  // 打開確認刪除對話框
  deleteConfirmModal.value.show();
};
const confirmDelete = () =>
  executeWithLoading('cmdDel', async () => {
    const delPayload = {
      systemCode: formData.systemCode,
      procCode: formData.procCode
    };
    try {
      const res = await iamnc4020.deleteProcdesc(delPayload);
      if (res.result) {
        alertStore.show('刪除成功', 'success');
        Object.assign(formData, defaultData);
        queryStatus.value = 'Init';
        clearValidationErrors();
      } else {
        const errorMessage = getErrorMessage(res, '刪除失敗');
        alertStore.show(errorMessage, 'danger');
      }
    } catch (error) {
      if (error.response && error.response.data) {
        alertStore.show(getErrorMessage(error.response.data, '刪除過程中發生錯誤'), 'danger');
      } else {
        alertStore.show(error.message || '刪除過程中發生錯誤', 'danger');
      }
    }
  });
// 清除
const onClear = () => {
  executeWithLoading(
    'cmdCls',
    () => {
      Object.assign(formData, defaultData);
      queryStatus.value = 'Init';

      clearValidationErrors(); // 清除驗證錯誤
      alertStore.show('表單已清除', 'success');
    },
    50
  ); // 較短的最小延遲時間
};

// --- 生命週期 ---
/**
 * 設置 modal callback
 * QueryModal 回填（不跳頁）
 */
const setupModalCallback = () => {
  const owner = 'IAMNC4020S01';
  searchStore.registerModalCallback(data => {
    handleSelectQuery(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};
const consumeListEvent = () => {
  const event = searchStore.consumePendingEvent();
  if (event) {
    handleSelectQuery(event);
  }
};

onMounted(() => {
  init();
  setupModalCallback();
});

const init = async () => {
  loadingStore.show();
  try {
    await Promise.all([getSysCodeList(), getProcCodeList(formData.systemCode)]);
  } catch {
    alertStore.show('初始化發生問題', 'danger');
  } finally {
    loadingStore.hide();
  }
};

onUnmounted(() => {
  // 清理工作
});
/**
 * 組件被激活時（keep-alive 恢復）
 * - 處理從 S02 列表頁面帶回的資料（使用 pendingEvent）
 * - 重新註冊 modalCallback
 */
onActivated(() => {
  // eslint-disable-next-line no-console
  console.log('[IAMNC4020S01] onActivated - 組件被激活');
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  setupModalCallback();

  // 檢查是否有 pendingEvent（從 S02 回來）
  const hasPendingEvent = searchStore.hasPendingEvent();
  // eslint-disable-next-line no-console
  console.log('[IAMNC4020S01] onActivated - hasPendingEvent:', hasPendingEvent);

  if (hasPendingEvent) {
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] onActivated - 從 S02 回來，消費 pendingEvent');
    consumeListEvent();
    return; // 處理完 pendingEvent 直接返回
  }

  // 檢查快取是否被清除，需要重新初始化
  const hasCache = systemCodeList.value.length > 0;
  if (!hasCache && queryStatus.value === 'Init') {
    // eslint-disable-next-line no-console
    console.log('[IAMNC4020S01] onActivated - 快取被清除，重新初始化');
    init();
  }
});
</script>

<style lang="scss" scoped>
/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}

.bvn-fix :deep(input[type='file'].form-control) {
  display: block !important;
  width: 100% !important;
  min-height: calc(1.5em + 0.75rem + 2px) !important;
  padding: 0.375rem 0.75rem !important;
  // border: 1px solid var(--bs-border-color) !important;
  border: 1px solid #ddd !important;
  background-color: var(--bs-body-bg) !important;
  box-sizing: border-box !important;

  position: relative !important;
  clip: auto !important;
  clip-path: none !important;
  opacity: 1 !important;
  overflow: visible !important;
}
.invalid-msg {
  width: 100%;
  margin-top: 0.25rem;
  font-size: 0.875rem;
  color: #dc3545;
}
</style>
