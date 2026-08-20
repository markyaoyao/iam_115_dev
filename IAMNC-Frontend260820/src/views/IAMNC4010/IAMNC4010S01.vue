<!-- eslint-disable no-use-before-define -->
<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="20">
          <BaseCol :col="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="typeName">應用系統</label>
                <BaseSelect
                  v-model="formData.typeName"
                  :options="apList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="applyDateRange">公告日期起迄</label>
                <div>
                  <div class="inline-flex-group">
                    <BaseDatePickerStartToEnd
                      date-start-id="validateStart"
                      date-end-id="validateEnd"
                      :custom-start-date="formData.validateStart"
                      :custom-end-date="formData.validateEnd"
                      :auto-fill-end="true"
                      :show-picker="true"
                      :emit-a-d="true"
                      @datepicker-start-date="onRangeUpdate('start', $event)"
                      @datepicker-end-date="onRangeUpdate('end', $event)"
                      class="me-2"
                      style="min-width: 250px"
                      :class="{ 'is-invalid': validateMsg !== '' }"
                    ></BaseDatePickerStartToEnd>
                    (YYY/MM/DD)
                  </div>

                  <div v-if="validateMsg !== ''" class="invalid-msg">
                    {{ validateMsg }}
                  </div>
                </div>
              </div>
              <div class="form-pair">
                <label class="pair-label" for="onlyCurrentValid">目前生效</label>
                <BFormCheckbox v-model="formData.onlyCurrentValid" id="onlyCurrentValid">
                </BFormCheckbox>
              </div>
            </div>
          </BaseCol>
          <BaseCol :col="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label" for="implement">呈現方式</label>
                <BaseSelect
                  v-model="formData.implement"
                  :options="displayTypeList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label" for="displayOrder">排序方式</label>
                <BaseSelect
                  v-model="formData.displayOrder"
                  :options="displayOrdList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
            </div>
          </BaseCol>
          <!-- <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="applyDateRange">公告日期起迄</label>
                <div>
                  <div class="inline-flex-group" style="width: 60%">
                    <BaseDatePickerStartToEnd
                      date-start-id="validateStart"
                      date-end-id="validateEnd"
                      :custom-start-date="formData.validateStart"
                      :custom-end-date="formData.validateEnd"
                      :auto-fill-end="true"
                      :show-picker="true"
                      :emit-a-d="true"
                      @datepicker-start-date="onRangeUpdate('start', $event)"
                      @datepicker-end-date="onRangeUpdate('end', $event)"
                      class="me-2"
                      :class="{ 'is-invalid': validateMsg !== '' }"
                    ></BaseDatePickerStartToEnd>
                    (YYY/MM/DD)
                  </div>

                  <div v-if="validateMsg !== ''" class="invalid-msg">
                    {{ validateMsg }}
                  </div>
                </div>
              </div>
            </div>
          </BaseCol> -->
          <!-- <BaseCol :col="24">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <label class="pair-label" for="displayOrder">排序方式</label>
                <BaseSelect
                  v-model="formData.displayOrder"
                  :options="displayOrdList"
                  placeholder="請選擇"
                  :clearable="false"
                  :searchable="false"
                />
              </div>
            </div>
          </BaseCol> -->
          <!-- <BaseCol :span="24">
            <div class="form-grid single-column">
              <div class="form-pair">
                <label class="pair-label" for="onlyCurrentValid">目前生效</label>
                <BFormCheckbox v-model="formData.onlyCurrentValid" id="onlyCurrentValid">
                </BFormCheckbox>
              </div>
            </div>
          </BaseCol> -->
        </BaseRow>
      </BaseForm>
    </div>
    <div class="d-flex justify-content-center my-4">
      <BButton variant="outline-success" @click="cmdAdd" v-show="allowed('Add')">新增</BButton>
      <BButton variant="outline-success" @click="cmdQry" v-show="allowed('Query')">查詢</BButton>
      <BButton variant="outline-success" @click="cmdClear" v-show="allowed('Clear')">清除</BButton>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC4010S01'
});
// Placeholder component
import { ref, reactive, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { iamnc4010 } from '../../api/modules/request';
import { useSearchStore } from '@/stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';

const router = useRouter();
const alert = useAlertStore();
const store = useSearchStore();
// Button權限控制
const { allowed } = usePageButtonPermission();

const init = async () => {
  await Promise.all([getApList()]);
};
const defaultData = reactive({
  typeName: 'MED3', // 系統別
  implement: '1', // 呈現方式
  validateStart: '', // 公告事項起日
  validateEnd: '', // 公告事項迄日
  displayOrder: 'A', // 排序方式
  onlyCurrentValid: false //目前生效
});

const formData = reactive({
  ...defaultData
});

const displayTypeList = ref([
  { value: '1', label: '1-公告事項' },
  { value: '2', label: '2-POPUP視窗' },
  { value: 'X', label: 'X-綜合' }
]);

const displayOrdList = ref([
  { value: 'A', label: 'A-更新日期' },
  { value: 'B', label: 'B-排序調整' },
  { value: 'C', label: 'C-業務別與排序調整' }
]);

const apList = ref();
const getApList = async () => {
  try {
    const response = await iamnc4010.getSystemList();
    if (response.result) {
      apList.value = response.data.map((e) => {
        return { value: e.value, label: `${e.value}.${e.label}` };
      });
    }
  } catch (error) {
    console.log('獲取應用系統列表失敗', error);
  }
};

const onRangeUpdate = (field, value) => {
  if (field === 'start') {
    formData.validateStart = value;
  }
  if (field === 'end') {
    formData.validateEnd = value;
  }
};

const cmdAdd = () => {
  router.push({ name: 'IAMNC4010S03' });
};

const validateMsg = ref('');
const cmdQry = async () => {
  if (
    (formData.validateStart === '' && formData.validateEnd !== '') ||
    (formData.validateStart !== '' && formData.validateEnd === '')
  ) {
    validateMsg.value = '請輸入公告日期起迄日';
    return;
  } else {
    validateMsg.value = '';
  }
  try {
    const payload = {
      typeName: formData.typeName, // 系統別
      implement: formData.implement, // 呈現方式
      validateStart: formData.validateStart, // 公告事項起日
      validateEnd: formData.validateEnd, // 公告事項迄日
      displayOrder: formData.displayOrder, // 排序方式
      onlyCurrentValid: formData.onlyCurrentValid, //目前生效
      pageIndex: 1,
      pageSize: 20
    };

    const res = await iamnc4010.getBulletinsList(payload);
    if (res.data.length === 0) {
      alert.show('無符合條件資料', 'warning');
    } else {
      // 儲存查詢條件 in searchStore
      store.setLastQueryArgs(payload);
      // 儲存查詢結果 in searchStore
      store.setResults(res.data.items, res);
      router.push({ name: 'IAMNC4010S02' });
    }
  } catch (err) {
    console.log('查詢公告事項發生問題：', err);
  }
};

const cmdClear = async () => {
  formData.typeName = defaultData.typeName;
  formData.implement = defaultData.implement;
  formData.validateStart = defaultData.validateStart;
  formData.validateEnd = defaultData.validateEnd;
  formData.displayOrder = defaultData.displayOrder;
  formData.onlyCurrentValid = defaultData.onlyCurrentValid;

  // pendingReviewRecords.value.length = 0
  // init();
};

// --- 生命週期 ---
onMounted(() => {
  init();
});
</script>

<style lang="scss" scoped>
/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}

.invalid-msg {
  width: 100%;
  margin-top: 0.25rem;
  font-size: 0.875rem;
  color: #dc3545;
}
</style>
