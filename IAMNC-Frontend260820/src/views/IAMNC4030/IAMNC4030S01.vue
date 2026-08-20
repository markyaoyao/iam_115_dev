<template>
  <div>
    <BTabs v-model="activeTabId">
      <BTab id="password-rule" title="密碼規則">
        <div class="p-2 mt-2">
          <BaseForm>
            <table class="table table-bordered table-xl">
              <tbody>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <span>預設密碼</span>
                        <BFormInput
                          id="lwod"
                          v-model="formData.lwod"
                          :type="pwdIsFocused ? 'text' : 'password'"
                          class="user-input"
                          maxlength="16"
                          :style="{ width: '200px' }"
                          :class="{ 'is-invalid': formError.lwod }"
                          @blur="
                            validateField('lwod');
                            pwdIsFocused = false;
                          "
                          @focus="pwdIsFocused = true"
                        />
                      </div>
                      <div v-if="formError.lwod !== ''" class="invalid-msg">
                        {{ formError.lwod }}
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <span class="is-required">最小長度至少</span>
                        <BFormInput
                          id="passMinLen"
                          v-model.number="formData.passMinLen"
                          type="number"
                          class="user-input"
                          min="1"
                          max="16"
                          :style="{ width: '100px' }"
                          :class="{ 'is-invalid': formError.passMinLen }"
                          @blur="validateField('passMinLen')"
                        />
                        <span>個字元(0~16, 0 -表取消限制)</span>
                      </div>
                      <div v-if="formError.passMinLen !== ''" class="invalid-msg">
                        {{ formError.passMinLen }}
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <BFormCheckbox v-model="formData.passNoSameIdName" class="d-flex">
                          不可與使用者代號或是使用者名稱相同
                        </BFormCheckbox>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <BFormCheckbox v-model="formData.passNoSpecChar" class="d-flex">
                          不可含空白或特殊字元，只能用A-Z(a-z)或是數字0-9組成
                        </BFormCheckbox>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <BFormCheckbox v-model="formData.passMixCharNum" class="d-flex">
                          必須為文數字組合
                        </BFormCheckbox>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair">
                        <div class="d-flex align-items-center">
                          <BFormCheckbox v-model="passNoDefault">不可與最近</BFormCheckbox>

                          <BFormInput
                            id="passNoSameTimes"
                            v-model.number="formData.passNoSameTimes"
                            type="number"
                            class="user-input d-inline-block me-2"
                            min="0"
                            max="20"
                            :style="{ width: '100px' }"
                            :class="{ 'is-invalid': formError.passNoSameTimes }"
                            :disabled="!passNoDefault"
                            @focus="onPassNoSameTimesFocus"
                            @blur="onPassNoSameTimesBlur(() => validateField('passNoSameTimes'))"
                          />
                          <span>次內(含)相同(0~20,0-表取消限制)</span>
                        </div>
                      </div>
                      <div v-if="formError.passNoSameTimes !== ''" class="invalid-msg">
                        {{ formError.passNoSameTimes }}
                      </div>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </BaseForm>
        </div>
      </BTab>
      <BTab id="account-rule" title="帳號與期限規則">
        <div class="p-2 mt-2">
          <BaseForm>
            <table class="table table-bordered table-xl">
              <tbody>
                <tr>
                  <td class="d-flex align-items-center gap-4">
                    <div class="single-column p-1">
                      <div class="form-pair">
                        <label class="is-required" for="inputSystemId">應用系統</label>
                        <BaseSelect
                          v-model="formData.apId"
                          :options="systemOptions"
                          :disabled="applyToAllApplicationSystems"
                        />
                      </div>
                    </div>

                    <div class="d-flex align-items-center">
                      <BFormCheckbox v-model="applyToAllApplicationSystems">
                        套用到所有應用系統
                      </BFormCheckbox>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="">
                        <div class="form-pair d-flex">
                          <span class="is-required">最小長度至少</span>
                          <BFormInput
                            id="userIdMinLen"
                            v-model.number="formData.userIdMinLen"
                            type="number"
                            class="user-input"
                            min="1"
                            max="20"
                            :style="{ width: '100px' }"
                            :class="{ 'is-invalid': formError.userIdMinLen }"
                            @blur="validateField('userIdMinLen')"
                          />
                          <span>個字元(1~20, 0 -表取消限制)</span>
                        </div>
                        <div v-if="formError.userIdMinLen !== ''" class="invalid-msg">
                          {{ formError.userIdMinLen }}
                        </div>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <div class="d-flex align-items-center is-required">
                          <BFormCheckbox v-model="isIdDisableInDays" />
                          <BFormInput
                            id="idDisableInDays"
                            v-model.number="formData.idDisableInDays"
                            type="number"
                            class="user-input mx-2 d-inline-block"
                            min="0"
                            max="999"
                            :style="{ width: '100px' }"
                            :disabled="!isIdDisableInDays"
                            :class="{ 'is-invalid': formError.idDisableInDays }"
                            @focus="onIdDisableInDaysFocus"
                            @blur="onIdDisableInDaysBlur(() => validateField('idDisableInDays'))"
                          />
                          <span>天內(含)未登入即設定停用(0~999, 0-表取消限制)</span>
                        </div>
                      </div>
                      <div v-if="formError.idDisableInDays !== ''" class="invalid-msg">
                        {{ formError.idDisableInDays }}
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column">
                      <div class="form-pair d-flex">期限</div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair">
                        <div>
                          <div class="d-flex align-items-center">
                            <BFormRadioGroup
                              v-model="passNoChange"
                              label="期限"
                              v-slot="{ ariaDescribedby }"
                            >
                              <BFormRadio :value="true" :aria-describedby="ariaDescribedby">
                                密碼永遠正確
                              </BFormRadio>
                              <BFormRadio :value="false" :aria-describedby="ariaDescribedby">
                                密碼需於幾
                              </BFormRadio>
                            </BFormRadioGroup>
                            <BFormInput
                              id="passChangeInDays"
                              v-model.number="formData.passChangeInDays"
                              type="number"
                              class="user-input d-inline-block me-3"
                              min="0"
                              max="999"
                              :style="{ width: '100px' }"
                              :class="{ 'is-invalid': formError.passChangeInDays }"
                              :disabled="passNoChange"
                              @focus="onPassChangeInDaysFocus"
                              @blur="
                                onPassChangeInDaysBlur(() => validateField('passChangeInDays'))
                              "
                            />
                            <span>天內(含)變更(0~999,0-表取消限制)</span>
                          </div>
                          <div v-if="formError.passChangeInDays !== ''" class="invalid-msg">
                            {{ formError.passChangeInDays }}
                          </div>
                        </div>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex flex-column align-items-start">
                        <div class="d-flex align-items-center">
                          <span>鎖定與關閉設定</span>
                          <div>
                            <div class="d-flex align-items-center ms-3">
                              <BFormRadioGroup
                                v-model="idUnlockDefault"
                                label="鎖定與關閉設定"
                                class="d-flex"
                                v-slot="{ ariaDescribedby }"
                              >
                                <BFormRadio :value="true" :aria-describedby="ariaDescribedby">
                                  人工解除鎖定
                                </BFormRadio>
                                <div>
                                  <BFormRadio :value="false" :aria-describedby="ariaDescribedby">
                                    系統於幾
                                  </BFormRadio>
                                </div>
                              </BFormRadioGroup>
                              <BFormInput
                                id="idUnlockInMins"
                                v-model.number="formData.idUnlockInMins"
                                type="number"
                                class="user-input d-inline-block me-3"
                                min="0"
                                max="999"
                                :style="{ width: '100px' }"
                                :class="{ 'is-invalid': formError.idUnlockInMins }"
                                :disabled="idUnlockDefault"
                                @focus="onIdUnlockInMinsFocus"
                                @blur="onIdUnlockInMinsBlur(() => validateField('idUnlockInMins'))"
                              />
                              <span>分鐘內(含)自動解除鎖定(0~999, 0-表人工解除)</span>
                            </div>
                          </div>
                        </div>

                        <div v-if="formError.idUnlockInMins !== ''" class="invalid-msg">
                          {{ formError.idUnlockInMins }}
                        </div>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td>
                    <div class="single-column p-1">
                      <div class="form-pair d-flex">
                        <div class="d-flex align-items-center">
                          <BFormCheckbox v-model="enableIDLockoutPolicy" />
                          <span>同一天密碼連續錯誤次數</span>
                          <BFormInput
                            id="idLockInContTimes"
                            v-model.number="formData.idLockInContTimes"
                            type="number"
                            class="user-input mx-2 d-inline-block"
                            min="0"
                            max="20"
                            :style="{ width: '100px' }"
                            :disabled="!enableIDLockoutPolicy"
                            :class="{ 'is-invalid': formError.idLockInContTimes }"
                            @focus="onIdLockInContTimesFocus"
                            @blur="
                              onIdLockInContTimesBlur(() => validateField('idLockInContTimes'))
                            "
                          />
                          <span>次內(含)鎖定(0~20, 0-表取消限制)</span>
                        </div>
                      </div>
                      <div v-if="formError.idLockInContTimes !== ''" class="invalid-msg">
                        {{ formError.idLockInContTimes }}
                      </div>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </BaseForm>
        </div>
      </BTab>
    </BTabs>

    <div class="case_btn_group my-4">
      <BButton variant="outline-success" @click="cmdUpd" v-show="allowed('Update')">更正</BButton>
      <BButton variant="outline-success" @click="cmdCls" v-show="allowed('Clear')">清除</BButton>
      <BButton variant="outline-success" @click="cmdRefresh" v-show="allowed('Refresh')"
        >重新整理</BButton
      >
    </div>
  </div>
</template>

<script setup>
/** @typedef {import('./types').SystemList} SystemList */
/** @typedef {import('./types').RuleLwod} RuleLwod */
/** @typedef {import('./types').RuleAcct} RuleAcct */
/** @typedef {import('./types').FormData} FormData */
/** @typedef {import('./types').ApiInitData} ApiInitData */
/** @typedef {import('./types').RuleLwodParams} RuleLwodParams */
/** @typedef {import('./types').RuleAcctParams} RuleAcctParams */
/** @typedef {import('./types').StringValueOption} StringValueOption */

defineOptions({
  name: 'IAMNC4030S01'
});

import { reactive, onMounted, ref, watch } from 'vue';
import { iamnc4030 } from '@/api/modules/request';
import { toYesNo, toBoolean, isNumber } from './utils';
// Stores
import { useAlertStore } from '@/stores/alertStore';
// Button權限控制
import { usePageButtonPermission } from '@/composables/usePageButtonPermission.js';
const { allowed } = usePageButtonPermission();
// Loading
import { useLoadingStore } from '@/stores/loadingStore';

import { useBooleanControl } from './composables/useBooleanControl';

const loadingStore = useLoadingStore();

const alertStore = useAlertStore();
// 控制預設密碼欄位要顯示明碼或是Password
const pwdIsFocused = ref(false);

const activeTabId = ref('');

/** @type {import('vue').Ref<StringValueOption[]>} */
const systemOptions = ref([]);

const applyToAllApplicationSystems = ref(false);

/** @type {FormData} */
const defaultData = {
  userIdMinLen: 1, // 帳戶代碼的最小長度
  idDisableInDays: 0, // 帳戶期限未使用停用設定天數
  lwod: '', // 預設密碼
  passMinLen: 0, // 密碼最小長度
  passNoSameIdName: false, // 密碼不可與使用者代號或使用者名稱相同
  passNoSpecChar: true, // 密碼不可含特殊字元
  passMixCharNum: false, // 密碼必需為文數字組合
  passNoSameTimes: 0, // 限制密碼不可近幾次相同的次數
  passChangeInDays: 90, // 密碼最長使用期限
  idUnlockInMins: 0, // 系統自動解除鎖定時間(分鐘)
  idLockInContTimes: 0, // 同一天密碼連續錯誤次數
  apId: 'IAM' // 應用系統

  // 另外以 computed 處理與 passNoSameTimes 的連動
  // passNoDefault: false,
};

// updateRuleLWOD 的參數之一
// 可以要求後端移除此參數，有 passNoSameTimes 已足夠
// 限制密碼不可與近幾次相同
const {
  booleanController: passNoDefault,
  onFocus: onPassNoSameTimesFocus,
  onBlur: onPassNoSameTimesBlur
} = useBooleanControl(
  () => formData.passNoSameTimes !== 0,
  (val) => {
    formData.passNoSameTimes = val ? 3 : 0;
    if (!val) {
      formError.passNoSameTimes = '';
    }
  }
);

// 帳戶期限未使用停用設定開關
const {
  booleanController: isIdDisableInDays,
  onFocus: onIdDisableInDaysFocus,
  onBlur: onIdDisableInDaysBlur
} = useBooleanControl(
  () => formData.idDisableInDays !== 0,
  (val) => {
    formData.idDisableInDays = val ? 60 : 0;
    if (!val) {
      formError.idDisableInDays = '';
    }
  }
);

// 密碼永遠正確 Y:密碼永遠正確 N:需於 n 天內變更
const {
  booleanController: passNoChange,
  onFocus: onPassChangeInDaysFocus,
  onBlur: onPassChangeInDaysBlur
} = useBooleanControl(
  () => formData.passChangeInDays === 0,
  (val) => {
    formData.passChangeInDays = val ? 0 : 90;
    if (val) {
      formError.passChangeInDays = '';
    }
  }
);

// 鎖定與關閉設定 Y:人工解除設定 N:系統於 n 分鐘內自動解除鎖定
const {
  booleanController: idUnlockDefault,
  onFocus: onIdUnlockInMinsFocus,
  onBlur: onIdUnlockInMinsBlur
} = useBooleanControl(
  () => formData.idUnlockInMins === 0,
  (val) => {
    formData.idUnlockInMins = val ? 0 : 5;
    if (val) {
      formError.idUnlockInMins = '';
    }
  }
);

// 鎖定與關閉設定 Y:人工解除設定 N:系統於 n 分鐘內自動解除鎖定
const {
  booleanController: enableIDLockoutPolicy,
  onFocus: onIdLockInContTimesFocus,
  onBlur: onIdLockInContTimesBlur
} = useBooleanControl(
  () => formData.idLockInContTimes !== 0,
  (val) => {
    formData.idLockInContTimes = val ? 3 : 0;
    if (!val) {
      formError.idLockInContTimes = '';
    }
  }
);

const formData = reactive({ ...defaultData });

// --- 表單驗證相關 ---
// 表單驗證error message
const formError = reactive({
  userIdMinLen: '',
  idDisableInDays: '',
  lwod: '',
  passMinLen: '',
  passNoSameTimes: '',
  passChangeInDays: '',
  idUnlockInMins: '',
  idLockInContTimes: ''
});

// 表單欄位驗證
/** @type {(val:string) => void} */
const validateField = (field) => {
  const ranges = {
    userIdMinLen: { min: 1, max: 20 },
    idDisableInDays: { min: 0, max: 999 },
    passMinLen: { min: 0, max: 16 },
    passNoSameTimes: { min: 0, max: 20 },
    passChangeInDays: { min: 0, max: 999 },
    idUnlockInMins: { min: 0, max: 999 },
    idLockInContTimes: { min: 0, max: 20 }
  };

  switch (field) {
    case 'userIdMinLen':
    case 'idDisableInDays':
    case 'passMinLen':
    case 'passNoSameTimes':
    case 'passChangeInDays':
    case 'idUnlockInMins':
    case 'idLockInContTimes':
      formError[field] =
        formData[field] < ranges[field].min ||
        formData[field] > ranges[field].max ||
        !isNumber(formData[field])
          ? '輸入數值未於設定範圍，請重新輸入。'
          : '';
      break;
    case 'lwod':
      formError.lwod = formData.lwod.length > 16 ? '預設密碼過長，請重新輸入。' : '';
      break;
  }
};

// 驗證全部
const validateAll = () => {
  validateField('userIdMinLen'); // 帳戶代碼的最小長度
  validateField('passMinLen'); // 密碼最小長度
  if (isIdDisableInDays.value) {
    validateField('idDisableInDays'); // 帳戶期限未使用停用設定天數
  }
  if (passNoDefault.value) {
    validateField('passNoSameTimes'); // 限制密碼不可與近幾次相同
  }
  if (!passNoChange.value) {
    validateField('passChangeInDays'); // 密碼最長使用期限
  }
  if (!idUnlockDefault.value) {
    validateField('idUnlockInMins'); // 鎖定與關閉設定 (2) 系統自動解除鎖定時間(分鐘)
  }
  if (enableIDLockoutPolicy.value) {
    validateField('idLockInContTimes'); // 同一天密碼連續錯誤次數
  }
  // 判斷formError 是否有錯誤訊息
  const existError = Object.values(formError).some((value) => value.length > 0);
  return existError;
};
// 重置驗證
const resetValidate = () => {
  Object.keys(formError).forEach((key) => {
    formError[/** @type {keyof typeof formError} */ (key)] = '';
  });
};

/** @type {(ruleLwodData: RuleLwod) => void} */
function setRuleLwod(ruleLwodData) {
  formData.passMinLen = ruleLwodData.passMinLen ?? defaultData.passMinLen;
  formData.passNoSameIdName =
    ruleLwodData.passNoSameIdName == null
      ? defaultData.passNoSameIdName
      : toBoolean(ruleLwodData.passNoSameIdName);
  formData.passNoSpecChar =
    ruleLwodData.passNoSpecChar == null
      ? defaultData.passNoSpecChar
      : toBoolean(ruleLwodData.passNoSpecChar);
  formData.passMixCharNum =
    ruleLwodData.passMixCharNum == null
      ? defaultData.passMixCharNum
      : toBoolean(ruleLwodData.passMixCharNum);
  formData.passNoSameTimes = ruleLwodData.passNoSameTimes ?? defaultData.passNoSameTimes;
  formData.lwod = ruleLwodData.lwod ?? defaultData.lwod;
}

/** @type {(ruleLwodData: RuleAcct) => void} */
function setRuleAcct(ruleAcctData) {
  formData.userIdMinLen = ruleAcctData.userIdMinLen ?? defaultData.userIdMinLen;
  formData.idDisableInDays = ruleAcctData.idDisableInDays ?? defaultData.idDisableInDays;
  formData.passChangeInDays = ruleAcctData.passChangeInDays ?? defaultData.passChangeInDays;
  formData.idUnlockInMins = ruleAcctData.idUnlockInMins ?? defaultData.idUnlockInMins;
  formData.idLockInContTimes = ruleAcctData.idLockInContTimes ?? defaultData.idLockInContTimes;
}

// --- 呼叫 API ---
const getInitData = async () => {
  loadingStore.show();
  try {
    const res = await iamnc4030.getInitData();
    const apiData = /** @type {ApiInitData} */ (res.data);
    if (apiData !== null) {
      setRuleLwod(apiData.ruleLwod);
      setRuleAcct(apiData.ruleAcct);

      /** @type {SystemList} */
      const _systemList = apiData.systemList;
      systemOptions.value = _systemList.map((i) => ({
        value: i.value,
        text: `${i.value} - ${i.label}`
      }));
    }
  } catch (err) {
    // 錯誤處理
    if (err instanceof Error) {
      alertStore.show(`初始化資料載入失敗: ${err.message || '未知錯誤'}`, 'danger');
    }
  } finally {
    loadingStore.hide();
  }
};

// 更正
const cmdUpd = async () => {
  if (validateAll()) {
    return;
  }

  try {
    loadingStore.show();
    let res;

    if (activeTabId.value === 'password-rule') {
      /** @type {RuleLwodParams} */
      const ruleLwodPayload = {
        passMinLen: formData.passMinLen,
        passNoSameIdName: toYesNo(formData.passNoSameIdName),
        passNoSpecChar: toYesNo(formData.passNoSpecChar),
        passMixCharNum: toYesNo(formData.passMixCharNum),
        passNoSameTimes: formData.passNoSameTimes,
        passNoDefault: toYesNo(passNoDefault.value),
        lwod: formData.lwod
      };

      res = await iamnc4030.updateRuleLWOD(ruleLwodPayload);
    } else {
      /** @type {RuleAcctParams} */
      const ruleAcctPayload = {
        apIds: applyToAllApplicationSystems.value
          ? systemOptions.value.map((o) => o.value)
          : [formData.apId],
        userIdMinLen: formData.userIdMinLen,
        idDisableInDays: formData.idDisableInDays,
        passChangeInDays: formData.passChangeInDays,
        idUnlockInMins: formData.idUnlockInMins,
        idLockInContTimes: formData.idLockInContTimes
      };

      res = await iamnc4030.updateRuleAcct(ruleAcctPayload);
    }

    if (res.result) {
      alertStore.show('更新成功', 'success');
    } else {
      throw new Error(res.message);
    }
  } catch (err) {
    // console.log('更新使用者帳戶原則發生問題：', err);
    // 錯誤處理
    if (err instanceof Error) {
      alertStore.show(`更新使用者帳戶原則失敗: ${err.message || '未知錯誤'}`, 'danger');
    }
  } finally {
    loadingStore.hide();
  }
};

async function refresh(apId = formData.apId) {
  try {
    loadingStore.show();
    let res;

    if (activeTabId.value === 'password-rule') {
      res = await iamnc4030.getRuleLWOD();
    } else {
      res = await iamnc4030.getRuleAcct({ ApId: apId });
    }

    if (res.result) {
      if (activeTabId.value === 'password-rule') {
        const apiData = /** @type {RuleLwod} */ (res.data);
        setRuleLwod(apiData);
      } else {
        const apiData = /** @type {RuleAcct} */ (res.data);
        setRuleAcct(apiData);
      }
      alertStore.show('載入成功', 'success');
    } else {
      throw new Error(res.message);
    }
  } catch (err) {
    if (err instanceof Error) {
      alertStore.show(`重新載入資料失敗: ${err.message || '未知錯誤'}`, 'danger');
    }
  } finally {
    loadingStore.hide();
  }
}
// 重新整理
const cmdRefresh = () => {
  refresh();
};
// 清除
const cmdCls = () => {
  Object.assign(formData, defaultData);
  applyToAllApplicationSystems.value = false;
  // 重置表單驗證
  resetValidate();
  alertStore.show('表單已清除', 'success');
};
// --- 呼叫 API ---

watch(
  () => formData.apId,
  (newApId) => {
    refresh(newApId);
  }
);

// --- 生命周期 ---
onMounted(() => {
  getInitData();
});
</script>

<style lang="scss" scoped>
.group-tag {
  color: #00848c;
}

.invalid-msg {
  width: 100%;
  margin-top: 0.25rem;
  font-size: 0.875rem;
  color: #dc3545;
}
/* 響應式：小螢幕時強制單列 */
@media (max-width: 768px) {
  .responsive-form {
    --form-columns: 1fr !important;
  }
}
</style>
