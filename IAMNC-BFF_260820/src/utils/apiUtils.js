import axios from "axios";
import { API_BASE_URL } from "../../server.js";

// 創建 axios 實例
export const axiosApi = axios.create({
  timeout: 30000,
  headers: {
    "Content-Type": "application/json",
  },
});

// 請求攔截器
axiosApi.interceptors.request.use(
  (config) => {
    console.log(`[API Request] ${config.method?.toUpperCase()} ${config.url}`);
    if (config.data) {
      console.log(`[API Request Body]`, JSON.stringify(config.data, null, 2));
    }
    return config;
  },
  (error) => {
    console.error("[API Request Error]", error);
    return Promise.reject(error);
  }
);

// 響應攔截器
axiosApi.interceptors.response.use(
  (response) => {
    console.log(`[API Response] ${response.status} ${response.config.url}`);
    console.log(`[API Response Data]`, JSON.stringify(response.data, null, 2));
    return response;
  },
  (error) => {
    console.error(
      "[API Response Error]",
      error.response?.status,
      error.response?.data
    );
    return Promise.reject(error);
  }
);

// 統一錯誤處理函數
export const responseErr = (res, err, customMessage = null) => {
  console.error("[Error Handler]", err);

  const timestamp = new Date().toISOString();
  let statusCode = 500;
  let errorMessage = customMessage || "服務器內部錯誤";
  let errorDetails = {};

  // 處理 axios 錯誤
  if (err.response) {
    // 服務器響應了錯誤狀態碼
    statusCode = err.response.status;
    errorMessage =
      err.response.data?.message || err.response.statusText || errorMessage;
    errorDetails = {
      status: err.response.status,
      data: err.response.data,
      headers: err.response.headers,
    };
  } else if (err.request) {
    // 請求已發送但沒有收到響應
    statusCode = 503;
    errorMessage = "後端服務無法連接";
    errorDetails = {
      message: "網络連接超時或服務不可用",
      timeout: err.timeout,
      code: err.code,
    };
  } else if (err.code === "ECONNREFUSED") {
    statusCode = 503;
    errorMessage = "後端服務拒絕連接";
  } else if (err.code === "ETIMEDOUT") {
    statusCode = 504;
    errorMessage = "請求超時";
  }

  // 自定義業務錯誤
  if (err.name === "ValidationError") {
    statusCode = 400;
    errorMessage = "請求參數驗證失敗";
  } else if (err.name === "UnauthorizedError") {
    statusCode = 401;
    errorMessage = "未授權訪問";
  } else if (err.name === "ForbiddenError") {
    statusCode = 403;
    errorMessage = "禁止訪問";
  } else if (err.name === "NotFoundError") {
    statusCode = 404;
    errorMessage = "資源不存在";
  }

  const errorResponse = {
    success: false,
    error: {
      message: errorMessage,
      type: err.name || "ServerError",
      timestamp: timestamp,
      ...(process.env.NODE_ENV === "development" && {
        details: errorDetails,
        stack: err.stack,
      }),
    },
  };

  res.status(statusCode).json(errorResponse);
};
