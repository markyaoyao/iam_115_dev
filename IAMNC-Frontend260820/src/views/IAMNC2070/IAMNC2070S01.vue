<template>
  <div>
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="responsive-form triple-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="userKind">應用系統</label>
                <BaseSelect
                  v-model="formData.systemId"
                  :options="systemOptions"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  :disabled="controlDisabled.cmdSystemId"
                  @blur="validateField('systemId')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="funcCode">程式功能代號</label>
                <BFormInput
                  id="funcCode"
                  v-model="formData.funcCode"
                  maxlength="20"
                  :class="{ 'is-invalid': validationErrors.funcCode }"
                  @blur="onUserIdBlur"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="funcName">程式功能名稱</label>
                <BFormInput
                  id="funcName"
                  v-model="formData.funcName"
                  maxlength="20"
                  :class="{ 'is-invalid': validationErrors.funcName }"
                  disabled
                />
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form single-column">
              <div class="form-pair textarea-pair">
                <label class="pair-label is-required" for="applyDesc">申請原因說明</label>
                <div class="d-flex align-items-end gap-2">
                  <BFormTextarea
                    id="applyDesc"
                    v-model="formData.applyDesc"
                    rows="2"
                    type="text"
                    :disabled="controlDisabled.cmdApplyDesc"
                    required
                  />
                  <BButton
                    id="showApplReasonPhrases"
                    :disabled="controlDisabled.cmdbtnPhrase"
                    @click="showApplReasonPhrases(true)"
                  >
                    片語
                  </BButton>
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24">
            <div class="responsive-form double-column">
              <div class="form-pair">
                <label class="pair-label">請勾選申請項目</label>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" class="pl-72">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <div class="inline-flex-group gap-2">
                  <BFormCheckbox
                    input-class="me-0"
                    id="whiteFlagMark"
                    v-model="formData.whiteFlagMark"
                    :disabled="controlDisabled.cmdWhiteFlagMark || formData.userKind === '0'"
                    @update:modelValue="onWhiteListChange"
                  />
                  <label class="pair-label wide-label">同仁稽核型態</label>
                  <BFormRadioGroup
                    id="auditType"
                    v-model="formData.auditType"
                    :options="auditTypeOptions"
                    name="auditType"
                    style="display: flex"
                  />
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="24" class="pl-72">
            <div class="responsive-form single-column">
              <div class="form-pair">
                <div class="inline-flex-group gap-2">
                  <BFormCheckbox
                    input-class="me-0"
                    id="whiteFlagMark"
                    v-model="formData.whiteFlagMark"
                    :disabled="controlDisabled.cmdWhiteFlagMark || formData.userKind === '0'"
                    @update:modelValue="onWhiteListChange"
                  />
                  <label class="pair-label wide-label">是否為權責設定作業</label>
                  <BFormRadioGroup
                    id="isAuthFunction"
                    v-model="formData.isAuthFunction"
                    :options="isAuthFunctionOptions"
                    name="isAuthFunction"
                    @change="onIsAuthFunctionChange"
                  />
                </div>
              </div>
            </div>
          </BaseCol>

          <BaseCol :span="2"></BaseCol>

          <BaseCol
            v-if="formData.isAuthFunction && branchOuOptionsKey > 0"
            :key="branchOuOptionsKey"
            :span="12"
          >
            <table class="table table-bordered align-middle">
              <thead>
                <tr>
                  <th v-for="column in authFunTableColumns" :key="column.key" :style="column.style">
                    {{ column.title }}
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="(item, index) in branchOuOptions"
                  :key="`${item.branchCode}-${branchOuOptionsKey}-${index}`"
                >
                  <td>
                    <label :for="`chk-${item.branchCode}`"
                      >{{ item.branchCode }}-{{ item.branchName }}</label
                    >
                  </td>
                  <td class="select-cell">
                    <div class="select-wrapper">
                      <BaseSelect
                        :id="`sel-${item.branchCode}`"
                        :model-value="item.selectedOuId"
                        :options="item.ouOptions"
                        :clearable="false"
                        :searchable="false"
                        @update:model-value="(val) => updateBranchOu(index, val)"
                      />
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </BaseCol>
        </BaseRow>

        <BaseInfoPanel :form-data="formData" />
      </BaseForm>
    </div>

    <div class="case_btn_group my-4">
      <FormActionButtons
        :disabled="finalControlDisabled"
        :buttonLoading="buttonLoading"
        @submit="submit"
        @delete="deleteApplicationByKey"
        @query="openModal"
        @clear="clear"
        @back="$router.back()"
      />
    </div>
    <!-- 審查流程彈窗 -->
    <BModal v-model="isFlowModalVisible" :size="'xl'" :title="'電子表單流程'" no-footer>
      <ReviewFlowContent :formData="formData" :reviewFlowStep="reviewFlowStep" />
    </BModal>
    <!-- 片語彈窗 -->
    <BModal v-model="isPhraseVisible" size="lg" no-footer @hidden="handlePhrasesModalCancel">
      <BTable
        :items="applReasonPhrases"
        :fields="tableColumns"
        hover
        responsive
        @row-clicked="handlePhrasesModalSelect"
      />
      <div class="text-center">
        <BButton variant="secondary" @click="handlePhrasesModalCancel"> 取消 </BButton>
      </div>
    </BModal>

    <!-- <BModal v-model="isUserSelectModalVisible" size="xl" title="選取人員" no-footer>
      <UserCopyPanel
        ref="userCopyPanelRef"
        v-model:role-list="userListOfSameUnit"
        v-model:selected-role-list="formData.selectedList"
        :onRoleKindChange="onRoleKindChange"
        :init-pulse="initPulse"
        :ouList="ouList"
        :formData="formData"
        :controlDisabled="controlDisabled"
      />

      <div class="d-flex justify-content-center gap-2 mt-3">
        <BButton variant="outline-success" @click="confirmUserSelect"> 確認 </BButton>

        <BButton variant="outline-success" @click="cancelUserSelect"> 取消 </BButton>
      </div>
    </BModal> -->
    <!-- 查詢視窗 -->
    <BaseQueryModal
      v-model:visible="isModalVisible"
      title="使用者權限申請查詢"
      url="IAMNC2060S02"
      :fields="fields"
      :query="query"
      @select="handleSelectQuery"
    />
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC2060S01'
});
import { ref, reactive, computed, onMounted, onActivated } from 'vue';
import { authContext } from '@/stores/auth';
import { iamnc2060, iamnc1010 } from '../../api/modules/request';
import BaseInfoPanel from '@/components/common/Panel/BaseInfoPanel.vue';
// import UserCopyPanel from '../../components/common/Modal/UserCopyModal.vue/index.js';
import { useReviewFlow } from '@/composables/useReviewFlow.js';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import { useLoadingStore } from '@/stores/loadingStore';
import dayjs from 'dayjs';

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

const initPulse = ref(0);
const alertStore = useAlertStore();
const loadingStore = useLoadingStore();

const isUserSelectModalVisible = ref(false);
const selectedListBackup = ref([]);

const selectedUserText = computed(() => {
  if (!formData.selectedList || formData.selectedList.length === 0) {
    return '';
  }

  return formData.selectedList.map((item) => item.label || item.value).join('；');
});

const openUserSelectModal = () => {
  selectedListBackup.value = JSON.parse(JSON.stringify(formData.selectedList || []));
  isUserSelectModalVisible.value = true;
};

const confirmUserSelect = () => {
  selectedListBackup.value = [];
  isUserSelectModalVisible.value = false;
};

const cancelUserSelect = () => {
  formData.selectedList = JSON.parse(JSON.stringify(selectedListBackup.value || []));
  selectedListBackup.value = [];
  isUserSelectModalVisible.value = false;
};

// UserCopyPanel 的 ref
const userCopyPanelRef = ref(null);

// SearchStore - 用於從 S02 帶資料回來
const searchStore = useSearchStore();

const Pagesize = ref(10);

// 同單位人員清單
const userListOfSameUnit = ref([]);
const orgRoleList = ref([]); // 原始的單位人員列表
const ouList = ref([]);

// 生命週期標記：防止重複初始化
const isMounted = ref(false);

const branchOuOptions = ref([]); // 業務組選項
const branchOuOptionsKey = ref(0); // 用於強制重新渲染的 key

//  初始表單資料
const defaultData = {
  systemId: 'MED3',
  applyType: null,
  applyDate: null,
  applyNo: null,
  flowStatus: null,
  submitBranchCode: null,
  submitBranchName: '',
  submitterId: null,
  submitterName: '',
  submitOuId: null,
  submitOuName: '',
  selOuID: null,
  approvalDate: null,
  applyDesc: '前次登入醫療資訊系統，至今已逾180天。',
  accountEnabled: 'Y', // checkbox default (帳戶啟用: Y / N)
  selectedList: [],
  thisFlowOrder: null,
  thisFlowOrderName: null,
  orgLevelId: null,
  branchCode: null,
  auditType: '0',
  isAuthFunction: false
};

const formData = reactive({ ...defaultData });
const branchCodeList = ref([]);
const systemOptions = ref([]);
const auditTypeOptions = ref([
  { text: '不留Log', value: '0' },
  { text: '留Log、原因預設', value: '1' },
  { text: '留Log、留原因', value: '2' },
  { text: '留Log、不留原因', value: '3' }
]);

const isAuthFunctionOptions = ref([
  { text: '是', value: true },
  { text: '否', value: false }
]);

// 表格欄位定義 - 對應支援其他分區別
const authFunTableColumns = [
  {
    key: 'branchCode',
    title: '業務組',
    style: { width: '20%', textAlign: 'center' }
  },
  {
    key: 'authUnit',
    title: '權責單位',
    style: { width: '75%', textAlign: 'center' }
  }
];

// ====== 查詢彈跳視窗 ======
import BaseQueryModal from '@/components/common/Modal/BaseQueryModal.vue';
import { fieldMap } from '../../config/fieldMap.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';

const dynamicOptions = reactive({});
dynamicOptions.value = { branchCodeList };
const { openModal, fields, isModalVisible } = useQueryModalConfig(
  fieldMap,
  'IAMNC2060S01',
  dynamicOptions
);

// ====== CRUD 按鈕群組 ======
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
// 按鈕控制
import { useControlState } from '../../composables/useControlState.js';
import { controlDisableMaps } from '@/views/IAMNC2060/composables/controlDisableMaps.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';

const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2060);

// 按鈕覆蓋系統
const buttonOverrides = reactive({});

// 最終的按鈕禁用狀態（合併基礎狀態和覆蓋狀態）
const finalControlDisabled = computed(() => {
  return {
    ...controlDisabled,
    ...buttonOverrides
  };
});

// 按鈕載入狀態管理 (直接從 controlDisableMaps 提取按鈕名稱)
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2060
);

// ====== 審查流程彈窗 ======
import ReviewFlowContent from '@/components/common/Modal/ReviewFlowModalContent.vue';
// 控制審查流程狀態彈窗
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);

const isFlowModalVisible = ref(false);
const handleQueryFlow = async () => {
  await executeWithLoading('cmdQueryFlow', async () => {
    await queryReviewFlow();
    isFlowModalVisible.value = true;
  });
};

// ======= 片語視窗 =======
import { usePhraseTable } from '../../composables/usePhraseTable.js';

const {
  isPhraseVisible,
  applReasonPhrases,
  tableColumns,
  handlePhrasesModalSelect,
  handlePhrasesModalCancel,
  showApplReasonPhrases
} = usePhraseTable(formData);

// 更新業務組的 selectedOuId (用於 BaseSelect 的 @update:model-value)
function updateBranchOu(index, selectedOuId) {
  branchOuOptions.value[index].selectedOuId = selectedOuId;
  branchOuOptionsKey.value = Date.now(); // 強制重新渲染
  console.log('');
}

function onIsAuthFunctionChange() {
  if (formData.isAuthFunction) {
    clearBranchSelections();
  }
}

// 初始化表單
const initFormData = async () => {
  loadingStore.show('載入初始資料中...');
  try {
    const payload = {
      userId: authContext.userId,
      branchCode: authContext.branchCode
    };

    const res = await iamnc2060.getInitData(payload);

    // 處理branchCode的label
    branchCodeList.value = res.data.branchCodeList.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });

    // QueryModal 的branchCode 動態下拉
    dynamicOptions.branchCode = branchCodeList.value;
    // 處理ouList 的label
    ouList.value = res.data.organizationList.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });
    ouList.value.unshift({
      value: res.data.userInfo.ouId,
      label: '同填表人組織單位',
      ouName: res.data.userInfo.ouName // 填表人組織單位名稱
    });

    formData.branchCode = authContext.branchCode;
    formData.submitBranchCode = res.data.userInfo.branchCode;
    formData.submitBranchName = res.data.branchCodeList.find(
      (e) => e.value === res.data.userInfo.branchCode
    )?.label;
    // 填表人 ID/姓名固定用 authContext（完整名字），避免 API 回傳遮蔽版覆蓋
    formData.submitterId = authContext.userId;
    formData.submitterName = authContext.userName;
    formData.submitOuId = res.data.userInfo.ouId;
    formData.submitOuName = res.data.userInfo.ouName;
    formData.selOuID = res.data.userInfo.ouId;
    formData.orgLevelId = res.data.userInfo.orgLevelId; // 申請人職等

    const today = dayjs().format('YYYY-MM-DD');
    formData.applyDate = formatTaiwanDate(today);

    // 取得組織單位人員列表
    getOuUserList();
  } catch (error) {
    console.log('取得初始化資料發生問題：', error);
  } finally {
    loadingStore.hide();
  }
};

// 載入業務組與權責單位選項
const loadBranchOuOptions = (branchOuOptionsData) => {
  if (!branchOuOptionsData) {
    return false;
  }

  // 過濾並處理業務組資料
  branchOuOptions.value = branchOuOptionsData
    .filter((b) => !shouldExcludeBranch(b.branchName)) // 排除特定的業務組
    .map((b) => ({
      branchCode: b.branchCode,
      branchName: b.branchName,
      ouOptions: (b.ouOptions || b.OuOptions || []).map((item) => ({
        value: item.value,
        label: `${item.value} - ${item.label}`
      })),
      checked: !!b.checked,
      selectedOuId: b.selectedOuId || ''
    }));

  return true;
};

// 取得組織單位人員列表
const getOuUserList = async () => {
  try {
    const payload = {
      branchCode: authContext.branchCode,
      orgOuID: ouList.value.map((e) => (e.value !== 'ZZZZZZ' ? e.value : formData.submitOuId)),
      submitBranchCode: formData.submitBranchCode,
      userId: ''
    };

    const res = await iamnc2060.getSameUnitUserList(payload);

    if (res.message === 'Success') {
      orgRoleList.value = [...res.data];

      // 處理 Default 同單位人員列表 的label
      userListOfSameUnit.value = res.data
        .filter((item) => item.ouId === formData.submitOuId)
        .map((e) => {
          return { value: e.userId, label: `${e.userId}-${e.userName}` };
        });
    }
  } catch (error) {
    console.log('取得組織單位人員發生問題：', error);
  }
};

// 取得已選取使用者列表
const getSelectedUserList = async () => {
  try {
    const payload = {
      applyNo: formData.applyNo
    };
    const res = await iamnc2060.getSelUserList(payload);

    if (res.result) {
      formData.selectedList = res.data.map((e) => {
        return { value: e.userId, label: `${e.userId}-${e.userName}` };
      });
    }
  } catch (error) {
    console.log('取得已選取使用者列表發生問題：', error);
  }
};

// 切換組織單位選擇下拉選單時，顯示對應單位的人員選單
const onRoleKindChange = async (data) => {
  formData.selOuID = data;
  const roleList = [...orgRoleList.value];

  // 先移除已選擇的人員
  if (formData.selectedList.length > 0) {
    formData.selectedList.forEach((i) => {
      const idx = roleList.findIndex((e) => e.userId === i.value);
      if (idx > -1) {
        roleList.splice(idx, 1);
      }
    });
  }

  userListOfSameUnit.value.length = 0;
  userListOfSameUnit.value = roleList
    .filter((item) => item.ouId === data)
    .map((e) => {
      return { value: e.userId, label: `${e.userId}-${e.userName}` };
    });
};

// 格式化台灣日期
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

const handleSelectQuery = async (raw) => {
  if (!raw) {
    return; // 靜默返回
  }
  console.log('[IAMNC2060S01] handleSelectQuery 收到資料:', raw);

  let payload = null;

  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
    queryStatus.value = 'HasData';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2060S01] 來源: S02 列表頁', payload);
  }
  // --- 2. BaseQueryModal 回來 ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[IAMNC2060S01] 來源: QueryModal', payload);
  }
  // --- 3. 直接傳入單筆資料（兼容性處理）---
  else if (raw.applyNo) {
    payload = raw;
    queryStatus.value = 'HasDatum';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2060S01] 來源: 直接資料', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.warn('[IAMNC2060S01] 無法解析資料結構:', raw);
    return; // 沒有可用資料，靜默返回
  }

  try {
    const dropdownData = searchStore.dropdownData;

    if (branchCodeList.value.length === 0) {
      Object.assign(branchCodeList.value, dropdownData.branchCodeList);
    }

    // 從 branchCodeList 取得申請人原屬分區別對應的中文名稱
    const usrBranchCodeData = dropdownData.branchCodeList.filter(
      (e) => e.value === payload.submitBranchCode
    );
    const branchName = usrBranchCodeData[0].label.split('-')[1];
    formData.submitBranchName = branchName;

    // 從 ouList 取得申請人原隸屬單位對應的中文名稱
    const usrOuData = dropdownData.ouList.filter((e) => e.value === payload.submitOuId);
    formData.submitOuName = usrOuData[0].ouName;

    formData.applyType = payload.applyType;
    formData.applyDate = payload.applyDate;
    formData.applyNo = payload.applyNo;
    formData.thisFlowOrder = payload.reviewStatus;
    formData.thisFlowOrderName = payload.reviewStatusName;
    formData.submitBranchCode = payload.submitBranchCode;
    formData.submitterId = payload.submitUserId;
    formData.submitterName = payload.submitUserName;
    formData.submitOuId = payload.submitOuId;
    formData.selOuID = payload.submitOuId;
    formData.approvalDate = payload.decideDate;
    formData.applyDesc = payload.applyDesc;
    formData.accountEnabled = payload.idEnable;
    formData.selectedList = [];

    // 處理權責設定作業的業務組選擇
    if (formData.isAuthFunction && payload.mgrOuIdList && payload.mgrOuIdList.length > 0) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1020S01] handleQuerySelection - 處理業務組選擇', payload.mgrOuIdList);

      // 先清空表格（設置 key 為 0 會卸載表格）
      branchOuOptionsKey.value = 0;

      // 使用 nextTick 替代 setTimeout，確保 Vue 更新完成
      setTimeout(() => {
        // eslint-disable-next-line no-console
        console.log('[IAMNC1020S01] handleQuerySelection - 開始更新業務組選擇');
        console.log('[IAMNC1020S01] branchOuOptions.value:', branchOuOptions.value);

        // 更新資料 - 使用索引來更新以觸發響應式
        payload.mgrOuIdList.forEach((mgrOu) => {
          const index = branchOuOptions.value.findIndex(
            (b) => String(b.branchCode) === String(mgrOu.branchCode)
          );

          // eslint-disable-next-line no-console
          console.log(
            `[IAMNC1020S01] 處理業務組 ${mgrOu.branchCode}, ouId: ${mgrOu.ouId}, index: ${index}`
          );

          if (index !== -1) {
            const branch = branchOuOptions.value[index];
            if (branch.ouOptions) {
              const ouExists = branch.ouOptions.some(
                (ou) => String(ou.value) === String(mgrOu.ouId)
              );

              // eslint-disable-next-line no-console
              console.log(`[IAMNC1020S01] ouId ${mgrOu.ouId} 存在: ${ouExists}`);

              if (ouExists) {
                // 使用索引直接更新，確保響應式
                branchOuOptions.value[index].checked = true;
                branchOuOptions.value[index].selectedOuId = mgrOu.ouId;
                // eslint-disable-next-line no-console
                console.log(
                  `[IAMNC1020S01] 已更新業務組 ${mgrOu.branchCode}: checked=true, selectedOuId=${mgrOu.ouId}`
                );
              }
            }
          }
        });

        // 重新掛載表格
        branchOuOptionsKey.value = Date.now();
        // eslint-disable-next-line no-console
        console.log(
          '[IAMNC1020S01] handleQuerySelection - 業務組選擇更新完成，key:',
          branchOuOptionsKey.value
        );
      }, 100); // 增加延遲到 100ms
    } else if (!formData.isAuthFunction) {
      // eslint-disable-next-line no-console
      console.log('[IAMNC1020S01] handleQuerySelection - 非權責設定作業，清空業務組選擇');
      // 非權責設定作業，清空業務組選擇
      clearBranchSelections();
    }

    // 清空按鈕覆蓋狀態
    Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

    // 判斷是否來自列表頁面
    const isFromListPage = raw.selectedApplyData && raw.isFromListPage;

    // 按鈕控制邏輯
    if (isFromListPage) {
      // 1. 從列表頁進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (payload.reviewStatus !== 'A1') {
        // 2. 從列表頁 + flowStatus !== 'A1' - 回前畫面啟用, 刪除禁用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = true;
      } else {
        // 3. 從列表頁 + flowStatus == 'A1' - 兩者都啟用
        buttonOverrides.cmdBack = false;
        buttonOverrides.cmdDel = false;
      }
    } else {
      // 4. 直接輸入進入 - 新增按鈕禁用
      buttonOverrides.cmdIns = true;

      if (payload.reviewStatus !== 'A1') {
        // 5. 直接輸入 + flowStatus !== 'A1' - 兩者都禁用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = true;
      } else {
        // 6. 直接輸入 + flowStatus == 'A1' - 回前畫面禁用, 刪除啟用
        buttonOverrides.cmdBack = true;
        buttonOverrides.cmdDel = false;
      }
    }

    // 取得已選取使用者列表
    await getSelectedUserList();
  } catch (error) {
    console.error('[IAMNC2030S01] handleSelectQuery error:', error);
  }
};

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

// 查詢應用系統清單
const systemListQuery = async () => {
  const params = {
    pageIndex: 1,
    pageSize: 200
  };

  try {
    const response = await iamnc1010.query(params);
    loadSystemOptions(response.data.items);
  } catch (err) {
    const errorMessage = getErrorMessage(err.response?.data || err, '查詢失敗');
    alertStore.show(errorMessage, 'danger');
    return null;
  }
};

// 載入系統清單
const loadSystemOptions = (systemList) => {
  if (!systemList) {
    return false;
  }

  systemOptions.value = systemList.map((item) => ({
    value: item.systemId,
    label: `${item.systemId} - ${item.systemName}`
  }));
  return true;
};

function clearBranchSelections() {
  if (!Array.isArray(branchOuOptions.value)) {
    return;
  }
  branchOuOptions.value = branchOuOptions.value.map((branch) => ({
    branchCode: branch.branchCode,
    branchName: branch.branchName,
    ouOptions: [...branch.ouOptions],
    checked: false,
    selectedOuId: ''
  }));
  // 更新 key 強制重新渲染
  branchOuOptionsKey.value += 1;
}

// ======== 表單欄位驗證 ========
const validationErrors = reactive({
  applyDesc: '',
  selectedList: '',
  systemId: false
});

const validateField = (field) => {
  switch (field) {
    case 'systemId':
      validationErrors.systemId = !formData.systemId || formData.systemId.trim() === '';
      break;
    case 'applyDesc':
      validationErrors.applyDesc =
        formData.applyDesc.trim() === '' ? '「申請原因說明」欄位不可空白' : '';
      break;
    case 'selectedList':
      validationErrors.selectedList =
        formData.selectedList.length === 0 ? '「已選取使用者」無任何申請項目' : '';
      break;
  }
};

// ========= 事件 Handler ========
//  新增
const submit = async () => {
  // 表單欄位驗證
  validateField('applyDesc');
  validateField('selectedList');
  const existError = Object.values(validationErrors).some((value) => value.length > 0);
  if (existError) {
    alertStore.show('請檢查必填欄位', 'warning');
    return;
  }
  executeWithLoading('cmdIns', async () => {
    try {
      loadingStore.show();
      const selRolesList = [];
      formData.selectedList.forEach((e) => {
        selRolesList.push(e.value);
      });
      const payload = {
        isNewFlowCase: true,
        formType: 'R',
        applyType: 'A',
        branchCode: formData.submitBranchCode,
        applyDesc: formData.applyDesc,
        systemId: 'IAM',
        multiUserMark: formData.selectedList.length > 1 ? true : false,
        jointReviewMark: false,
        applyerOuId: formData.submitOuId,
        applyerId: formData.submitterId,
        selectedUsersId: selRolesList,
        selectedRolesId: [],
        submitterId: formData.submitterId,
        submitBranchCode: formData.submitBranchCode,
        submitOuId: formData.submitOuId,
        submitOrgLevelId: formData.orgLevelId,
        idEnable: formData.accountEnabled === 'Y' ? true : false
      };

      const res = await iamnc2060.addRactiveApplication(payload);
      if (res.result) {
        alertStore.show('送出申請單成功!', 'success');
        formData.applyNo = res.data.applyNo;
        formData.thisFlowOrder = res.data.thisFlowOrder;
        formData.thisFlowOrderName = res.data.thisFlowOrderName;

        queryStatus.value = 'SuccessInsert';
      }
    } catch (error) {
      console.log('新增申請作業發生問題：', error);
    } finally {
      loadingStore.hide();
    }
  });
};
// 清除
const clear = async (action) => {
  // 清空相關列表
  userListOfSameUnit.value = [];

  // 清空驗證錯誤
  Object.keys(validationErrors).forEach((key) => {
    validationErrors[key] = '';
  });

  // 重置狀態
  queryStatus.value = 'Init';

  // 清空按鈕覆蓋狀態
  Object.keys(buttonOverrides).forEach((key) => delete buttonOverrides[key]);

  // 完整重置表單資料為預設值
  Object.assign(formData, {
    ...defaultData,
    selectedList: [] // 確保陣列被清空而不是共用參考
  });

  // 清空 UserCopyPanel 組件內的搜尋輸入框
  if (userCopyPanelRef.value) {
    userCopyPanelRef.value.clearSearchInput();
  }

  // 重新初始化表單資料（會設定登入者資訊和日期）
  if (action === 'delete') {
    initFormData();
  } else {
    await initFormData();
    alertStore.show('表單已清除', 'success');
  }
};
// 刪除
const deleteApplicationByKey = async () => {
  if (formData.applyNo === '' || formData.applyNo === null) {
    alertStore.show('請先選擇要刪除的申請單', 'warning');
    return;
  }
  // ✅ 確認刪除對話框
  const confirmed = window.confirm(
    `確定要刪除申請單「${formData.applyNo}」嗎？\n\n` +
      `申請日期：${formData.applyDate || '未知'}\n` +
      `申請人：${formData.submitterName || '未知'} (${formData.submitterId || '未知'})\n` +
      `申請類型：恢復使用\n\n` +
      `此操作無法復原，請確認！`
  );

  if (!confirmed) {
    return; // 使用者取消刪除
  }
  executeWithLoading(
    'cmdDel',
    async () => {
      try {
        const res = await iamnc2060.deleteRactiveApplication(formData.applyNo);

        if (res.result && res) {
          alertStore.show('刪除成功', 'success');

          // 刪除成功後，清除表單
          clear('delete');
        } else {
          const errorMessage = res.message ? res.message : '刪除失敗';
          alertStore.show(errorMessage, 'danger');
        }
      } catch (error) {
        const errorMessage = error.response?.data?.message || error.message || '刪除失敗';
        alertStore.show(errorMessage, 'danger');
      }
    },
    50
  );
};
// 查詢
const query = async (payload) => {
  try {
    const params = {
      branchCode: payload.branchCode,
      applyNo: payload.applyNo,
      ApplySDay: payload.ApplySDay,
      ApplyEDay: payload.ApplyEDay,
      includeDecided: payload.isApproved ? true : false,
      loginUserId: authContext.userId,
      pageIndex: 1,
      pageSize: Pagesize.value
    };

    const res = await iamnc2060.getAcountReactiveApplyList(params);

    // 檢查 API 回應是否成功
    if (res.result === true) {
      // 查詢成功
      if (res.data != null) {
        const items = res.data.items || [];
        const totalCount = res.data.totalCount || 0;

        // 檢查是否有資料
        if (totalCount === 0 || items.length === 0) {
          // 查無資料 - 顯示提示訊息
          alertStore.show('查無符合條件的資料', 'info');
          return null; // 返回 null，BaseQueryModal 會關閉
        }

        //  暫存S01上，各個下拉選單資訊到 searchStore
        const ddlData = {
          branchCodeList: branchCodeList.value,
          ouList: ouList.value
        };
        searchStore.setDropdownDataData(ddlData);

        // 有資料 - 返回給 BaseQueryModal 處理
        return {
          data: res.data,
          totalCount,
          params
        };
      } else {
        // res.data 為 null - 查無資料
        alertStore.show('查無符合條件的資料', 'info');
        return null;
      }
    } else {
      // 查詢失敗 - 顯示錯誤訊息
      const errorMessage = res.message || '查詢失敗';
      alertStore.show(errorMessage, 'danger');
      return null;
    }
  } catch (error) {
    // 異常錯誤
    const errorMessage = error.response?.data?.message || error.message || '查詢過程中發生錯誤';
    alertStore.show(errorMessage, 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC2060S01] query error:', error);
    return null;
  }
};

// ======== 生命週期 ========
/**
 * 設置 modal callback
 * QueryModal 回填（不跳頁）
 */
const setupModalCallback = () => {
  const owner = 'IAMNC2010S01';
  searchStore.registerModalCallback((data) => {
    handleSelectQuery(data);
  }, owner);
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });
};

onMounted(async () => {
  await initFormData();
  isMounted.value = true;
  // 註冊資料選擇監聽器
  setupModalCallback();

  // 取得應用系統下拉清單
  systemListQuery();
});

const consumeListEvent = () => {
  const event = searchStore.consumePendingEvent();
  if (event) {
    handleSelectQuery(event);
  }
};

/**
 * 組件被激活時（keep-alive 恢復）
 * - 處理從 S02 列表頁面帶回的資料（使用 pendingEvent）
 * - 重新註冊 modalCallback
 * - 從同模組的子頁面（S02）回來時不重新初始化
 * - 當只是打開/關閉模態框時不重新初始化
 * - cacheManager 已經處理了模組切換時的快取清除
 */
onActivated(() => {
  scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } });

  // 重新註冊 modalCallback
  setupModalCallback();

  // 如果還沒有完成首次掛載，跳過（避免與 onMounted 重複執行）
  if (!isMounted.value) {
    return;
  }

  // 檢查是否有 pendingEvent（從 S02 回來）
  const hasPendingEvent = searchStore.hasPendingEvent();

  if (hasPendingEvent) {
    // 從同模組的 S02 回來，只回填資料，不重新初始化
    consumeListEvent();
    return;
  }

  // cacheManager 會在模組切換時清除 systemStore
  // 檢查 branchCodeList 是否為空，判斷是否需要重新初始化
  if (branchCodeList.value.length === 0) {
    initFormData();
  }
});
</script>
<style scoped>
.selected-user-row {
  display: flex;
  align-items: center;
  gap: 1rem;
  width: 100%;
}

.required-button-wrap {
  display: inline-flex;
  align-items: center;
  white-space: nowrap;
}

.required-mark {
  color: #dc3545;
  margin-right: 2px;
  font-weight: bold;
}

.selected-user-textarea {
  width: 100%;
}

.wide-label {
  width: fit-content;
  text-align: left;
}

.pl-72 {
  padding-left: 72px;
}
</style>
