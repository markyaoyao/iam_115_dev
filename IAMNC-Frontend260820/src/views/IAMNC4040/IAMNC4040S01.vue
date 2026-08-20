<template>
  <div style="margin-top: 20px; padding: 40px 30px 10px 30px">
    <div class="fieldset-area" style="margin: 2.5rem; padding: 2% 0%">
      <BaseForm>
        <BaseRow :gutter="20">
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="baTchSeqNo">批次紀錄識別號</label>
                <input
                  v-model="formData.baTchSeqNo"
                  class="form-control form-control-sm"
                  id="inputUserName"
                  MaxLength="24"
                  required
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="funID">功能代號</label>
                <input
                  v-model="formData.funID"
                  class="form-control form-control-sm"
                  id="inputUserName"
                  MaxLength="24"
                  required
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="applyDateRange">LOG紀錄日期區間</label>
                <div class="inline-flex-group" style="width: 70%">
                  <BaseDatePickerStartToEnd
                    date-start-id="SDate"
                    date-end-id="EDate"
                    :custom-start-date="formData.SDate"
                    :custom-end-date="formData.EDate"
                    :auto-fill-end="true"
                    :show-picker="true"
                    :emit-a-d="true"
                    @datepicker-start-date="onRangeUpdate('SDate', $event)"
                    @datepicker-end-date="onRangeUpdate('EDate', $event)"
                    class="me-2"
                    :class="{ 'is-invalid': validateMsg !== '' }"
                  ></BaseDatePickerStartToEnd>
                </div>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="logType">LOG類別</label>
                <BaseSelect
                  v-model="formData.logType"
                  :options="logTypeList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="branchCode">分區別</label>
                <BaseSelect
                  v-model="formData.branchCode"
                  :options="branchCodeList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label" for="usrId">使用者代號</label>
                <input
                  v-model="formData.usrId"
                  class="form-control form-control-sm"
                  id="inputUserName"
                  MaxLength="20"
                  required
                />
              </div>
            </div>
          </BaseCol>
        </BaseRow>
      </BaseForm>
    </div>
    <div class="d-flex justify-content-center mt-4">
      <BButton variant="outline-success" @click="query">查詢...</BButton>
      <BButton variant="outline-success" @click="resetForm">清除</BButton>
    </div>
  </div>
</template>
<script setup>
defineOptions({
  name: 'IAMNC4040S01'
});
import { ref, reactive, onMounted, computed } from 'vue';
import { useRouter } from 'vue-router';
// import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';
import dayjs from 'dayjs';

const alert = useAlertStore();
// const store = useSearchStore();
const router = useRouter();

const today = dayjs().format('YYYY-MM-DD');
// 格式化台灣日期
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

const defaultData = {
  baTchSeqNo: '', // 批次紀錄識別號
  funID: '', // 功能代號
  logType: '', // LOG類別
  branchCode: '', // 分區別
  usrId: '', //使用者代號
  SDate: formatTaiwanDate(today),
  EDate: formatTaiwanDate(today)
};

const formData = reactive({
  ...defaultData
});

const branchCodeList = ref([]);
const getBranchCodeDropdown = async () => {
  try {
    const res = [
      { value: '0', label: '署本部' },
      { value: '1', label: '臺北業務組' },
      { value: '2', label: '北區業務組' },
      { value: '3', label: '中區業務組' },
      { value: '4', label: '南區業務組' },
      { value: '5', label: '高屏業務組' },
      { value: '6', label: '東區業務組' },
      { value: 'A', label: '全署' }
    ];

    branchCodeList.value = res.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });
  } catch (error) {
    console.error('獲取分區別列表失敗:', error);
  }
};

const logTypeList = ref([]);
const getlogTypeDropdown = async () => {
  try {
    // const response = await iamnc3000.getBranchCodeDropdown()
    // const result = response.data
    // if (result.success) {
    //   if (result.data != null) {
    //     branchCodeList.value = result.data
    //   }
    // }
    logTypeList.value = [
      { value: '', label: '' },
      { value: '1', label: '1-點選作業' },
      { value: '2', label: '2-使用者密碼的訊息' },
      { value: '3', label: '3-資料處理或作業執行狀態的訊息' },
      { value: '4', label: '4-匯入上傳檔案訊息' },
      { value: '9', label: '9-其他自訂的訊息' }
    ];
  } catch (error) {
    console.error('獲取分區別列表失敗:', error);
  }
};

const init = async () => {
  await Promise.all([getBranchCodeDropdown(), getlogTypeDropdown()]);
};

// --- DatePicker ---
const onRangeUpdate = (type, value) => {
  formData[type] = value;

  validateField('validDateRange');
};

// 查詢
const query = async () => {
  try {
    const payload = {
      baTchSeqNo: formData.baTchSeqNo, // 批次紀錄識別號
      funID: formData.funID.toUpperCase(), // 功能代號
      logType: formData.logType, // LOG類別
      branchCode: formData.branchCode, // 分區別
      usrId: formData.usrId.toUpperCase(), //使用者代號
      SDate: formData.SDate,
      EDate: formData.EDate
    };

    let res = [];
    // 有資料時
    res = [
      {
        FUN_ID: 'IAMI1020', // 功能代號
        MSG_NAME: '32000-修改成功', // 訊息
        LOG_TIME: '114/12/17 15:02:47', // 記錄時間
        LOG_NAME: '資料處理或作業執行狀態的訊息', // LOG類別
        BRANCH_CODE: '0', // 分區別
        BATCH_SEQ_NO: '20251217150247702A123456', // 批次紀錄識別號
        TXT_USR_ID: 'A123456', // 使用者代號
        EXT_FIELD1: 'Chrome', // 擴展欄位一
        EXT_FIELD2: 'Windows 10', // 擴展欄位二
        EXT_FIELD3: '', // 擴展欄位三
        PGM_ID: 'IAMI1020S01' // 來源程式代碼
      }
    ];
    if (res.length === 0) {
      alert.show('查無資料', 'warning');
    } else {
      router.push({ name: 'IAMNC4040S02' });
    }
  } catch (err) {
    console.log('查詢LOG紀錄失敗：', err);
  }
};

// 清除
const resetForm = async () => {
  Object.keys(formData).forEach((key) => {
    formData[key] = defaultData[key];
  });

  init();
};

// ========== 生命週期 ==========

onMounted(() => {
  init();
});
</script>

<style lang="scss" scoped>
/* Fieldset 樣式 */
.fieldset-area {
  position: relative;
  border: 1px solid #00848c;
  border-radius: 8px;
  background-color: none;
}

.inline-flex-group {
  display: flex !important;
  align-items: center !important;
  gap: 8px !important;
  flex: 1;
}

.textarea-bottom-align {
  align-items: flex-end !important; /* 覆蓋為底部對齊 */
}

.textarea-input {
  flex: 1;
  resize: vertical; /* 允許垂直調整大小 */
}

.textarea-btn {
  flex-shrink: 0; /* 防止按鈕被壓縮 */
  margin-bottom: 0; /* 確保按鈕貼頂 */
}

.textarea-pair {
  align-items: flex-start !important; /* 頂部對齊 */
}
/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}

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

.description-content {
  color: blue;
  ul {
    padding-left: 0;
  }
  .txt-danger {
    color: red;
    font-weight: bold;
  }
}
</style>
