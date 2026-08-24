import axios from "axios";
import { responseErr } from "../../utils/apiUtils.js";
import { API_BASE_URL } from "../../../server.js";
import FormDataForFileUpload from "form-data";

/**
 * IAMNC Controller
 *
 * 模組索引（按在文件中的位置）：
 * ===================================
 *
 * 【基礎工具函數】
 * - requireBaseUrl()
 * - handleErr()
 * - buildUrl()
 * - extractParams()
 * - toPascalCase()
 * - validateRequired()
 * - validatePathParams()
 * - buildPathWithParams()
 * - doRequest()
 *
 * 【舊版 API（向下相容）】
 * - IAMNC2020 - 用戶角色映射相關
 * - IAMCommon - 通用代碼/單位查詢
 * - IAMNC2010 - 初始化/角色清單/申請記錄
 * - IAMNC3000 - 待審核清單
 * - IAMNC3020 - 權限審核明細/提交
 *
 * 【新版模組】（應按編碼順序排列，目前順序待調整）
 * - IAMNC1040N01 - 組織管理 (Organization Management)
 * - IAMNC1050N01 - 用戶管理 (User Management)
 * - IAMNC1010N01 - 系統管理 (Systems Management) ⚠️ 應提前
 * - IAMNC1020N01 - 功能管理 (Function Management) ⚠️ 應提前
 * - IAMNC1030N01 - 角色管理 (Role Management)
 * - IAMNC1031N01 - 角色功能管理 (Role Function Management)
 *
 * 【正確的模組順序】（建議未來重構時調整）
 * 1. IAMNC1010N01 - 系統管理
 * 2. IAMNC1020N01 - 功能管理
 * 3. IAMNC1030N01 - 角色管理
 * 4. IAMNC1031N01 - 角色功能管理
 * 5. IAMNC1040N01 - 組織管理
 * 6. IAMNC1050N01 - 用戶管理
 *
 * 【向下相容別名】
 * - 文件末尾的舊API別名映射
 */

const iamncController = {};

// 獲取基礎URL（向下相容）
function requireBaseUrl() {
  return API_BASE_URL.replace(/\/+$/, "");
}

// 向下相容的錯誤處理（保留原有邏輯）
function handleErr(error, res) {
  // 使用新的統一錯誤處理
  responseErr(res, error);
}

// 建立完整 URL 並附加查詢參數（自動忽略空值）
function buildUrl(path, query) {
  const base = requireBaseUrl();

  // 根據後端 API URL 決定前綴
  // 如果是 K8s 內部服務 (h20-iamnc-api-svc)，使用 /iamncapi
  // 如果是外部服務 (med3appdev.intra.nhi.gov.tw)，使用 /iamnc0000s/api
  const isInternalK8s = base.includes("h20-iamnc-api-svc") || base.includes("localhost");
  const apiPrefix = isInternalK8s ? "/iamncapi" : "/iamnc0000s/api";

  let url = base + apiPrefix + path;
  if (query && typeof query === "object") {
    const params = new URLSearchParams();
    Object.entries(query).forEach(([k, v]) => {
      if (v !== undefined && v !== null && v !== "") params.append(k, v);
    });
    const qs = params.toString();
    if (qs) url += (url.includes("?") ? "&" : "?") + qs;
  }
  return url;
}

/**
 * 從 req.query 或 req.body 提取參數（支持大小寫不敏感）
 * @param {object} source - req.query 或 req.body
 * @param {string[]} paramNames - 需要提取的參數名稱數組（使用 camelCase）
 * @returns {object} 提取後的參數對象（camelCase）
 */
function extractParams(source, paramNames) {
  const result = {};
  paramNames.forEach((name) => {
    // 支持 PascalCase 和 camelCase
    const pascalCase = name.charAt(0).toUpperCase() + name.slice(1);
    const value = source[pascalCase] || source[name];
    // 允許陣列和物件直接傳遞，只過濾掉 undefined、null 和空字串（但保留空陣列）
    if (value !== undefined && value !== null) {
      if (Array.isArray(value) || typeof value === "object") {
        result[name] = value;
      } else if (value !== "") {
        result[name] = value;
      }
    }
  });
  return result;
}

/**
 * 將 camelCase 參數對象轉換為 PascalCase（用於發送給 .NET 後端）
 * @param {object} params - camelCase 格式的參數對象
 * @returns {object} PascalCase 格式的參數對象
 */
function toPascalCase(params) {
  const result = {};
  Object.entries(params).forEach(([key, value]) => {
    const pascalKey = key.charAt(0).toUpperCase() + key.slice(1);
    result[pascalKey] = value;
  });
  return result;
}

/**
 * 驗證必填參數
 * @param {object} params - 參數對象
 * @param {string[]} requiredFields - 必填欄位名稱數組
 * @returns {object|null} 如果有缺失則返回錯誤對象，否則返回 null
 */
function validateRequired(params, requiredFields) {
  for (const field of requiredFields) {
    const value = params[field];
    // 檢查是否存在
    if (value === undefined || value === null) {
      return {
        success: false,
        message: `缺少必填參數: ${field}`,
      };
    }
    // 如果是陣列，檢查是否為空
    if (Array.isArray(value) && value.length === 0) {
      return {
        success: false,
        message: `必填參數 ${field} 不能為空陣列`,
      };
    }
    // 如果是字串，檢查是否為空白
    if (typeof value === "string" && value.trim() === "") {
      return {
        success: false,
        message: `必填參數 ${field} 不能為空白`,
      };
    }
  }
  return null;
}

/**
 * 驗證路徑參數
 * @param {object} params - 路徑參數對象
 * @param {string[]} requiredParams - 必填參數名稱
 * @returns {object|null} 如果有缺失則返回錯誤對象，否則返回 null
 */
function validatePathParams(params, requiredParams) {
  for (const field of requiredParams) {
    if (!params[field]) {
      return {
        success: false,
        message: `缺少 ${field} 參數`,
      };
    }
  }
  return null;
}

/**
 * 構建帶路徑參數的 URL 路徑
 * @param {string} template - 路徑模板，例如 "/test/{systemId}/{roleId}"
 * @param {object} params - 參數對象
 * @returns {string} 替換後的路徑
 */
function buildPathWithParams(template, params) {
  let path = template;
  Object.entries(params).forEach(([key, value]) => {
    path = path.replace(`{${key}}`, encodeURIComponent(value));
  });
  return path;
}

/**
 * 建立轉發 headers（用於檔案上傳等直接使用 axios 的場景）
 * 將前端傳來的重要 headers 合併到 formData headers 中
 * @param {object} req - Express request 物件
 * @param {object} formData - FormData 物件
 * @returns {object} 合併後的 headers
 */
function buildForwardHeaders(req, formData) {
  const headers = {
    ...formData.getHeaders(),
  };
  const headersToForward = ["x-user-id", "x-branch-code", "authorization"];
  headersToForward.forEach((headerName) => {
    if (req.headers[headerName]) {
      headers[headerName] = req.headers[headerName];
    }
  });
  return headers;
}

/**
 * 發送請求到後端 API
 * @param {string} method - HTTP 方法
 * @param {string} url - 完整 URL
 * @param {object} body - 請求 body
 * @param {object} res - Express response 物件
 */
async function doRequest(method, url, body, res, originalReq = null, isFileDownload = false) {
  try {
    console.log(`[DEBUG] doRequest - ${method.toUpperCase()} ${url}`);
    console.log(`[DEBUG] doRequest - originalReq provided:`, !!originalReq);
    
    // 如果有 originalReq，記錄所有 headers
    if (originalReq) {
      console.log(`[DEBUG] doRequest - All incoming headers:`, JSON.stringify(originalReq.headers, null, 2));
    }

    // 基本 headers
    const headers = { "content-type": "application/json" };
    // 如果有原始請求，傳遞重要的 headers
    if (originalReq) {
      const headersToForward = [
        "x-user-id",
        "x-branch-code",
        "authorization",
        "content-type",
      ];
      headersToForward.forEach((headerName) => {
        if (originalReq.headers[headerName]) {
          headers[headerName] = originalReq.headers[headerName];
          console.log(
            `[DEBUG] doRequest - ✅ Forwarding header ${headerName}: ${originalReq.headers[headerName]}`
          );
        } else {
          console.log(
            `[DEBUG] doRequest - ❌ Header ${headerName} NOT found in request`
          );
        }
      });
    } else {
      console.log(`[DEBUG] doRequest - ⚠️  No originalReq provided, only forwarding content-type`);
    }

    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;

    const cfg = {
      method: method.toLowerCase(),
      url,
      headers,
      timeout: requestTimeout,
      validateStatus: () => true, // 接受所有狀態碼
    };

    console.log(
      `[DEBUG] doRequest - Request headers:`,
      JSON.stringify(cfg.headers, null, 2)
    );

    if (["post", "put", "patch", "delete"].includes(cfg.method) && body) {
      cfg.data = body;
    }
    const response = await axios(cfg);
    console.log(
      `[DEBUG] doRequest - Response: ${response.status} ${response.statusText}`
    );
	console.log(`[DEBUG] doRequest - Response data:`, response.data);
	
	// 判斷若為檔案下載時，需做額外處理
	if (isFileDownload) {
      res.setHeader('Content-Type', response.headers['content-type'] || 'application/octet-stream');
      if (response.headers['content-disposition']) {
        res.setHeader('Content-Disposition', response.headers['content-disposition']);
      }
	  res.setHeader('Access-Control-Expose-Headers', 'Content-Disposition')
      return res.status(response.status).send(response.data);
    }

    // 正確傳遞後端的狀態碼
    return res.status(response.status).json(response.data);
  } catch (error) {
    console.error(`[ERROR] doRequest - Network error:`, error.message);
    // 只有在網路錯誤或其他非 HTTP 錯誤時才會到這裡
    return handleErr(error, res);
  }
}

// ================== 現有功能（已統一回傳格式） ==================
// IAMNC2020 初始化資料
iamncController.getIAMNC2020InitData = async (req, res) => {
  try {
    const params = extractParams(req.query, ["loginUserId", "branchCode"]);
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/userRole/initData", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2020 單選按鈕新增動作
iamncController.radioButtonAddAction = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "formType",
      "applyType",
      "systemId",
      "branchCode",
      "userId",
      "ouId",
    ]);

    // 驗證必填參數
    const validationError = validateRequired(params, [
      "formType",
      "applyType",
      "systemId",
      "branchCode",
      "userId",
      "ouId",
    ]);
    if (validationError) {
      return res.status(400).json(validationError);
    }
    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/applicationType/add"),
      params,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2020 單選按鈕移除動作
iamncController.radioButtonRemoveAction = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "applyType",
      "systemId",
      "branchCode",
      "userId",
    ]);

    // 驗證必填參數
    const validationError = validateRequired(params, [
      "applyType",
      "systemId",
      "branchCode",
      "userId",
    ]);
    if (validationError) {
      return res.status(400).json(validationError);
    }

    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/applicationType/remove"),
      params,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2020 授權角色功能查詢
iamncController.authorizedQuery = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "userIds",
      "ouIds",
      "systemId",
      "idEnable",
      "eDate",
    ]);

    // 驗證必填參數
    const validationError = validateRequired(params, ["branchCode", "userIds"]);
    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 驗證 userIds 是否為陣列
    if (!Array.isArray(params.userIds)) {
      return res.status(400).json({
        success: false,
        message: "UserIds 必須是陣列格式",
      });
    }

    // 轉換為 PascalCase 給後端
    const requestBody = toPascalCase(params);

    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/authorized/search"),
      requestBody,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2020 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
iamncController.getUserRoleMapping = async (req, res) => {
  try {
    const url = buildUrl("/iamnc2020n01/UserRoleMapping/search/");
    return doRequest("post", url, req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMCommon CheckUserAndManager
iamncController.checkUserAndManager = async (req, res) => {
  try {
    const params = extractParams(req.query, ["userId"]);
    const validationError = validateRequired(params, ["userId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnccommon/CheckUserAndManager", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 初始化資料
iamncController.initData = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc2010n01/customRoleFunction/initData"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得新增申請類別相關資料
iamncController.addApplicationType = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        "/IAMNC2010N01/customRoleFunction/applicationType/add",
        req.query
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得變更建立角色功能權利定義相關資料
iamncController.removeApplicationType = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        "/IAMNC2010N01/customRoleFunction/applicationType/remove",
        req.query
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得角色資料
iamncController.getCustomRoleFunctionRole = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC2010N01/customRoleFunction/role", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得第一層資料夾功能
iamncController.getFirstFolderFunctions = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        "/IAMNC2010N01/customRoleFunction/functions/firstFolder",
        req.query
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得可用功能清單
iamncController.getAvailableFunctionsForCustomRole = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC2010N01/customRoleFunction/availablefunctions"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 角色清單（systemId, ouId, applyType 必填；roleKind 選填）
iamncController.authorityRolePhrase = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "systemId",
      "ouId",
      "roleKind",
      "applyType",
    ]);
    const validationError = validateRequired(params, [
      "systemId",
      "ouId",
      "applyType",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc2010n01/customRoleFunction/authorityRolePhrase", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 查詢角色檔及使用者角色關聯檔之角色與已授權角色資料
iamncController.currentRoleFunctionMapping = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId", "roleId", "roleKind"]);
    const validationError = validateRequired(params, ["systemId", "roleId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl(
        "/iamnc2010n01/customRoleFunction/roleFunctionMapping/current",
        params
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 搜尋申請紀錄
iamncController.applicationRecordsSearch = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2010n01/customRoleFunction/application/records/search"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 自訂角色功能權限提交
iamncController.customRoleFunPermission = async (req, res) => {
  try {
    const applyNo = req.params.applyNo || req.query.applyNo;
    return doRequest(
      "get",
      buildUrl(
        `/iamnc2010n01/customRoleFunction/application/${encodeURIComponent(
          applyNo
        )}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 自訂角色權限申請
iamncController.customRolePermissionRequest = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2010n01/customRoleFunction/permission/application"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 自訂角色權限刪除
iamncController.deleteCustomRolePermission = async (req, res) => {
  try {
    return doRequest(
      "delete",
      buildUrl(
        `/iamnc2010n01/customRoleFunction/permission/application/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2010 取得專案角色類別
iamncController.loadingRoleKinds = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2010n01/RoleKinds/"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 取得角色類型清單 - GET /IAMNC2010N01/customRoleFunction/roleKinds
iamncController.getCustomRoleFunctionRoleKinds = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId"]);
    return doRequest(
      "get",
      buildUrl("/IAMNC2010N01/customRoleFunction/roleKinds", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 取得匯出檔案 - GET /IAMNC2010N01/customRoleFunction/application/download
iamncController.getExportFile = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(`/IAMNC2010N01/customRoleFunction/application/download/${encodeURIComponent(
          req.params.applyNo
        )}`),
      null,
      res,
      req,
	  true    
	);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== 新增模組 API ==================
// IAMCommon (其他通用代碼/單位)
iamncController.getApplReasonPhrases = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMCommon/pharseCode", req.query),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getUsersOfSameUnitByUnit = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/userRole/users/byUnit", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.authorizedRoles = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/userRole/roles/authorized", req.query),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 用戶組織單位清單 - GET /iamnc2020n01/userRole/ou/list?ouId=xxx
iamncController.userOuList = async (req, res) => {
  try {
    // 提取查詢參數（ouId 為可選參數）
    const params = extractParams(req.query, ["ouId"]);

    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/userRole/ou/list", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.checkUserInfo = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/CheckUserInfo", req.query),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.checkManagerExists = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/CheckManagerExists", req.query),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.submitRolePermission = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/permission/application"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.reviewFlow = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/iamnc2020n01/userRole/reviewFlow/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.roleFunSearch = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/roleFunction/search"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.funSearch = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/function/search"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.applicationRecordsSearch2020 = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2020n01/userRole/application/records/search"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.applicationDetailByKey = async (req, res) => {
  try {
    const applyNo =
      req.params.applyNo || req.query.applyNo || req.body?.applyNo;
    return doRequest(
      "get",
      buildUrl(
        `/iamnc2020n01/userRole/application/${encodeURIComponent(applyNo)}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.deleteApplication = async (req, res) => {
  try {
    return doRequest(
      "delete",
      buildUrl(
        `/iamnc2020n01/userRole/permission/application/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC3000N01
iamncController.getIAMNC3000InitData = async (req, res) => {
  try {
    return doRequest("get", buildUrl("/IAMNC3000N01/InitData"), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.pendingReviewList = async (req, res) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "applySDate",
      "applyEDate",
      "branchCode",
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備查詢參數（轉換為大駝峰給後端）
    const queryData = {
      FormType: params.formType || null,
      ApplySDate: params.applySDate,
      ApplyEDate: params.applyEDate,
      ExmLevel: params.exmLevel || null,
      BranchCode: params.branchCode,
      PageIndex: params.pageIndex,
      PageSize: params.pageSize
    };

    return doRequest(
      "post",
      buildUrl("/IAMNC3000N01/PendingReviewList"),
      queryData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.batchApprovalSubmit = async (req, res) => {
  try {
    const params = req.body;

    return doRequest(
      "post",
      buildUrl("/IAMNC3000N01/BatchApprovalSubmit"),
      params,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getGetBatchProgress = async (req, res) => {
  try {
    return doRequest("get", buildUrl(`/IAMNC3000N01/GetBatchProgress/${encodeURIComponent(req.params.batchId)}`), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.branchCode = async (req, res) => {
  try {
    return doRequest("get", buildUrl("/IAMNC3000N01/BranchCode"), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.formType = async (req, res) => {
  try {
    return doRequest("get", buildUrl("/IAMNC3000N01/FormType"), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.exmLevel = async (req, res) => {
  try {
    return doRequest("get", buildUrl("/IAMNC3000N01/ExmLevel"), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3001N01 權限申請審查案件查詢作業 ==================
iamncController.getIAMNC3001InitData = async (req, res) => {
  try {
    return doRequest("post", buildUrl("/IAMNC3001N01/InitData"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getMgrOuIDList = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC3001N01/getmgrouidlist"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getApplyNoDate = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/IAMNC3001N01/getapplynodate/${encodeURIComponent(req.params.batchNo)}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getPermissionReviewCasesList = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC3001N01/getpermissionreviewcaseslist"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getPermissionReviewCasesForOne = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC3001N01/getpermissionreviewcasesforone"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.SubmitOK = async (req, res) => {
  try {
    return doRequest("post", buildUrl("/IAMNC3001N01/SubmitOK"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.SubmitDecide = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC3001N01/SubmitDecide"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3010N01 (自訂)角色與功能權利審查作業 ==================
iamncController.customRoleFunPermissionDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/IAMNC3010N01/CustomRoleFunPermissionDetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.SubmitCustomRoleFunPermissionDecision = async (req, res) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "applyNo",
      "decideMark",
      "thisReviewOrder"
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備提交資料（轉換為大駝峰給後端）
    const submitData = {
      ApplyNo: params.applyNo,
      DecideMark: params.decideMark,
      ReviewComment: params.reviewComment || null,
      SelfApprovalMark: params.selfApprovalMark || null,
      ThisReviewOrder: params.thisReviewOrder,
      ExecUserId: params.execUserId,
    };

    return doRequest(
      "post",
      buildUrl("/iamnc3010n01/SubmitCustomRoleFunPermissionDecision/"),
      submitData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3020N01 使用者審查作業 ==================
iamncController.permissionReviewDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/IAMNC3020N01/userpermission/reviewdetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.UserPermissionReviewSubmit = async (req, res) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "systemId",
      "applyNo",
      "decideMark",
      "selectedRoleList",
      "thisReviewOrder",
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備提交資料（轉換為大駝峰給後端）
    const submitData = {
      SystemId: params.systemId,
      ApplyNo: params.applyNo,
      DecideMark: params.decideMark,
      ReviewComment: params.reviewComment || null,
      SelectedUserList: params.selectedUserList || null,
      SelectedRoleList: params.selectedRoleList,
      SelfApprovalMark: params.selfApprovalMark || null,
      ThisReviewOrder: params.thisReviewOrder,
    };
    return doRequest(
      "post",
      buildUrl("/iamnc3020n01/userpermission/submit/"),
      submitData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3030N01 使用者帳號新增異動審查作業 ==================
iamncController.getUserAccountApplyFormReviewDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/iamnc3030n01/useraccountapplyformreviewdetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.submitUserAccountReviewDetailDecision = async (req, res) => {
  try {
    const params = req.body;
	
    return doRequest(
      "post",
      buildUrl("/iamnc3030n01/submitUserAccountReviewdetaildecision/"),
      params,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3040N01 人員延長使用期限審查作業 ==================
iamncController.PersonnelExtensionOfPeriodDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/iamnc3040n01/personnelextensionofperioddetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.SubmitPersonnelExtensionOfPeriodDetailDecision = async (
  req,
  res
) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "applyNo",
      "decideMark",
      "thisReviewOrder",
      // "reviewComment",
      "selectedUserList",
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備提交資料（轉換為大駝峰給後端）
    const submitData = {
      ApplyNo: params.applyNo,
      DecideMark: params.decideMark,
      ReviewComment: params.reviewComment || null,
      SelectedUserList: params.selectedUserList,
      SelfApprovalMark: params.selfApprovalMark || null,
      ThisReviewOrder: params.thisReviewOrder,
    };

    return doRequest(
      "post",
      buildUrl("/IAMNC3040N01/submitpersonnelextensionofperioddetaildecision/"),
      submitData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3050N01 複製他人權限申請審查作業 ==================
iamncController.CopyPermissionDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/iamnc3050n01/copypermissiondetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.SubmitCopyPermissionsReviewDetailDecision = async (
  req,
  res
) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "applyNo",
      "decideMark",
      "thisReviewOrder",
      // "reviewComment",
      "selectedUserList",
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備提交資料（轉換為大駝峰給後端）
    const submitData = {
      ApplyNo: params.applyNo,
      DecideMark: params.decideMark,
      ReviewComment: params.reviewComment || null,
      SelectedUserList: params.selectedUserList,
      SelfApprovalMark: params.selfApprovalMark || null,
      ThisReviewOrder: params.thisReviewOrder,
    };
    console.log("3050", submitData);
    return doRequest(
      "post",
      buildUrl("/iamnc3050n01/submitcopypermissionsreviewdetaildecision/"),
      submitData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC3060N01 使用者帳號申請恢復使用審查作業 ==================
iamncController.UserAccountRecoveryDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl(
        `/iamnc3060n01/useraccountrecoverydetail/${encodeURIComponent(
          req.params.applyNo
        )}`
      ),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.submit = async (req, res) => {
  try {
    const params = req.body;

    // 驗證必填參數（使用小駝峰）
    const validationError = validateRequired(params, [
      "applyNo",
      "decideMark",
      "thisReviewOrder",
      // "reviewComment",
      "selectedUserList",
    ]);

    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 準備提交資料（轉換為大駝峰給後端）
    const submitData = {
      ApplyNo: params.applyNo,
      DecideMark: params.decideMark,
      ReviewComment: params.reviewComment || null,
      SelectedUserList: params.selectedUserList,
      SelfApprovalMark: params.selfApprovalMark || null,
      ThisReviewOrder: params.thisReviewOrder,
    };

    return doRequest(
      "post",
      buildUrl("/iamnc3060n01/submit/"),
      submitData,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1040N01 Organization Management ==================
// 查詢組室別 - GET /iamncapi/iamnc1040n01/organization?branchCode=0&pageIndex=1
iamncController.getOrganization = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "branchCode",
      "ouId",
      "pageIndex",
      "pageSize",
      "ouName",
      "loginUserId",
    ]);
    return doRequest(
      "get",
      buildUrl("/iamnc1040n01/organization", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 組織管理初始化資料 - GET /iamncapi/iamnc1040n01/organization/InitData?userId=
iamncController.getOrganizationInitData = async (req, res) => {
  try {
    // 移除註解掉的代碼中的錯誤引用
    return doRequest(
      "get",
      buildUrl("/iamnc1040n01/organization/InitData"),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 新增組室別 - POST /iamncapi/iamnc1040n01/organization
iamncController.createOrganization = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1040n01/organization"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 更新組室別 - PUT /iamncapi/iamnc1040n01/organization/{ouId}
iamncController.updateOrganization = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["ouId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1040n01/organization/{ouId}",
      req.params
    );
    return doRequest("put", buildUrl(path), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 刪除組室別 - DELETE /iamncapi/iamnc1040n01/organization/{branchCode}/{ouId}
iamncController.deleteOrganization = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "branchCode",
      "ouId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1040n01/organization/{branchCode}/{ouId}",
      req.params
    );
    return doRequest("delete", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1050N01 User Management ==================
// 1. 取得初始化資料 - GET /iamncapi/iamnc1050n01/users/initdata
// 注意：從 headers 中獲取 userId 和 branchCode
iamncController.getUserInitData = async (req, res) => {
  try {
    // 從 headers 中獲取 userId 和 branchCode
    const userId = req.headers["x-user-id"];
    const branchCode = req.headers["x-branch-code"];

    console.log("[DEBUG] getUserInitData - x-user-id:", userId);
    console.log("[DEBUG] getUserInitData - x-branch-code:", branchCode);

    // 驗證必填參數
    if (!userId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填 header: x-user-id",
      });
    }

    if (!branchCode) {
      return res.status(400).json({
        success: false,
        message: "缺少必填 header: x-branch-code",
      });
    }

    // 將 userId 作為查詢參數傳遞給後端
    const params = { userId };

    return doRequest(
      "get",
      buildUrl("/iamnc1050n01/users/initdata", params),
      null,
      res,
      req // 轉發 headers 到後端
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2. 查詢使用者 - POST /iamncapi/iamnc1050n01/users/search
iamncController.searchUsers = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1050n01/users/search"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 取得使用者詳細資料 - GET /iamncapi/iamnc1050n01/users/{branchCode}/{userId}
iamncController.getUserDetail = async (req, res) => {
  try {
    const { branchCode, userId } = req.params;
    if (!branchCode || !userId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數: branchCode 或 userId",
      });
    }
    return doRequest(
      "get",
      buildUrl(`/iamnc1050n01/users/${branchCode}/${userId}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 4. 刪除使用者 - DELETE /iamncapi/iamnc1050n01/users/{branchCode}/{userId}
iamncController.deleteUser = async (req, res) => {
  try {
    const { branchCode, userId } = req.params;
    if (!branchCode || !userId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數: branchCode 或 userId",
      });
    }
    return doRequest(
      "delete",
      buildUrl(`/iamnc1050n01/users/${branchCode}/${userId}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 5. 新增使用者 - POST /iamncapi/iamnc1050n01/users
iamncController.createUser = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1050n01/users"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 6. 更新使用者 - PUT /iamncapi/iamnc1050n01/users/{userId}
iamncController.updateUser = async (req, res) => {
  try {
    const { userId } = req.params;
    if (!userId) {
      return res
        .status(400)
        .json({ success: false, message: "缺少必填參數: userId" });
    }
    return doRequest(
      "put",
      buildUrl(`/iamnc1050n01/users/${userId}`),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 7. 重置使用者密碼 - POST /iamncapi/iamnc1050n01/users/reset-password
iamncController.resetUserPassword = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1050n01/users/reset-password"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 8. 驗證主管 - GET /iamncapi/iamnc1050n01/users/validate-manager
iamncController.validateManager = async (req, res) => {
  try {
    const params = extractParams(req.query, ["branchCode", "mgrId"]);
    return doRequest(
      "get",
      buildUrl("/iamnc1050n01/users/validate-manager", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 9. 匯入使用者 - POST /iamncapi/iamnc1050n01/users/import_users
iamncController.importUsers = async (req, res) => {
  try {
	// 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "CsvFile"
   formData.append("CsvFile", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const userId = "";
	formData.append("UserId", userId);

    const url = buildUrl("/iamnc1050n01/users/import_users");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
	const response = await axios.post(url, formData);

    return res.status(response.status).json(response.data);
  } catch (error) {
    // return handleErr(error, res);

	// 因apiUtils.js會將錯誤訊息多包一層,需額外處理
	const timestamp = new Date().toISOString();
  	let statusCode = 500;
  	let errorMessage = "";
  	let errorDetails = {};

  	// 處理 axios 錯誤
  	if (error.response) {
    	// 服務器響應了錯誤狀態碼
    	statusCode = error.response.status;
    	errorMessage =
      	error.response.data?.message || error.response.statusText || errorMessage;
    	errorDetails = {
      		status: error.response.status,
      		data: error.response.data,
      		headers: error.response.headers,
   		 };
  	} else if (error.request) {
    	// 請求已發送但沒有收到響應
    	statusCode = 503;
    	errorMessage = "後端服務無法連接";
    	errorDetails = {
      		message: "網络連接超時或服務不可用",
      		timeout: error.timeout,
      		code: error.code,
    	};
 	 } else if (ererrorr.code === "ECONNREFUSED") {
    	statusCode = 503;
    	errorMessage = "後端服務拒絕連接";
  	} else if (error.code === "ETIMEDOUT") {
    	statusCode = 504;
    	errorMessage = "請求超時";
  	}

  	// 自定義業務錯誤
  	if (error.name === "ValidationError") {
    	statusCode = 400;
    	errorMessage = "請求參數驗證失敗";
  	} else if (error.name === "UnauthorizedError") {
    	statusCode = 401;
    	errorMessage = "未授權訪問";
  	} else if (error.name === "ForbiddenError") {
    	statusCode = 403;
    	errorMessage = "禁止訪問";
  	} else if (error.name === "NotFoundError") {
    	statusCode = 404;
    	errorMessage = "資源不存在";
  	}

  	const errorResponse = {
    	success: error.response.data?.success,
    	message: errorMessage || error.response.data?.message,
      	type: error.name || "ServerError",
      	timestamp: timestamp,
      		...(process.env.NODE_ENV === "development" && {
        	details: errorDetails,
        	stack: error.stack,
     	}),
		data: error.response.data?.data,
		errorCode: error.response.data?.errorCode,
		errors: error.response.data?.errors

  	};
	return res.status(statusCode).json(errorResponse);
  }
};

// 10. 使用者角色查詢 - POST /iamncapi/iamnccommon/GetRoleId
iamncController.getUserRoleInfo = async(req, res) => {
 try {
    return doRequest(
      "post",
      buildUrl("/iamnccommon/GetRoleId"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. 主管代碼查詢 - POST /iamncapi/iamnccommon/GetSupervisorList
iamncController.getSupervisorList = async(req, res) => {
 try {
    return doRequest(
      "post",
      buildUrl("/iamnccommon/GetSupervisorList"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
}

// 12. 印表機群組列表查詢 - GET /iamncapi/iamnc1050n01/users/GetPrinterGroups
iamncController.getPrinterGroupList = async(req, res) => {
	try{
		return doRequest(
			"get", 
			buildUrl('/iamnc1050n01/users/GetPrinterGroups'),
			null, 
			res, 
			req
		);
	}
	catch(error){
		return handleErr(error, res)
	}
}

// 13. 匯入使用者應用系統 - POST /iamncapi/iamnc1050n01/users/import_apps
iamncController.importApps = async (req, res) => {
  try {
	// 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "CsvFile"
   formData.append("CsvFile", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const userId = "";
	formData.append("UserId", userId);

    const url = buildUrl("/iamnc1050n01/users/import_apps");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData);

    return res.status(response.status).json(response.data);
  } catch (error) {
    // return handleErr(error, res);

	// 因apiUtils.js會將錯誤訊息多包一層,需額外處理
	const timestamp = new Date().toISOString();
  	let statusCode = 500;
  	let errorMessage = "";
  	let errorDetails = {};

  	// 處理 axios 錯誤
  	if (error.response) {
    	// 服務器響應了錯誤狀態碼
    	statusCode = error.response.status;
    	errorMessage =
      	error.response.data?.message || error.response.statusText || errorMessage;
    	errorDetails = {
      		status: error.response.status,
      		data: error.response.data,
      		headers: error.response.headers,
   		 };
  	} else if (error.request) {
    	// 請求已發送但沒有收到響應
    	statusCode = 503;
    	errorMessage = "後端服務無法連接";
    	errorDetails = {
      		message: "網络連接超時或服務不可用",
      		timeout: error.timeout,
      		code: error.code,
    	};
 	 } else if (ererrorr.code === "ECONNREFUSED") {
    	statusCode = 503;
    	errorMessage = "後端服務拒絕連接";
  	} else if (error.code === "ETIMEDOUT") {
    	statusCode = 504;
    	errorMessage = "請求超時";
  	}

  	// 自定義業務錯誤
  	if (error.name === "ValidationError") {
    	statusCode = 400;
    	errorMessage = "請求參數驗證失敗";
  	} else if (error.name === "UnauthorizedError") {
    	statusCode = 401;
    	errorMessage = "未授權訪問";
  	} else if (error.name === "ForbiddenError") {
    	statusCode = 403;
    	errorMessage = "禁止訪問";
  	} else if (error.name === "NotFoundError") {
    	statusCode = 404;
    	errorMessage = "資源不存在";
  	}

  	const errorResponse = {
    	success: error.response.data?.success,
    	message: errorMessage || error.response.data?.message,
      	type: error.name || "ServerError",
      	timestamp: timestamp,
      		...(process.env.NODE_ENV === "development" && {
        	details: errorDetails,
        	stack: error.stack,
     	}),
		data: error.response.data?.data,
		errorCode: error.response.data?.errorCode,
		errors: error.response.data?.errors

  	};
	return res.status(statusCode).json(errorResponse);
  }
};

// 14. 使用者隸屬組織清單查詢 - GET /iamncapi/iamnc1050n01/users/GetBranchCode
iamncController.getUserOuidList = async(req, res) => {
	try{
		return doRequest(
			"get", 
			buildUrl('/iamnc1050n01/users/GetBranchCode'),
			null, 
			res, 
			req
		);
	}
	catch(error){
		return handleErr(error, res)
	}
};

// ================== IAMNC1010N01 Systems Management ==================
// 查詢系統資料
iamncController.getSystemInfo = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "systemId",
      "systemName",
      "pageIndex",
      "pageSize",
    ]);
    return doRequest(
      "get",
      buildUrl("/iamnc1010n01/systems", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 查詢系統詳細資料
iamncController.getSystemDetail = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId", "systemName"]);
    const validationError = validateRequired(params, [
      "systemId",
      "systemName",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1010n01/systems/detail", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 新增系統
iamncController.createSystem = async (req, res) => {
  try {
    return doRequest("post", buildUrl("/iamnc1010n01/systems"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 更新系統
iamncController.updateSystem = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1010n01/systems/{systemId}",
      req.params
    );
    return doRequest("put", buildUrl(path), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 刪除系統
iamncController.deleteSystem = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1010n01/systems/{systemId}",
      req.params
    );
    return doRequest("delete", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1020N01 Function Management ==================
// 1. 取得初始化資料
iamncController.getFunctionInitData = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc1020n01/functions/init-data"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2. 取得功能權利（查詢列表） - POST /iamncapi/iamnc1020n01/functions/search
iamncController.searchFunctions = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1020n01/functions/search"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 取得功能權利明細 - GET /iamncapi/iamnc1020n01/functions/{systemId}/{functionId}
iamncController.getFunctionDetail = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "functionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/{functionId}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 4. 新增功能權利 - POST /iamncapi/iamnc1020n01/functions
iamncController.createFunction = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1020n01/functions"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 5. 更新功能權利 - PUT /iamncapi/iamnc1020n01/functions/{systemId}/{functionId}
iamncController.updateFunction = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "functionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/{functionId}",
      req.params
    );
    return doRequest("put", buildUrl(path), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 6. 刪除功能權利 - DELETE /iamncapi/iamnc1020n01/functions/{systemId}/{functionId}
iamncController.deleteFunction = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "functionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/{functionId}",
      req.params
    );
    return doRequest("delete", buildUrl(path), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 7. 刪除前確認 - GET /iamncapi/iamnc1020n01/functions/{systemId}/{functionId}/check-before-delete
iamncController.checkBeforeDeleteFunction = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "functionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/{functionId}/check-before-delete",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 8. CSV 檔案匯入 - POST /iamncapi/iamnc1020n01/functions/import-csv
iamncController.importCsvFunctions = async (req, res) => {
  try {
    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "CsvFile"
    formData.append("CsvFile", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const systemId = req.body.SystemId || req.body.systemId;
    const userId = req.body.UserId || req.body.userId;
    const branchCode = req.body.BranchCode || req.body.branchCode;
    const clientIpAddr = req.body.ClientIpAddr || req.body.clientIpAddr;

    // 檢查必填欄位
    if (!systemId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填欄位 SystemId",
      });
    }

    formData.append("SystemId", systemId);
    if (userId) formData.append("UserId", userId);
    if (branchCode) formData.append("BranchCode", branchCode);
    if (clientIpAddr) formData.append("ClientIpAddr", clientIpAddr);

    const url = buildUrl("/iamnc1020n01/functions/import-csv");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData, {
      headers: buildForwardHeaders(req, formData),
      maxContentLength: Infinity,
      maxBodyLength: Infinity,
      timeout: requestTimeout,
      validateStatus: () => true,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 9. 驗證父功能代號是否存在 - GET /iamncapi/iamnc1020n01/functions/check-parent/{systemId}/{parentFunctionId}
iamncController.checkParentFunction = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "parentFunctionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/check-parent/{systemId}/{parentFunctionId}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 10. 取得父功能選擇資料 - GET /iamncapi/iamnc1020n01/functions/parent-functions/{systemId}
iamncController.getParentFunctions = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/parent-functions/{systemId}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. 取得功能樹狀結構資料 - GET /iamncapi/iamnc1020n01/functions/{systemId}/tree-view
iamncController.getFunctionTreeView = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    const params = extractParams(req.query, ["firstFolderId"]);
    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/tree-view",
      req.params
    );
    return doRequest("get", buildUrl(path, params), null, res);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 12. 取得程式路徑清單 - GET /iamncapi/iamnc1020n01/functions/program-paths/{systemId}
iamncController.getProgramPaths = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/program-paths/{systemId}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 13. 取得功能對應的角色 - GET /iamncapi/iamnc1020n01/functions/{systemId}/{functionId}/roles
iamncController.getFunctionRoles = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "systemId",
      "functionId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1020n01/functions/{systemId}/{functionId}/roles",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1030N01 Role Management ==================
// 1. 取得初始化資料 - GET /iamncapi/iamnc1030n01/roles/init-data?loginUserId=
iamncController.getRoleInitData = async (req, res) => {
  try {
    console.log("[DEBUG] getRoleInitData - req.query:", req.query);
    console.log(
      "[DEBUG] getRoleInitData - req.headers['x-user-id']:",
      req.headers["x-user-id"]
    );
    console.log(
      "[DEBUG] getRoleInitData - req.headers['x-branch-code']:",
      req.headers["x-branch-code"]
    );

    const params = extractParams(req.query, ["loginUserId"]);
    console.log(
      "[DEBUG] getRoleInitData - params after extractParams:",
      params
    );

    // 如果 query 中沒有 loginUserId，嘗試從 headers 中獲取
    if (!params.loginUserId) {
      const userIdFromHeader = req.headers["x-user-id"];
      console.log(
        "[DEBUG] getRoleInitData - userIdFromHeader:",
        userIdFromHeader
      );
      if (userIdFromHeader) {
        params.loginUserId = userIdFromHeader;
        console.log(
          "[DEBUG] getRoleInitData - params after header fallback:",
          params
        );
      }
    }

    const validationError = validateRequired(params, ["loginUserId"]);
    if (validationError) {
      console.log(
        "[DEBUG] getRoleInitData - validation failed:",
        validationError
      );
      return res.status(400).json(validationError);
    }

    console.log("[DEBUG] getRoleInitData - final params:", params);
    const fullUrl = buildUrl("/iamnc1030n01/roles/init-data", params);
    console.log("[DEBUG] getRoleInitData - calling URL:", fullUrl);

    return doRequest("get", fullUrl, null, res, req);
  } catch (error) {
    console.error("[ERROR] getRoleInitData:", error);
    return handleErr(error, res);
  }
};

// 2. 取得角色類別清單 - GET /iamncapi/iamnc1030n01/roles/role-kinds?systemId=
iamncController.getRoleKinds = async (req, res) => {
  try {
    const params = extractParams(req.query, ["apId"]);
    const validationError = validateRequired(params, ["apId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1030n01/roles/role-kinds", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2.1. 取得頁面權限配置 - GET /iamncapi/iamnc1030n01/roles/permissions (使用 header 中的 x-user-id 和 x-branch-code)
iamncController.getRolePermissions = async (req, res) => {
  try {
    // 從 headers 中獲取 userId 和 branchCode
    const userId = req.headers["x-user-id"];
    const branchCode = req.headers["x-branch-code"];

    console.log("[DEBUG] getRolePermissions - x-user-id:", userId);
    console.log("[DEBUG] getRolePermissions - x-branch-code:", branchCode);

    // 驗證必填參數
    if (!userId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填 header: x-user-id",
      });
    }

    if (!branchCode) {
      return res.status(400).json({
        success: false,
        message: "缺少必填 header: x-branch-code",
      });
    }

    // 不需要在 URL 中傳遞參數，headers 會通過 doRequest 自動轉發
    return doRequest(
      "get",
      buildUrl("/iamnc1030n01/roles/permissions"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2.2. 取得角色與使用者對應關係 - GET /iamncapi/iamnc1030n01/roles/users-mapping?apId=&roleId=
iamncController.getRoleUsersMapping = async (req, res) => {
  try {
    const params = extractParams(req.query, ["apId", "roleId"]);
    const validationError = validateRequired(params, ["apId", "roleId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1030n01/roles/users-mapping", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 查詢角色清單 - POST /iamncapi/iamnc1030n01/roles/role-list
iamncController.queryRoles = async (req, res) => {
  try {
    // 提取參數（支持大小寫不敏感）
    const params = extractParams(req.body, [
      "apId",
      "roleType",
      "roleId",
      "roleName",
      "pageIndex",
      "pageSize",
    ]);

    // 驗證必填欄位
    if (!params.apId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數 apId",
      });
    }

    // 設置默認值並轉換為 PascalCase
    const requestBody = toPascalCase({
      apId: params.apId,
      pageIndex: params.pageIndex || 1,
      pageSize: params.pageSize || 20,
      ...(params.roleType && { roleType: params.roleType }),
      ...(params.roleId && { roleId: params.roleId }),
      ...(params.roleName && { roleName: params.roleName }),
    });

    console.log("🚀 queryRoles called with body:", requestBody);
    const url = buildUrl("/iamnc1030n01/roles/role-list");
    console.log("📡 Requesting URL:", url);
    return doRequest("post", url, requestBody, res, req);
  } catch (error) {
    console.error("❌ queryRoles error:", error.message);
    return handleErr(error, res);
  }
};

// 4. 取得角色明細 - GET /iamncapi/iamnc1030n01/roles/{apId}/{roleId}
iamncController.getRoleDetail = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "apId",
      "roleId",
      "ouId",
      "roleType",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1030n01/roles/{apId}/{roleId}/{ouId}/{roleType}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 5. 新增角色 - POST /iamncapi/iamnc1030n01/roles
iamncController.createRole = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1030n01/roles"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 6. 更新角色 - PUT /iamncapi/iamnc1030n01/roles
iamncController.updateRole = async (req, res) => {
  try {
    return doRequest(
      "put",
      buildUrl("/iamnc1030n01/roles"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 7. 刪除角色 - DELETE /iamncapi/iamnc1030n01/roles/{apId}/{roleId}
iamncController.deleteRole = async (req, res) => {
  try {
    const { apId, roleId } = req.params;
    const validationError = validatePathParams(req.params, [
      "apId",
      "roleId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1030n01/roles/{apId}/{roleId}",
      req.params
    );
    return doRequest("delete", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 7-1. 刪除前查詢確認 - GET /iamncapi/iamnc1030n01/roles/{apId}/{roleId}/delete-info
iamncController.getDeleteInfo = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, [
      "apId",
      "roleId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc1030n01/roles/{apId}/{roleId}/delete-info",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 8. 批次匯入角色 - POST /iamncapi/iamnc1030n01/roles/import
iamncController.importRoles = async (req, res) => {
  try {
    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "CsvFile"
   
    formData.append("CsvFile", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const systemId = req.body.systemId || req.body.systemId;
    const loginUserId = req.body.loginUserId || req.body.LoginUserId;
    const branchCode = req.body.BranchCode || req.body.branchCode;
    const clientIpAddr = req.body.ClientIpAddr || req.body.clientIpAddr;

    // 檢查必填欄位
    if (!systemId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填欄位 systemId",
      });
    }

    formData.append("systemId", systemId);
    formData.append("LoginUserId", loginUserId);
    formData.append("BranchCode", branchCode);
    formData.append("ClientIpAddr", clientIpAddr);

    const url = buildUrl("/iamnc1030n01/roles/import");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData, {
      headers: buildForwardHeaders(req, formData),
      maxContentLength: Infinity,
      maxBodyLength: Infinity,
      timeout: requestTimeout,
      validateStatus: () => true,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 9. 取得角色擁有人初始化資料 - GET /iamncapi/iamnc1030n01/owner/init?systemId=&roleId=
iamncController.getRoleOwnerInit = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId", "roleId"]);
    const validationError = validateRequired(params, ["systemId", "roleId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1030n01/owner/init", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 10. 更新角色擁有人 - PUT /iamncapi/iamnc1030n01/owner
iamncController.updateRoleOwner = async (req, res) => {
  try {
    return doRequest(
      "put",
      buildUrl("/iamnc1030n01/owner"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. 批次匯入角色擁有人 - POST /iamncapi/iamnc1030n01/owner/import
iamncController.importRoleOwners = async (req, res) => {
  try {
    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "CsvFile"
    formData.append("CsvFile", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const systemId = req.body.systemId || req.body.systemId;
    const loginUserId = req.body.loginUserId || req.body.LoginUserId;
    const branchCode = req.body.BranchCode || req.body.branchCode;
    const clientIpAddr = req.body.ClientIpAddr || req.body.clientIpAddr;

    // 檢查必填欄位
    if (!systemId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填欄位 systemId",
      });
    }

    formData.append("systemId", systemId);
    formData.append("LoginUserId", loginUserId);
    formData.append("BranchCode", branchCode);
    formData.append("ClientIpAddr", clientIpAddr);

    const url = buildUrl("/iamnc1030n01/owner/import");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData, {
      headers: buildForwardHeaders(req, formData),
      maxContentLength: Infinity,
      maxBodyLength: Infinity,
      timeout: requestTimeout,
      validateStatus: () => true,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1031N01 Role Function Management ==================
// 1. IAMNC1031S01 初始化 - GET /iamncapi/iamnc1031n01/rolefunction/InitData
iamncController.getRoleFunctionInitData = async (req, res) => {
  try {
    const params = extractParams(req.query, ["loginUserId", "systemId"]);
    const validationError = validateRequired(params, [
      "loginUserId",
      "systemId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1031n01/rolefunction/InitData", params),
      null,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 取得可選程式功能清單 - POST /iamncapi/iamnc1031n01/rolefunction/availablefunctions
iamncController.getAvailableFunctions = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "systemId",
      "firstFolderId",
      "roleId",
      "selectedFunctions",
      "branchCode",
      "loginUserId",
    ]);
    const validationError = validateRequired(params, [
      "systemId",
      "firstFolderId",
      "branchCode",
      "loginUserId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/availablefunctions"),
      body,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 4. 取得已選程式功能清單 - GET /iamncapi/iamnc1031n01/rolefunction/selectedfunctions
iamncController.getSelectedFunctions = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId", "roleId"]);
    const validationError = validateRequired(params, ["systemId", "roleId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1031n01/rolefunction/selectedfunctions", params),
      null,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 【停用】舊的角色功能對照更新路徑。最終寫的是 IAMNO_REL_ROLE_FUN，
// 該表已無人讀取；DTO 也只有兩段鍵、無法表達單位自訂角色。
// 畫面上的「更正」走 updateByPermissions。
// 詳見後端 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明。
// // 5. 更新角色程式功能對照 - POST /iamncapi/iamnc1031n01/rolefunction/update
// iamncController.updateRoleFunction = async (req, res) => {
//   try {
//     const params = extractParams(req.body, [
//       "systemId",
//       "roleId",
//       "selectedFunctions",
//       "loginUserId",
//       "branchCode",
//       "clientIpAddr",
//     ]);
//     const validationError = validateRequired(params, [
//       "systemId",
//       "roleId",
//       "selectedFunctions",
//       "loginUserId",
//       "branchCode",
//     ]);
//     if (validationError) return res.status(400).json(validationError);

//     const body = toPascalCase(params);
//     return doRequest(
//       "post",
//       buildUrl("/iamnc1031n01/rolefunction/update"),
//       body,
//       res,
//       req  // 傳遞 req 以轉發 headers
//     );
//   } catch (error) {
//     return handleErr(error, res);
//   }
// };

// 7. 批次匯入角色功能對照 - 取得匯入初始資料 - GET /iamncapi/iamnc1031n01/rolefunction/import/initdata
iamncController.getImportInitData = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemId"]);
    const validationError = validateRequired(params, ["systemId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1031n01/rolefunction/import/initdata", params),
      null,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 8. 批次匯入角色功能對照 - POST /iamncapi/iamnc1031n01/rolefunction/import
iamncController.importRoleFunction = async (req, res) => {
  try {
    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    // 使用 FormData 來傳遞檔案到後端 API
    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    // 附加檔案 - 使用後端期望的欄位名稱 "FileContent"
    formData.append("FileContent", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    // 附加其他欄位 - 支援大小寫不敏感的欄位名稱
    const systemId = req.body.SystemId || req.body.systemId;
    const clientIpAddr = req.body.ClientIpAddr || req.body.clientIpAddr;
    const fileName = req.body.FileName || req.body.fileName || file.originalname;

    // 檢查必填欄位
    if (!systemId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填欄位 SystemId",
      });
    }

    formData.append("SystemId", systemId);
    formData.append("FileName", fileName);
    if (clientIpAddr) formData.append("ClientIpAddr", clientIpAddr);

    const url = buildUrl("/iamnc1031n01/rolefunction/import");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData, {
      headers: buildForwardHeaders(req, formData),
      maxContentLength: Infinity,
      maxBodyLength: Infinity,
      timeout: requestTimeout,
      validateStatus: () => true,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 10. 驗證功能互斥性 - POST /iamncapi/iamnc1031n01/rolefunction/functions/validateexclusive
iamncController.validateFunctionExclusive = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/functions/validateexclusive"),
      req.body,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. - POST /iamncapi/iamnc1031n01/getFunctionsByPermissions
iamncController.getFunctionsByPermissions = async (req, res) => {
  try {
    // 暫時強制設定 x-branch-code 為 0 (測試用)
    const modifiedReq = {
      ...req,
      headers: {
        ...req.headers,
        'x-branch-code': '0'
      }
    };
    
    console.log('[DEBUG] getFunctionsByPermissions - 強制設定 x-branch-code = 0');
    
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/getFunctionsByPermissions"),
      req.body,
      res,
      modifiedReq  // 使用修改過的 req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11-1. queryRoleAuthorizedFunctionsWithButtonState - 查詢角色已授權功能的按鈕權限狀態（含勾選狀態）
iamncController.queryRoleAuthorizedFunctionsWithButtonState = async (req, res) => {
  try {
    console.log('[DEBUG] queryRoleAuthorizedFunctionsWithButtonState - 呼叫後端專屬 API');
    
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/queryRoleAuthorizedFunctionsWithButtonState"),  // 呼叫後端的對應 API
      req.body,
      res,
      req  // 正常傳遞 req，包含所有原始 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. - POST /iamncapi/iamnc1031n01/getSelectedFunctionsByPermissions
iamncController.getSelectedFunctionsByPermissions = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/getSelectedFunctionsByPermissions"),
      req.body,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 取得該角色所有需要資料控管功能的資料權限設定（IAMCO_ROLE_FUN_DATA）
iamncController.getRoleDataPermissions = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/dataPermissions/query"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 更新某支功能的資料功能權限
iamncController.updateFunctionDataPermissions = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/dataPermissions/update"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 匯入角色權限（按鈕功能／資料權限兩種格式）
// 與第 8 點的舊匯入分開：格式不同、寫入的資料表也不同，
// 這裡多帶一個 ImportType 讓後端知道要用哪一種格式解析。
iamncController.importRolePermissions = async (req, res) => {
  try {
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res.status(400).json({ success: false, message: "請選擇CSV檔" });
    }

    const FormData = (await import("form-data")).default;
    const formData = new FormData();

    formData.append("FileContent", file.buffer, {
      filename: file.originalname,
      contentType: file.mimetype,
    });

    const systemId = req.body.SystemId || req.body.systemId;
    const importType = req.body.ImportType || req.body.importType;
    const clientIpAddr = req.body.ClientIpAddr || req.body.clientIpAddr;
    const fileName = req.body.FileName || req.body.fileName || file.originalname;

    if (!systemId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填欄位 SystemId",
      });
    }

    formData.append("SystemId", systemId);
    formData.append("FileName", fileName);
    if (importType) formData.append("ImportType", importType);
    if (clientIpAddr) formData.append("ClientIpAddr", clientIpAddr);

    const url = buildUrl("/iamnc1031n01/rolefunction/permissions/import");
    const requestTimeout = Number(process.env.API_REQUEST_TIMEOUT) || 300000;
    const response = await axios.post(url, formData, {
      headers: buildForwardHeaders(req, formData),
      maxContentLength: Infinity,
      maxBodyLength: Infinity,
      timeout: requestTimeout,
      validateStatus: () => true,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 取得系統別清單（資料權限設定的上方選單）
iamncController.getDataSubSystems = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/dataPermissions/subSystems"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.updateByPermissions = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1031n01/rolefunction/updateByPermissions"),
      req.body,
      res,
      req  // 傳遞 req 以轉發 headers
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 11. - GET /iamncapi/iamnc1031n01/getFunctionsBusCode
iamncController.getFunctionsBusCode = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemCode"]);
    const validationError = validateRequired(params, [
      "systemCode",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc1031n01/rolefunction/getFunctionsBusCode", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC2030N01 使用者帳戶原則 ==================
iamncController.iamnc2030initdata = async (req, res) => {
  try {
    console.log(`[DEBUG] doRequest - ${req}`);
    const params = extractParams(req.body, ["userId", "branchCode"]);
    const validationError = validateRequired(params, ["userId", "branchCode"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest("post", buildUrl("/iamnc2030n01/InitData"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
iamncController.getuseraccountchangeapplication = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2030n01/getuseraccountchangeapplication"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
iamncController.submitaccountchangeapplicationreqest = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc2030n01/submitaccountchangeapplicationreqest"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
iamncController.CheckUserIdExist = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["userId"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc2030n01/checkuseridexist/{userId}",
      req.params
    );
    return doRequest("get", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
iamncController.deleteuseraccountchangeapplication = async (req, res) => {
  try {
    const validationError = validatePathParams(req.params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);

    const path = buildPathWithParams(
      "/iamnc2030n01/deleteuseraccountchangeapplication/{applyNo}",
      req.params
    );
    return doRequest("delete", buildUrl(path), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC2040S01 人員延長使用期限申請作業 ==================
iamncController.iamnc2040initdata = async (req, res) => {
  try {
    // console.log('updateRolePermission req >>>',req)
    // console.log(`[DEBUG] doRequest - ${req}`);
    console.log(`[DEBUG] doRequesll;l;lt - ${req}`);
    const params = extractParams(req.body, ["userId", "branchCode"]);
    const validationError = validateRequired(params, ["userId", "branchCode"]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest("post", buildUrl("/iamnc2040n01/InitData"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. IAMNC2040S01 取得使用者同單位人員列表 - POST /iamncapi/iamnc2040n01/getusersofsameunitbyunit
iamncController.iamnc2040getSameUnitUserList = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
      "userId",
      "searchMethod",
    ]);
    const validationError = validateRequired(params, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "post",
      buildUrl("/iamnc2040n01/getusersofsameunitbyunit"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. IAMNC2040S01 取得已選取使用者列表 - GET /iamncapi/iamnc2060n01/getselecteduserlist
iamncController.iamnc2040getSelUserList = async (req, res) => {
  try {
    const params = extractParams(req.query, ["applyNo"]);
    const validationError = validateRequired(params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc2040n01/getselecteduserlist", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. IAMNC2040S01 查詢人員延長使用期限申請資料- POST ​/iamncapi​/iamnc2040n01​/getpersonnelextensionofperiod
iamncController.getPersonnelExtensionOfPeriod = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "applyNo",
      "applySDate",
      "applyEDate",
      "includeDecided",
      "loginUserId",
      "pageIndex",
      "pageSize",
    ]);
    const validationError = validateRequired(params, [
      "includeDecided",
      "pageIndex",
      "pageSize",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2040n01/getpersonnelextensionofperiod"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. IAMNC2040S01 新增人員延長使用期限申請作業 - POST /iamncapi/iamnc2040n01/summitpersonnelextensionofperiodyreqest
iamncController.summitPersonnelExtensionOfPeriody = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "isNewFlowCase",
      "formType",
      "applyType",
      "branchCode",
      "applyDesc",
      "systemId",
      "multiUserMark",
      "jointReviewMark",
      "sDate",
      "eDate",
      "applyerOuId",
      "applyerId",
      "selectedUsersId",
      "selectedRolesId",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    const validationError = validateRequired(params, [
      "isNewFlowCase",
      "multiUserMark",
      "jointReviewMark",
      "sDate",
      "eDate",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2040n01/summitpersonnelextensionofperiodyreqest"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 6. IAMNC2040S01 刪除人員延長使用期限申請作業 - DELETE ​/iamncapi​/iamnc2040n01​/deletepersonnelextensionofperiodyrequest/{applyNo}
iamncController.deletePersonnelExtensionOfPeriody = async (req, res) => {
  try {
    const { applyNo } = req.params;
    const validationError = validatePathParams(req.params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);
    console.log(
      `[DEBUG] >>>/iamnc2040n01/deletepersonnelextensionofperiodyrequest/${encodeURIComponent(
        applyNo
      )}`
    );
    return doRequest(
      "delete",
      buildUrl(
        `/iamnc2040n01/deletepersonnelextensionofperiodyrequest/${encodeURIComponent(
          applyNo
        )}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC2050S01 人員延長使用期限申請作業 ==================
iamncController.iamnc2050initdata = async (req, res) => {
  try {
    console.log(`[DEBUG] doRequesll;l;lt - ${req}`);
    const params = extractParams(req.body, ["userId", "branchCode"]);
    const validationError = validateRequired(params, ["userId", "branchCode"]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest("post", buildUrl("/iamnc2050n01/initData"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. IAMNC2050S01 取得使用者同單位人員列表 - POST /iamncapi/iamnc2050n01/getusersofsameunitbyunit
iamncController.iamnc2050getSameUnitUserList = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
      "userId",
      "searchMethod",
    ]);
    const validationError = validateRequired(params, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "post",
      buildUrl("/iamnc2050n01/getusersofsameunitbyunit"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. IAMNC2050S01 取得已選取使用者列表 - GET /iamncapi/iamnc2050n01/getselecteduserlist
iamncController.iamnc2050getSelUserList = async (req, res) => {
  try {
    const params = extractParams(req.query, ["applyNo"]);
    const validationError = validateRequired(params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc2050n01/getselecteduserlist", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. IAMNC2050S01 查詢使用者帳號申請恢復使用申請清單 - POST ​/iamncapi​/iamnc2060n01​/getuseraccountrecoveryapplication
iamncController.getCopyPermissions = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "applyNo",
      "applySDate",
      "applyEDate",
      "includeDecided",
      "loginUserId",
      "pageIndex",
      "pageSize",
    ]);
    const validationError = validateRequired(params, [
      "includeDecided",
      "pageIndex",
      "pageSize",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2050n01/getcopypermissions"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. IAMNC2050S01 新增使用者帳號申請恢復使用申請 - POST /iamncapi/iamnc2060n01/insertuseraccountrecoveryapplicationn
iamncController.inserCopyPermissions = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "isNewFlowCase",
      "formType",
      "applyType",
      "branchCode",
      "applyDesc",
      "systemId",
      "copyOuId",
      "copyUserId",
      "multiUserMark",
      "jointReviewMark",
      "applyerOuId",
      "applyerId",
      "selectedUsersId",
      "selectedRolesId",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    const validationError = validateRequired(params, [
      "isNewFlowCase",
      "copyOuId",
      "copyUserId",
      "multiUserMark",
      "jointReviewMark",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2050n01/insercopypermissions"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 6. IAMNC2050S01 刪除使用者帳號申請恢復使用申請清單 - DELETE ​/iamncapi​/iamnc2060n01​/deleteuseraccountrecoveryapplication​/{applyNo}
iamncController.deleteCopyPermissions = async (req, res) => {
  try {
    const { applyNo } = req.params;
    const validationError = validatePathParams(req.params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);
    console.log(
      `[DEBUG] >>>/iamnc2050n01/deletecopypermissions/${encodeURIComponent(
        applyNo
      )}`
    );
    return doRequest(
      "delete",
      buildUrl(
        `/iamnc2050n01/deletecopypermissions/${encodeURIComponent(applyNo)}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC2060S01 使用者帳號申請恢復使用申請作業 ==================
// 1. IAMNC2060S01 初始化 - POST ​/iamncapi​/iamnc2060n01​/initdata
iamncController.getAcountReactiveInitData = async (req, res) => {
  try {
    const params = extractParams(req.body, ["userId", "branchCode"]);
    const validationError = validateRequired(params, ["userId", "branchCode"]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest("post", buildUrl("/iamnc2060n01/initdata"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. IAMNC2060S01 取得使用者同單位人員列表 - POST /iamncapi/iamnc2060n01/getusersofsameunitbyunit
iamncController.getSameUnitUserList = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
      "userId",
      "searchMethod",
    ]);
    const validationError = validateRequired(params, [
      "branchCode",
      "orgOuID",
      "submitBranchCode",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "post",
      buildUrl("/iamnc2060n01/getusersofsameunitbyunit"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. IAMNC2060S01 取得已選取使用者列表 - GET /iamncapi/iamnc2060n01/getselecteduserlist
iamncController.getSelUserList = async (req, res) => {
  try {
    const params = extractParams(req.query, ["applyNo"]);
    const validationError = validateRequired(params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc2060n01/getselecteduserlist", params),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. IAMNC2060S01 查詢使用者帳號申請恢復使用申請清單 - POST ​/iamncapi​/iamnc2060n01​/getuseraccountrecoveryapplication
iamncController.getAcountReactiveApplyList = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "branchCode",
      "applyNo",
      "applySDate",
      "applyEDate",
      "includeDecided",
      "loginUserId",
      "pageIndex",
      "pageSize",
    ]);
    const validationError = validateRequired(params, [
      "includeDecided",
      "pageIndex",
      "pageSize",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2060n01/getuseraccountrecoveryapplication"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. IAMNC2060S01 新增使用者帳號申請恢復使用申請 - POST /iamncapi/iamnc2060n01/insertuseraccountrecoveryapplicationn
iamncController.insertuseraccountrecoveryapplication = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "isNewFlowCase",
      "formType",
      "applyType",
      "branchCode",
      "applyDesc",
      "systemId",
      "multiUserMark",
      "jointReviewMark",
      "applyerOuId",
      "applyerId",
      "selectedUsersId",
      "selectedRolesId",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    const validationError = validateRequired(params, [
      "isNewFlowCase",
      "multiUserMark",
      "jointReviewMark",
      "submitterId",
      "submitBranchCode",
      "submitOuId",
      "submitOrgLevelId",
      "idEnable",
    ]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc2060n01/insertuseraccountrecoveryapplication"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 6. IAMNC2060S01 刪除使用者帳號申請恢復使用申請清單 - DELETE ​/iamncapi​/iamnc2060n01​/deleteuseraccountrecoveryapplication​/{applyNo}
iamncController.deleteAccountReactiveApplication = async (req, res) => {
  try {
    const { applyNo } = req.params;
    const validationError = validatePathParams(req.params, ["applyNo"]);
    if (validationError) return res.status(400).json(validationError);
    return doRequest(
      "delete",
      buildUrl(
        `/iamnc2060n01/deleteuseraccountrecoveryapplication/${encodeURIComponent(
          applyNo
        )}`
      ),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// ================== IAMNC4010 公告事項管理作業 ==================
// 1. IAMNC4010S01 取得系統列表 - GET /iamncapi/iamnc4010n01/getsystemlist
iamncController.getSystemList = async (req, res) => {
  try {
    return doRequest("get", buildUrl("/iamnc4010n01/getsystemlist"), null, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. IAMNC4010S01 讀取公告清單 - POST /iamncapi/iamnc4010n01/getbulletinslist
iamncController.getBulletinsList = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "typeName",
      "implement",
      "validateStart",
      "validateEnd",
      "onlyCurrentValid",
      "displayOrder",
    ]);
    const validationError = validateRequired(params, ["onlyCurrentValid"]);
    if (validationError) return res.status(400).json(validationError);

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc4010n01/getbulletinslist"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. IAMNC4010S01 讀取單筆公告 - GET /iamncapi/iamnc4010n01/getbulletins
iamncController.getBulletin = async (req, res) => {
  try {
    const params = extractParams(req.query, ["msgseq"]);
    const validationError = validateRequired(params, ["msgseq"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc4010n01/getbulletins", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. IAMNC4010S01 新增公告事項 - POST /iamncapi/iamnc4010n01/insertbulletiinfo
iamncController.insertBulletiinfo = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "subject",
      "content",
      "displayType",
      "apId",
      "validSDate",
      "validEDate",
      "isTop",
      "topOrder",
      "txtUsrId",
      "procUrl",
      "urlButtonName",
      "limitReadMark",
      "closeCountdown",
      "attSeq1",
      "fileNo1",
      "fileName1",
      "attSeq2",
      "fileNo2",
      "fileName2",
      "attSeq3",
      "fileNo3",
      "fileName3",
      "attSeq4",
      "fileNo4",
      "fileName4",
    ]);
    const validationError = validateRequired(params, [
      "subject",
      "displayType",
      "apId",
      "validSDate",
      "validEDate",
      "topOrder",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const formData = new FormDataForFileUpload();
    formData.append("subject", req.body.subject);
    formData.append("content", req.body.content);
    formData.append("displayType", req.body.displayType);
    formData.append("apId", req.body.apId);
    formData.append("validSDate", req.body.validSDate);
    formData.append("validEDate", req.body.validEDate);
    formData.append("isTop", req.body.isTop);
    formData.append("topOrder", req.body.topOrder);
    formData.append("apId", req.body.apId);
    formData.append("txtUsrId", req.body.txtUsrId);
    formData.append("procUrl", req.body.procUrl);
    formData.append("urlButtonName", req.body.urlButtonName);
    formData.append("limitReadMark", req.body.limitReadMark);
    formData.append("closeCountdown", req.body.closeCountdown);
    formData.append("attSeq1", req.body.attSeq1 || null);
    formData.append("fileNo1", req.body.fileNo1 || null);
    formData.append("fileName1", req.body.fileName1 || null);
    formData.append("attSeq2", req.body.attSeq2 || null);
    formData.append("fileNo2", req.body.fileNo2 || null);
    formData.append("fileName2", req.body.fileName2 || null);
    formData.append("attSeq3", req.body.attSeq3 || null);
    formData.append("fileNo3", req.body.fileNo3 || null);
    formData.append("fileName3", req.body.fileName3 || null);
    formData.append("attSeq4", req.body.attSeq4 || null);
    formData.append("fileNo4", req.body.fileNo4 || null);
    formData.append("fileName4", req.body.fileName4 || null);

    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    if (req.files && req.files.length > 0) {
      req.files.forEach((item) => {
        formData.append(item.fieldname, item.buffer, {
          filename: item.originalname,
          contentType: item.mimetype,
        });
      });
    }

    const formHeaders = formData.getHeaders();
    const originalReqHeader = {
      headers: {
        ...formHeaders,
        ...( req.headers["x-user-id"] && { "x-user-id": req.headers["x-user-id"] } ),
        ...( req.headers["x-branch-code"] && { "x-branch-code": req.headers["x-branch-code"] } ),
        ...( req.headers["authorization"] && { "authorization": req.headers["authorization"] } ),
      },
    };

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc4010n01/insertbulletiinfo"),
      formData,
      res,
      originalReqHeader
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. IAMNC4010S01 更新公告事項 - POST /iamncapi/iamnc4010n01/updatebulletiinfo
iamncController.updateBulletiinfo = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "msgSeq",
      "subject",
      "content",
      "displayType",
      "apId",
      "validSDate",
      "validEDate",
      "isTop",
      "topOrder",
      "txtUsrId",
      "procUrl",
      "urlButtonName",
      "limitReadMark",
      "closeCountdown",
      "attSeq1",
      "fileNo1",
      "fileName1",
      "attSeq2",
      "fileNo2",
      "fileName2",
      "attSeq3",
      "fileNo3",
      "fileName3",
      "attSeq4",
      "fileNo4",
      "fileName4",
    ]);
    const validationError = validateRequired(params, [
      "msgSeq",
      "subject",
      "displayType",
      "apId",
      "validSDate",
      "validEDate",
      "topOrder",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const formData = new FormDataForFileUpload();
    formData.append("msgSeq", req.body.msgSeq);
    formData.append("subject", req.body.subject);
    formData.append("content", req.body.content);
    formData.append("displayType", req.body.displayType);
    formData.append("apId", req.body.apId);
    formData.append("validSDate", req.body.validSDate);
    formData.append("validEDate", req.body.validEDate);
    formData.append("isTop", req.body.isTop);
    formData.append("topOrder", req.body.topOrder);
    formData.append("apId", req.body.apId);
    formData.append("txtUsrId", req.body.txtUsrId);
    formData.append("procUrl", req.body.procUrl);
    formData.append("urlButtonName", req.body.urlButtonName);
    formData.append("limitReadMark", req.body.limitReadMark);
    formData.append("closeCountdown", req.body.closeCountdown);
    formData.append("attSeq1", req.body.attSeq1 || "");
    formData.append("fileNo1", req.body.fileNo1 || "");
    formData.append("fileName1", req.body.fileName1 || "");
    formData.append("attSeq2", req.body.attSeq2 || "");
    formData.append("fileNo2", req.body.fileNo2 || "");
    formData.append("fileName2", req.body.fileName2 || "");
    formData.append("attSeq3", req.body.attSeq3 || "");
    formData.append("fileNo3", req.body.fileNo3 || "");
    formData.append("fileName3", req.body.fileName3 || "");
    formData.append("attSeq4", req.body.attSeq4 || "");
    formData.append("fileNo4", req.body.fileNo4 || "");
    formData.append("fileName4", req.body.fileName4 || "");

    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    if (req.files && req.files.length > 0) {
      req.files.forEach((item) => {
        formData.append(item.fieldname, item.buffer, {
          filename: item.originalname,
          contentType: item.mimetype,
        });
      });
    }

    const formHeaders = formData.getHeaders();
    const originalReqHeader = {
      headers: {
        ...formHeaders,
        ...( req.headers["x-user-id"] && { "x-user-id": req.headers["x-user-id"] } ),
        ...( req.headers["x-branch-code"] && { "x-branch-code": req.headers["x-branch-code"] } ),
        ...( req.headers["authorization"] && { "authorization": req.headers["authorization"] } ),
      },
    };

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc4010n01/updatebulletiinfo"),
      formData,
      res,
      originalReqHeader
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 6. IAMNC2060S01 刪除公告事項 - DELETE /iamncapi/iamnc4010n01/deletebulletiinfo/{msgseq}
iamncController.deleteBulletiinfo = async (req, res) => {
  try {
    const { msgseq } = req.params;
    const validationError = validatePathParams(req.params, ["msgseq"]);
    if (validationError) return res.status(400).json(validationError);
    return doRequest(
      "delete",
      buildUrl(`/iamnc4010n01/deletebulletiinfo/${encodeURIComponent(msgseq)}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// ================== IAMNC4020 作業畫面使用規定說明設定 ==================
// 1. IAMNC4020 取得醫療子系統列表 - GET /iamncapi/iamnc4020n01/getsystemcodelist
iamncController.getSysCodeList = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc4020n01/getsystemcodelist"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. IAMNC4020 取得作業畫面代碼列表 - GET  /iamncapi/iamnc4020n01/getproccodelist
iamncController.getProcCodeList = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemCode"]);
    const validationError = validateRequired(params, ["systemCode"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc4020n01/getproccodelist", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. IAMNC4020 查詢作業畫面使用規定說明設定清單 - GET  /iamncapi/iamnc4020n01/getprocdesclist
iamncController.getProcDescList = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "systemCode",
      "procCode",
      "pageIndex",
      "pageSize",
    ]);
    const validationError = validateRequired(params, [
      "systemCode",
      "pageIndex",
      "pageSize",
    ]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/iamnc4020n01/getprocdesclist", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. IAMNC4020 新增作業畫面使用規定說明設定 - POST  /iamncapi/iamnc4020n01/insertprocdesciinfo
iamncController.insertPprocDesc = async (req, res) => {
  try {
    // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
    const file = req.files && req.files.length > 0 ? req.files[0] : null;

    if (!file) {
      return res
        .status(400)
        .json({ success: false, message: "請上傳說明附件" });
    }

    const params = extractParams(req.body, [
      "systemCode",
      "procCode",
      "procDesc",
      "loginUserId",
      "objectKey",
      "fileName",
    ]);

    const validationError = validateRequired(params, [
      "systemCode",
      "procCode",
      "loginUserId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const formData = new FormDataForFileUpload();
    formData.append("systemCode", req.body.systemCode);
    formData.append("procCode", req.body.procCode);
    formData.append("procDesc", req.body.procDesc);
    formData.append("loginUserId", req.body.loginUserId);
    formData.append("fileName", req.body.fileName);

    for (const file of req.files) {
      formData.append("files", file.buffer, {
        filename: file.originalname,
        contentType: file.mimetype,
      });
    }
    const formHeaders = formData.getHeaders();
    const originalReqHeader = {
      headers: {
        ...formHeaders,
        ...( req.headers["x-user-id"] && { "x-user-id": req.headers["x-user-id"] } ),
        ...( req.headers["x-branch-code"] && { "x-branch-code": req.headers["x-branch-code"] } ),
        ...( req.headers["authorization"] && { "authorization": req.headers["authorization"] } ),
      },
    };
    return doRequest(
      "post",
      buildUrl("/iamnc4020n01/insertprocdesciinfo"),
      formData,
      res,
      originalReqHeader
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. IAMNC4020 更新作業畫面使用規定說明設定 - POST  /iamncapi/iamnc4020n01/updateprocdesciinfo
iamncController.updatePprocDesc = async (req, res) => {
  // 處理 upload.any() 的情況 - 檔案會在 req.files 陣列中
  const file = req.files && req.files.length > 0 ? req.files[0] : null;

  if (!file && req.body.objectKey === "") {
    return res.status(400).json({ success: false, message: "請上傳說明附件" });
  }
  try {
    const params = extractParams(req.body, [
      "systemCode",
      "procCode",
      "procDesc",
      "loginUserId",
      "objectKey",
      "fileName",
    ]);

    const validationError = validateRequired(params, [
      "systemCode",
      "procCode",
      "loginUserId",
    ]);
    if (validationError) return res.status(400).json(validationError);

    const formData = new FormDataForFileUpload();
    formData.append("systemCode", req.body.systemCode);
    formData.append("procCode", req.body.procCode);
    formData.append("procDesc", req.body.procDesc);
    formData.append("loginUserId", req.body.loginUserId);
    formData.append("objectKey", req.body.objectKey);
    formData.append("fileName", req.body.fileName);
    if (file !== null) {
      for (const file of req.files) {
        formData.append("files", file.buffer, {
          filename: file.originalname,
          contentType: file.mimetype,
        });
      }
    }

    const formHeaders = formData.getHeaders();
    const originalReqHeader = {
      headers: {
        ...formHeaders,
        ...( req.headers["x-user-id"] && { "x-user-id": req.headers["x-user-id"] } ),
        ...( req.headers["x-branch-code"] && { "x-branch-code": req.headers["x-branch-code"] } ),
        ...( req.headers["authorization"] && { "authorization": req.headers["authorization"] } ),
      },
    };

    // const body = toPascalCase(params);
    return doRequest(
      "post",
      buildUrl("/iamnc4020n01/updateprocdesciinfo"),
      formData,
      res,
      originalReqHeader
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 6. IAMNC4020 刪除作業畫面使用規定說明設定 - DELETE /iamncapi/iamnc4020n01/deleteprocdesciinfo/{systemCode}/{procCode}
iamncController.deleteProcdesc = async (req, res) => {
  try {
    const params = extractParams(req.query, ["systemCode", "procCode"]);
    const validationError = validatePathParams(params, [
      "systemCode",
      "procCode",
    ]);
    if (validationError) return res.status(400).json(validationError);
    return doRequest(
      "delete",
      buildUrl("/iamnc4020n01/deleteprocdesciinfo"),
      params,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC4030N01 使用者帳戶原則 ==================
// 1. IAMNC4030N01 初始化 - GET /iamncapi/iamnc4030n01/initdata
iamncController.initdata = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc4030n01/InitData"),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 2. 取得密碼規則資料 - GET ​/iamncapi​/IAMNC4030N01​/RuleLwod
iamncController.getRuleLwod = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc4030n01/RuleLwod"),
      null,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 3. 更新密碼規則資料 - PUT /iamncapi/IAMNC4030N01/RuleLWOD
iamncController.putRuleLWOD = async (req, res) => {
  try {
    return doRequest(
      "put",
      buildUrl("/iamnc4030n01/RuleLWOD"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 4. 取得帳號與期限規則資料 - GET ​/iamncapi​/IAMNC4030N01​/RuleAcct
iamncController.getRuleAcct = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/iamnc4030n01/RuleAcct", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};
// 5. 更新帳號與期限規則資料 - PUT /iamncapi/IAMNC4030N01/RuleAcct
iamncController.putRuleAcct = async (req, res) => {
  try {
    return doRequest(
      "put",
      buildUrl("/iamnc4030n01/RuleAcct"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC0003N01 醫療權限佈告欄 ==================
iamncController.getBullientData = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC0003N01/GetBullientData"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

iamncController.getBullientDownloadFile = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC0003N01/DownloadFile"),
      req.body,
      res
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ===== Backward compatibility aliases (暫時保留舊名稱，之後可移除) =====

iamncController.IAMCommon_getApplReasonPhrases =
  iamncController.getApplReasonPhrases;
iamncController.IAMNC2020_roleKindList = iamncController.roleKindList;
iamncController.IAMNC2020_authorizedRoles = iamncController.authorizedRoles;
iamncController.IAMNC2020_userOuList = iamncController.userOuList;
iamncController.IAMNC2020_checkUserInfo = iamncController.checkUserInfo;
iamncController.IAMNC2020_checkManagerExists =
  iamncController.checkManagerExists;
iamncController.IAMNC2020_submitRolePermission =
  iamncController.submitRolePermission;
iamncController.IAMNC2020_reviewFlow = iamncController.reviewFlow;
iamncController.IAMNC2020_roleFunSearch = iamncController.roleFunSearch;
iamncController.IAMNC2020_funSearch = iamncController.funSearch;
iamncController.IAMNC2020_applicationRecordsSearch =
  iamncController.applicationRecordsSearch2020;
iamncController.IAMNC2020_applicationDetailByKey =
  iamncController.applicationDetailByKey;
iamncController.IAMNC2020_deleteApplication = iamncController.deleteApplication;

iamncController.IAMNC3000_pendingReviewList = iamncController.pendingReviewList;
iamncController.IAMNC3000_branchCode = iamncController.branchCode;
iamncController.IAMNC3000_formType = iamncController.formType;
iamncController.IAMNC3000_exmLevel = iamncController.exmLevel;

iamncController.IAMNC3020_permissionReviewDetail =
  iamncController.permissionReviewDetail;
iamncController.IAMNC3020_submit = iamncController.submit;

// ================== IAMNC0001N01 Menu Management ==================
// 取得選單資料- GET /iamncapi/iamnc0001n01/menu
iamncController.getMenu = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "userId",
      "systemId",
      "branchCode",
    ]);
    return doRequest(
      "get",
      buildUrl("/iamnc0001n01/menu", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// IAMNC2020 短語清單 - GET /iamnc2020n01/userRole/phrases
iamncController.phraseList = async (req, res) => {
  try {
    const params = extractParams(req.query, ["applyType"]);
    return doRequest(
      "get",
      buildUrl("/iamnc2020n01/userRole/phrases", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC0000N01 Login/Logout/Token Management ==================
// 1. 使用者登入 - POST /iamncapi/iamnc0000n01/login
// 特殊處理：登入 API 始終打到外部環境（根據 NODE_ENV 或預設為 dev）
iamncController.login = async (req, res) => {
  try {
    const params = extractParams(req.body, [
      "userId",
      "branchCode",
      "busCode",
      "systemCode",
    ]);

    // 驗證必填參數
    const validationError = validateRequired(params, [
      "userId",
      "branchCode",
      "busCode",
      "systemCode",
    ]);
    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 轉換為 PascalCase 給後端
    const requestBody = toPascalCase(params);

    // 使用環境變數中的 iamnc0000 服務 URL
    const iamnc0000sBaseUrl = process.env.IAMNC0000S_URL || 'https://med3appdev.intra.nhi.gov.tw/iamnc0000s';
    const loginUrl = `${iamnc0000sBaseUrl}/api/iamnc0000n01/login`;

    // 直接使用 axios 呼叫登入 API（不使用 doRequest）
    const https = (await import("https")).default;
    
    // 只轉發必要的 headers
    const forwardHeaders = {};
    if (req.headers.authorization) {
      forwardHeaders.Authorization = req.headers.authorization;
    }
    
    const response = await axios.post(loginUrl, requestBody, {
      headers: {
        "Content-Type": "application/json",
        ...forwardHeaders,
      },
      httpsAgent: new https.Agent({
        rejectUnauthorized: false, // 忽略 SSL 憑證驗證
        keepAlive: false, // 關閉 keep-alive 避免連接問題
      }),
      timeout: 30000, // 30 秒超時
    });

    const loginData = response.data;

    // 如果登入成功且有 keyId，自動呼叫 getUserByKeyId
    if (loginData.rtnCode === "0" && loginData.data) {
      const keyId = loginData.data;
      
      try {
        // ① 構建 getUserByKeyId 的 URL
        const getUserUrl = `${iamnc0000sBaseUrl}/api/iamnc0000n01/userbykeyidget`;
        
        // 使用 keyId 作為 Bearer token 呼叫 getUserByKeyId
        const userResponse = await axios.post(getUserUrl, null, {
          headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${keyId}`,
          },
          httpsAgent: new https.Agent({
            rejectUnauthorized: false,
            keepAlive: false,
          }),
          timeout: 30000,
        });

        const userInfoData = userResponse.data;

        // 驗證使用者資訊和權限
        // 檢查 1: 是否成功取得使用者資訊
        if (userInfoData.rtnCode !== "0" || !userInfoData.data) {
          return res.status(401).json({
            success: false,
            rtnCode: "401",
            rtnMsg: "登入失敗：無法取得使用者資訊",
            data: null,
          });
        }

        // 檢查 2: userInfo 是否為空（找不到該使用者）
        if (!userInfoData.data.userInfo) {
          return res.status(404).json({
            success: false,
            rtnCode: "404",
            rtnMsg: "登入失敗：找不到該使用者",
            data: null,
          });
        }

        // 檢查 3: functionsData 是否為空（沒有權限）
        if (!userInfoData.data.menuInfo || 
            !userInfoData.data.menuInfo.functionsData || 
            userInfoData.data.menuInfo.functionsData.length === 0) {
          return res.status(403).json({
            success: false,
            rtnCode: "403",
            rtnMsg: "登入失敗：使用者沒有任何權限，無法登入系統",
            data: null,
            userInfo: userInfoData.data.userInfo,
          });
        }

        // ② 如果成功取得使用者資訊且有權限,再呼叫 GetRouterInfo
        try {
          // 構建 GetRouterInfo 的 URL (使用 buildUrl 確保路徑正確)
          const getRouterUrl = buildUrl("/iamnccommon/GetRouterInfo");
          
          console.log('[Login] GetRouterInfo URL:', getRouterUrl);
          
          // 準備 GetRouterInfo 的參數
          const routerParams = {
            BusCode: params.busCode || "IAM",
            UserId: params.userId,
            BranchCode: params.branchCode,
          };

          // 呼叫 GetRouterInfo
          const routerResponse = await axios.post(getRouterUrl, routerParams, {
            headers: {
              "Content-Type": "application/json",
              "Authorization": `Bearer ${keyId}`,
            },
            httpsAgent: new https.Agent({
              rejectUnauthorized: false,
              keepAlive: false,
            }),
            timeout: 30000,
          });

          // 合併所有結果
          return res.status(response.status).json({
            ...loginData,
            userInfo: userInfoData,
            routerInfo: routerResponse.data,
          });
        } catch (routerError) {
          console.error("取得 Router 資訊失敗:", routerError.message);
          // 即使取得 Router 資訊失敗，仍返回前面的結果
          return res.status(response.status).json({
            ...loginData,
            userInfo: userInfoData,
            routerInfo: null,
            routerInfoError: routerError.message,
          });
        }
      } catch (userError) {
        console.error("取得使用者資訊失敗:", userError.message);
        // 如果是 axios 錯誤且有回應，可能是認證失敗
        if (userError.response) {
          return res.status(401).json({
            success: false,
            rtnCode: "401",
            rtnMsg: "登入失敗：無法驗證使用者",
            data: null,
          });
        }
        // 其他錯誤
        return res.status(500).json({
          success: false,
          rtnCode: "500",
          rtnMsg: `登入失敗：${userError.message}`,
          data: null,
        });
      }
    }

    return res.status(response.status).json(loginData);
  } catch (error) {
    console.error("登入 API 錯誤:", {
      message: error.message,
      code: error.code,
      url: error.config?.url,
      status: error.response?.status,
      data: error.response?.data,
    });
    
    // 如果是網路連接錯誤
    if (error.code === 'ECONNRESET' || error.code === 'ETIMEDOUT' || error.code === 'ENOTFOUND') {
      return res.status(503).json({
        success: false,
        message: `無法連接到後端 API: ${error.message}`,
        code: error.code,
      });
    }
    
    // 如果後端有回應
    if (error.response) {
      return res.status(error.response.status).json(error.response.data);
    }
    
    return handleErr(error, res);
  }
};

// 2. 透過 KeyId 取得使用者資訊 - POST /iamncapi/iamnc0000n01/userbykeyidget
iamncController.getUserByKeyId = async (req, res) => {
  try {
    // Authorization 從 header 中取得，會透過 doRequest 自動轉發
    const authorization = req.headers["authorization"];

    if (!authorization) {
      return res.status(400).json({
        success: false,
        message: "缺少必填 header: Authorization",
      });
    }

    return doRequest(
      "post",
      buildUrl("/iamnc0000n01/userbykeyidget"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 使用者登出 - POST /iamncapi/iamnc0000n01/logout
iamncController.logout = async (req, res) => {
  try {
    const params = extractParams(req.query, ["keyId", "userId"]);

    // 驗證必填參數
    const validationError = validateRequired(params, ["keyId", "userId"]);
    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 使用環境變數中的 iamnc0000 服務 URL
    const iamnc0000sBaseUrl = process.env.IAMNC0000S_URL || 'https://med3appdev.intra.nhi.gov.tw/iamnc0000s';
    const logoutUrl = `${iamnc0000sBaseUrl}/api/iamnc0000n01/logout`;
    
    // 添加查詢參數
    const urlWithParams = `${logoutUrl}?keyId=${encodeURIComponent(params.keyId)}&userId=${encodeURIComponent(params.userId)}`;

    // 使用 axios 直接呼叫外部 API
    const https = (await import("https")).default;
    
    const forwardHeaders = {};
    if (req.headers.authorization) {
      forwardHeaders.Authorization = req.headers.authorization;
    }
    if (req.headers["x-user-id"]) {
      forwardHeaders["x-user-id"] = req.headers["x-user-id"];
    }
    if (req.headers["x-branch-code"]) {
      forwardHeaders["x-branch-code"] = req.headers["x-branch-code"];
    }

    const response = await axios.post(urlWithParams, null, {
      headers: {
        "Content-Type": "application/json",
        ...forwardHeaders,
      },
      httpsAgent: new https.Agent({
        rejectUnauthorized: false,
        keepAlive: false,
      }),
      timeout: 30000,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    console.error("登出 API 錯誤:", {
      message: error.message,
      code: error.code,
      status: error.response?.status,
      data: error.response?.data,
    });
    
    if (error.response) {
      return res.status(error.response.status).json(error.response.data);
    }
    
    return handleErr(error, res);
  }
};

// 4. 延長 Token 有效期限 - PUT /iamncapi/iamnc0000n01/extendtokenup
iamncController.extendToken = async (req, res) => {
  try {
    const params = extractParams(req.query, ["keyId"]);

    // 驗證必填參數
    const validationError = validateRequired(params, ["keyId"]);
    if (validationError) {
      return res.status(400).json(validationError);
    }

    // 根據環境決定延長 Token API 的完整 URL
    const getExtendTokenApiUrl = () => {
      const env = process.env.NODE_ENV || 'dev';
      switch (env) {
        case 'dev':
          return 'https://med3appdev.intra.nhi.gov.tw/iamnc0000s/api/iamnc0000n01/extendtokenup';
        case 'sit':
          return 'https://med3appsit.intra.nhi.gov.tw/iamnc0000s/api/iamnc0000n01/extendtokenup';
        case 'uat':
          return 'https://med3appuat.intra.nhi.gov.tw/iamnc0000s/api/iamnc0000n01/extendtokenup';
        case 'prod':
          return 'https://med3app.intra.nhi.gov.tw/iamnc0000s/api/iamnc0000n01/extendtokenup';
        default:
          return 'https://med3appdev.intra.nhi.gov.tw/iamnc0000s/api/iamnc0000n01/extendtokenup';
      }
    };

    const extendTokenUrl = getExtendTokenApiUrl();
    
    // 添加查詢參數
    const urlWithParams = `${extendTokenUrl}?keyId=${encodeURIComponent(params.keyId)}`;

    // 使用 axios 直接呼叫外部 API
    const https = (await import("https")).default;
    
    const forwardHeaders = {};
    if (req.headers.authorization) {
      forwardHeaders.Authorization = req.headers.authorization;
    }
    if (req.headers["x-user-id"]) {
      forwardHeaders["x-user-id"] = req.headers["x-user-id"];
    }
    if (req.headers["x-branch-code"]) {
      forwardHeaders["x-branch-code"] = req.headers["x-branch-code"];
    }

    const response = await axios.put(urlWithParams, null, {
      headers: {
        "Content-Type": "application/json",
        ...forwardHeaders,
      },
      httpsAgent: new https.Agent({
        rejectUnauthorized: false,
        keepAlive: false,
      }),
      timeout: 30000,
    });

    return res.status(response.status).json(response.data);
  } catch (error) {
    console.error("延長 Token API 錯誤:", {
      message: error.message,
      code: error.code,
      status: error.response?.status,
      data: error.response?.data,
    });
    
    if (error.response) {
      return res.status(error.response.status).json(error.response.data);
    }
    
    return handleErr(error, res);
  }
};

// ================== IAMNC1060N01 代理人設定 ==================
// 代理人設定初始化資料 - GET /iamncapi/iamnc1060n01/delegate/InitData
iamncController.getDelegateInitData = async (req, res) => {
  try {
    // 移除註解掉的代碼中的錯誤引用
    return doRequest(
      "get",
      buildUrl("/iamnc1060n01/delegate/initData"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 查詢代理人設定清單 - GET /iamncapi/iamnc1060n01/delegate/search?PageIndex=1&PageSize=10
iamncController.getDelegateListData = async (req, res) => {
  try {
    const params = extractParams(req.query, [
      "branchCode",
      "funId",
      "reviewUserId",
      "reviewUserName",
      "agentUserId",
      "date",
      "sDate",
      "eDate",
      "reviewOrder",
      "ouId",
      "pageIndex",
      "pageSize",
      "mode", // 1060: 只要查詢該登入帳號的資料; 1061: 查詢所有資料
    ]);


    // 移除註解掉的代碼中的錯誤引用
    return doRequest(
      "get",
      buildUrl("/iamnc1060n01/delegate/search", params),
        null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 查詢單筆代理人設定清單 - GET /iamncapi/iamncapi/IAMNC1060N01/delegate/GetDelegateDetail?delegateId=123
iamncController.getDelegateDetail = async (req, res) => {
  try {
    const params = extractParams(req.query, ["RowId"]);
    const validationError = validateRequired(params, ["RowId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/IAMNC1060N01/delegate/GetDelegateDetail", params),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 新增代理人設定 - POST  /iamncapi/iamncapi/IAMNC1060N01/createDelegate
iamncController.insertDelegate = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/iamnc1060n01/delegate/createDelegate"),
      req.body, res, req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 查詢代理人/審核人清單 - GET /iamncapi/iamncapi/IAMNC1060N01/delegate/getUsers
iamncController.getDelegateUsers = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC1060N01/delegate/getUsers", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 更新代理人 - PUT /iamncapi/IAMNC1060N01/delegate/UpdateDelegate
iamncController.updateDelegate = async (req, res) => {
  try {
    return doRequest("put", buildUrl("/IAMNC1060N01/delegate/UpdateDelegate"), req.body, res, req);
  } catch (error) {
    return handleErr(error, res);
  }
};

// 刪除代理人 - DELETE /iamncapi/IAMNC1060N01/delegate/{delegateId}
iamncController.deleteDelegate = async (req, res) => {
  try {
    const { delegateId} = req.params;
    if (!delegateId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數",
      });
    }
    return doRequest(
      "delete",
      buildUrl(`/IAMNC1060N01/delegate/${delegateId}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1070N01 代理人業務類別 ====================
// 1. 查詢列表 - GET /iamncapi/IAMNC1070N01/AgentType/search
iamncController.getAgentTypeListData = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC1070N01/AgentType/search", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2. 取得單筆 - GET /iamncapi/IAMNC1070N01/AgentType/GetDetail
iamncController.getAgentTypeDetail = async (req, res) => {
  try {
    const params = extractParams(req.query, ["TypeId"]);
    const validationError = validateRequired(params, ["TypeId"]);
    if (validationError) return res.status(400).json(validationError);

    return doRequest(
      "get",
      buildUrl("/IAMNC1070N01/AgentType/GetDetail", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 新增 - POST /iamncapi/IAMNC1070N01/AgentType/Create
iamncController.postCreateAgentType = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC1070N01/AgentType/Create"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 4. 更新 - PUT /iamncapi/IAMNC1070N01/AgentType/Update
iamncController.putUpdateAgentType = async (req, res) => {
  try {
    return doRequest(
      "put",
      buildUrl("/IAMNC1070N01/AgentType/Update"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 5. 刪除 - DELETE /iamncapi/IAMNC1070N01/AgentType/Delete/{TypeId}
iamncController.deleteAgentType = async (req, res) => {
  try {
    const { typeId } = req.params;
    if (!typeId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數",
      });
    }
    return doRequest(
      "delete",
      buildUrl(`/IAMNC1070N01/AgentType/Delete/${typeId}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// ================== IAMNC1080N01 人員轉調離職 ====================
// 1. 初始化 - GET /iamncapi/IAMNC1080N01/InitData
iamncController.getLeaveInitData = (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC1080N01/InitData"),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 2. 查詢列表 - GET /iamncapi/IAMNC1080N01/search
iamncController.getLeaveSearchList = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC1080N01/search", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 3. 查詢明細 - GET /iamncapi/IAMNC1080N01
iamncController.getLeaveDetail = async (req, res) => {
  try {
    return doRequest(
      "get",
      buildUrl("/IAMNC1080N01", req.query),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 4. 新增 - POST /iamncapi/IAMNC1080N01/Create
iamncController.postLeaveCreate = async (req, res) => {
  try {
    return doRequest(
      "post",
      buildUrl("/IAMNC1080N01/Create"),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 5. 更新 - PUT /iamncapi/IAMNC1080N01/Update
iamncController.putLeaveUpdate = async (req, res) => {
  try {
    const path = buildPathWithParams(
      "/IAMNC1080N01/Update/{RowId}",
      req.params
    );
    return doRequest(
      "put",
      buildUrl(path),
      req.body,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};

// 6. 刪除 - DELETE /iamncapi/IAMNC1080N01/Delete/{RowId}
iamncController.deleteLeave = async (req, res) => {
  try {
    const { RowId } = req.params;
    if (!RowId) {
      return res.status(400).json({
        success: false,
        message: "缺少必填參數",
      });
    }
    return doRequest(
      "delete",
      buildUrl(`/IAMNC1080N01/Delete/${RowId}`),
      null,
      res,
      req
    );
  } catch (error) {
    return handleErr(error, res);
  }
};


export default iamncController;
