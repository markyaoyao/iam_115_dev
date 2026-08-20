import { reactive, ref, computed } from 'vue';

/**
 * 共用最小欄位表單模型 (Factory)。
 * 目的：集中管理「可送出(domain)」與「純 UI 狀態(ui)」並提供動態 payload 白名單控制。
 * 使用情境：多個申請頁共用：提交者 / 分區別 / 基礎流程欄位。
 *
 * options:
 *  - autoToday: Boolean  是否自動帶入今天日期到 applyDate
 *  - extraDomain: Object  擴充業務欄位 (會進 domain，可加入白名單後送出)
 *  - extraUI: Object      擴充純 UI 狀態欄位 (永不送出)
 *  - payloadExtraWhitelist: String[] 啟動時立即追加到白名單的欄位
 *  - baseWhitelistOverride: String[]  完全覆蓋內建白名單
 *
 * 回傳：
 *  - domain: reactive 可送出資料(原始來源)
 *  - ui: reactive 介面狀態
 *  - submitterName / submitBranchName: computed 衍生 (submitterName 僅映射，不落實欄位)
 *  - whitelist: ref<String[]> 目前有效白名單 (動態可調)
 *  - buildPayload(): 根據 whitelist 抽取 domain 欄位 -> 送出物件
 *  - setSubmitter(), setBranchCodeList(), applyInit(), applyAuthContext(): 初始化/整合輔助
 *  - addToWhitelist(), removeFromWhitelist(), replaceWhitelist(): 動態調整白名單
 *  - resetDomain(), resetUI(): 重置函式
 */
export function createFormModelBase(options = {}) {
  // <-- 工廠函式
  const {
    autoToday = true,
    extraDomain = {},
    extraUI = {},
    payloadExtraWhitelist = [],
    baseWhitelistOverride = null
  } = options;

  // -------- 外部資料 --------
  let externalBranchCodeList = null; // 可以動態設定

  // -------- Domain 基礎欄位 --------
  const todayISO = () => new Date().toISOString().split('T')[0];
  const baseDomainDefaults = {
    applyDate: autoToday ? todayISO() : null, // 預設今日，可關閉 autoToday 延遲決定
    applyNo: null,
    thisFlowOrder: null,
    approvalDate: null,
    submitterId: null,
    submitOuId: null,
    submitBranchCode: null,
    loginBranchCode: null
    // submitOrgLevelId: null,
  };
  const domain = reactive({ ...baseDomainDefaults, ...extraDomain });

  // -------- UI 狀態 (不進 payload) --------
  const uiDefaults = { loading: false, ready: false, error: null };
  const ui = reactive({ ...uiDefaults, ...extraUI });

  // -------- Maps / Cache (名稱對照 / 快取，避免不同步) --------
  const submitterMap = ref({}); // userId -> userObject
  const branchMap = ref({}); // branchCode -> { code,name }

  /**
   * 設定提交者 (僅存 id，其餘顯示資訊以 map/computed 取得，避免冗餘)
   * @param {Object} user - { id,name,ouId,originBranchCode,branchCode,... }
   */
  function setSubmitter(user) {
    if (!user || !user.id) {return;}
    submitterMap.value[user.id] = user;
    domain.submitterId = user.id;
    // 只在尚未有值時補：避免後續頁面操作覆蓋
    if (!domain.submitOuId) {domain.submitOuId = user.ouId || null;}
    if (!domain.submitBranchCode) {domain.submitBranchCode = user.originBranchCode || user.branchCode || null;}
  }

  /**
   * 設定分區別清單並轉 map 加速查詢
   * @param {Array<{code:string,name?:string}>} list
   */
  function setBranchCodeList(list) {
    if (Array.isArray(list)) {
      branchMap.value = list.reduce((acc, b) => {
        if (b.code) {acc[b.code] = b;}
        return acc;
      }, {});
    }
  }

  // -------- Computed (不落實值的顯示欄位) --------
  const submitterName = computed(() => {
    const u = submitterMap.value[domain.submitterId];
    return u?.name || '';
  });
  const submitBranchName = computed(() => {
    const code = domain.submitBranchCode;
    // 如果有外部傳入的 branchCodeList，優先使用
    if (externalBranchCodeList && externalBranchCodeList.value) {
      const branchItem = externalBranchCodeList.value.find(b => b.value === code);
      return branchItem?.name || '';
    }
    // 否則使用內部 branchMap
    return branchMap.value[code]?.name || '';
  });

  // -------- Payload 白名單（支援動態調整） --------
  let initialBaseWhitelist = [
    'applyDate',
    'submitterId',
    'submitOuId',
    'submitBranchCode',
    'loginBranchCode'
  ];
  if (Array.isArray(baseWhitelistOverride)) {
    // 完全覆蓋模式：呼叫端自行決定全部欄位
    initialBaseWhitelist = [...baseWhitelistOverride];
  }
  const whitelistRef = ref([...new Set([...initialBaseWhitelist, ...payloadExtraWhitelist])]);

  /** 新增欄位到白名單（去重） */
  function addToWhitelist(keys) {
    if (!keys) {return;}
    const arr = Array.isArray(keys) ? keys : [keys];
    const set = new Set(whitelistRef.value);
    arr.forEach(k => {
      if (k && typeof k === 'string') {set.add(k);}
    });
    whitelistRef.value = [...set];
  }

  /** 自白名單移除欄位 */
  function removeFromWhitelist(keys) {
    if (!keys) {return;}
    const arr = Array.isArray(keys) ? keys : [keys];
    const set = new Set(whitelistRef.value);
    arr.forEach(k => set.delete(k));
    whitelistRef.value = [...set];
  }

  /** 完整替換白名單（高風險操作） */
  function replaceWhitelist(keys) {
    if (Array.isArray(keys)) {whitelistRef.value = [...new Set(keys)];}
  }

  /**
   * 建立送出資料 (payload)。
   * 僅複製 domain 中屬於白名單的欄位，不包含任何 UI 狀態；
   * 可用 extra 合併臨時欄位（如 token、固定旗標）。
   * @param {Object} extra - 額外合併欄位
   */
  function buildPayload(extra = {}) {
    const out = {};
    for (const k of whitelistRef.value) {out[k] = domain[k] ?? null;}
    return { ...out, ...extra };
  }

  // -------- Reset --------
  /** 重置 domain (全部或指定欄位) */
  function resetDomain(fields) {
    const defaults = { ...baseDomainDefaults, ...extraDomain };
    if (Array.isArray(fields) && fields.length) {
      fields.forEach(f => {
        if (f in defaults) {domain[f] = defaults[f];}
      });
    } else {
      Object.keys(defaults).forEach(k => {
        domain[k] = defaults[k];
      });
    }
  }
  /** 重置 UI 狀態 (全部或指定欄位) */
  function resetUI(fields) {
    const defaults = { ...uiDefaults, ...extraUI };
    if (Array.isArray(fields) && fields.length) {
      fields.forEach(f => {
        if (f in defaults) {ui[f] = defaults[f];}
      });
    } else {
      Object.keys(defaults).forEach(k => {
        ui[k] = defaults[k];
      });
    }
  }

  // -------- 外部整合 --------
  /** 將 useCommonInit 的結果套入 (submitter / branchCodeList) */
  function applyInit(init) {
    if (init?.submitter) {setSubmitter(init.submitter);}
    if (Array.isArray(init?.branchCodeList)) {setBranchCodeList(init.branchCodeList);}
  }
  /**
   * 從 authContext 注入登入者基礎資訊。
   * 不覆蓋已存在的 domain 值，避免使用者操作被回寫。
   */
  function applyAuthContext(auth) {
    if (!auth) {return;}
    if (auth.userId && !domain.submitterId) {domain.submitterId = auth.userId;}
    if (auth.userName) {
      // 只需確保 map 有資料以供 computed 顯示
      submitterMap.value[auth.userId] = { id: auth.userId, name: auth.userName };
    }
    if (auth.loginBranchCode && !domain.submitBranchCode) {domain.submitBranchCode = auth.loginBranchCode;}
  }

  // -------- 設定函數 --------
  /**
   * 設定外部分區別清單（用於 computed 計算）
   */
  function setExternalBranchCodeList(list) {
    externalBranchCodeList = list;
  }

  return {
    // state
    domain,
    ui,
    // cache
    submitterMap,
    branchMap,
    // computed
    submitterName,
    submitBranchName,
    // helpers
    setSubmitter,
    setBranchCodeList,
    setExternalBranchCodeList,
    buildPayload,
    addToWhitelist,
    removeFromWhitelist,
    applyInit,
    applyAuthContext
  };
}

// 使用示例：
// const form = createFormModelBase()
// form.addToWhitelist(['systemId'])
// form.removeFromWhitelist('approvalDate')
// const payload = form.buildPayload()
