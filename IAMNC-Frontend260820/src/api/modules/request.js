import * as serverApi from './serverApi';
import axios from 'axios';

// API 路徑前綴：localhost 需要 /iamncbff，其他環境不需要（因為環境變數已包含 /iamncbff）
const isLocalhost = import.meta.env.VITE_API_URL?.includes('localhost');
const prefix = isLocalhost ? '/iamncbff' : '';

// ========================================
// 登入相關 API (IAMNC0000N01)
// ========================================

/**
 * 登入
 * POST /iamnc0000n01/login
 * 注意：登入 API 回應包含 userInfo 和 routerInfo，需要特殊處理
 */
export const login = async (params) => {
  // 直接使用 axios 呼叫，保留完整回應結構
  const axiosApi = axios.create({
    baseURL: import.meta.env.VITE_API_URL,
    timeout: 20000
  });

  try {
    const res = await axiosApi.post(`${prefix}/iamnc0000n01/login`, params);

    // 登入成功，返回完整結構
    const hasRtnCode = res.data.rtnCode !== undefined;
    const rtnCode = res.data.rtnCode ?? res.status;
    const isSuccess = hasRtnCode
      ? rtnCode === '0' || rtnCode === 0
      : (res.data.success ?? res.data.Success ?? true);

    return {
      result: isSuccess,
      data: res.data.data, // token
      message: res.data.rtnMsg ?? res.data.Message ?? res.data.message,
      rtnCode,
      rtnMsg: res.data.rtnMsg ?? res.data.Message ?? res.data.message,
      userInfo: res.data.userInfo, // ← 保留 userInfo
      routerInfo: res.data.routerInfo // ← 保留 routerInfo
    };
  } catch (err) {
    return {
      result: false,
      data: null,
      message: err.response?.data?.rtnMsg || err.response?.data?.message || '登入失敗',
      rtnCode: err.response?.data?.rtnCode || err.response?.status
    };
  }
};

/**
 * AD 驗證
 * 檢查當前使用者是否已有 AD 登入
 */
export const adValidation = async (params) => {
  return await serverApi.Post('/adValidation', params, { usePrefix: false });
};

// /**
//  * 雙因子登入 (使用 Keycloak Token)
//  */
export const tokenLogin = async (params) => {
  return await serverApi.Post('/tokenLogin', params, { usePrefix: false });
};

/**
 * 根據 Token 取得使用者資料
 * POST /iamnc0000n01/userbykeyidget
 * 回傳包含：userInfo, menuInfo, routerInfo
 */
export const userbyKeyIdGet = async (token) => {
  // 使用 axios 直接呼叫，保留完整回應結構（包含 userInfo, menuInfo, routerInfo）
  const axiosApi = axios.create({
    baseURL: import.meta.env.VITE_API_URL,
    timeout: 20000,
    headers: {
      'Content-Type': 'application/json;charset=utf-8',
      Accept: 'application/json',
      Authorization: `Bearer ${token}`
    }
  });

  try {
    const res = await axiosApi.post(`${prefix}/iamnc0000n01/userbykeyidget`, { token });

    const hasRtnCode = res.data.rtnCode !== undefined;
    const rtnCode = res.data.rtnCode ?? res.status;
    const isSuccess = hasRtnCode
      ? rtnCode === '0' || rtnCode === 0
      : (res.data.success ?? res.data.Success ?? true);

    return {
      result: isSuccess,
      data: {
        userInfo: res.data.userInfo, // ⭐ 保留 userInfo
        menuInfo: res.data.menuInfo, // ⭐ 保留 menuInfo
        routerInfo: res.data.routerInfo // ⭐ 保留 routerInfo
      },
      message: res.data.rtnMsg ?? res.data.Message ?? res.data.message,
      rtnCode,
      rtnMsg: res.data.rtnMsg ?? res.data.Message ?? res.data.message
    };
  } catch (err) {
    return {
      result: false,
      data: null,
      message: err.response?.data?.rtnMsg || err.response?.data?.message || '取得使用者資料失敗',
      rtnCode: err.response?.data?.rtnCode || err.response?.status
    };
  }
};

/**
 * 登出
 * POST /iamnc0000n01/logout
 * @param {Object} params
 * @param {string} params.keyId - Token (必填)
 * @param {string} params.userId - 使用者ID (必填)
 */
export const logoutHandler = async (params) => {
  return await serverApi.Post(
    `${prefix}/iamnc0000n01/logout`,
    {},
    {
      headers: {
        Authorization: `Bearer ${params.keyId}`
      },
      params: {
        keyId: params.keyId,
        userId: params.userId
      }
    }
  );
};

/**
 * 延長 Token 有效期
 * PUT /iamnc0000n01/extendtokenup
 */
export const extendToken = async (params) => {
  return await serverApi.Put(`${prefix}/iamnc0000n01/extendtokenup`, params);
};

// ========================================
// AD 認證雙因子 API
// ========================================

// 公文卡登入
export const hicosLogin = async (params) => {
  return await serverApi.Post('/api/hma/auth/hicosLogin', params, { usePrefix: false });
};

// Email 取得 OTP
export const emailGetkey = async (params) => {
  return await serverApi.Post('/api/hma/auth/emailGetkey', params, { usePrefix: false });
};

// Email OTP 驗證
export const emailVerification = async (params) => {
  return await serverApi.Post('/api/hma/auth/emailVerification', params, { usePrefix: false });
};

// 憑證登入
export const cardLogin = async (params) => {
  return await serverApi.Post('/api/hma/auth/cardLogin', params, { usePrefix: false });
};

export const home = () => {
  return serverApi.Get('/api/hma/home', {}, { usePrefix: false });
};

export const iamncApi = {
  // 確認使用者及主管是否存在
  checkUserAndManager: async (userId) => {
    return await serverApi.Get(`${prefix}/iamnccommon/checkuserandmanager`, { userId });
  },
  // 取得使用者擁有之角色
  getUserRoleMapping: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/authorized/search`, params);
  }
};

export const iamnc0003 = {
  // 1. 公佈欄
  getBullientData: async (payload) => {
    return await serverApi.Post(`${prefix}/IAMNC0003N01/GetBullientData`, payload);
  },
  getAttFileData: async (payload) => {
    return await serverApi.Post(`${prefix}/IAMNC0003N01/DownloadFile`, payload);
  }
};

// ========================================
// iamnc2010n01 - 自訂角色功能權限
// ========================================
export const iamnc2010 = {
  // 1. 取得初始化資料
  initData: async (userId) => {
    return await serverApi.Get(`${prefix}/iamnc2010n01/customRoleFunction/initData`, { userId });
  },

  // 2. 取得新增申請類別相關資料
  addApplicationType: async (params) => {
    return await serverApi.Get(
      `${prefix}/iamnc2010n01/customRoleFunction/applicationType/add`,
      params
    );
  },

  // 3. 取得變更建立角色功能權利定義相關資料
  removeApplicationType: async (params) => {
    return await serverApi.Get(
      `${prefix}/iamnc2010n01/customRoleFunction/applicationType/remove`,
      params
    );
  },

  // 4. 取得第一層資料夾清單（FirstFolder）
  getFirstFolders: async (systemId) => {
    return await serverApi.Get(`${prefix}/iamnc2010n01/customRoleFunction/functions/firstFolder`, {
      systemId
    });
  },

  // 5. 取得可選程式功能清單（根據 firstFolderId 遞迴查詢）
  getAvailableFunctions: async (queryData) => {
    return await serverApi.Post(
      `${prefix}/iamnc2010n01/customRoleFunction/availablefunctions`,
      queryData
    );
  },

  // 6. 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
  getRoleFunctionMappingCurrent: async (params) => {
    return await serverApi.Get(
      `${prefix}/iamnc2010n01/customRoleFunction/roleFunctionMapping/current`,
      params
    );
  },

  // 7. 查詢申請單紀錄資料
  searchApplicationRecords: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc2010n01/customRoleFunction/application/records/search`,
      params
    );
  },

  // 8. 使用申請單號取得申請單明細資料
  getApplicationByNo: async (applyNo) => {
    return await serverApi.Get(
      `${prefix}/iamnc2010n01/customRoleFunction/application/${encodeURIComponent(applyNo)}`
    );
  },

  // 9. 提交自訂角色權限申請單
  submitPermissionApplication: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc2010n01/customRoleFunction/permission/application`,
      params
    );
  },

  // 10. 刪除自訂角色權限申請單
  deletePermissionApplication: async (applyNo) => {
    return await serverApi.Delete(
      `${prefix}/iamnc2010n01/customRoleFunction/permission/application/${encodeURIComponent(applyNo)}`
    );
  },

  // 11. 取得角色類型清單
  getRoleKinds: async (systemId) => {
    return await serverApi.Get(`${prefix}/iamnc2010n01/customRoleFunction/roleKinds`, { systemId });
  },

  // 12. 取得匯出檔案
  getExportFile: async (applyNo) => {
    return await serverApi.Get(
      `${prefix}/iamnc2010n01/customRoleFunction/application/download/${encodeURIComponent(applyNo)}`,
      {},
      { responseType: 'blob' }
    );
  }
};

export const iamnc1010 = {
  // 1. 查詢系統資料
  query: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1010n01/systems`, params);
  },

  // 2. 新增系統
  insert: async (data) => {
    return await serverApi.Post(`${prefix}/iamnc1010n01/systems`, data);
  },

  // 3. 更新系統
  update: async (data) => {
    return await serverApi.Put(`${prefix}/iamnc1010n01/systems/${data.systemId}`, data);
  },

  // 4. 刪除系統
  delete: async (data) => {
    return await serverApi.Delete(`${prefix}/iamnc1010n01/systems/${data.systemId}`, data);
  },

  // 5. 查詢系統詳細資料
  detail: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1010n01/systems/detail`, {
      systemId: params.systemId,
      systemName: params.systemName
    });
  }
};

export const iamnc1030 = {
  // 1. 取得初始化資料（loginUserId 通過 HTTP Header 傳遞）
  getRoleInitData: async () => {
    return await serverApi.Get(`${prefix}/iamnc1030n01/roles/init-data`);
  },

  // 2. 取得角色類別清單
  getRoleKinds: async (systemId) => {
    const params = systemId ? { systemId } : {};
    return await serverApi.Get(`${prefix}/iamnc1030n01/roles/role-kinds`, params);
  },

  // 3. 查詢角色清單
  queryRoles: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc1030n01/roles/role-list`, params);
  },

  // 4. 取得頁面權限配置（userId 和 branchCode 從 Headers 自動取得）
  getRolePermissions: async () => {
    return await serverApi.Get(`${prefix}/iamnc1030n01/roles/permissions`);
  },

  // 5. 取得角色明細
  // 角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID 四欄（IAMCO_ROLE 主鍵），
  // 後端路由為 {apId}/{roleId}/{ouId}/{roleType}，四段都要帶。
  getRoleDetail: async (apId, roleId, ouId, roleType) => {
    return await serverApi.Get(
      `${prefix}/iamnc1030n01/roles/${apId}/${roleId}/${ouId}/${roleType}`
    );
  },

  // 6. 新增角色
  createRole: async (data) => {
    return await serverApi.Post(`${prefix}/iamnc1030n01/roles`, data);
  },

  // 7. 更新角色 - RESTful URL 參數格式
  updateRole: async (data) => {
    // 驗證必填參數
    if (!data.systemId || !data.roleId) {
      throw new Error('systemId 和 roleId 為必填參數');
    }
    return await serverApi.Put(`${prefix}/iamnc1030n01/roles`, data);
  },

  // 8. 刪除角色 - RESTful URL 參數格式
  deleteRole: async (data) => {
    const { systemId, roleId } = data;
    // 驗證必填參數
    if (!systemId || !roleId) {
      throw new Error('systemId 和 roleId 為必填參數');
    }
    return await serverApi.Delete(`${prefix}/iamnc1030n01/roles/${systemId}/${roleId}`);
  },

  // 8-1. 取得刪除資訊
  getDeleteInfo: async (systemId, roleId) => {
    return await serverApi.Get(`${prefix}/iamnc1030n01/roles/${systemId}/${roleId}/delete-info`);
  },

  // 9. 批次匯入角色（支援 CSV）
  importRoles: async (formData) => {
    return await serverApi.Post(`${prefix}/iamnc1030n01/roles/import`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 10. 取得角色使用者對照
  getUsersMapping: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1030n01/roles/users-mapping`, params);
  }
};

export const iamnc1040 = {
  // GET http://localhost:7267/api/iam/organization/InitData - 取得初始化資料
  initData: async () => {
    return await serverApi.Get(`${prefix}/iamnc1040n01/organization/initdata`);
  },

  // GET http://localhost:7267/api/iam/organization - 查詢組織
  query: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1040n01/organization`, params);
  },

  // POST http://localhost:7267/api/iam/organization - 新增組織
  create: async (data) => {
    return await serverApi.Post(`${prefix}/iamnc1040n01/organization`, data);
  },

  // PUT http://localhost:7267/api/iam/organization/{ouId} - 更新組織
  update: async (ouId, data) => {
    return await serverApi.Put(`${prefix}/iamnc1040n01/organization/${ouId}`, data);
  },

  // DELETE http://localhost:7267/api/iam/organization/{branchCode}/{ouId} - 刪除組織
  delete: async (branchCode, ouId) => {
    return await serverApi.Delete(`${prefix}/iamnc1040n01/organization/${branchCode}/${ouId}`);
  }
};

export const iamnc2020 = {
  getRoleKindList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/roles/authorized`, params);
  },
  getAuthorizedRoles: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/roles/authorized`, params);
  },
  getUserOuList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/ou/list`, params);
  },
  submit: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/permission/application`, params);
  },
  queryReviewFlow: async (applyNo) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/reviewFlow/${applyNo}`);
  },
  queryRoleFunMapping: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/roleFunction/search`, params);
  },
  queryFunPermission: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/function/search`, params);
  },
  query: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc2020n01/userRole/application/records/search`,
      params
    );
  },
  // 根據申請單號查詢明細（從 S02 列表選擇時使用）
  queryDetailByKey: async (applyNo) => {
    return await serverApi.Get(
      `${prefix}/iamnc2020n01/userRole/application/${encodeURIComponent(applyNo)}`
    );
  },
  delete: async (applyNo) => {
    return await serverApi.Delete(
      `${prefix}/iamnc2020n01/userRole/permission/application/${applyNo}`
    );
  },

  // 初始化資料 - 取得系統清單、分區代碼清單等基本資料
  initData: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/initData`, params);
  },

  // 取得同單位使用者清單
  getUsersOfSameUnitByUnit: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/users/byUnit`, params);
  },

  // 取得片語清單 (根據申請類型)
  getPhraseList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2020n01/userRole/phrases`, params);
  },

  // 新增權限申請 - 處理申請類型為「新增」時的相關資料載入
  radioButtonAddAction: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/applicationType/add`, params);
  },

  // 移除權限申請 - 處理申請類型為「移除」時的相關資料載入
  radioButtonRemoveAction: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/applicationType/remove`, params);
  },

  /**
   * 已授權查詢 - 查詢使用者已授權的角色和功能
   * 對應 VB 功能: IAMUserControl001.cmdSearch2_Click -> QueryIamiRelUsrRol
   *
   * @param {Object} params - 查詢參數
   * @param {string} params.BranchCode - 分區別代碼（必填）
   * @param {string[]} params.UserIds - 使用者ID清單（必填，陣列格式）
   * @param {string[]} [params.OuIds] - 組織單位ID清單（可選，陣列格式）
   * @param {string} [params.SystemId] - 應用系統ID（可選）
   * @param {string} [params.IdEnable] - 是否啟用（可選，Y/N/A=全部）
   * @param {string} [params.EDate] - 查詢日期（可選，格式：yyyy/MM/dd）
   * @returns {Promise} API 回應 - 使用者基本資訊和已授權項目列表
   */
  authorizedQuery: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc2020n01/userRole/authorized/search`, params);
  }
};

// IAMNC2030 - 使用者帳戶原則
export const iamnc2030 = {
  // 1. 取得初始化資料
  getInitData: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2030n01/initdata`, payload);
  },
  getApplyerUserInfo: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2030n01/CheckUserIdExist/${params.userId}`);
  },
  submitInfo: async (payload) => {
    return await serverApi.Post(
      `${prefix}/iamnc2030n01/submitaccountchangeapplicationreqest`,
      payload
    );
  },
  delete: async (applyNo) => {
    return await serverApi.Delete(
      `${prefix}/iamnc2030n01/deleteuseraccountchangeapplication/${applyNo}`
    );
  },
  query: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2030n01/getuseraccountchangeapplication`, payload);
  }
};

// IAMNC2040 - 使用者帳戶原則
export const iamnc2040 = {
  // 1. 取得初始化資料
  getInitData: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2040n01/initdata`, payload);
  },
  // 2.  取得使用者同單位人員列表
  getSameUnitUserList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2040n01/getusersofsameunitbyunit`, payload);
  },
  // 3. 取得已選取使用者列表
  getSelUserList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2040n01/getselecteduserlist`, params);
  },
  // 4. 查詢使用者帳號申請恢復使用申請清單
  getPersonnelExtensionOfPeriod: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2040n01/getpersonnelextensionofperiod`, payload);
  },
  // 5. 新增使用者帳號申請恢復使用申請
  SummitPersonnelExtensionOfPeriody: async (payload) => {
    return await serverApi.Post(
      `${prefix}/iamnc2040n01/summitpersonnelextensionofperiodyreqest`,
      payload
    );
  },
  // 6. 刪除使用者帳號申請恢復使用申請清單
  deletePersonnelExtensionOfPeriody: async (applyNo) => {
    return await serverApi.Delete(
      `${prefix}/iamnc2040n01/deletepersonnelextensionofperiodyrequest/${applyNo}`
    );
  }
};

// IAMNC2050 - 使用者帳戶原則
export const iamnc2050 = {
  // 1. 取得初始化資料
  getInitData: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2050n01/initdata`, payload);
  },
  // 2.  取得使用者同單位人員列表
  getSameUnitUserList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2050n01/getusersofsameunitbyunit`, payload);
  },
  // 3. 取得已選取使用者列表
  getSelUserList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2050n01/getselecteduserlist`, params);
  },
  // 4. 查詢使用者帳號申請恢復使用申請清單
  getCopyPermissions: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2050n01/getcopypermissions`, payload);
  },
  // 5. 新增使用者帳號申請恢復使用申請
  inserCopyPermissions: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2050n01/insercopypermissions`, payload);
  },
  // 6. 刪除使用者帳號申請恢復使用申請清單
  deleteCopyPermissions: async (applyNo) => {
    return await serverApi.Delete(`${prefix}/iamnc2050n01/deletecopypermissions/${applyNo}`);
  }
};

// IAMNC2060S01 - 使用者帳號申請恢復使用申請作業
export const iamnc2060 = {
  // 1. 取得初始化資料
  getInitData: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2060n01/initdata`, payload);
  },
  // 2.  取得使用者同單位人員列表
  getSameUnitUserList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc2060n01/getusersofsameunitbyunit`, payload);
  },
  // 3. 取得已選取使用者列表
  getSelUserList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc2060n01/getselecteduserlist`, params);
  },
  // 4. 查詢使用者帳號申請恢復使用申請清單
  getAcountReactiveApplyList: async (payload) => {
    return await serverApi.Post(
      `${prefix}/iamnc2060n01/getuseraccountrecoveryapplication`,
      payload
    );
  },
  // 5. 新增使用者帳號申請恢復使用申請
  addRactiveApplication: async (payload) => {
    return await serverApi.Post(
      `${prefix}/iamnc2060n01/insertuseraccountrecoveryapplication`,
      payload
    );
  },
  // 6. 刪除使用者帳號申請恢復使用申請清單
  deleteRactiveApplication: async (applyNo) => {
    return await serverApi.Delete(
      `${prefix}/iamnc2060n01/deleteuseraccountrecoveryapplication/${applyNo}`
    );
  }
};

export const iamnc3000 = {
  getInitData: async () => {
    return await serverApi.Get(`${prefix}/iamnc3000n01/initdata`);
  },
  getPendingReviewList: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc3000n01/pendingreviewlist`, params);
  },
  submitBatchReviewList: async(params) => {
    return await serverApi.Post(`${prefix}/iamnc3000n01/batchapprovalsubmit`, params);
  },
  getBatchReviewListProcessStatus: async(batchNo) => {
    return await serverApi.Get(`${prefix}/iamnc3000n01/getbatchprogress/${batchNo}`);
  }
};

export const iamnc3001 = {
  getInitData: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc3001n01/initdata`, payload);
  },
  getMgrOuIDList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc3001n01/getmgrouidlist`, payload);
  },
  getApplyNoDate: async (batchNo) => {
    return await serverApi.Get(`${prefix}/iamnc3001n01/getapplynodate/${batchNo}`);
  },
  getPermissionReviewCasesList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc3001n01/getpermissionreviewcaseslist`, payload);
  },
  getPermissionReviewCasesForOne: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc3001n01/getpermissionreviewcasesforone`, payload);
  },
  submitOK: async (payload) => {
    return await serverApi.Post(`${prefix}/IAMNC3001N01/SubmitOK`, payload);
  },
  submitDecide: async (payload) => {
    return await serverApi.Post(`${prefix}/IAMNC3001N01/SubmitDecide`, payload);
  }
};

export const iamnc3010 = {
  getCustomRoleFunPermissionDetail: async (id) => {
    return await serverApi.Get(`${prefix}/iamnc3010n01/CustomRoleFunPermissionDetail/${id}`);
  },
  submit: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc3010n01/SubmitCustomRoleFunPermissionDecision`,
      params
    );
  }
};

export const iamnc3020 = {
  getPermissionReviewDetail: async (id) => {
    return await serverApi.Get(`${prefix}/iamnc3020n01/userpermission/reviewdetail/${id}`);
  },
  submit: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc3020n01/userpermission/submit`, params);
  }
};

export const iamnc3030 = {
  getUserAccountApplyFormReviewDetail: async (applyNo) => {
    return await serverApi.Get(
      `${prefix}/iamnc3030n01/useraccountapplyformreviewdetail/${applyNo}`
    );
  },
  submit: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc3030n01/submitUserAccountReviewdetaildecision`,
      params
    );
  }
};

export const iamnc3040 = {
  getPermissionReviewDetail: async (id) => {
    return await serverApi.Get(`${prefix}/iamnc3040n01/personnelextensionofperioddetail/${id}`);
  },
  submit: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc3040n01/submitpersonnelextensionofperioddetaildecision`,
      params
    );
  }
};

export const iamnc3050 = {
  getCopyPermissionDetail: async (id) => {
    return await serverApi.Get(`${prefix}/iamnc3050n01/copypermissiondetail/${id}`);
  },
  SubmitCopyPermissionsReviewDetailDecision: async (params) => {
    return await serverApi.Post(
      `${prefix}/iamnc3050n01/submitcopypermissionsreviewdetaildecision`,
      params
    );
  }
};

export const iamnc3060 = {
  getUserAccountRecoveryDetail: async (id) => {
    return await serverApi.Get(`${prefix}/iamnc3060n01/useraccountrecoverydetail/${id}`);
  },
  submit: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc3060n01/submit`, params);
  }
};

export const iamnc1020 = {
  // 取得初始化資料
  initData: async () => {
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/init-data`);
  },

  // 取得功能權利（查詢列表）
  getFunctionsList: async (searchQuery) => {
    return await serverApi.Post(`${prefix}/iamnc1020n01/functions/search`, searchQuery);
  },

  // 取得功能權利明細
  getFunctionDetail: async (systemId, functionId) => {
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/${systemId}/${functionId}`);
  },

  // 新增功能權利
  createFunction: async (functionData) => {
    return await serverApi.Post(`${prefix}/iamnc1020n01/functions`, functionData);
  },

  // 更新功能權利
  updateFunction: async (systemId, functionId, functionData) => {
    return await serverApi.Put(
      `${prefix}/iamnc1020n01/functions/${systemId}/${functionId}`,
      functionData
    );
  },

  // 刪除前確認 - 對應 ASP.NET 的 CheckBeforeDelete 功能
  checkBeforeDelete: async (systemId, functionId) => {
    return await serverApi.Get(
      `${prefix}/iamnc1020n01/functions/${systemId}/${functionId}/check-before-delete`
    );
  },

  // 刪除功能權利 - 對應 ASP.NET 的 AccessDB_Delete_All_Relative_IAMI_FUNCTION
  deleteFunction: async (systemId, functionId) => {
    return await serverApi.Delete(`${prefix}/iamnc1020n01/functions/${systemId}/${functionId}`);
  },

  // CSV 檔案匯入
  importCsv: async (csvData) => {
    return await serverApi.Post(`${prefix}/iamnc1020n01/functions/import-csv`, csvData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 驗證父功能代號是否存在
  checkParentFunction: async (systemId, parentFunctionId) => {
    return await serverApi.Get(
      `${prefix}/iamnc1020n01/functions/check-parent/${systemId}/${parentFunctionId}`
    );
  },

  // 取得父功能選擇資料
  getParentFunctions: async (systemId) => {
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/parent-functions/${systemId}`);
  },

  // 取得功能樹狀結構資料
  getFunctionTreeView: async (systemId, firstFolderId = null) => {
    const params = firstFolderId ? { firstFolderId } : {};
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/${systemId}/tree-view`, params);
  },

  // 取得程式路徑清單
  getProgramPaths: async (systemId) => {
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/program-paths/${systemId}`);
  },

  // 取得功能對應的角色清單
  getFunctionRoles: async (systemId, functionId) => {
    return await serverApi.Get(`${prefix}/iamnc1020n01/functions/${systemId}/${functionId}/roles`);
  }
};

// IAMNC1031 - 角色與程式功能對照作業
export const iamnc1031 = {
  // IAMNC1031S01 初始化
  initData: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1031N01/rolefunction/initdata`, params);
  },

  // 取得可選程式功能清單
  getAvailableFunctions: async (queryData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/availablefunctions`,
      queryData
    );
  },

  // 取得已選程式功能清單
  getSelectedFunctions: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1031N01/rolefunction/selectedfunctions`, params);
  },

  // 【停用】舊的角色功能對照更新路徑。最終寫的是 IAMNO_REL_ROLE_FUN，
  // 該表已無人讀取；DTO 也只有兩段鍵、無法表達單位自訂角色。
  // 畫面上的「更正」走 updateByPermissions。
  // 詳見後端 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明。
  // // 更新角色程式功能對照
  // updateRoleFunction: async (updateData) => {
  //   return await serverApi.Post(`${prefix}/IAMNC1031N01/rolefunction/update`, updateData);
  // },

  // 取得匯入初始資料 (所有角色和功能清單)
  getImportInitData: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1031N01/rolefunction/import/initdata`, params);
  },

  // 統一的批次匯入含驗證
  importRoleFunctionCsv: async (formData) => {
    return await serverApi.Post(`${prefix}/IAMNC1031N01/rolefunction/import`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 取得子系統代號
  getFunctionsBusCode: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1031N01/rolefunction/getFunctionsBusCode`, params);
  },

  // 取得可選程式功能清單(含按鈕權限)
  getFunctionsByPermissions: async (queryData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/getFunctionsByPermissions`,
      queryData
    );
  },

  // 取得已選程式功能清單(含按鈕權限)
  getSelectedFunctionsByPermissions: async (queryData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/getSelectedFunctionsByPermissions`,
      queryData
    );
  },

  // 查詢角色已授權功能的按鈕權限狀態（含勾選狀態）
  queryRoleAuthorizedFunctionsWithButtonState: async (queryData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/queryRoleAuthorizedFunctionsWithButtonState`,
      queryData
    );
  },

  // 更新
  updateByPermissions: async (updateData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/updateByPermissions`,
      updateData
    );
  },

  // 取得該角色所有需要資料控管功能的資料權限設定（IAMCO_ROLE_FUN_DATA）
  // 需帶完整的四段角色鍵 systemId / roleType / ouId / roleId
  // subSys 可省略，後端會沿用該角色既有的系統別並在回應裡帶回 effectiveSubSys
  getRoleDataPermissions: async (query) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/dataPermissions/query`,
      query
    );
  },

  // 匯入角色權限。formData 需帶 SystemId / FileName / FileContent
  // 檔案是單一 xlsx，三個工作表分別對應功能授權、按鈕權限、資料權限
  importRolePermissions: async (formData) => {
    return await serverApi.Post(`${prefix}/IAMNC1031N01/rolefunction/permissions/import`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 【停用】資料權限設定改以功能代號導覽後不再需要系統別清單。
  // 詳見後端 IAMNC1031N01Repository.GetDataSubSystems 的停用說明。
  // // 取得系統別清單。依規格書 IAMCO_FUN.DATA_SOURCE 的資料描述
  // // 「系統別=ICMCO_CODE(PXX,986)」，系統別與功能無關，是一份共用代碼
  // getDataSubSystems: async () => {
  //   return await serverApi.Post(
  //     `${prefix}/IAMNC1031N01/rolefunction/dataPermissions/subSystems`,
  //     {}
  //   );
  // },

  // 更新某支功能的資料功能權限
  updateFunctionDataPermissions: async (query) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/dataPermissions/update`,
      query
    );
  },

  // 驗證功能互斥性
  validateFunctionExclusive: async (validationData) => {
    return await serverApi.Post(
      `${prefix}/IAMNC1031N01/rolefunction/functions/validateexclusive`,
      validationData
    );
  }
};

// IAMNC1050 - 使用者資料維護
export const iamnc1050 = {
  // 1. 取得初始化資料
  getInitData: async () => {
    return await serverApi.Get(`${prefix}/iamnc1050n01/users/initdata`);
  },

  // 2. 查詢使用者資料
  searchUsers: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc1050n01/users/search`, params);
  },

  // 3. 取得使用者詳細資料
  getUserDetail: async (branchCode, userId) => {
    return await serverApi.Get(`${prefix}/iamnc1050n01/users/${branchCode}/${userId}`);
  },

  // 4. 刪除使用者
  deleteUser: async (branchCode, userId) => {
    return await serverApi.Delete(`${prefix}/iamnc1050n01/users/${branchCode}/${userId}`);
  },

  // 5. 新增使用者
  createUser: async (data) => {
    return await serverApi.Post(`${prefix}/iamnc1050n01/users`, data);
  },

  // 6. 更新使用者
  updateUser: async (userId, data) => {
    return await serverApi.Put(`${prefix}/iamnc1050n01/users/${userId}`, data);
  },

  // 7. 重設密碼
  resetPassword: async (data) => {
    return await serverApi.Post(`${prefix}/iamnc1050n01/users/reset-password`, data);
  },

  // 8. 驗證主管代號
  validateManager: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1050n01/users/validate-manager`, params);
  },

  // 9. 批次匯入使用者
  importUsers: async (formData) => {
    return await serverApi.Post(`${prefix}/iamnc1050n01/users/import_users`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 10. 使用者角色查詢
  getUserRoleInfo: async (data) => {
    return await serverApi.Post(`${prefix}/iamnccommon/GetRoleId`, data);
  },

  // 11. 主管代碼查詢
  getSupervisorList: async (data) => {
    return await serverApi.Post(`${prefix}/iamnccommon/GetSupervisorList`, data);
  },

  // 12. 印表機群組列表查詢
  getPrinterGroupList: async (branchCode) => {
    return await serverApi.Get(`${prefix}/iamnc1050n01/users/GetPrinterGroups/${branchCode}`);
  },

  // 13. 批次匯入使用者應用系統
  importApps: async (formData) => {
    return await serverApi.Post(`${prefix}/iamnc1050n01/users/import_apps`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // 14. 查詢使用者隸屬組織清單
  getUserOuidList: async (branchCode) => {
    return await serverApi.Get(`${prefix}/iamnc1050n01/users/GetBranchCode/${branchCode}`);
  }
};

// IAMNC4010 - 公告事項管理作業
export const iamnc4010 = {
  // 1. 取得系統列表
  getSystemList: async () => {
    return await serverApi.Get(`${prefix}/iamnc4010n01/getsystemlist`);
  },
  // 2. 讀取公告清單
  getBulletinsList: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc4010n01/getbulletinslist`, payload);
  },
  // 3. 讀取單筆公告
  getBulletin: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc4010n01/getbulletins`, params);
  },
  // 4. 新增公告事項
  insertBulletiinfo: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc4010n01/insertbulletiinfo`, payload, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  // 5. 更新公告事項
  updateBulletiinfo: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc4010n01/updatebulletiinfo`, payload, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  // 6. 刪除公告事項
  deleteBulletiinfo: async (msgseq) => {
    return await serverApi.Delete(`${prefix}/iamnc4010n01/deletebulletiinfo/${msgseq}`);
  }
};

// IAMNC4020 - 作業畫面使用規定說明設定
export const iamnc4020 = {
  // 1. 取得醫療子系統列表
  getSysCodeList: async () => {
    return await serverApi.Get(`${prefix}/iamnc4020n01/getsystemcodelist`);
  },
  // 2. 取得作業畫面代碼列表
  getProcCodeList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc4020n01/getproccodelist`, params);
  },
  // 3. 查詢作業畫面使用規定說明設定清單
  getProcDescList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc4020n01/getprocdesclist`, params);
  },
  // 4. 新增作業畫面使用規定說明設定
  insertPprocDesc: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc4020n01/insertprocdesciinfo`, payload, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  // 5. 更新作業畫面使用規定說明設定
  updatePprocDesc: async (payload) => {
    return await serverApi.Post(`${prefix}/iamnc4020n01/updateprocdesciinfo`, payload, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },
  // 6. 刪除作業畫面使用規定說明設定
  deleteProcdesc: async (payload) => {
    return await serverApi.Delete(`${prefix}/iamnc4020n01/deleteprocdesciinfo`, payload);
  }
};

// IAMNC4030 - 使用者帳戶原則
export const iamnc4030 = {
  // 1. 取得初始化資料
  getInitData: async () => {
    return await serverApi.Get(`${prefix}/iamnc4030n01/initdata`);
  },
  // 2. 取得密碼規則資料
  getRuleLWOD: async () => {
    return await serverApi.Get(`${prefix}/iamnc4030n01/RuleLwod`);
  },
  // 3. 更新密碼規則資料
  updateRuleLWOD: async (payload) => {
    return await serverApi.Put(`${prefix}/iamnc4030n01/RuleLWOD`, payload);
  },
  // 4. 取得帳號與期限規則資料
  getRuleAcct: async (payload) => {
    return await serverApi.Get(`${prefix}/iamnc4030n01/RuleAcct`, payload);
  },
  // 5. 更新帳號與期限規則資料
  updateRuleAcct: async (payload) => {
    return await serverApi.Put(`${prefix}/iamnc4030n01/RuleAcct`, payload);
  }
};

// IAMNC1060 - 代理人設定
export const iamnc1060 = {
  // 1. 取得初始化資料
  initData: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1060n01/delegate/initdata`, params);
  },
  // 2. 查詢代理人清單 /iamncapi/iamnc1060n01/delegate/search?PageIndex=1&PageSize=10
  queryDelegateList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1060n01/delegate/search`, params);
  },
  // 3. 查詢單筆代理人資料 /iamncapi/iamnc1060n01/delegate/GetDelegateDetail?delegateId=1
  getDelegateDetail: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1060n01/delegate/GetDelegateDetail`, params);
  },
  // 4. 新增代理人設定 - POST /iamncapi/iamncapi/IAMNC1060N01/createDelegate
  create: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc1060n01/delegate/createDelegate`, params);
  },
  // 5. 取得同分區使用者清單
  getUsers: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1060n01/delegate/getUsers`, params);
  },
  // 6. 更新代理人設定 PUT /iamncapi/iamncapi/IAMNC1060N01/delegate/UpdateDelegate
  updateDelegate: async (params) => {
    return await serverApi.Put(`${prefix}/iamnc1060n01/delegate/UpdateDelegate`, params);
  },
  // 7. 刪除代理人設定 DELETE /iamncapi/iamnc1060n01/delegate/{delegateId}
  deleteDelegate: async (params) => {
    return await serverApi.Delete(`${prefix}/iamnc1060n01/delegate/${params}`);
  }
};

// IAMNC1070 - 代理人設定
export const iamnc1070 = {
  // 1. 查詢列表
  getAgentTypeList: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1070n01/AgentType/search`, params);
  },
  // 2. 取得單筆
  getAgentTypeDetail: async (params) => {
    return await serverApi.Get(`${prefix}/iamnc1070n01/AgentType/GetDetail`, params);
  },
  // 3. 新增
  create: async (params) => {
    return await serverApi.Post(`${prefix}/iamnc1070n01/AgentType/Create`, params);
  },
  // 4. 更新
  update: async (params) => {
    return await serverApi.Put(`${prefix}/iamnc1070n01/AgentType/Update`, params);
  },
  // 5. 刪除
  delete: async (params) => {
    return await serverApi.Delete(`${prefix}/iamnc1070n01/AgentType/Delete/${params}`);
  }
};

// IAMNC1080 - 人員轉調離職
export const iamnc1080 = {
  // 1. 初始化
  getInitData: async () => {
    return await serverApi.Get(`${prefix}/IAMNC1080N01/InitData`);
  },
  // 2. 查詢列表
  getSearchList: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1080N01/search`, params);
  },
  // 3. 查詢明細
  getDetail: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1080N01`, params);
  },
  // 4. 新增
  create: async (params) => {
    return await serverApi.Post(`${prefix}/IAMNC1080N01/Create`, params);
  },
  // 5. 更新
  update: async (rowId, params) => {
    return await serverApi.Put(`${prefix}/IAMNC1080N01/Update/${rowId}`, params);
  },
  // 6. 刪除
  delete: async (params) => {
    return await serverApi.Delete(`${prefix}/IAMNC1080N01/Delete/${params}`);
  },
  // 7. 取得使用者清單 (BFF 轉接至 /IAMNC1060N01/delegate/getUsers)
  getUsers: async (params) => {
    return await serverApi.Get(`${prefix}/IAMNC1080N01/getUsers`, params);
  }
};

// ========================================
// IAMNCCommon - 通用 API
// ========================================

/**
 * 取得 Router 資訊
 * POST /iamncapi/IAMNCCommon/GetRouterInfo
 */
export const getRouterInfo = async (params) => {
  return await serverApi.Post(`${prefix}/iamncapi/IAMNCCommon/GetRouterInfo`, params);
};

// 取得客戶端 IP 地址
export const clientIp = async () => {
  try {
    // 使用免費的 IP 查詢服務
    const response = await fetch('https://api.ipify.org?format=json');
    const data = await response.json();
    return { result: true, data: { ip: data.ip } };
  } catch {
    // 如果無法取得外部 IP，返回本地 IP
    return { result: false, data: { ip: '127.0.0.1' } };
  }
};

// 前端日誌記錄
export const frontendLog = async (logData) => {
  try {
    return await serverApi.Post(`${prefix}/common/frontend-log`, logData);
  } catch (error) {
    // 如果日誌 API 失敗，靜默處理，不影響主要功能
    // console.warn('前端日誌記錄失敗:', error);
    return { result: false, error: error.message };
  }
};
