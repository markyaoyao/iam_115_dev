<template>
  <!--
    QueryModal 通用查詢彈窗
    - 動態渲染傳入的欄位 (props.fields)
    - 支援文字/下拉/單選/複選/日期區間
    - 查詢後依結果數量自動分流：多筆→列表路由 / 單筆→回呼回填 / 0 筆→提示
    - Range 日期使用快取 (rangeModels) 確保引用穩定避免 schema 汙染
  -->
  <BModal
    v-model:visible="localVisible"
    :title="title"
    size="lg"
    hide-footer
    :backdrop="'static'"
    :keyboard="false"
    @hidden="closeModal"
    @shown="onModalShown"
  >
    <div class="pe-5">
      <!-- 表單主體：以欄位設定迭代生成 -->
      <BaseForm>
        <BaseRow :gutter="20">
          <div class="responsive-modal-form" :style="{ '--form-columns': formColumns }">
            <BaseCol
              v-for="(field, idx) in innerFields"
              :key="field.id || field.key || idx"
              :span="24"
            >
              <div class="modal-form-pair">
                <label class="modal-pair-label" :for="field.id">{{ field.label }}</label>

                <!-- 下拉選單 -->
                <BaseSelect
                  v-if="field.type === 'select'"
                  :id="field.id"
                  v-model="form[field.key]"
                  :options="Array.isArray(field.options) ? field.options : []"
                  :clearable="false"
                  :searchable="false"
                  :disabled="field.disable"
                  :required="field.required"
                  :menuWidth="'20rem'"
                  @update:model-value="handleFieldChange(field.key, $event, field)"
                />

                <!-- 複選框：目前假設只有單一 options[0] 做布林開關 -->
                <BFormCheckbox
                  v-else-if="field.type === 'checkbox'"
                  :id="`${field.key}-query-${idx}`"
                  v-model="form[field.key]"
                  :disabled="field.disable"
                  :required="field.required"
                >
                  {{
                    Array.isArray(field.options) && field.options.length > 0
                      ? field.options[0].label
                      : ''
                  }}
                </BFormCheckbox>

                <!-- 日期區間選擇器 (range=true) 使用自訂快取 getRangeModel -->
                <BaseDatePickerStartToEnd
                  :key="accountValidPickerKey"
                  v-else-if="field.type === 'date' && field.range"
                  :model-value="getRangeModel(field)"
                  :date-start-id="field.startId || field.startKey"
                  :date-end-id="field.endId || field.endKey"
                  :disabled="field.disable"
                  :custom-start-date="field.defaultValue.start"
                  :custom-end-date="field.defaultValue.end"
                  :show-picker="true"
                  :emit-a-d="true"
                  @datepicker-start-date="onRangeUpdate(field, 'start', $event)"
                  @datepicker-end-date="onRangeUpdate(field, 'end', $event)"
                />

                <!-- 日期選擇器 (range=false)  -->
                <BaseDatePickerSingle
                  v-else-if="field.type === 'date' && !field.range"
                  :model-value="field.defaultValue"
                  :date-id="field.key"
                  :is-disabled="field.disable"
                  :custom-default-date="field.defaultValue"
                  :show-picker="true"
                  :emit-a-d="true"
                  @datepicker-date="onSelDateUpdate(field, $event)"
                />

                <!-- 單選群組 -->
                <BFormRadioGroup
                  v-else-if="field.type === 'radio'"
                  :id="`${field.key}-query-${idx}`"
                  v-model="form[field.key]"
                  type="radio"
                  :options="Array.isArray(field.options) ? field.options : []"
                  :disabled="field.disable"
                  :required="field.required"
                />

                <!-- 文字 / 其他類型輸入 -->
                <BFormInput
                  v-else
                  :id="`${field.key}-query-${idx}`"
                  v-model="form[field.key]"
                  style="max-width: 20rem"
                  :type="field.type || 'text'"
                  :disabled="field.disable"
                  :required="field.required"
                  :MaxLength="field.maxLength"
                  @input="handleInput(field, $event)"
                />
              </div>
            </BaseCol>
          </div>
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 底部操作列 -->
    <template #footer>
      <div class="w-100 d-flex justify-content-center gap-2">
        <BButton variant="outline-success" :disabled="queryLoading" @click="onQuery">
          <span
            v-if="queryLoading"
            class="spinner-border spinner-border-sm me-1"
            role="status"
            aria-hidden="true"
          />
          確定
        </BButton>
        <BButton variant="outline-success" :disabled="clearLoading" @click="onClear">
          <span
            v-if="clearLoading"
            class="spinner-border spinner-border-sm me-1"
            role="status"
            aria-hidden="true"
          />
          清除
        </BButton>
        <BButton variant="outline-success" :disabled="cancelLoading" @click="onCancel">
          <span
            v-if="cancelLoading"
            class="spinner-border spinner-border-sm me-1"
            role="status"
            aria-hidden="true"
          />
          取消
        </BButton>
      </div>
    </template>
  </BModal>
</template>

<script setup>
/**
 * QueryModal.vue
 * ---------------------------------------------------------------------------
 * 目的：通用查詢彈窗，集中處理「表單輸入 → 查詢 → 結果分流」的標準流程。
 * 設計重點：
 * 1. 動態欄位渲染 (由外部傳入 fields 設定)；支援多種 input Type + 日期區間。
 * 2. 日期區間使用 rangeModels 快取以維持引用穩定，避免外部 schema 被污染。
 * 3. 查詢回傳資料數：>1 → 進入列表頁 (S02)；=1 → 回填(S01)單筆資料；=0 → 顯示提示。
 * 4. 查詢參數 (params) 可存入 searchStore 供後續頁面 / activated 還原。
 * 5. 重新開啟 Modal 預設重新初始化表單；不保留「上次輸入」。
 * 6. 與外部耦合點：props.query (查詢函式)、emit('select') (單筆回填)、router.push。
 * ---------------------------------------------------------------------------
 */
import { ref, reactive, computed, watch, nextTick } from 'vue';
import { useRouter } from 'vue-router';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';
import BaseDatePickerSingle from '@/components/common/DatePicker/BaseDatePickerSingle.vue';
import { useSearchStore } from '../../../stores/searchStore';
import { useAlertStore } from '../../../stores/alertStore';
import { authContext } from '@/stores/auth';

// 按鈕載入狀態
const queryLoading = ref(false);
const clearLoading = ref(false);
const cancelLoading = ref(false);
const accountValidPickerKey = ref(0);

const alertStore = useAlertStore();
const searchStore = useSearchStore();
const router = useRouter();

// ---------------- Props / Emits 定義 ----------------
// Props:
//   visible: Boolean - 外部控制 Modal 顯示/隱藏
//   title: String - Modal 標題文字
//   url: String - 多筆查詢後導向的路由名稱
//   fields: Array - 欄位設定陣列(Key, Label, Type, Options, Range, DefaultValue 等)
//   query: Function - 查詢函式，接收參數並回傳 { data, params }
//   formColumns: Number|String - Grid 欄位數量
// Emits:
//   update:visible - v-model 同步顯示狀態
//   select - 單筆查詢結果回傳事件
//   close - Modal 關閉事件
const props = defineProps({
  visible: { type: Boolean, default: false },
  title: String,
  url: String,
  fields: { type: Array, required: false, default: () => [] },
  query: Function,
  formColumns: { type: [Number, String], default: 1 },
  onFieldChange: { type: Function, default: null }, // 欄位變更回調函數
  onModalInit: { type: Function, default: null }, // Modal 開啟時的初始化回調函數
  setOuIdOnFieldChange: { type: Boolean, default: true } // 欄位值變更時改動組織單位
});

const emit = defineEmits(['update:visible', 'select', 'close', 'field-change', 'modal-init']);

// localVisible: 由 props.visible 同步，控制 BModal 顯示
// 初次開啟初始化表單並快照，後續開啟恢復初始快照
const localVisible = ref(props.visible);

//  1. 首次開啟：initForm -> snapshotInitial
//  2. 後續開啟：restoreInitial()
const initialSnapshot = reactive({});
const hasInitialSnapshot = ref(false);

// ---------------- 表單模型 ----------------

// form: 存放各欄位輸入的 reactive 物件
const form = reactive({});
// innerFields: 欄位清單 alias，方便後續擴充過濾
const innerFields = computed(() => props.fields ?? []); // 若後續需動態過濾可在此擴充

// ---------------- 日期 Range 快取策略 ----------------
// rangeModels: 使用 Map 提升查找性能
const rangeModels = new Map(); // key: "startKey|endKey" → reactive({ start, end })

// 工廠函式：創建日期區間模型
const createRangeModel = (field) => {
  return reactive({
    start: form[field.startKey] ?? '',
    end: form[field.endKey] ?? ''
  });
};

// rangeKey: 生成唯一 key
function rangeKey(field) {
  return `${field.startKey || field.startId}|${field.endKey || field.endId}`;
}

// getRangeModel: 取得或創建日期區間引用，保持引用穩定
function getRangeModel(field) {
  if (!field?.range) {
    return { start: '', end: '' };
  }

  const key = rangeKey(field);

  if (!rangeModels.has(key)) {
    rangeModels.set(key, createRangeModel(field));
  }

  return rangeModels.get(key);
}

// onRangeUpdate: 同步更新 form 及 rangeModels
function onRangeUpdate(field, type, val) {
  if (!field?.range) {
    return;
  }
  const key = rangeKey(field);
  let startValue = '';
  let endValue = '';
  if (type === 'start') {
    startValue = val ?? '';
  } else {
    endValue = val ?? '';
  }

  // 確保快取存在
  if (!rangeModels.has(key)) {
    rangeModels.set(key, createRangeModel(field));
  }

  // 同步更新快取和表單
  const rangeModel = rangeModels.get(key);
  if (type === 'start') {
    rangeModel.start = startValue;
    form[field.startKey] = startValue;
  } else {
    rangeModel.end = endValue;
    form[field.endKey] = endValue;
  }
}

//
function onSelDateUpdate(field, val) {
  form[field.key] = val ?? '';
}
// ---------------- 可見性同步 & 初始值快照策略 ----------------

// --------------------------------------------------------------------------
// applyDefaultFieldValues: 根據 fields.defaultValue 套用預設，並移除多餘鍵名 (可選)
// 支援動態預設值：如果 defaultValue 是函數，則每次呼叫時重新計算
// --------------------------------------------------------------------------
// Helper: 設定單一欄位預設值並記錄鍵名
function applyDefaultForKey(key, value, keepKeys) {
  form[key] = value;
  keepKeys.add(key);
}

// Helper: 取得欄位的預設值，支援動態計算
function getFieldDefaultValue(field) {
  if (!Object.prototype.hasOwnProperty.call(field, 'defaultValue')) {
    return '';
  }

  // 如果 defaultValue 是函數，則執行它來取得動態值
  if (typeof field.defaultValue === 'function') {
    try {
      return field.defaultValue();
    } catch {
      // 如果動態預設值計算失敗，使用空字串作為備用值
      return '';
    }
  }

  // 否則直接返回靜態值
  return field.defaultValue;
}

function applyDefaultFieldValues({ removeUnusedFormKeys = false } = {}) {
  const keepKeys = new Set();
  props.fields.forEach((f) => {
    if (f.range) {
      // range defaultValue: 若為物件即使用，否則預設空字串
      const rawDefaultValue = getFieldDefaultValue(f);
      const dv =
        rawDefaultValue && typeof rawDefaultValue === 'object'
          ? rawDefaultValue
          : { start: '', end: '' };
      applyDefaultForKey(f.startKey, dv.start, keepKeys);
      applyDefaultForKey(f.endKey, dv.end, keepKeys);

      // 更新日期區間快取
      const key = rangeKey(f);
      if (rangeModels.has(key)) {
        const rangeModel = rangeModels.get(key);
        rangeModel.start = dv.start;
        rangeModel.end = dv.end;
      }
    } else if (f.key) {
      const dv = getFieldDefaultValue(f);
      applyDefaultForKey(f.key, dv, keepKeys);
    }
  });
  if (removeUnusedFormKeys) {
    Object.keys(form).forEach((k) => {
      if (!keepKeys.has(k)) {
        delete form[k];
      }
    });
  }
  accountValidPickerKey.value++;
}

// snapshotInitial: 將 form 當前值複製到 initialSnapshot (備份表單初始狀態)
function snapshotInitial() {
  Object.keys(initialSnapshot).forEach((k) => delete initialSnapshot[k]);
  Object.keys(form).forEach((k) => {
    initialSnapshot[k] = form[k];
  });
}

// restoreInitial: 從 initialSnapshot 恢復 form 及 rangeModels (從初始狀態備份還原表單值)
function restoreInitial() {
  // 恢復表單值
  Object.keys(form).forEach((k) => {
    if (!Object.prototype.hasOwnProperty.call(initialSnapshot, k)) {
      delete form[k];
    }
  });
  Object.keys(initialSnapshot).forEach((k) => {
    form[k] = initialSnapshot[k];
  });

  // 恢復日期區間快取
  props.fields
    .filter((f) => f.range)
    .forEach((f) => {
      const key = rangeKey(f);
      if (rangeModels.has(key)) {
        const rangeModel = rangeModels.get(key);
        rangeModel.start = form[f.startKey] ?? '';
        rangeModel.end = form[f.endKey] ?? '';
      }
    });

  accountValidPickerKey.value++;
}

watch(
  () => props.visible,
  (v) => (localVisible.value = v)
);
watch(localVisible, (v) => {
  emit('update:visible', v);

  if (v) {
    if (!hasInitialSnapshot.value) {
      applyDefaultFieldValues({ removeUnusedFormKeys: true }); // 初次顯示，設定預設值並移除多餘鍵名
      snapshotInitial(); // 備份表單初始狀態
      hasInitialSnapshot.value = true;
    } else {
      restoreInitial(); // 之後每次顯示還原初始值
    }

    handleFieldChange('branchCode', authContext.branchCode);
  }
});

watch(
  () => props.fields,
  () => {
    if (!localVisible.value) {
      hasInitialSnapshot.value = false;
    }
  }
);

// ---------------- 欄位變更處理 ----------------
// handleFieldChange: 當欄位值變更時觸發，通知父組件
const handleFieldChange = async (fieldKey, newValue, field) => {
  // ✅ 只在 branchCode 欄位變更時處理 ouId
  if (fieldKey === 'branchCode') {
    if (newValue !== authContext.branchCode) {
      form['ouId'] = ''; // 切換到其他分區，清空組織單位
    } else {
      if (props.setOuIdOnFieldChange) {
        form['ouId'] = authContext.ouId; // 切換回登入者分區，恢復組織單位
      }
    }
  }

  // 觸發 emit 事件，讓父組件可以監聽
  emit('field-change', { fieldKey, newValue, field, form });

  // 如果父組件提供了 onFieldChange 回調函數，也呼叫它
  if (props.onFieldChange && typeof props.onFieldChange === 'function') {
    try {
      await props.onFieldChange(fieldKey, newValue, field, form);
    } catch {
      // 欄位變更處理失敗，靜默處理
    }
  }
};

// ✅ 處理輸入事件（支援 transform）
const handleInput = (field, event) => {
  // 如果欄位配置中有 transform 函數，執行轉換
  if (field.transform) {
    form[field.key] = event.target.value.toUpperCase();
  }
};

// ---------------- Blur 目前 focus ----------------
// 用於避免按鈕殘留 focus 樣式
const blurActiveElement = () => {
  if (document.activeElement) {
    document.activeElement.blur();
  }
};

// ---------------- 統一查詢 + 分流邏輯 ----------------
// onQuery: 收集 form 參數, 呼叫 props.query, 處理多筆/單筆/無資料邏輯
const onQuery = async () => {
  if (queryLoading.value) {
    return;
  }

  queryLoading.value = true;
  try {
    const param = {};
    Object.keys(form).forEach((k) => {
      param[k] = form[k];
    });

    // 沒提供查詢函式 → 統一使用 store 回填（與單筆查詢路徑一致）
    if (typeof props.query !== 'function') {
      try {
        // 使用 searchStore 的統一 API：emitSelection(data, 'modal')
        searchStore.emitSelection(param, 'modal');
      } catch (err) {
        // 防護：避免 store 錯誤導致 modal 崩潰
        // eslint-disable-next-line no-console
        console.error('BaseQueryModal: error while delivering no-query param to searchStore', err);
      }

      blurActiveElement();
      localVisible.value = false;
      return;
    }

    const response = await props.query(param);
    // 如果 query 函數返回 null，表示驗證失敗或查詢錯誤，關閉彈窗並停止處理
    if (response === null || response === undefined) {
      blurActiveElement();
      localVisible.value = false;
      return;
    }

    const safeResponse = response || {};
    const params = safeResponse.params || null;

    // 處理 API 回傳的資料結構：response.data.items
    let list = [];
    if (safeResponse.data && Array.isArray(safeResponse.data.items)) {
      // 資料在 response.data.items 中
      list = safeResponse.data.items;
    } else if (Array.isArray(safeResponse.data)) {
      // 相容舊格式：資料直接在 response.data 中
      list = safeResponse.data;
    } else if (safeResponse.data) {
      // 單筆資料
      list = [safeResponse.data];
    }

    if (params) {
      searchStore.setLastQueryArgs(params);
    }
    if (!Array.isArray(list)) {
      list = [];
    }

    if (list.length > 1) {
      // 多筆 → 列表 (S02)
      searchStore.setResults(list, safeResponse); // 傳遞完整響應
      blurActiveElement();
      localVisible.value = false;
      if (props.url) {
        router.push({ name: props.url });
      }
    } else if (list.length === 1) {
      // 單筆 → 透過 store 傳遞給 S01 頁面
      const item = { ...list[0] };

      try {
        // 使用 searchStore 的統一 API：emitSelection(data, 'modal')
        searchStore.emitSelection(item, 'modal');
      } catch (err) {
        // 記錄不致命錯誤，避免整個 modal 崩潰
        // eslint-disable-next-line no-console
        console.error('BaseQueryModal: error while delivering single result to searchStore', err);
      }

      blurActiveElement();
      localVisible.value = false;
    } else {
      // 無資料 - 仍然導向 S02 頁面顯示空列表
      searchStore.setResults([], safeResponse); // 傳遞完整響應（即使是空的）
      blurActiveElement();
      localVisible.value = false;
      if (props.url) {
        router.push({ name: props.url });
      }
    }
  } catch {
    alertStore.show('查詢失敗', 'danger');
    blurActiveElement();
    localVisible.value = false;
  } finally {
    queryLoading.value = false;
  }
};

// 清除按鈕處理
const onClear = async () => {
  if (clearLoading.value) {
    return;
  }

  clearLoading.value = true;
  try {
    applyDefaultFieldValues();
    blurActiveElement();

    // 觸發初始化回調，重新載入預設資料（例如：角色類別）
    if (props.onModalInit && typeof props.onModalInit === 'function') {
      await props.onModalInit(form);
    }
  } finally {
    clearLoading.value = false;
  }
};

// 取消按鈕處理
const onCancel = async () => {
  if (cancelLoading.value) {
    return;
  }

  cancelLoading.value = true;
  try {
    localVisible.value = false;
    emit('close');
  } finally {
    cancelLoading.value = false;
  }
};

// ---------------- 延遲初始化日期區間子元件 ----------------
// dateRangeComponents: 存放子元件 refs
// onModalShown: Modal 顯示後觸發 ensureInit
const dateRangeComponents = []; // 儲存日期區間子元件實例

async function onModalShown() {
  // Modal 顯示後初始化所有子元件
  await nextTick(); // 等待子元件掛載完成
  dateRangeComponents.forEach((component) => {
    if (component.ensureInit) {
      component.ensureInit();
    }
    accountValidPickerKey.value++;
  });

  // 觸發 emit 事件，讓父組件可以監聽
  emit('modal-init', form);

  // 如果父組件提供了 onModalInit 回調函數，也呼叫它
  if (props.onModalInit && typeof props.onModalInit === 'function') {
    try {
      await props.onModalInit(form);
    } catch {
      // Modal 初始化處理失敗，靜默處理
    }
  }
}

// ---------------- 關閉流程 ----------------
// closeModal: 隱藏 Modal, 清空子元件實例, emit close
function closeModal() {
  localVisible.value = false;
  dateRangeComponents.length = 0;
  emit('close');
}
</script>

<style scoped>
.responsive-modal-form {
  width: 100%;
  display: grid;
  grid-template-columns: var(--form-columns);
  margin-bottom: 1rem;
  padding: 0.75rem;
  gap: 1rem;
}
.single-modal-column {
  --form-columns: 1fr;
}
.double-modal-column {
  --form-columns: 1fr 1fr;
}
.triple-modal-column {
  --form-columns: 1fr 1fr 1fr;
}
.modal-form-pair {
  display: grid;
  grid-template-columns: auto 1fr;
  align-items: center;
  gap: 1rem;
}
.modal-pair-label {
  font-weight: bold;
  color: #16858d;
  white-space: nowrap;
  text-align: right;
  width: 10rem;
  min-width: 10rem;
  overflow: hidden;
  text-overflow: ellipsis;
}
.modal-inline-flex-group {
  display: flex !important;
  align-items: center !important;
  gap: 8px !important;
  flex: 1;
}
@media (max-width: 768px) {
  .modal-responsive-form {
    --form-columns: 1fr !important;
  }
}
</style>
