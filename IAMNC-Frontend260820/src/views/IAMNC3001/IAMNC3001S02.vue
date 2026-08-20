<template>
  <div>
    <div>
      <div class="d-flex justify-content-center mb-4">
        <BButton variant="outline-success" @click="onDecide" v-show="allowed('Confirm')"
          >確認</BButton
        >
        <BButton variant="outline-success" @click="onBack" v-show="allowed('Back')"
          >回前畫面</BButton
        >
      </div>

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
                    disabled
                  />
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="applyDateRange">確認日期期間</label>
                  <div class="inline-flex-group">{{ formData.sDate }} ~ {{ formData.eDate }}</div>
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="batchNo">表單產製批次號</label>
                  {{ formData.batchNo }}
                </div>
              </div>
            </BaseCol>

            <BaseCol :col="24">
              <div class="responsive-form triple-column">
                <div class="form-pair">
                  <label class="pair-label" for="applName">使用者</label>
                  {{ formData.applName }}
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="mgrOuID">組織單位</label>
                  {{ formData.ouID }}
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="thisReviewOrderName">最後審查結果狀態</label>
                  {{ formData.thisReviewOrderName }}
                </div>
              </div>
            </BaseCol>

            <BaseCol :col="24">
              <div class="responsive-form triple-column">
                <div class="form-pair">
                  <label class="pair-label" for="usrExmDate">使用者確認日期</label>
                  {{ formData.usrExmDate }}
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="mgrExmDate">核定日期</label>
                  {{ formData.mgrExmDate }}
                </div>

                <div class="form-pair">
                  <label class="pair-label" for="mgrUsr">核定人員</label>
                  {{ formData.mgrUsr }}
                </div>
              </div>
            </BaseCol>

            <BaseCol :col="24">
              <div class="responsive-form single-column">
                <div class="form-pair">
                  <label class="pair-label" for="applyDateRange">白名單有效期間</label>
                  <div class="inline-flex-group" style="width: 60%">
                    {{ formData.wListDate }}
                  </div>
                </div>
              </div>
            </BaseCol>
          </BaseRow>
        </BaseForm>
      </div>

      <div class="info-group my-4">
        <span>申請表單編號： {{ formData.applyNo }}</span>
        <span>角色權限數： {{ formData.rolCount }}</span>
        <span>功能權限數：{{ formData.funCount }}</span>
      </div>

      <div class="d-flex flex-column align-items-stretch w-100 collapse-group">
        <div class="border rounded px-2 py-4 bg-white position-relative w-100">
          <div
            class="position-absolute top-0 start-1 translate-middle-y bg-white px-2 small text-body-secondary"
          >
            <a
              data-bs-toggle="collapse"
              href=".multi-collapse"
              role="button"
              aria-expanded="false"
              aria-controls="roleList funList"
            >
              權限申請詳細資料
            </a>
          </div>

          <!-- 角色 -->
          <div class="border rounded p-2 bg-white position-relative w-100 collapse-group">
            <div
              class="position-absolute top-0 start-1 translate-middle-y bg-white px-2 small text-body-secondary"
            >
              <a
                data-bs-toggle="collapse"
                href="#rolList"
                role="button"
                aria-expanded="false"
                aria-controls="rolList"
              >
                已授權角色資料：{{ formData.rolCount }} 筆
              </a>
            </div>

            <div class="p-2 mt-1 w-100 collapse multi-collapse show" id="rolList">
              <div class="table-responsive mt-4 w-100">
                <table class="table table-striped table-bordered table-hover table-xl">
                  <thead class="table-light">
                    <tr>
                      <th v-for="field in rolTableFields" :key="field.key">
                        {{ field.label }}
                      </th>
                    </tr>
                  </thead>

                  <tbody>
                    <tr v-if="!formData.rolePermission || formData.rolePermission.length === 0">
                      <td colspan="100%" class="text-center">查無資料</td>
                    </tr>

                    <tr
                      v-else
                      v-for="(item, index) in formData.rolePermission"
                      :key="item.applyNo || index"
                    >
                      <td>{{ index + 1 }}</td>

                      <td>
                        <input
                          type="checkbox"
                          v-model="item.applyRemoveMark"
                          true-value="Y"
                          false-value="N"
                          :disabled="formData.thisReviewOrder !== 'A0'"
                        />
                      </td>

                      <td>
                        <input
                          type="checkbox"
                          v-model="item.reviewRemoveMark"
                          true-value="Y"
                          false-value="N"
                          :disabled="
                            formData.thisReviewOrder !== 'A1' || item.applyRemoveMark !== 'Y'
                          "
                        />
                      </td>

                      <td>{{ item.systemCode }}</td>
                      <td>{{ item.code }}</td>
                      <td>{{ item.cName }}</td>
                      <td>{{ item.mgrOuId }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <!-- 功能 -->
          <div class="border rounded p-2 bg-white position-relative w-100 mt-4">
            <div
              class="position-absolute top-0 start-1 translate-middle-y bg-white px-2 small text-body-secondary"
            >
              <a
                data-bs-toggle="collapse"
                href="#funList"
                role="button"
                aria-expanded="false"
                aria-controls="funList"
              >
                已授權功能筆數：{{ formData.funCount }} 筆
              </a>
            </div>

            <div class="p-2 mt-1 w-100 collapse multi-collapse show" id="funList">
              <div class="table-responsive mt-4 w-100">
                <table class="table table-striped table-bordered table-hover table-xl">
                  <thead class="table-light">
                    <tr>
                      <th v-for="field in funTableFields" :key="field.key">
                        {{ field.label }}
                      </th>
                    </tr>
                  </thead>

                  <tbody>
                    <tr v-if="!formData.funPermission || formData.funPermission.length === 0">
                      <td colspan="100%" class="text-center">查無資料</td>
                    </tr>

                    <tr
                      v-else
                      v-for="(item, index) in formData.funPermission"
                      :key="item.applyNo || index"
                    >
                      <td>{{ index + 1 }}</td>

                      <td>
                        <input
                          type="checkbox"
                          v-model="item.applyRemoveMark"
                          true-value="Y"
                          false-value="N"
                          :disabled="formData.thisReviewOrder !== 'A0'"
                        />
                      </td>

                      <td>
                        <input
                          type="checkbox"
                          v-model="item.reviewRemoveMark"
                          true-value="Y"
                          false-value="N"
                          :disabled="
                            formData.thisReviewOrder !== 'A1' || item.applyRemoveMark !== 'Y'
                          "
                        />
                      </td>

                      <td>{{ item.systemCode }}</td>
                      <td>{{ item.code }}</td>
                      <td>{{ item.cName }}</td>
                      <td>{{ item.mgrOuId }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="d-flex justify-content-center mt-4">
        <BButton variant="outline-success" @click="onDecide" v-show="allowed('Confirm')"
          >確認</BButton
        >
        <BButton variant="outline-success" @click="onBack" v-show="allowed('Back')"
          >回前畫面</BButton
        >
      </div>
    </div>
  </div>
</template>

<script setup>
import BaseCol from '@/components/common/Row/BaseCol.vue';
import { ref, reactive, onMounted, onActivated, onUnmounted } from 'vue';
import { useRouter, onBeforeRouteLeave } from 'vue-router';
import { iamnc3001 } from '../../api/modules/request';
import { useAlertStore } from '@/stores/alertStore';
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
// Button權限控制
const { allowed } = usePageButtonPermission();
// ===== 新增：全域 Loading Store =====
import { useLoadingStore } from '@/stores/loadingStore';
const loadingStore = useLoadingStore();

const alertStore = useAlertStore();
const router = useRouter();

const rolTableFields = [
  { key: 'rolNo', label: '項次' },
  { key: 'applRemoveRol', label: '申請移除', type: 'checkbox' },
  { key: 'exmRemoveRol', label: '核定移除', type: 'checkbox' },
  { key: 'ap空的ID', label: '應用系統' },
  { key: 'rolID', label: '角色代號' },
  { key: 'rolName', label: '角色名稱' },
  { key: 'rolGroup', label: '權屬別' }
];

const funTableFields = [
  { key: 'rolNo', label: '項次' },
  { key: 'applRemoveRol', label: '申請移除', type: 'checkbox' },
  { key: 'exmRemoveRol', label: '核定移除', type: 'checkbox' },
  { key: 'apID', label: '應用系統' },
  { key: 'funID', label: '功能代號' },
  { key: 'funName', label: '功能名稱' },
  { key: 'funGroup', label: '權屬別' }
];

const branchCodeList = ref([]);

const formData = reactive({
  batchNo: '',
  applyNo: '',
  branchCode: 'A0',
  sDate: '',
  eDate: '',
  applName: '',
  ouID: '',
  thisReviewOrder: '',
  thisReviewOrderName: '',
  usrExmDate: '',
  mgrExmDate: '',
  mgrUsr: '',
  wListDate: '', // ✅ 補齊：template 會用到
  rolCount: 0,
  funCount: 0,
  rolePermission: [],
  funPermission: []
});

// ---------- 工具函式：空值統一 ----------
const s = (v) => {
  if (v === null || v === undefined) {
    return '';
  }
  const str = String(v);
  return str.trim() === '' ? '' : str;
};

const join2 = (a, b, sep = ' - ') => {
  const A = s(a);
  const B = s(b);
  if (A && B) {
    return `${A} ${sep} ${B}`;
  }
  return A || B || '';
};

const range2 = (a, b, sep = ' ~ ') => {
  const A = s(a);
  const B = s(b);
  if (A && B) {
    return `${A} ${sep} ${B}`;
  }
  return A || B || '';
};

const arr = (v) => (Array.isArray(v) ? v : []);

// ---------- 生命週期 ----------
onMounted(() => {
  InintData();
});

onActivated(() => {
  InintData();
});

onUnmounted(() => {
  clearPageData();
});

onBeforeRouteLeave(() => {
  clearPageData();
});

const InintData = async () => {
  loadingStore.show('資料載入中...');
  const key = 'IAMNC3001S02_CTX';

  let ctx;
  try {
    const raw = localStorage.getItem(key);
    if (!raw) {
      router.back();
      return;
    }
    ctx = JSON.parse(raw);
  } catch (e) {
    loadingStore.hide();
    localStorage.removeItem(key);
    alertStore.show('載入明細發生錯誤', 'danger');

    router.back();
    return;
  }

  try {
    const payload = {
      applyNo: ctx.applyNo,
      nextrevieworder: ctx.exmLevel
    };

    const response = await iamnc3001.getPermissionReviewCasesForOne(payload);
    if (response.data) {
      branchCodeList.value = response.data.branchCodeList || [];
      getDetailData(response.data, ctx);
      localStorage.removeItem(key);
      loadingStore.hide();
    } else {
      loadingStore.hide();
      alertStore.show(response?.message || '載入明細失敗', 'danger');
      localStorage.removeItem(key);
    }
  } catch (err) {
    loadingStore.hide();
    localStorage.removeItem(key);
    alertStore.show('載入明細發生錯誤', 'danger');
  }
};

// ---------- 資料整理 ----------
const getDetailData = (data, ctx) => {
  const items = data?.items || {};

  const applyDetail = {
    batchNo: s(ctx?.batchNo),
    applyNo: s(ctx?.applyNo),
    branchCode: s(items?.applyBranchCode),
    sDate: s(ctx?.sDate),
    eDate: s(ctx?.eDate),

    applName: join2(items?.applyUserId, items?.applyUserName),
    ouID: join2(items?.applyOuId, items?.applyOuName),

    thisReviewOrderName: join2(items?.nextReviewOrder, items?.nextReviewOrderName),
    thisReviewOrder: s(items?.nextReviewOrder),

    usrExmDate: s(items?.reviewDate),
    mgrExmDate: s(items?.decideDate),
    mgrUsr: join2(items?.mgrUserId, items?.mgrUserName),

    wListDate: range2(items?.wlistStartDate, items?.wlistEndDate),

    rolCount: items?.roleCnt ?? 0,
    funCount: items?.funCnt ?? 0,

    rolePermission: arr(data?.roleDetailList),
    funPermission: arr(data?.applyDetailList)
  };

  Object.assign(formData, applyDetail);
};

// ---------- 動作 ----------
const onBack = () => {
  router.back();
};

const onDecide = async () => {
  try {
    loadingStore.show('資料送出中...');
    // 只送「有勾選」的（Y）
    const roleDetailLists = arr(formData.rolePermission)
      .filter((item) => item.applyRemoveMark === 'Y' || item.reviewRemoveMark === 'Y')
      .map((item) => ({
        checkApplyRemove: item.applyRemoveMark === 'Y',
        checkDecideRemove: item.reviewRemoveMark === 'Y',
        systemCode: item.systemCode,
        code: item.code,
        apId: item.apId,
        dataType: 'R'
      }));

    const applyDetailLists = arr(formData.funPermission)
      .filter((item) => item.applyRemoveMark === 'Y' || item.reviewRemoveMark === 'Y')
      .map((item) => ({
        checkApplyRemove: item.applyRemoveMark === 'Y',
        checkDecideRemove: item.reviewRemoveMark === 'Y',
        systemCode: item.systemCode,
        code: item.code,
        apId: item.apId,
        dataType: 'F'
      }));

    const params = {
      applyNo: formData.applyNo,
      thisReviewOrder: formData.thisReviewOrder,
      roleDetailLists,
      applyDetailLists
    };

    const response = await iamnc3001.submitDecide(params);

    if (response?.success) {
      sessionStorage.removeItem('systemOptions');
      sessionStorage.removeItem('branchCodeOptions');
      sessionStorage.removeItem('roleOptions');
      sessionStorage.removeItem('ouOptions');

      alertStore.show('確認成功', 'success');
      loadingStore.hide();
      router.push({ name: 'IAMNC3001S01' });
    } else {
      loadingStore.hide();
      alertStore.show(response?.message || '確認失敗', 'danger');
    }
  } catch (error) {
    loadingStore.hide();
    alertStore.show('確認時發生錯誤', 'danger');
  }
};
// ---------- 清除 ----------
const clearPageData = () => {
  loadingStore.hide();

  // 清表單資料
  Object.assign(formData, {
    batchNo: '',
    applyNo: '',
    branchCode: '',
    sDate: '',
    eDate: '',
    applName: '',
    ouID: '',
    thisReviewOrder: '',
    thisReviewOrderName: '',
    usrExmDate: '',
    mgrExmDate: '',
    mgrUsr: '',
    wListDate: '',
    rolCount: 0,
    funCount: 0,
    rolePermission: [],
    funPermission: []
  });

  // 清其他 ref
  branchCodeList.value = [];

  // 清 localStorage（你 S02 用到的）
  localStorage.removeItem('IAMNC3001S02_CTX');

  // 若有 sessionStorage
  sessionStorage.removeItem('systemOptions');
  sessionStorage.removeItem('branchCodeOptions');
  sessionStorage.removeItem('roleOptions');
  sessionStorage.removeItem('ouOptions');
};
</script>

<style lang="scss" scoped>
.info-group {
  width: 80%;
  display: flex;
  justify-content: space-between;
}
.collapse-group {
  a {
    text-decoration: none;
    font-weight: bold;
    font-size: 16px;
    color: #00848c;
  }
}
</style>
