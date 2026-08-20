<!-- eslint-disable no-use-before-define -->
<template>
  <div>
    <div class="fieldset-area">
      <BaseForm id="announcement-form">
        <BaseRow>
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="subject">公告主旨</label>
                <div>
                  <BFormInput
                    id="subject"
                    type="text"
                    class="form-input"
                    v-model="formData.subject"
                    :class="{ 'is-invalid': validationErrors.subject !== '' }"
                    style="width: 450px"
                    @blur="validateField('subject')"
                  />
                  <div v-if="validationErrors.subject !== ''" class="invalid-msg">
                    {{ validationErrors.subject }}
                  </div>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="apId">應用系統</label>
                <div>
                  <BaseSelect
                    v-model="formData.apId"
                    :options="apList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    required
                    class="w-50"
                    @close="validateField('apId')"
                    :class="{ 'is-invalid': validationErrors.apId !== '' }"
                  />
                  <div v-if="validationErrors.apId !== ''" class="invalid-msg">
                    {{ validationErrors.apId }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
          <!-- <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="displayType">呈現方式</label>
                <div>
                  <BaseSelect
                    v-model="formData.displayType"
                    :options="displayTypeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    @close="validateField('displayType')"
                    :class="{ 'is-invalid': validationErrors.displayType !== '' }"
                  />
                  <div v-if="validationErrors.displayType" class="invalid-msg">
                    {{ validationErrors.displayType }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol> -->
          <!-- <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="apId">系統別</label>
                <div>
                  <BaseSelect
                    v-model="formData.apId"
                    :options="apList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    required
                    class="w-50"
                    @close="validateField('apId')"
                    :class="{ 'is-invalid': validationErrors.apId !== '' }"
                  />
                  <div v-if="validationErrors.apId !== ''" class="invalid-msg">
                    {{ validationErrors.apId }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol> -->
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="displayType">呈現方式</label>
                <div>
                  <BaseSelect
                    v-model="formData.displayType"
                    :options="displayTypeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    @close="validateField('displayType')"
                    :class="{ 'is-invalid': validationErrors.displayType !== '' }"
                  />
                  <div v-if="validationErrors.displayType" class="invalid-msg">
                    {{ validationErrors.displayType }}
                  </div>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="applyDateRange">公告日期起迄</label>
                <div>
                  <div class="inline-flex-group" style="width: 60%">
                    <BaseDatePickerStartToEnd
                      date-start-id="validSDate"
                      date-end-id="validEDate"
                      :custom-start-date="formData.validSDate"
                      :custom-end-date="formData.validEDate"
                      :show-picker="true"
                      :emit-a-d="true"
                      @datepicker-start-date="onRangeUpdate('validSDate', $event)"
                      @datepicker-end-date="onRangeUpdate('validEDate', $event)"
                      class="me-2"
                      :class="{
                        'is-invalid': validationErrors.validDateRange !== ''
                      }"
                    ></BaseDatePickerStartToEnd>
                    (YYY/MM/DD)
                  </div>
                  <div v-if="validationErrors.validDateRange !== ''" class="invalid-msg">
                    {{ validationErrors.validDateRange }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="topOrder">置頂序號</label>
                <div class="w-50">
                  <BFormInput
                    id="topOrder"
                    type="text"
                    maxlength="3"
                    class="form-input w-50"
                    v-model="formData.topOrder"
                    @blur="validateField('topOrder')"
                    :class="{
                      'is-invalid': validationErrors.topOrder !== ''
                    }"
                  />
                  <div v-if="validationErrors.topOrder !== ''" class="invalid-msg">
                    {{ validationErrors.topOrder }}
                  </div>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="isTop">置頂 </label>
                <BFormCheckbox v-model="formData.isTop" value="Y" unchecked-value="N">
                </BFormCheckbox>
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label align-middle" for="fileList">公告附件</label>
                <div>
                  <BFormGroup class="bvn-fix w-50">
                    <BFormFile
                      :model-value="attachFileList"
                      placeholder="未選擇任何檔案"
                      multiple
                      no-button
                      @change="handleFilesChange"
                      form="announcement-form"
                      id="fileList"
                      require
                      accept=".txt,.csv,.pdf,.doc,.docx"
                      :class="{
                        'is-invalid': validationErrors.fileList || invalidAttachment.length > 0
                      }"
                    />
                    <div class="mt-2" v-if="attachFileList.length > 0">
                      <div class="flex-column" v-for="(item, index) in attachFileList" :key="index">
                        {{ item.fileName }}
                        <button
                          class="border-0 bg-transparent"
                          @click.prevent="removeFile('valid', index)"
                        >
                          <i class="bi bi-trash3 text-danger"></i>
                        </button>
                      </div>
                      <div
                        class="invalid-msg"
                        v-for="(item, index) in invalidAttachment"
                        :key="index"
                      >
                        <span> {{ item.name }} 檔案格式或檔案大小不符合！</span>
                      </div>
                      <div class="invalid-msg" v-if="validationErrors.fileList !== ''">
                        {{ validationErrors.fileList }}
                      </div>
                    </div>
                  </BFormGroup>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="content">公告內容</label>
                <BaseEditor
                  v-model="formData.content"
                  @blur="validateField('content')"
                ></BaseEditor>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="procURL">作業連結網址</label>
                <div class="inline-flex-group">
                  <BFormInput
                    id="procURL"
                    type="text"
                    class="form-input"
                    v-model="formData.procUrl"
                    :disabled="formData.displayType !== '2' && formData.displayType !== 'X'"
                  />
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="urlButtonName">連結按鍵名稱</label>
                <div class="inline-flex-group">
                  <BFormInput
                    id="urlButtonName"
                    type="text"
                    class="form-input w-50"
                    v-model="formData.urlButtonName"
                    required
                    :disabled="formData.displayType !== '2' && formData.displayType !== 'X'"
                  />
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="limitReadMark">公告閱讀對象限制註記</label>
                <div class="inline-flex-group">
                  <BFormInput
                    id="limitReadMark"
                    type="text"
                    class="form-input w-25 me-2"
                    v-model="formData.limitReadMark"
                    disabled
                  />
                  <span>(空值：全部、U：個別使用者)</span>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="countDown">公告閱讀對象限制註記</label>
                <div class="inline-flex-group">
                  <BFormInput
                    id="countDown"
                    type="text"
                    class="form-input w-25 me-2"
                    v-model="formData.countDown"
                    :disabled="formData.displayType !== '2' && formData.displayType !== 'X'"
                  />
                  <span>(秒)</span>
                </div>
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>
    <div class="d-flex flex-column align-items-center">
      <div class="case_btn_group my-4 w-100">
        <BButton
          v-show="allowed('Add')"
          variant="outline-success"
          :disabled="controlDisabled.cmdIns || buttonLoading.cmdIns"
          @click="onInsert"
        >
          <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdIns"></BSpinner>
          新增
        </BButton>
        <BButton
          v-show="allowed('Update')"
          variant="outline-success"
          :disabled="controlDisabled.cmdUpdate || buttonLoading.cmdUpdate"
          @click="onUpdate"
        >
          <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdUpdate"></BSpinner>
          更正
        </BButton>
        <BButton
          v-show="allowed('Delete')"
          variant="outline-success"
          :disabled="controlDisabled.cmdDel || buttonLoading.cmdDel"
          @click="onDelete"
        >
          <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdDel"></BSpinner>
          刪除
        </BButton>
        <BButton
          v-show="allowed('Clear')"
          variant="outline-success"
          :disabled="controlDisabled.cmdCls || buttonLoading.cmdCls"
          @click="onClear"
        >
          <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdCls"></BSpinner>
          清除
        </BButton>
        <BButton
          v-show="allowed('Copy')"
          variant="outline-success"
          :disabled="controlDisabled.cmdCopy || buttonLoading.cmdCopy"
          @click="onCopy"
        >
          <BSpinner small variant="light" class="me-1" v-if="buttonLoading.cmdCopy"></BSpinner>
          資料複制
        </BButton>
        <BButton
          v-show="allowed('Back')"
          variant="outline-success"
          :disabled="controlDisabled.cmdBack || buttonLoading.cmdBack"
          @click="cmdBack"
        >
          回前畫面
        </BButton>
        <BButton
          v-show="allowed('Query')"
          variant="outline-success"
          :disabled="controlDisabled.cmdQry || buttonLoading.cmdQry"
          @click="onQuery"
        >
          查詢...
        </BButton>
      </div>
      <span class="text-danger">備註：本功能不支援中文檔名</span>
    </div>
  </div>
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
    <p>確認刪除此公告事項？</p>
  </BModal>
</template>

<script setup>
defineOptions({
  name: 'IAMNC4010S03'
});
import { ref, reactive, onMounted, onActivated, watch, onDeactivated } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { authContext } from '@/stores/auth';
import { iamnc4010 } from '../../api/modules/request';
import BaseSelect from '@/components/common/Form/BaseSelect.vue';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';
import BaseEditor from './component/BaseEditor.vue';
import { useAlertStore } from '@/stores/alertStore';

// 按鈕與區塊狀態控制
import { useControlState } from '../../composables/useControlState.js';
import { controlDisableMaps } from '@/views/IAMNC4010/composables/controlDisableMaps.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';
// Loading
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const router = useRouter();
const route = useRoute();

// Button權限控制
const { allowed } = usePageButtonPermission();

// 按鈕狀態控制
const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC4010);

// 按鈕載入狀態管理 (直接從 controlDisableMaps 提取按鈕名稱)
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC4010
);

// 刪除確認對話框 ref
const deleteConfirmModal = ref(null);

const alertStore = useAlertStore();

const init = async () => {
  await Promise.all([getApList()]);
};
// 呈現方式
const displayTypeList = ref([
  { value: '1', label: '1-公告事項' },
  { value: '2', label: '2-POPUP視窗' },
  { value: 'X', label: 'X-綜合' }
]);

// 表單預設值
const defaultData = {
  msgSeq: 0, // seqID
  subject: '', // 公告主旨
  content: '', // 公告內容
  displayType: '1', // 呈現方式
  validSDate: '', // 公告起日
  validEDate: '', // 公告迄日
  isTop: 'N', // 置頂
  topOrder: '', // 置頂排序
  apId: '', // 系統別
  txtUsrId: '', // 更新者帳號
  txtDate: '', // 更新日期
  procUrl: '', // 作業連結網址
  urlButtonName: '', // 連結按鈕名稱
  limitReadMark: '', // 公告閱讀對象限制註記
  closeCountdown: 30, // 關閉視窗倒數秒數
  fileList: [] // 公告附件
};
const formData = reactive({ ...defaultData });

watch(
  () => formData.displayType,
  (val) => {
    if (val === '2' || val === 'X') {
      formData.countDown = 30;
    } else {
      formData.procURL = '';
      formData.urlButtonName = '';
      formData.countDown = 0;
    }
  }
);

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage) => {
  // 優先使用 response.message
  if (response.message) {
    return response.message;
  }

  // 處理 data.Message 的情況
  if (response.data && response.data.Message) {
    if (Array.isArray(response.data.Message)) {
      // 如果 Message 是陣列，取第一個錯誤訊息
      return response.data.Message.length > 0 ? response.data.Message[0] : defaultMessage;
    } else if (typeof response.data.Message === 'string') {
      return response.data.Message;
    }
  }

  return defaultMessage;
};
// --- 表單驗證相關 ---
const validationErrors = reactive({
  subject: '',
  displayType: '',
  apId: '',
  validDateRange: '',
  topOrder: '',
  content: '',
  fileList: ''
});

// 表單欄位驗證
const validateField = (field) => {
  switch (field) {
    case 'subject':
      validationErrors.subject =
        formData.subject.trim() === ''
          ? '公告主旨欄位不可空白'
          : formData.subject.length > 30
            ? '超過字數上限!字數上限30字!'
            : '';
      break;
    case 'displayType':
      validationErrors.displayType = formData.displayType === '' ? '呈現方式欄位不可空白' : '';
      break;
    case 'apId':
      validationErrors.apId = formData.apId === '' ? '系統別欄位不可空白' : '';
      break;
    case 'validDateRange':
      validationErrors.validDateRange =
        formData.validSDate === '' || formData.validEDate === '' ? '公告日期起迄欄位不可空白' : '';
      break;
    case 'topOrder':
      const valid = /^\d{0,3}$/.test(formData.topOrder);
      validationErrors.topOrder =
        valid === false
          ? '請輸入數字格式'
          : formData.topOrder.trim() === ''
            ? '置頂序號欄位不可空白'
            : '';
    case 'content':
      validationErrors.content =
        formData.content.length > 4000 ? '超過字數上限!字數上限4000字!' : '';
      break;
    // case 'fileList':
    //   // validationErrors.fileList = formData.fileList.length === 0 ? '請上傳公告附件' : '';
    //   validationErrors.fileList =
    //     invalidAttachment.value.length === 0 && formData.fileList.length === 0
    //       ? '請上傳公告附件'
    //       : '';
    //   break;
  }
};
// 驗證全部
const validateAll = () => {
  validateField('subject');
  validateField('displayType');
  validateField('apId');
  validateField('validDateRange');
  validateField('topOrder');
  // validateField('fileList');

  // 判斷validationErrors 是否有錯誤訊息
  const existError = Object.values(validationErrors).some((value) => value !== '');
  return !existError;
};
// 重置驗證
const resetValidate = () => {
  Object.keys(validationErrors).forEach((key) => {
    validationErrors[key] = '';
  });
};
// --- 表單驗證相關 ---

// --- DatePicker ---
const onRangeUpdate = (type, value) => {
  formData[type] = value;

  validateField('validDateRange');
};
// --- DatePicker ---

// --- 檔案上傳檢核相關 ---
const inputFileList = ref([]);
const attachFileList = ref([]);
const invalidAttachment = ref([]);
const fileRules = reactive({
  accept: [
    'text/plain',
    'text/csv',
    'application/pdf',
    'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
    'application/msword'
  ],
  maxFiles: 4,
  maxSize: 10
});
const handleFilesChange = (files) => {
  // 重置檢核狀態
  validationErrors.fileList = '';
  invalidAttachment.value.length = 0;

  let tempList = Array.from(Object.values(files.target.files));

  // 檢查檔案數量
  if (tempList.length + attachFileList.value.length > fileRules.maxFiles) {
    validationErrors.fileList = `最多只能上傳 ${fileRules.maxFiles} 個檔案！`;
    tempList.length = 0;
    files.target.value = '';
    return;
  }
  // 檢查檔案格式及大小並加入附件清單
  let maxfileSize = fileRules.maxSize * 1024 * 1024;
  tempList.forEach((el) => {
    const isTypeOk = fileRules.accept.includes(el.type);
    const isSizeOk = el.size <= maxfileSize;
    const isNameCN = /[\u4E00-\u9FFF\u3400-\u4DBF]/.test(el.name);
    if (isTypeOk && isSizeOk && !isNameCN) {
      attachFileList.value.push({
        attSeq: null,
        fileNo: 0,
        fileName: el.name,
        files: el
      });
    } else {
      invalidAttachment.value.push(el);
    }
  });

  files.target.value = '';
};

// 刪除附件檔
const removeFile = (type, id) => {
  if (type === 'valid') {
    attachFileList.value.splice(id, 1);
  }
  if (type === 'invalid') {
    invalidAttachment.value.splice(id, 1);
  }
  // 重置檢核狀態
  if (invalidAttachment.value.length === 0) {
    validationErrors.fileList = '';
  }
};

// --- 檔案上傳檢核相關 ---

// --- 呼叫 API ---
const apList = ref([]);
const getApList = async () => {
  try {
    const res = await iamnc4010.getSystemList();
    if (res.result) {
      apList.value = res.data.map((e) => {
        return { value: e.value, label: `${e.value}.${e.label}` };
      });
    }
  } catch (error) {
    console.log('獲取系統別列表失敗', error);
  }
};

const getBulletinDetail = async (seq) => {
  try {
    const payload = {
      msgseq: seq
    };
    const res = await iamnc4010.getBulletin(payload);
    if (res.result) {
      // 顯示載入狀態
      // alertStore.show('正在載入公告詳細資料... ', 'info');
      Object.keys(res.data).forEach((key) => {
        if (res.data.content === null) {
          formData.content = '';
        }
        formData[key] = res.data[key];
      });
      if (formData.fileList.length > 0) {
        formData.fileList.forEach((item) => {
          attachFileList.value.push({
            attSeq: item.attSeq,
            fileNo: item.fileNo,
            fileName: item.fileName,
            files: item.files
          });
        });
      }
      queryStatus.value = 'HasData';
    }
  } catch (error) {
    console.log('獲取公告資訊失敗:', error);
  }
};

// 新增
const onInsert = () => {
  if (!validateAll()) return;
  executeWithLoading(
    'cmdIns',
    async () => {
      loadingStore.show();
      try {
        const payload = new FormData();

        payload.append('subject', formData.subject);
        payload.append('content', formData.content || '');
        payload.append('displayType', formData.displayType);
        payload.append('validSDate', formData.validSDate);
        payload.append('validEDate', formData.validEDate);
        payload.append('isTop', formData.isTop || 'N');
        payload.append('topOrder', +formData.topOrder);
        payload.append('apId', formData.apId);
        payload.append('txtUsrId', authContext.userId);
        payload.append('procUrl', formData.procUrl || '');
        payload.append('urlButtonName', formData.urlButtonName || '');
        payload.append('limitReadMark', formData.limitReadMark || '');
        payload.append('closeCountdown', formData.closeCountdown || 0);

        if (attachFileList.value.length > 0) {
          attachFileList.value.forEach((item, index) => {
            payload.append(`attSeq${index + 1}`, '');
            payload.append(`fileNo${index + 1}`, index + 1);
            payload.append(`fileName${index + 1}`, item.fileName);
            payload.append(`files${index + 1}`, item.files);
          });
        }

        const res = await iamnc4010.insertBulletiinfo(payload);
        if (res.result) {
          alertStore.show('新增成功', 'success');

          Object.assign(formData, defaultData);
          attachFileList.value.length = 0;
          queryStatus.value = 'HasData';
          resetValidate();
          await getBulletinDetail(res.data.applyNo);
        } else {
          const errorMessage = getErrorMessage(response, '新增失敗');
          alertStore.show(errorMessage, 'danger');
        }
      } catch (error) {
        // 如果錯誤來自後端 API，嘗試提取錯誤訊息
        if (error.response && error.response.data) {
          const errorMessage = getErrorMessage(error.response.data, '新增過程中發生錯誤');
          alertStore.show(errorMessage, 'danger');
        } else {
          alertStore.show(error.message || '新增過程中發生錯誤', 'danger');
        }
      } finally {
        loadingStore.hide();
      }
    },
    50
  ); // 較短的最小延遲時間
};
// 更正
const onUpdate = () => {
  if (!validateAll()) return;
  executeWithLoading(
    'cmdUpdate',
    async () => {
      loadingStore.show();
      try {
        const payload = new FormData();

        payload.append('msgSeq', formData.msgSeq);
        payload.append('subject', formData.subject);
        payload.append('content', formData.content || '');
        payload.append('displayType', formData.displayType);
        payload.append('validSDate', formData.validSDate);
        payload.append('validEDate', formData.validEDate);
        payload.append('isTop', formData.isTop || 'N');
        payload.append('topOrder', +formData.topOrder);
        payload.append('apId', formData.apId);
        payload.append('txtUsrId', authContext.userId);
        payload.append('procUrl', formData.procUrl || '');
        payload.append('urlButtonName', formData.urlButtonName || '');
        payload.append('limitReadMark', formData.limitReadMark || '');
        payload.append('closeCountdown', formData.closeCountdown || 0);

        if (attachFileList.value.length > 0) {
          attachFileList.value.forEach((item, index) => {
            payload.append(`attSeq${index + 1}`, item.attSeq || '');
            payload.append(`fileNo${index + 1}`, index + 1);
            payload.append(`fileName${index + 1}`, item.fileName);
            payload.append(`files${index + 1}`, item.files);
          });
        }

        const res = await iamnc4010.updateBulletiinfo(payload);
        if (res.result) {
          alertStore.show('更正成功', 'success');

          Object.assign(formData, defaultData);
          attachFileList.value.length = 0;
          resetValidate();
          await getBulletinDetail(res.data.applyNo);
        } else {
          const errorMessage = getErrorMessage(response, '更正失敗');
          alertStore.show(errorMessage, 'danger');
        }
      } catch (error) {
        // 如果錯誤來自後端 API，嘗試提取錯誤訊息
        if (error.response && error.response.data) {
          const errorMessage = getErrorMessage(error.response.data, '更正過程中發生錯誤');
          alertStore.show(errorMessage, 'danger');
        } else {
          alertStore.show(error.message || '新增過程中發生錯誤', 'danger');
        }
      } finally {
        loadingStore.hide();
      }
    },
    50
  ); // 較短的最小延遲時間
};
// 刪除
const onDelete = () => {
  // 打開確認刪除對話框
  deleteConfirmModal.value.show();
};
const confirmDelete = () => {
  executeWithLoading(
    'cmdDel',
    async () => {
      loadingStore.show();
      try {
        const res = await iamnc4010.deleteBulletiinfo(formData.msgSeq);
        if (res.result) {
          alertStore.show('刪除成功', 'success');

          Object.assign(formData, defaultData);
          queryStatus.value = 'Init';
          resetValidate();
          window.history.back();
        } else {
          const errorMessage = getErrorMessage(response, '刪除失敗');
          alertStore.show(errorMessage, 'danger');
        }
      } catch (error) {
        // 如果錯誤來自後端 API，嘗試提取錯誤訊息
        if (error.response && error.response.data) {
          const errorMessage = getErrorMessage(error.response.data, '刪除過程中發生錯誤');
          alertStore.show(errorMessage, 'danger');
        } else {
          alertStore.show(error.message || '刪除過程中發生錯誤', 'danger');
        }
      } finally {
        loadingStore.hide();
      }
    },
    50
  ); // 較短的最小延遲時間
};
// 清除
const onClear = () => {
  executeWithLoading(
    'cmdCls',
    async () => {
      Object.assign(formData, defaultData);
      attachFileList.value.length = 0;
      resetValidate(); // 清除驗證錯誤

      queryStatus.value = 'Init';

      alertStore.show('表單已清除', 'success');
    },
    100
  ); // 較短的最小延遲時間
};
// 資料複制
const onCopy = () => {
  formData.msgSeq = 0;
  formData.content = '';
  formData.fileList.length = 0;
  attachFileList.value.length = 0;

  queryStatus.value = 'CopyData';
};
// 回前畫面
const cmdBack = () => {
  executeWithLoading(
    'cmdBack',
    async () => {
      window.history.back();
    },
    100
  );
};
// 查詢
const onQuery = () => {
  router.push({ name: 'IAMNC4010S01' });
};
// --- 生命週期 ---
const initFlag = ref(false);
onMounted(async () => {
  initFlag.value = true;
  loadingStore.show();
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  try {
    await init();
    if (Object.keys(route.query).length !== 0) {
      await getBulletinDetail(route.query.msgSeq);
    }
  } catch (error) {
    //
  } finally {
    loadingStore.hide();
  }
});

onActivated(async () => {
  if (!initFlag.value) {
    initFlag.value = true;
    if (apList.value.length === 0) {
      await init();
    }
    if (Object.keys(route.query).length !== 0) {
      await getBulletinDetail(route.query.msgSeq);
    }
  }
});

// 重置initFlag
onDeactivated(() => {
  initFlag.value = false;
  Object.keys(defaultData).forEach((key) => {
    if (key === 'fileList') {
      formData.fileList.length = 0;
    } else {
      formData[key] = defaultData[key];
    }
  });
  attachFileList.value.length = 0;
  resetValidate();
});
</script>

<style lang="scss" scoped>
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

  &.is-invalid {
    border-color: #dc3545 !important;
  }
}

.dropdown.is-invalid :deep(.btn_input_select_dropdown) {
  border-color: #dc3545 !important;
}

.date_years_month_group.is-invalid :deep(.date_item) {
  border-color: #dc3545 !important;
}

.ck .ck-editor__main {
  height: 500px;
}
.invalid-msg {
  width: 100%;
  margin-top: 0.25rem;
  font-size: 0.875rem;
  color: #dc3545;
}
</style>
