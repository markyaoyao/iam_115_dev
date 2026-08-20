<template>
  <div>
    <div>
      <div class="fieldset-area">
        <BaseForm>
          <BaseRow :gutter="20">
            <BaseCol :col="24">
              <div class="responsive-form triple-column">
                <div class="form-pair">
                  <label class="pair-label" for="branchCode">分區別</label>
                  <BaseSelect
                    v-model="formData.branchCode"
                    :options="branchCodeList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    @update:modelValue="getmgrOuIDListDropdown"
                  />
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="applyDateRange">確認日期期間</label>
                  <div class="inline-flex-group">
                    <BaseDatePickerStartToEnd
                      date-start-id="SDate"
                      date-end-id="EDate"
                      :show-picker="true"
                      :emit-a-d="true"
                      date-title="確認日期期間"
                      :custom-start-date="formData.SDate"
                      :custom-end-date="formData.EDate"
                    />
                  </div>
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="applyNo">表單產製批次號</label>
                  <BaseSelect
                    v-model="formData.applyNo"
                    :options="applNoList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    @update:modelValue="getApplyNoDate"
                  />
                </div>
              </div>
            </BaseCol>

            <BaseCol :col="24">
              <div class="responsive-form triple-column">
                <div class="form-pair">
                  <label class="pair-label" for="caseProcStatus">處理狀況</label>
                  <BaseSelect
                    id="caseProcStatus"
                    v-model="formData.caseProcStatus"
                    :options="[
                      { value: '0', label: '0-待確認' },

                      { value: '1', label: '1-已確認' }
                    ]"
                    @update:modelValue="query"
                  />
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="mgrOuID">組織單位</label>
                  <BaseSelect
                    v-model="formData.mgrOuID"
                    :options="mgrOuIDList"
                    :clearable="false"
                    :searchable="false"
                    @update:modelValue="query"
                  />
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="exmLevel">確認層級別</label>
                  <BaseSelect
                    v-model="formData.exmLevel"
                    :options="exmLevelList"
                    placeholder="請選擇"
                    :clearable="false"
                    :searchable="false"
                    @update:modelValue="getmgrOuIDListDropdown"
                  />
                </div>
              </div>
            </BaseCol>
          </BaseRow>
        </BaseForm>

        <div class="d-flex justify-content-center my-2">
          <BButton variant="outline-success" v-show="allowed('Confirm')" @click="submit"
            >確認</BButton
          >

          <BButton variant="outline-success" @click="resetForm" v-show="allowed('Clear')"
            >清除</BButton
          >
        </div>
      </div>

      <div class="my-3 description-content">
        <span>定期權限確認說明：</span>

        <ol>
          <li>
            [使用者確認]：「分區別」請選取<span class="txt-danger">"全署"</span>、
            「處理狀況」請選取<span class="txt-danger">"0-待確認"</span>、
            再選取右上方「確認層級別」為<span class="txt-danger">"A0-使用者"</span>。
          </li>

          <li>
            [單位主管確認]：「分區別」請選取<span class="txt-danger">"全署"</span>、
            「處理狀況」請選取<span class="txt-danger">"0-待確認"</span>、
            再選取右上方「確認層級別」為<span class="txt-danger">"A1-申請單位主管"</span>

            (若代理單位主管確認者，需申請過IAM_EXM_A1角色才可執行代理職責)。
          </li>

          <li>
            可選取清單列之[全選]勾選資料列後，按[確認]鍵即可完成批次確認；或點選資料列「申請表單編號」
            進入明細查看畫面，以執行單筆確認。
          </li>
        </ol>
      </div>

      <div class="table-responsive w-100 h-100">
        <DisplayTable
          :items="list"
          :totalCount="totalCount"
          :pageIndex="pageIndex"
          :pageSize="pageSize"
          :onRefresh="refresh"
          :onPageChange="handlePageChange"
          :isLoading="isLoading"
          :defaultButtonGroup="false"
        >
          <template #table-header>
            <th v-for="field in tableFields" :key="field.key">
              <!-- <input
                type="checkbox"
                v-if="field.type === 'checkbox'"
                v-model="selectAll"
                :indeterminate.prop="isIndeterminate"
                @change="toggleSelectAll"
              /> -->

              {{ field.label }}
            </th>
          </template>

          <template #table-row="{ item }">
            <tr style="cursor: pointer">
              <td>{{ item.seq }}</td>

              <td>
                <input
                  type="checkbox"
                  :value="item"
                  v-model="selectedItems"
                  :disabled="item.removeMark === 'Y'"
                />
              </td>
              <td>{{ item.removeMark === 'Y' ? 'Y' : '' }}</td>
              <td>{{ item.reviewOrder }}{{ item.reviewOrderName }}</td>
              <td>{{ item.applyBranchCode }}</td>
              <td>
                <a
                  href="#"
                  @click.prevent="
                    go3001S02(
                      formData.applyNo,
                      item.flowProcNo,
                      item.reviewOrder,
                      formData.SDate,
                      formData.EDate
                    )
                  "
                >
                  {{ item.flowProcNo }}
                </a>
              </td>
              <td>{{ item.applyUserId }}{{ item.applyUserName }}</td>
              <td>{{ item.applyOuId }}{{ item.applyOuName }}</td>
              <td>
                <div class="d-flex flex-column justify-content-center align-items-center gap-2">
                  <BButton>撤銷</BButton>
                  <BButton>重送</BButton>
                </div>
              </td>
              <!-- <td>{{ item.mgrUsrId }}{{ item.mgrUsrName }}</td>
              <td>{{ item.mgrReviewDate }}</td>
              <td>{{ item.pmReviewDate }}</td>
              <td>{{ item.roleCnt }}</td>
              <td>{{ item.funCnt }}</td>
              <td>{{ item.wlistSDate }}</td>
              <td>{{ item.wlistEDate }}</td> -->
            </tr>
          </template>
        </DisplayTable>

        <div class="d-flex justify-content-center my-4">
          <BButton
            v-show="allowed('Confirm')"
            variant="outline-success"
            :disabled="isSubmit"
            @click="submit"
            >確認</BButton
          >
          <BButton variant="outline-success" @click="resetForm" v-show="allowed('Clear')"
            >清除</BButton
          >
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC3001S01'
});
import { ref, reactive, onMounted, onActivated, onUnmounted, computed, watch, nextTick } from 'vue';
import { authContext } from '@/stores/auth';
import { iamnc3001 } from '../../api/modules/request';
import { useListPage } from '../../composables/useListPage.js';
import BaseDatePickerStartToEnd from '@/components/common/DatePicker/BaseDatePickerStartToEnd.vue';
import BaseSelect from '@/components/common/Form/BaseSelect.vue';
import DisplayTable from '@/components/common/Table/DisplayTable.vue';
import { useRouter } from 'vue-router';
import { useAlertStore } from '@/stores/alertStore';
// Button權限控制
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
const { allowed } = usePageButtonPermission();
// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const alertStore = useAlertStore();
const router = useRouter();

const branchCodeList = ref([]);
const applNoList = ref([]);
const exmLevelList = ref([]);
const mgrOuIDList = ref([]);
const selectedItems = ref([]); // 勾選列（存 row 物件）
const selectAll = ref(false); // 表頭全選 checkbox 狀態
// const isLoading = ref(false);
// const loadingText = ref('');

const tableFields = [
  { key: 'index', label: '項次' },
  { key: 'formType', label: '表單類別' },
  { key: 'submitter', label: '填表人' },
  { key: 'applyDate', label: '申請日期' },
  { key: 'applyNo', label: '申請表單編號' },
  { key: 'auditPerson', label: '審核人' },
  { key: 'auditResult', label: '審核結果' },
  { key: 'auditDate', label: '審核日期' },
  { key: '', label: '操作' }
  // { key: 'multiUserMark', label: '多人申請' },
  // { key: 'itemNo', label: '項次' },
  // { key: 'check', label: '全選', type: 'checkbox' },
  // { key: 'removeMark', label: '移除權限註記' },
  // { key: 'exmLevel', label: '待審層級' },
  // { key: 'branchCode', label: '分區別' },
  // { key: 'applyNo', label: '申請表單編號' },
  // { key: 'applName', label: '使用者' },
  // { key: 'ouID', label: '組織單位' },
  // { key: 'usrExmDate', label: '使用者確認日期' },
  // { key: 'mgrUsr', label: '核定主管' },
  // { key: 'mgrExmDate', label: '單位主管核定日期' },
  // { key: 'PMDate', label: '作管單位確認日期' },
  // { key: 'rolCount', label: '角色權限數' },
  // { key: 'funCount', label: '功能權限數' },
  // { key: 'WListSDate', label: '白名單有效起日' },
  // { key: 'WListEDate', label: '白名單有效迄日' }
];

const defaultData = {
  branchCode: 'A',
  caseProcStatus: '0',
  exmLevel: 'A',
  SDate: (() => {
    const startDate = new Date();
    startDate.setDate(startDate.getDate() - 60);
    const year = startDate.getFullYear() - 1911;
    const month = String(startDate.getMonth() + 1).padStart(2, '0');
    const day = String(startDate.getDate()).padStart(2, '0');
    return `${String(year).padStart(3, '0')}/${month}/${day}`;
  })(),
  EDate: (() => {
    const today = new Date();
    const year = today.getFullYear() - 1911;
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');
    return `${String(year).padStart(3, '0')}/${month}/${day}`;
  })()
};

const formData = reactive({
  ...defaultData,
  mgrOuID: '',
  applyNo: ''
});

const isSubmit = ref(false);
const initTag = ref(false);
onMounted(() => {
  initTag.value = true;
  console.log('[IAMNC3001S01] onMounted - Init tag ', initTag.value);
  initFormData();
});

onActivated(() => {
  console.log('[IAMNC3001S01] onActivated ');
  if (initTag.value) {
    return;
  }
  // 檢查快取是否被清除，需要重新初始化
  const hasCache =
    branchCodeList.value.length > 0 && applNoList.value.length > 0 && exmLevelList.value.length > 0;
  if (!hasCache) {
    initFormData();
  }
});

onUnmounted(() => {
  console.log('[IAMNC3001S01] onUnmounted - 銷毀組件');
});

// useListPage
const queryPayload = ref({
  exmlevel: '',
  branchCode: '',
  loginBranchCode: '',
  loginUserId: '',
  loginOuId: '',
  mgrOuId: '',
  applyNo: '',
  caseProcStatus: '',
  ownExmA1: '',
  pageIndex: 1,
  pageSize: 20
});

const { list, totalCount, pageIndex, pageSize, isLoading, refresh, handlePageChange } = useListPage(
  async (params) => {
    const payload = {
      exmlevel: formData.exmLevel,
      branchCode: formData.branchCode,
      loginBranchCode: authContext.branchCode,
      loginUserId: authContext.userId,
      loginOuId: formData.loginOuId,
      mgrOuId: formData.mgrOuID,
      applyNo: formData.applyNo,
      caseProcStatus: formData.caseProcStatus,
      ownExmA1: formData.ownExmA1,
      pageIndex: params.pageIndex || 1,
      pageSize: params.pageSize || 20
    };

    if (!payload.loginOuId) {
      return { success: true, data: null }; // data: null 讓 useListPage 靜默跳過，不顯示「查無資料」
    }

    return await iamnc3001.getPermissionReviewCasesList(payload);
  },
  queryPayload.value.pageSize
);

// 只計算可勾選列（排除 removeMark=Y）
const selectableRows = computed(() => list.value.filter((row) => row.removeMark !== 'Y'));

// 半選狀態
const isIndeterminate = computed(() => {
  const sel = selectedItems.value.length;
  const total = selectableRows.value.length;
  return sel > 0 && sel < total;
});

// 點表頭全選/取消全選
const toggleSelectAll = () => {
  if (selectAll.value) {
    selectedItems.value = [...selectableRows.value];
  } else {
    selectedItems.value = [];
  }
};

// 手動勾選列時，同步表頭全選狀態
watch(
  [selectedItems, selectableRows],
  () => {
    const total = selectableRows.value.length;
    const sel = selectedItems.value.length;

    if (total === 0) {
      selectAll.value = false;
      return;
    }

    selectAll.value = sel === total;
  },
  { deep: true }
);

watch(
  () => mgrOuIDList.value,
  () => {
    query();
  },
  { deep: true }
);
// 查詢（刷新資料時，清掉勾選避免誤送）
const query = () => {
  selectedItems.value = [];
  selectAll.value = false;
  pageIndex.value = 1;
  refresh();
};

// Add select function for DisplayTable component
// const select = (item) => {
//   // Handle row selection if needed
//   console.log('Selected item:', item);
// };

const initFormData = async () => {
  try {
    isLoading.value = true;
    loadingStore.show('資料載入中...');
    const payload = {
      userId: authContext.userId,
      branchCode: authContext.branchCode
    };

    const res = await iamnc3001.getInitData(payload);

    branchCodeList.value = res.data.branchCodeList.map((e) => ({
      value: e.value,
      label: `${e.value}-${e.label}`
    }));

    applNoList.value = res.data.selApplyNoList.map((e) => ({
      value: e.value,
      label: `${e.label}`
    }));

    applNoList.value.unshift({ value: '', label: '全部' });

    exmLevelList.value = res.data.selReviewLevelList.map((e) => ({
      value: e.value,
      label: `${e.label}`
    }));

    if (applNoList.value.length > 0) {
      formData.applyNo = applNoList.value[0].value;
    }

    formData.ownExmA1 = res.data.ownExmA1;
    formData.loginOuId = res.data.loginOuId;
    await getApplyNoDate();
    await getmgrOuIDListDropdown();

    await nextTick(() => {
      query();
    });
    isLoading.value = false;
    loadingStore.hide();
  } catch (error) {
    alertStore.show(`初始化資料載入失敗:${error.message}`, 'danger');
    isLoading.value = false;
    loadingStore.hide();
  }
};

const getmgrOuIDListDropdown = async () => {
  try {
    const payload = {
      branchCode: formData.branchCode,
      loginUserId: authContext.userId,
      reviewlevel: formData.exmLevel
    };

    if (!payload.branchCode || !payload.reviewlevel) {
      return;
    }

    const res = await iamnc3001.getMgrOuIDList(payload);

    mgrOuIDList.value = res.data.map((e) => ({
      value: e.value,
      label: `${e.value}-${e.label}`
    }));
  } catch (error) {
    alertStore.show(`獲取處理狀況列表失敗：${error.message}`, 'danger');
  }
};

const getApplyNoDate = async () => {
  try {
    if (formData.applyNo === '') {
      // 預設日期改為三個月前到今天;
      const today = new Date();
      const threeMonthsAgo = new Date(today);
      formData.SDate = `${threeMonthsAgo.getFullYear() - 1911}/${String(threeMonthsAgo.getMonth() - 2).padStart(2, '0')}/${String(threeMonthsAgo.getDate()).padStart(2, '0')}`;
      formData.EDate = `${today.getFullYear() - 1911}/${String(today.getMonth() + 1).padStart(2, '0')}/${String(today.getDate()).padStart(2, '0')}`;
    } else {
      if (!formData.applyNo) {
        isSubmit.value = true;
        return;
      }

      const res = await iamnc3001.getApplyNoDate(formData.applyNo);

      if (res.data !== null) {
        formData.SDate = res.data.sDate;
        formData.EDate = res.data.eDate;
      }
    }

    if (isRocBeforeToday(formData.EDate)) {
      isSubmit.value = true;
      alertStore.show('已過確認期限', 'warning');
    } else {
      isSubmit.value = false;
    }
  } catch (error) {
    isSubmit.value = true;
    alertStore.show(`獲取批次日期失敗：${error.message}`, 'danger');
  }
};

const resetForm = async () => {
  formData.branchCode = defaultData.branchCode;
  formData.caseProcStatus = defaultData.caseProcStatus;
  formData.exmLevel = defaultData.exmLevel;
  formData.SDate = defaultData.SDate;
  formData.EDate = defaultData.EDate;
  selectedItems.value = [];
  selectAll.value = false;
  list.value.length = 0;
  initFormData();
};

function rocToAd(dateStr) {
  const [y, m, d] = dateStr.split('/').map(Number);
  return new Date(y + 1911, m - 1, d);
}

function isRocBeforeToday(rocDate) {
  const aDate = rocToAd(rocDate);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  return aDate < today;
}

const go3001S02 = (batchNo, applyNo, exmLevel, sDate, eDate) => {
  const ctx = {
    batchNo,
    applyNo,
    exmLevel,
    sDate,
    eDate,
    ts: Date.now(),
    ttlMs: 1 * 60 * 1000
  };

  localStorage.setItem('IAMNC3001S02_CTX', JSON.stringify(ctx));
  router.push({ name: 'IAMNC3001S02' });
  // router.push({ name: 'IAMNC3001S02', query: { batchNo, applyNo, exmLevel, sDate, eDate } });
};

// 確認
const submit = async () => {
  try {
    isLoading.value = true;
    loadingStore.show();

    if (selectedItems.value.length === 0) {
      alertStore.show('請先勾選要確認的資料列', 'warning');
      isLoading.value = false;
      loadingStore.hide();
      return;
    }

    const payload = selectedItems.value.map((row) => ({
      applyNo: row.flowProcNo,
      thisReviewOrder: row.reviewOrder
    }));

    const response = await iamnc3001.submitOK(payload);

    if (response.result && response && response.data) {
      // 成功後清空特定快取（保留登入資訊）
      // 清除系統相關快取
      sessionStorage.removeItem('systemOptions');
      sessionStorage.removeItem('branchCodeOptions');
      sessionStorage.removeItem('roleOptions');
      sessionStorage.removeItem('ouOptions');
      if (response.data.isFlowClose) {
        isLoading.value = false;
        loadingStore.hide();
        alert.show('確認完成');
        query();
      } else {
        isLoading.value = false;
        loadingStore.hide();
        alert.show('確認完成');
      }
    } else {
      isLoading.value = false;
      loadingStore.hide();
      alert.show(response.message || '確認失敗', 'danger');
    }
  } catch (error) {
    isLoading.value = false;
    loadingStore.hide();
    alertStore.show(`確認失敗：${error.message}`, 'danger');
  }
};
</script>

<style lang="scss" scoped>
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

.table tr td .btn {
  margin: 0;
  width: fit-content;
  height: fit-content;
}
</style>
