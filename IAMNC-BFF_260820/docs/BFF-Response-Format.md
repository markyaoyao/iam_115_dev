# IAMNC BFF 回傳格式文件

## 概述

本文件描述 IAMNC BFF (Backend For Frontend) 服務會傳給前端的所有可能回傳格式與狀態碼。

BFF 採用**透傳機制**，會將後端 API 的響應格式和狀態碼完全傳遞給前端，同時處理網路連線問題和提供額外的管理功能。

## HTTP 狀態碼

### 成功狀態碼

- **200 OK** - 操作成功

### 錯誤狀態碼

- **400 Bad Request** - 業務邏輯錯誤或驗證失敗（後端透傳）
- **401 Unauthorized** - 未經身份驗證，token 無效或過期（BFF/後端處理）
- **403 Forbidden** - 權限不足，用戶沒有訪問該資源的權限（後端透傳）
- **404 Not Found** - 資源不存在（後端透傳）
- **500 Internal Server Error** - 系統內部錯誤（後端透傳）
- **503 Service Unavailable** - 後端服務無法連接（BFF 處理）
- **504 Gateway Timeout** - 請求超時（BFF 處理）

## 回傳格式類型

### 1. 後端 API 透傳格式

當後端 API 正常響應時，BFF 會完全透傳後端的 `ApiResponseVM<T>` 格式：

```json
{
  "success": boolean,
  "message": "string",
  "data": T | null,
  "errorCode": "string" | null,
  "errors": {
    "fieldName": ["error1", "error2"]
  } | null
}
```

### 2. BFF 網路錯誤格式

當 BFF 無法連接到後端時，會返回自己的錯誤格式：

```json
{
  "success": false,
  "error": {
    "message": "string",
    "type": "string",
    "timestamp": "ISO 8601 datetime",
    "details": {} // 開發環境才有
  }
}
```

## 詳細回傳格式

### 🟢 成功響應 (200 OK)

#### 1. 查無資料

```json
{
  "success": true,
  "message": "查無相關資料",
  "data": null,
  "errorCode": null,
  "errors": null
}
```

#### 2. 查詢到單筆資料（詳細格式）

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "totalCount": 1,
    "pageIndex": "1",
    "items": [
      {
        "systemId": "IAA",
        "systemName": "健保檔案應用線上申請",
        "systemLogo": "logo.png",
        "systemVersion": "1.0.0",
        "systemDesc": "系統描述",
        "systemPrgPath": "/path/to/system",
        "isVisible": true
      }
    ]
  },
  "errorCode": null,
  "errors": null
}
```

#### 3. 查詢到多筆資料（簡要格式）

```json
{
  "success": true,
  "message": "Success",
  "data": {
    "totalCount": 9,
    "pageIndex": "1",
    "items": [
      {
        "systemId": "IAA",
        "systemName": "健保檔案應用線上申請",
        "systemPrgPath": null,
        "isVisible": true
      },
      {
        "systemId": "IAM",
        "systemName": "醫療院所權限管理",
        "systemPrgPath": "/iam",
        "isVisible": true
      }
    ]
  },
  "errorCode": null,
  "errors": null
}
```

#### 4. 操作成功（新增/更新/刪除）

```json
{
  "success": true,
  "message": "Success",
  "data": true,
  "errorCode": null,
  "errors": null
}
```

### 🔴 業務邏輯錯誤 (400 Bad Request)

#### 1. 系統代碼重複

```json
{
  "success": false,
  "message": "系統代碼已存在，無法新增",
  "data": null,
  "errorCode": "DUPLICATE_ERROR",
  "errors": null
}
```

#### 2. 驗證失敗

```json
{
  "success": false,
  "message": "路由參數與內容的系統代碼不一致",
  "data": null,
  "errorCode": "VALIDATION_ERROR",
  "errors": null
}
```

#### 3. 資源不存在

```json
{
  "success": false,
  "message": "系統代碼不存在",
  "data": null,
  "errorCode": "VALIDATION_ERROR",
  "errors": null
}
```

#### 4. 操作失敗

```json
{
  "success": false,
  "message": "系統更新失敗",
  "data": null,
  "errorCode": "BUSINESS_ERROR",
  "errors": null
}
```

### 🔴 系統錯誤 (500 Internal Server Error)

#### 後端系統異常

```
"系統錯誤，請稍後再試"
```

**注意：** 這是純字符串格式，不是 JSON 物件。

### 🔴 BFF 網路錯誤

#### 1. 後端服務無法連接 (503 Service Unavailable)

```json
{
  "success": false,
  "error": {
    "message": "後端服務無法連接",
    "type": "ServerError",
    "timestamp": "2025-10-16T10:30:00.000Z",
    "details": {
      "message": "網络連接超時或服務不可用",
      "timeout": 30000,
      "code": "ECONNREFUSED"
    }
  }
}
```

#### 2. 請求超時 (504 Gateway Timeout)

```json
{
  "success": false,
  "error": {
    "message": "請求超時",
    "type": "ServerError",
    "timestamp": "2025-10-16T10:30:00.000Z"
  }
}
```

#### 3. 參數驗證失敗 (400 Bad Request)

```json
{
  "success": false,
  "error": {
    "message": "缺少必填參數: systemId",
    "type": "ValidationError",
    "timestamp": "2025-10-16T10:30:00.000Z"
  }
}
```

## BFF 管理端點

### 1. 基本服務檢查

**端點：** `GET /iamncbff/`

```json
{
  "ok": true,
  "service": "iamnc",
  "time": "2025-10-16T10:30:00.000Z",
  "message": "IAMNC BFF Service is running"
}
```

### 2. 健康檢查

**端點：** `GET /iamncbff/health`

```json
{
  "status": "OK",
  "timestamp": "2025-10-16T10:30:00.000Z",
  "service": "IAMNC BFF Server",
  "version": "1.0.0",
  "environment": {
    "current": "localhost",
    "name": "Local Development",
    "description": "本機開發環境"
  },
  "network": {
    "current_port": 7267,
    "expected_port": 7267,
    "api_base_url": "http://localhost:7266",
    "api_iam_url": "http://localhost:7267/iamncbff"
  },
  "endpoints": {
    "health": "http://localhost:7267/iamncbff/health",
    "logs": "http://localhost:7267/iamncbff/logs",
    "api_base": "http://localhost:7267/iamncbff/",
    "logs_live": "http://localhost:7267/iamncbff/show/live"
  },
  "system": {
    "node_env": "localhost",
    "working_directory": "d:\\NHI-NEW\\NHI3\\Intra\\IAMNC-BFF",
    "platform": "win32",
    "node_version": "v18.17.0",
    "uptime_seconds": 3600
  },
  "config_validation": {
    "port_match": true,
    "api_base_url_match": true,
    "api_iam_url_match": true,
    "api_url_configured": true,
    "iam_url_configured": true,
    "environment_detected": true
  }
}
```

### 3. 日誌查看

**端點：** `GET /iamncbff/logs`

```json
{
  "status": "SUCCESS",
  "timestamp": "2025-10-16T10:30:00.000Z",
  "stats": {
    "total": 150,
    "byLevel": {
      "log": 100,
      "error": 30,
      "warn": 15,
      "info": 5
    }
  },
  "filters": {
    "level": "all",
    "limit": "all",
    "since": "all time"
  },
  "logCount": 150,
  "logs": [
    {
      "timestamp": "2025-10-16T10:29:00.000Z",
      "level": "log",
      "message": "[DEBUG] doRequest - GET http://localhost:7266/iamncapi/iamnc1010n01/systems",
      "args": [
        "[DEBUG] doRequest - GET http://localhost:7266/iamncapi/iamnc1010n01/systems"
      ]
    }
  ],
  "usage": {
    "examples": [
      "/iamncbff/logs?level=error",
      "/iamncbff/logs?limit=50",
      "/iamncbff/logs?since=2025-10-16T00:00:00.000Z",
      "/iamncbff/logs?format=text"
    ]
  }
}
```

### 4. 即時日誌監控 (Server-Sent Events)

**端點：** `GET /iamncbff/show/live`

```
data: {"type": "connected", "timestamp": "2025-10-16T10:30:00.000Z", "message": "即時日誌監控已連接", "filter": "all"}

data: {"type": "log", "timestamp": "2025-10-16T10:30:01.000Z", "level": "log", "message": "[DEBUG] doRequest - GET http://localhost:7266/iamncapi/iamnc1010n01/systems"}

data: {"type": "log", "timestamp": "2025-10-16T10:30:02.000Z", "level": "log", "message": "[DEBUG] doRequest - Response: 200 OK"}
```

## 檔案上傳相關格式

### 1. CSV 匯入成功

```json
{
  "success": true,
  "message": "檔案匯入成功",
  "data": {
    "processedCount": 100,
    "successCount": 95,
    "errorCount": 5,
    "errors": ["第 3 行：系統代碼格式錯誤", "第 7 行：系統名稱不能為空"]
  },
  "errorCode": null,
  "errors": null
}
```

### 2. 檔案上傳錯誤

```json
{
  "success": false,
  "message": "請選擇CSV檔"
}
```

## 錯誤代碼對照表

### 後端錯誤代碼（透傳）

| 錯誤代碼           | 描述         | 說明                             |
| ------------------ | ------------ | -------------------------------- |
| `VALIDATION_ERROR` | 數據驗證失敗 | 輸入資料格式不正確或必填欄位為空 |
| `DUPLICATE_ERROR`  | 數據重複     | 系統代碼已存在                   |
| `NOT_FOUND`        | 數據不存在   | 指定的系統代碼不存在             |
| `BUSINESS_ERROR`   | 業務邏輯錯誤 | 資料庫操作失敗或其他業務邏輯問題 |
| `SYSTEM_ERROR`     | 系統錯誤     | 內部系統異常                     |

### BFF 錯誤類型

| 錯誤類型            | 描述           | 說明                   |
| ------------------- | -------------- | ---------------------- |
| `ServerError`       | 服務器錯誤     | 網路連線或後端服務問題 |
| `ValidationError`   | 驗證錯誤       | BFF 層參數驗證失敗     |
| `UnauthorizedError` | 未授權錯誤     | 身份驗證失敗           |
| `ForbiddenError`    | 禁止訪問錯誤   | 權限不足               |
| `NotFoundError`     | 資源不存在錯誤 | API 端點不存在         |

## 前端開發指南

### 1. 錯誤處理建議

```javascript
// 處理 API 響應
async function handleApiResponse(response) {
  // 檢查 HTTP 狀態碼
  if (response.status === 200) {
    const data = response.data;
    if (data.success) {
      // 成功處理
      return data.data;
    } else {
      // 業務邏輯錯誤
      throw new Error(data.message);
    }
  } else if (response.status === 400) {
    // 驗證錯誤或業務邏輯錯誤
    const data = response.data;
    throw new Error(data.message || data.error?.message);
  } else if (response.status === 500) {
    // 系統錯誤
    if (typeof response.data === "string") {
      throw new Error(response.data);
    } else {
      throw new Error(response.data.error?.message || "系統錯誤");
    }
  } else if (response.status >= 503) {
    // 網路錯誤
    const data = response.data;
    throw new Error(data.error?.message || "服務暫時無法使用");
  }
}
```

### 2. 資料結構處理

```javascript
// 處理分頁資料
function processPagedData(apiResponse) {
  if (apiResponse.success && apiResponse.data) {
    return {
      items: apiResponse.data.items || [],
      totalCount: apiResponse.data.totalCount || 0,
      pageIndex: parseInt(apiResponse.data.pageIndex) || 1,
    };
  }
  return { items: [], totalCount: 0, pageIndex: 1 };
}
```

### 3. 狀態碼判斷

- **200**: 操作成功，檢查 `response.data.success` 判斷業務結果
- **400**: 業務邏輯錯誤，顯示 `response.data.message` 給用戶
- **500**: 系統錯誤，顯示通用錯誤訊息
- **503/504**: 網路問題，提示用戶稍後重試

## 特殊注意事項

1. **響應格式不統一**:

   - 後端透傳：使用 `ApiResponseVM<T>` 格式
   - BFF 錯誤：使用 `{ success: false, error: {...} }` 格式
   - 500 錯誤：可能是純字符串

2. **狀態碼透傳**: BFF 會完全透傳後端的 HTTP 狀態碼

3. **開發環境額外資訊**: 在開發環境下，錯誤響應會包含 `details` 和 `stack` 資訊

4. **日誌記錄**: 所有 API 請求和響應都會被 BFF 記錄到日誌系統

5. **超時設定**: API 請求超時時間為 30 秒

---

**文件版本：** 1.0  
**更新日期：** 2025-10-16  
**維護人員：** IAMNC 開發團隊
