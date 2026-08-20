<template>
  <div>
    <!-- 區塊一：人員清單 / 複製 Panel + 基本資訊 + 申請原因 + 複製來源(雙欄) -->
    <div class="fieldset-area">
      <BaseForm>
        <BaseRow :gutter="24">
          <BaseCol :span="24">
            <div class="d-flex flex-row gap-3 ps-3 single-column">
              <div class="form-pair inline-flex-group">
                <label class="pair-label is-required">
                  <BButton
                    type="button"
                    :disabled="controlDisabled.cmdbtnArrow"
                    @click="handleUserCopyModal"
                  >
                    選取人員
                  </BButton>
                </label>
              </div>

              <BFormTextarea
                :model-value="selectedUserText"
                rows="3"
                readonly
                disabled
                placeholder="尚未選取人員"
                class="selected-user-textarea"
              />
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form form-grid double-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="systemId">應用系統</label>
                <!--  @update:model-value="onSystemChange" -->
                <BaseSelect
                  :model-value="formData.systemId"
                  :options="systemOptions"
                  :clearable="false"
                  :searchable="true"
                  :disabled="controlDisabled.cmdSystemList"
                  :class="{ 'is-invalid': validationErrors.systemId }"
                  :menuWidth="'320px'"
                  required
                  @blur="validateField('systemId')"
                />
              </div>
              <div class="form-pair">
                <label class="pair-label is-required" for="copyMethod">複製方法</label>
                <BFormRadioGroup
                  id="copyType"
                  v-model="formData.copyType"
                  :options="copyTypeOptions"
                  name="copyType"
                  class="d-flex flex-row"
                />
              </div>
            </div>
          </BaseCol>
          <BaseCol :span="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
                <label class="pair-label is-required" for="copyOuId">
                  <BButton
                    :disabled="
                      controlDisabled.cmdAuthorizedSearch || buttonLoading.cmdAuthorizedSearch
                    "
                    @click="openCopySourceModal"
                  >
                    複製來源
                  </BButton>
                </label>
                <div class="d-flex gap-3">
                  <BFormInput
                    :model-value="displayCopyUserName"
                    :placeholder="'顯示員編+姓名'"
                    :disabled="true"
                  />
                  <BFormInput
                    :model-value="displayCopyOuName"
                    :placeholder="'顯示單位'"
                    :disabled="true"
                  />
                </div>
                <!-- <BaseSelect
                  v-model="formData.copyOuId"
                  :options="copySourceOuList"
                  :clearable="false"
                  :searchable="false"
                  :disabled="controlDisabled.cmdCopySourceOuList"
                  @update:modelValue="onCopyOuIdChange"
                /> -->
              </div>
              <!-- <div class="form-pair">
                <label class="pair-label is-required" for="copyUserId">複製來源人員</label>
                <div class="inline-flex-group gap-2">
                  <BaseSelect
                    v-model="formData.copyUserId"
                    :options="copySourceUserList"
                    :clearable="false"
                    :searchable="false"
                    :disabled="controlDisabled.cmdCopySourceUserList"
                    required
                  />
                  <BButton
                    :disabled="
                      controlDisabled.cmdAuthorizedSearch || buttonLoading.cmdAuthorizedSearch
                    "
                    @click="queryAuthorizedSearch"
                  >
                    <BSpinner
                      small
                      variant="light"
                      class="me-1"
                      v-if="buttonLoading.cmdAuthorizedSearch"
                    />
                    已授權查詢
                  </BButton>
                </div>
              </div> -->
            </div>
          </BaseCol>
          <BaseCol :gutter="24">
            <div class="responsive-form form-grid single-column">
              <div class="form-pair">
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
                    :disabled="controlDisabled.cmdbtnPhrase || buttonLoading.cmdbtnPhrase"
                    @click="openPhraseModal"
                  >
                    <BSpinner
                      small
                      variant="light"
                      class="me-1"
                      v-if="buttonLoading.cmdbtnPhrase"
                    />
                    片語
                  </BButton>
                </div>
              </div>
            </div>
          </BaseCol>

          <!-- 🔹 fieldset 1：申請基本資料 -->
          <BaseInfoPanel :form-data="formData" />
        </BaseRow>
      </BaseForm>
    </div>

    <!-- 下方功能按鈕 -->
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

    <!-- 人員選取彈窗 -->
    <UserCopyModal v-model:visible="isUserCopyModalVisible" :role-list="userListOfSameUnit" />
    <!-- <BModal v-model="isUserSelectModalVisible" size="xl" title="選取人員" no-footer>
      <UserCopyModal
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

    <!-- 選擇複製來源彈窗 -->
    <BModal v-model="isCopySourceModalVisible" size="xl" title="選擇複製來源" no-footer>
      <div class="fieldset-area mb-3">
        <BaseForm>
          <BaseRow :gutter="20">
            <BaseCol :span="24">
              <div class="responsive-form double-column">
                <div class="form-pair">
                  <label class="pair-label" for="modalCopyOuId">單位別</label>
                  <BaseSelect
                    :model-value="tempCopyOuId"
                    :options="copySourceOuList"
                    :clearable="false"
                    :searchable="true"
                    :menuWidth="'320px'"
                    @update:model-value="onModalCopyOuChange"
                  />
                </div>
                <div class="form-pair">
                  <label class="pair-label" for="modalSearchKeyword">員工姓名</label>
                  <BFormInput
                    id="modalSearchKeyword"
                    v-model="modalSearchKeyword"
                    type="text"
                    placeholder="輸入姓名模糊搜尋"
                    style="width: 320px; max-width: 100%"
                  />
                </div>
              </div>
            </BaseCol>
          </BaseRow>
        </BaseForm>
      </div>

      <BTable
        :items="modalPaginatedUsers"
        :fields="modalUserFields"
        hover
        responsive
        @row-clicked="handleSelectCopySourceUser"
      >
        <template #cell(index)="data">
          {{ (modalCurrentPage - 1) * modalItemsPerPage + data.index + 1 }}
        </template>
      </BTable>

      <!-- 分頁元件 -->
      <BasePagination
        v-if="filteredModalUserList.length > 0"
        :pageIndex="modalCurrentPage"
        :totalPages="modalTotalPages"
        :totalCount="filteredModalUserList.length"
        :startPage="modalStartPage"
        :endPage="modalEndPage"
        @sendGoFirstPage="modalGoFirstPage"
        @sendPrevPage="modalPrevPage"
        @sendItActive="modalItActive"
        @sendNextPage="modalNextPage"
        @sendGoLastPage="modalGoLastPage"
      />

      <div class="text-center mt-3">
        <BButton variant="secondary" @click="closeCopySourceModal"> 取消 </BButton>
      </div>
    </BModal>
    <!-- 查詢視窗 -->
    <BaseQueryModal
      v-model:visible="isModalVisible"
      title="使用者權限申請查詢"
      url="IAMNC2050S02"
      :fields="fields"
      :query="query"
      @select="handleSelectQuery"
    />
    <!-- 已授權項目查詢彈窗 -->
    <AuthorizedItemsModal
      v-model:visible="isAuthorizedItemsVisible"
      :authorized-items="authorizedItemsList"
      :system-options="systemOptions"
      :user-info="currentUserInfo"
      @cancel="handleAuthorizedItemsCancel"
    />
  </div>
</template>

<script setup>
defineOptions({
  name: 'IAMNC2050S01'
});
import { ref, reactive, computed, onMounted, onActivated, watch } from 'vue';
import { authContext } from '@/stores/auth';
import { iamnc2050, iamnc2020 } from '../../api/modules/request';
import UserCopyModal from '../../components/common/Modal/UserCopyModal.vue';
import { useReviewFlow } from '@/composables/useReviewFlow.js';
import { useSearchStore } from '../../stores/searchStore';
import { useAlertStore } from '@/stores/alertStore';
import dayjs from 'dayjs';

// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

// 滾動到頁面頂部的通用函數
import { scrollToTop } from '@/composables/useScrollToTop.js';

// const isLoading = ref(false);
// const loadingText = ref('');
// const initPulse = ref(0);

const isUserSelectModalVisible = ref(false);
const selectedListBackup = ref([]);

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

// ====== 複製來源彈窗相關變數與函數 ======
import BasePagination from '../../components/common/Pagination/BasePagination.vue';

const isUserCopyModalVisible = ref(false);
const isCopySourceModalVisible = ref(false);
const tempCopyOuId = ref('');
const modalUserList = ref([]);
const modalUserFields = ref([
  { key: 'index', label: '項次', style: { width: '10%', textAlign: 'center' } },
  { key: 'ouIdLabel', label: '單位', style: { width: '30%', textAlign: 'center' } },
  { key: 'userId', label: '原編', style: { width: '30%', textAlign: 'center' } },
  { key: 'userName', label: '員工姓名', style: { width: '30%', textAlign: 'center' } }
]);

// 複製來源分頁狀態與計算
const modalCurrentPage = ref(1);
const modalItemsPerPage = ref(10);
const modalSearchKeyword = ref('');

watch(modalSearchKeyword, () => {
  modalCurrentPage.value = 1;
});

const filteredModalUserList = computed(() => {
  if (!modalSearchKeyword.value || modalSearchKeyword.value.trim() === '') {
    return displayModalUserList.value;
  }

  const keyword = modalSearchKeyword.value.trim().toLowerCase();
  return displayModalUserList.value.filter((user) => {
    return user.userName && user.userName.toLowerCase().includes(keyword);
  });
});

const modalTotalPages = computed(() => {
  const pages = Math.ceil(filteredModalUserList.value.length / modalItemsPerPage.value);
  const safePages = pages <= 0 ? 1 : pages;
  return Array.from({ length: safePages }, (_, i) => i + 1);
});

const modalPaginatedUsers = computed(() => {
  const startIndex = (modalCurrentPage.value - 1) * modalItemsPerPage.value;
  return filteredModalUserList.value.slice(startIndex, startIndex + modalItemsPerPage.value);
});

const modalStartPage = computed(() => {
  const totalPageCount = modalTotalPages.value.length;
  if (modalCurrentPage.value + 5 <= totalPageCount) return modalCurrentPage.value;
  if (modalCurrentPage.value + 5 > totalPageCount || modalCurrentPage.value === totalPageCount) {
    return Math.max(1, totalPageCount - 4);
  }
  return 1;
});

const modalEndPage = computed(() => {
  const totalPageCount = modalTotalPages.value.length;
  if (modalCurrentPage.value + 5 <= totalPageCount) {
    return modalCurrentPage.value + 4;
  }
  if (modalCurrentPage.value + 5 > totalPageCount || modalCurrentPage.value === totalPageCount) {
    return totalPageCount;
  }
  return totalPageCount;
});

const modalPrevPage = () => {
  if (modalCurrentPage.value > 1) {
    modalCurrentPage.value--;
  }
};

const modalNextPage = () => {
  if (modalCurrentPage.value < modalTotalPages.value.length) {
    modalCurrentPage.value++;
  }
};

const modalItActive = (page) => {
  modalCurrentPage.value = page === null ? 1 : page;
};

const modalGoFirstPage = () => {
  modalCurrentPage.value = 1;
};

const modalGoLastPage = () => {
  modalCurrentPage.value = modalTotalPages.value.length;
};

const getOuLabel = (ouId) => {
  if (!ouId) return '';
  const ou = copySourceOuList.value.find((e) => e.value === ouId);
  return ou ? ou.label : ouId;
};

const displayCopyOuName = computed(() => {
  return getOuLabel(formData.copyOuId);
});

const displayCopyUserName = computed(() => {
  if (!formData.copyUserId) return '';
  const user = copySourceUserList.value.find((e) => e.value === formData.copyUserId);
  return user ? user.label : formData.copyUserId;
});

const displayModalUserList = computed(() => {
  return modalUserList.value.map((user) => {
    return {
      ...user,
      ouIdLabel: getOuLabel(user.ouId)
    };
  });
});

const handleUserCopyModal = () => {
  isUserCopyModalVisible.value = !isUserCopyModalVisible.value;
};

const openCopySourceModal = async () => {
  tempCopyOuId.value = formData.copyOuId || '';
  modalSearchKeyword.value = ''; // 開啟時重置搜尋關鍵字
  await onModalCopyOuChange(tempCopyOuId.value);
  isCopySourceModalVisible.value = true;
};

const closeCopySourceModal = () => {
  isCopySourceModalVisible.value = false;
};

const onModalCopyOuChange = async (ouId) => {
  tempCopyOuId.value = ouId;
  modalCurrentPage.value = 1; // 切換單位時重置分頁
  modalSearchKeyword.value = ''; // 切換單位時重置搜尋關鍵字
  if (!ouId) {
    modalUserList.value = [];
    return;
  }

  // 檢查是否在快取中已存在該單位人員
  const cachedUsers = orgRoleList.value.filter((item) => item.ouId === ouId);
  if (cachedUsers.length > 0) {
    modalUserList.value = cachedUsers;
  } else {
    try {
      const payload = {
        branchCode: authContext.branchCode,
        orgOuID: [ouId],
        submitBranchCode: formData.submitBranchCode,
        userId: ''
      };
      const res = await iamnc2050.getSameUnitUserList(payload);
      if (res.message === 'Success') {
        modalUserList.value = res.data;
      } else {
        modalUserList.value = [];
      }
    } catch (error) {
      console.error('取得複製來源人員發生問題：', error);
      modalUserList.value = [];
    }
  }
};

const handleSelectCopySourceUser = (row) => {
  if (!row) return;
  formData.copyOuId = row.ouId;

  // 確保此單位的人員在 orgRoleList 中，以便後續同步與快取使用
  const hasDataInCache = orgRoleList.value.some((item) => item.ouId === row.ouId);
  if (!hasDataInCache && modalUserList.value.length > 0) {
    orgRoleList.value = [...orgRoleList.value, ...modalUserList.value];
  }

  extractCopySourceUserList(row.ouId);
  formData.copyUserId = row.userId;

  // 觸發驗證防呆
  validateField('copyOuId');
  validateField('copyUserId');

  isCopySourceModalVisible.value = false;
};

const selectedUserText = computed(() => {
  if (!formData.selectedList || formData.selectedList.length === 0) {
    return '';
  }

  return formData.selectedList.map((item) => item.label || item.value).join('；');
});

const alertStore = useAlertStore();
// SearchStore - 用於從 S02 帶資料回來
const searchStore = useSearchStore();

// UserCopyPanel 的 ref
// const userCopyPanelRef = ref(null);

// 同單位人員清單
const userListOfSameUnit = ref([]);
const orgRoleList = ref([]);
const ouList = ref([]);
const copySourceOuList = ref([]);
const copySourceUserList = ref([]);
const Pagesize = ref(10);

// 初始表單資料
const defaultData = {
  applyType: null,
  applyDate: null,
  applyNo: null,
  flowStatus: null,
  submitBranchCode: null,
  submitBranchCodeName: '',
  submitterId: null,
  submitterName: '',
  submitOuId: null,
  submitOuName: '',
  submitBranchName: '',
  applyDesc: '',
  accountStartDate: null,
  accountEndDate: null,
  accountEnabled: null,
  selectedList: [],
  thisReviewOrder: null,
  thisReviewOrderName: null,
  thisFlowOrder: null,
  thisFlowOrderName: null,
  approvalDate: null,
  copyOuId: null,
  copyUserId: null,
  selOuID: null,
  orgLevelId: null,
  branchCode: null,
  copyType: '0',
  systemId: 'MED3'
};

const formData = reactive({ ...defaultData });
const branchCodeList = ref([]);

// ====== 查詢彈跳視窗 ======
import BaseQueryModal from '@/components/common/Modal/BaseQueryModal.vue';
import { fieldMap } from '../../config/fieldMap.js';
import { useQueryModalConfig } from '../../composables/useQueryModal.js';

const dynamicOptions = reactive({});
dynamicOptions.value = { branchCodeList };
const { openModal, fields, isModalVisible } = useQueryModalConfig(
  fieldMap,
  'IAMNC2050S01',
  dynamicOptions
);

// ====== 已授權查詢彈窗 ======
import AuthorizedItemsModal from '../../components/common/Modal/AuthorizedItemsModal.vue';

const isAuthorizedItemsVisible = ref(false);
const authorizedItemsList = ref([]);
const systemOptions = ref([]);
const currentUserInfo = ref({
  userId: authContext.userId || '',
  userName: authContext.userName || '',
  ouId: authContext.ouId || '',
  ouName: authContext.ouName || '',
  branchId: authContext.branchCode || '',
  branchName: authContext.branchName || ''
});

const copyTypeOptions = ref([
  { text: '完全取代', value: '0' },
  { text: '額外附加', value: '1' }
]);

const handleAuthorizedItemsCancel = () => {
  isAuthorizedItemsVisible.value = false;
};

const getAuthorizedRoles = async () => {
  try {
    // 使用新的 authorizedQuery API 取代舊的 getAuthorizedRoles
    const params = createApiParams(
      {
        branchCode: formData.branchCode,
        userIds: formData.copyUserId,
        ouId: formData.copyOuId
      },
      'authorizedQuery'
    );
    const response = await iamnc2020.authorizedQuery(params);
    if (response && response.data && response.result !== false) {
      return response.data || [];
    }
    return [];
  } catch (error) {
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢已授權角色失敗');
    alert.show(errorMessage, 'danger');
    return [];
  }
};

const queryAuthorizedSearch = async () => {
  await executeWithLoading('cmdAuthorizedSearch', async () => {
    const response = await getAuthorizedRoles();

    // 檢查回傳資料結構
    if (response && response.authorizationsBySystem) {
      // 將 authorizationsBySystem 物件轉換為陣列格式
      const systemsArray = Object.values(response.authorizationsBySystem);

      if (systemsArray.length > 0) {
        authorizedItemsList.value = systemsArray;

        // 更新使用者資訊（如果有回傳）
        if (response.userInfo) {
          currentUserInfo.value = {
            userId: response.userInfo.userId || '',
            userName: response.userInfo.userName || '',
            ouId: response.userInfo.ouId || '',
            ouName: formData.submitOuName || '',
            branchId: authContext.branchCode || '',
            branchName: formData.submitBranchName || ''
          };
        }

        isAuthorizedItemsVisible.value = true;
      } else {
        alertStore.show('目前尚無已授權項目', 'info');
      }
    } else {
      alertStore.show('目前尚無已授權項目', 'info');
    }
  });
};

const createApiParams = (data, type = 'submit', additionalParams = {}) => {
  const commonParams = {
    ...additionalParams
  };

  switch (type) {
    case 'authorizedQuery': {
      // 處理使用者ID（支援單個或陣列）
      let userIds = data.userIds || data.UserIds || data.UserId || data.userId || data.applyerId;
      if (!Array.isArray(userIds)) {
        userIds = userIds ? [userIds] : [];
      }

      // 處理組織單位ID（支援單個或陣列）
      let ouIds = data.ouIds || data.OuIds || data.OuId || data.ouId || data.applyerOuId;
      if (ouIds && !Array.isArray(ouIds)) {
        ouIds = ouIds
          .split(',')
          .map((id) => id.trim())
          .filter((id) => id);
      }

      return {
        BranchCode: data.branchCode || data.BranchCode || authContext.branchCode || '',
        UserIds: userIds,
        OuIds: ouIds || undefined,
        ...commonParams
      };
    }
  }
};

// ====== CRUD 按鈕群組 ======
import FormActionButtons from '../../components/common/Form/FormActionButtons.vue';
// 按鈕控制
import { useControlState } from '../../composables/useControlState.js';
import { useButtonLoadingState } from '../../composables/useButtonLoadingState.js';
import { controlDisableMaps } from '../../config/controlDisableMaps.js';
const { loadingState: buttonLoading, executeWithLoading } = useButtonLoadingState(
  controlDisableMaps.IAMNC2050
);

const queryStatus = ref('Init'); // 初始狀態
const { controlDisabled } = useControlState(queryStatus, controlDisableMaps.IAMNC2050);

// 按鈕覆蓋系統
const buttonOverrides = reactive({});

// 最終的按鈕禁用狀態（合併基礎狀態和覆蓋狀態）
const finalControlDisabled = computed(() => {
  return {
    ...controlDisabled,
    ...buttonOverrides
  };
});

/**
 * 追蹤組件是否已經完成首次掛載
 * - 用於避免 onMounted 和 onActivated 同時執行導致重複初始化
 */
const isMounted = ref(false);

// ====== 審查流程彈窗 ======
import ReviewFlowContent from '@/components/common/Modal/ReviewFlowModalContent.vue';
// 控制審查流程狀態彈窗
const { reviewFlowStep, queryReviewFlow } = useReviewFlow(formData);

const isFlowModalVisible = ref(false);

const handleQueryFlow = async () => {
  // console.log('[2023]query-flow check applyid', formData.applyId);
  await executeWithLoading('cmdQueryFlow', async () => {
    if (formData.applyNo) {
      await queryReviewFlow();
      isFlowModalVisible.value = true;
    } else {
      alertStore.show('申請編號不存在', 'warning');
    }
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

const openPhraseModal = async () => {
  await executeWithLoading('cmdbtnPhrase', async () => {
    await showApplReasonPhrases(); // ← 原本的片語開窗邏輯
    isPhraseVisible.value = true; // ← 顯示彈窗
  });
};

// 初始化
const initFormData = async () => {
  loadingStore.show('載入初始資料中...');
  try {
    const payload = {
      userId: authContext.userId,
      branchCode: authContext.branchCode
    };

    const res = await iamnc2050.getInitData(payload);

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
    // 處理系統別的label
    systemOptions.value = res.data.systemList.map((e) => {
      return { value: e.value, label: `${e.value}-${e.label}` };
    });

    copySourceOuList.value = res.data.copyOuIDList.map((e) => {
      return { value: e.ouId, label: `${e.ouId}-${e.ouName}` };
    });

    formData.copyOuId = res.data.userInfo.ouId; // 複製來源的單位，預設就先用登入的組織單位
    formData.copyUserId = null;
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
    formData.copyType = '0';
    const today = dayjs().format('YYYY-MM-DD');
    formData.applyDate = formatTaiwanDate(today);

    // 取得組織單位人員列表
    await getOuUserList();

    // 預設不選取任何複製來源
    copySourceUserList.value = [];
  } catch (error) {
    alertStore.show(`初始化資料載入失敗: ${error.message}`, 'danger');
  } finally {
    loadingStore.hide();
  }
};

// 取得組織單位人員列表
const getOuUserList = async () => {
  try {
    // 合併 ouList 和 copySourceOuList，確保獲取所有需要的組織單位人員
    const allOuIds = new Set([
      ...ouList.value.map((e) => (e.value !== 'ZZZZZZ' ? e.value : formData.submitOuId)),
      ...copySourceOuList.value.map((e) => e.value)
    ]);

    const payload = {
      branchCode: authContext.branchCode,
      orgOuID: Array.from(allOuIds),
      submitBranchCode: formData.submitBranchCode,
      userId: ''
    };

    const res = await iamnc2050.getSameUnitUserList(payload);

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
    const res = await iamnc2050.getSelUserList(payload);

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
// const onRoleKindChange = async (data) => {
//   formData.selOuID = data;
//   const roleList = [...orgRoleList.value];

//   // 先移除已選擇的人員
//   if (formData.selectedList.length > 0) {
//     formData.selectedList.forEach((i) => {
//       const idx = roleList.findIndex((e) => e.userId === i.value);
//       if (idx > -1) {
//         roleList.splice(idx, 1);
//       }
//     });
//   }

//   userListOfSameUnit.value.length = 0;
//   userListOfSameUnit.value = roleList
//     .filter((item) => item.ouId === data)
//     .map((e) => {
//       return { value: e.userId, label: `${e.userId}-${e.userName}` };
//     });
// };

// 格式化台灣日期
const formatTaiwanDate = (dateStr) => {
  if (!dateStr) {
    return dateStr;
  }
  const twYear = dayjs(dateStr).year() - 1911;
  return `${twYear}/${dayjs(dateStr).format('MM/DD')}`;
};

// -------- 查詢回填 --------
const handleSelectQuery = async (raw) => {
  if (!raw) {
    return; // 靜默返回
  }

  // eslint-disable-next-line no-console
  console.log('[IAMNC2050S01] handleSelectQuery 收到資料:', raw);

  let payload = null;

  // --- 1. S02 列表回來（使用 pendingEvent）---
  if (raw.selectedApplyData && raw.isFromListPage) {
    payload = raw.selectedApplyData;
    queryStatus.value = 'HasData';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2050S01] 來源: S02 列表頁', payload);
  }
  // --- 2. BaseQueryModal 回來 ---
  else if (raw.data?.items?.length > 0) {
    payload = raw.data.items[0];
    // eslint-disable-next-line no-console
    console.log('[IAMNC2050S01] 來源: QueryModal', payload);
  }
  // --- 3. 直接傳入單筆資料（兼容性處理）---
  else if (raw.applyNo) {
    payload = raw;
    queryStatus.value = 'HasDatum';
    // eslint-disable-next-line no-console
    console.log('[IAMNC2050S01] 來源: 直接資料', payload);
  }

  if (!payload) {
    // eslint-disable-next-line no-console
    console.warn('[IAMNC2050S01] 無法解析資料結構:', raw);
    return; // 沒有可用資料，靜默返回
  }
  try {
    const dropdownData = searchStore.dropdownData;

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
    formData.approvalDate = payload.decideDate;
    formData.flowStatus = `${payload.reviewStatus} ${payload.reviewStatusName}`;
    formData.thisReviewOrder = payload.reviewStatus;
    formData.thisReviewOrderName = payload.reviewStatusName;
    formData.thisFlowOrder = payload.reviewStatus;
    formData.thisFlowOrderName = payload.reviewStatusName;
    formData.submitBranchCode = payload.submitBranchCode;
    formData.submitterId = payload.submitUserId;
    formData.submitterName = payload.submitUserName;
    formData.submitOuId = payload.submitOuId;
    formData.copyOuId = payload.copyOuId;
    formData.selOuID = payload.submitOuId;
    formData.applyDesc = payload.applyDesc;
    formData.accountEnabled = payload.idEnable;
    formData.selectedList = [];
    formData.copyType = payload.copyType || '0';

    await onCopyOuIdChange();
    formData.copyUserId = payload.copyUserId;

    // 取得已選取使用者列表
    await getSelectedUserList();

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
  } catch (error) {
    console.error('[IAMNC2050S01] handleSelectQuery error:', error);
  }
};
// ======== 表單欄位驗證 ========
const validationErrors = reactive({
  applyDesc: '',
  selectedList: '',
  copyOuId: '',
  copyUserId: '',
  systemId: ''
});

const validateField = (field) => {
  switch (field) {
    case 'applyDesc':
      if (!formData.applyDesc || formData.applyDesc.trim() === '') {
        validationErrors.applyDesc = '申請原因說明不可空白！';
      } else {
        validationErrors.applyDesc = '';
      }
      break;

    case 'copyOuId':
      if (!formData.copyOuId || formData.copyOuId.trim() === '') {
        validationErrors.copyOuId = '複製來源單位別不可空白！';
      } else {
        validationErrors.copyOuId = '';
      }
      break;

    case 'copyUserId':
      if (!formData.copyUserId || formData.copyUserId.trim() === '') {
        validationErrors.copyUserId = '複製來源人員不可空白！';
      } else {
        validationErrors.copyUserId = '';
      }
      break;

    case 'selectedList':
      if (!formData.selectedList || formData.selectedList.length === 0) {
        validationErrors.selectedList = '「已選取使用者」無任何申請項目';
      } else {
        validationErrors.selectedList = '';
      }
      break;
  }
};

const validateForm = () => {
  fieldsToValidate.forEach((field) => validateField(field));

  // 只要有任何一個欄位有錯誤訊息就算有錯
  const firstErrorMsg = Object.values(validationErrors).find((msg) => msg);

  if (firstErrorMsg) {
    // 這裡可以用「第一個錯誤」當 alert 訊息
    alertStore.show(firstErrorMsg, 'warning');
    return true; // 有錯
  }
  return false; // 沒錯
};

const fieldsToValidate = ['applyDesc', 'copyOuId', 'copyUserId', 'selectedList'];

// ========= 事件 Handler ========
//  新增
const submit = async () => {
  // 表單欄位驗證
  const existError = validateForm();
  if (existError) {
    return;
  }

  await executeWithLoading('cmdIns', async () => {
    const selRolesList = [];
    formData.selectedList.forEach((e) => {
      selRolesList.push(e.value);
    });
    const payload = {
      isNewFlowCase: true,
      formType: 'E',
      applyType: 'A',
      branchCode: formData.submitBranchCode,
      applyDesc: formData.applyDesc,
      systemId: 'IAM',
      multiUserMark: formData.selectedList.length > 1 ? true : false,
      jointReviewMark: false,
      copyOuId: formData.copyOuId,
      copyUserId: formData.copyUserId,
      applyerOuId: formData.submitOuId,
      applyerId: formData.submitterId,
      selectedUsersId: selRolesList,
      selectedRolesId: [],
      submitterId: formData.submitterId,
      submitBranchCode: formData.submitBranchCode,
      submitOuId: formData.submitOuId,
      submitOrgLevelId: formData.orgLevelId,
      copyType: formData.copyType,
      idEnable: formData.accountEnabled === 'Y' ? true : false
    };

    const res = await iamnc2050.inserCopyPermissions(payload);
    if (res.result) {
      alertStore.show('送出申請單成功!', 'success');
      formData.applyNo = res.data.applyNo;
      formData.flowStatus = `${res.data.thisFlowOrder} ${res.data.thisFlowOrderName}`;
      formData.thisReviewOrder = res.data.thisFlowOrder;
      formData.thisReviewOrderName = res.data.thisFlowOrderName;
      formData.thisFlowOrder = res.data.thisFlowOrder;
      formData.thisFlowOrderName = res.data.thisFlowOrderName;
      queryStatus.value = 'HasData';
    }
  });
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
      `申請類型：複製他人權限申請作業\n\n` +
      `此操作無法復原，請確認！`
  );

  if (!confirmed) {
    return; // 使用者取消刪除
  }

  await executeWithLoading('cmdDel', async () => {
    const res = await iamnc2050.deleteCopyPermissions(formData.applyNo);
    if (res.result && res) {
      alertStore.show('刪除成功', 'success');
      // 刪除成功後，清除表單
      clear('delete');
    } else {
      const errorMessage = res.message ? res.message : '刪除失敗';
      alertStore.show(errorMessage, 'danger');
    }
  });
};

// 清除
const clear = async (action) => {
  // 清空相關列表
  userListOfSameUnit.value = [];
  copySourceUserList.value = [];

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
  // if (userCopyPanelRef.value) {
  //   userCopyPanelRef.value.clearSearchInput();
  // }

  // 重新初始化表單資料（會設定登入者資訊和日期）
  if (action === 'delete') {
    initFormData();
  } else {
    await initFormData();
    alertStore.show('表單已清除', 'success');
  }
};

// 查詢
const query = async (payload) => {
  try {
    const params = {
      branchCode: payload.branchCode,
      applyNo: payload.applyNo,
      ApplySDate: payload.ApplySDay,
      ApplyEDate: payload.ApplyEDay,
      includeDecided: payload.isApproved ? true : false,
      loginUserId: authContext.userId,
      pageIndex: 1,
      pageSize: Pagesize.value
    };

    const res = await iamnc2050.getCopyPermissions(params);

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
          ouList: ouList.value,
          onCopyOuIdChange: onCopyOuIdChange.value,
          copySourceUserList: copySourceUserList.value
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
      const errorMessage = getErrorMessage(res, '查詢失敗');
      alertStore.show(errorMessage, 'danger');
      return null;
    }
  } catch (error) {
    // 異常錯誤
    const errorMessage = getErrorMessage(error.response?.data || error, '查詢過程中發生錯誤');
    alertStore.show(errorMessage, 'danger');
    // eslint-disable-next-line no-console
    console.error('[IAMNC2050S01] query error:', error);
    return null;
  }
};

// 從已載入的 orgRoleList 中提取指定組織單位的人員列表
// 用於初始化時避免重複 API 調用
const extractCopySourceUserList = (ouId) => {
  if (!ouId || !orgRoleList.value || orgRoleList.value.length === 0) {
    copySourceUserList.value = [];
    formData.copyUserId = '';
    return;
  }

  // 從 orgRoleList 中篩選出指定 ouId 的人員
  copySourceUserList.value = orgRoleList.value
    .filter((item) => item.ouId === ouId)
    .map((e) => {
      return { value: e.userId, label: `${e.userId}-${e.userName}` };
    });

  // 設置預設選中第一個人員
  if (copySourceUserList.value.length > 0) {
    formData.copyUserId = copySourceUserList.value[0].value;
  } else {
    formData.copyUserId = '';
  }
};

// 載入複製來源人員列表（獨立函數，用於初始化和下拉變更）
const loadCopySourceUserList = async (ouId) => {
  if (!ouId) {
    return;
  }

  const payload = {
    branchCode: authContext.branchCode,
    orgOuID: [ouId],
    submitBranchCode: formData.submitBranchCode,
    userId: ''
  };
  const res = await iamnc2050.getSameUnitUserList(payload);

  if (res.message === 'Success') {
    // 處理 Default 同單位人員列表 的label
    copySourceUserList.value = res.data.map((e) => {
      return { value: e.userId, label: `${e.userId}-${e.userName}` };
    });

    if (copySourceUserList.value.length > 0) {
      formData.copyUserId = copySourceUserList.value[0].value;
    } else {
      formData.copyUserId = '';
    }
  }
};

const onCopyOuIdChange = async () => {
  // 優化：先嘗試從已載入的 orgRoleList 中提取
  // 如果該單位的數據已在記憶體中，就不需要再次調用 API
  const hasDataInCache = orgRoleList.value.some((item) => item.ouId === formData.copyOuId);

  if (hasDataInCache) {
    // 從快取中提取，無需 API 調用
    extractCopySourceUserList(formData.copyOuId);
  } else {
    // 該單位數據不在快取中，需要調用 API
    await loadCopySourceUserList(formData.copyOuId);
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

const consumeListEvent = () => {
  const event = searchStore.consumePendingEvent();
  if (event) {
    handleSelectQuery(event);
  }
};

onMounted(async () => {
  await initFormData();
  isMounted.value = true;
  setupModalCallback();
});
/**
 * 組件被激活時（keep-alive 恢復）
 * - 處理從 S02 列表頁面帶回的資料（使用 pendingEvent）
 * - 重新註冊 modalCallback
 * - 從同模組的子頁面（S02）回來時不重新初始化
 * - 當只是打開/關閉模態框時不重新初始化
 * - cacheManager 處理了模組切換時的快取清除
 */
onActivated(async () => {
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
    await initFormData();
  }
});

// 通用錯誤訊息處理函數
const getErrorMessage = (response, defaultMessage = '操作失敗') => {
  // 優先使用 response.message（後端統一格式）
  if (response.message) {
    return response.message;
  }

  return defaultMessage;
};
</script>
<style scoped>
/* .modal-footer-btns {
  display: flex;
  justify-content: center;
  gap: 0.75rem;
  margin-top: 1rem;
} */

/* .selected-user-row {
  display: flex;
  align-items: center;
  gap: 1rem;
  width: 100%;
} */

/* .required-button-wrap {
  display: inline-flex;
  align-items: center;
  white-space: nowrap;
} */

/* .required-mark {
  color: #dc3545;
  margin-right: 2px;
  font-weight: bold;
} */

.selected-user-textarea {
  width: 100%;
}
</style>
