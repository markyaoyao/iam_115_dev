# API Response 版本控制配置說明

## 概述
API Response 支援顯示 `apiVersion` 和 `timestamp` 欄位，但為了符合規範要求，這些欄位預設為**關閉**狀態，需要透過環境變數明確啟用。

## 環境變數設定

### 1. 啟用 API 版本號
```bash
ENABLE_API_VERSION=TRUE
```
啟用後，API 回應會包含 `apiVersion` 欄位（預設值為 "1.0"）

### 2. 啟用時間戳記
```bash
ENABLE_API_TIMESTAMP=TRUE
```
啟用後，API 回應會包含 `timestamp` 欄位（ISO 8601 格式）

### 3. 同時啟用兩者
```bash
ENABLE_API_VERSION=TRUE
ENABLE_API_TIMESTAMP=TRUE
```

## API 回應範例

### 預設情況（未設定環境變數）
```json
{
  "success": true,
  "message": "查詢成功",
  "data": { ... },
  "errorCode": null,
  "errors": null
}
```

### 啟用 apiVersion 後
```json
{
  "success": true,
  "message": "查詢成功",
  "data": { ... },
  "errorCode": null,
  "errors": null,
  "apiVersion": "1.0"
}
```

### 啟用 timestamp 後
```json
{
  "success": true,
  "message": "查詢成功",
  "data": { ... },
  "errorCode": null,
  "errors": null,
  "timestamp": "2024-01-18T10:30:45.1234567Z"
}
```

### 同時啟用兩者
```json
{
  "success": true,
  "message": "查詢成功",
  "data": { ... },
  "errorCode": null,
  "errors": null,
  "apiVersion": "1.0",
  "timestamp": "2024-01-18T10:30:45.1234567Z"
}
```

## 開發環境設定

### Visual Studio
1. 在專案屬性 > Debug > General > Open debug launch profiles UI
2. 在 Environment variables 區塊加入：
   ```
   ENABLE_API_VERSION=TRUE
   ENABLE_API_TIMESTAMP=TRUE
   ```

### launchSettings.json
```json
{
  "profiles": {
    "Med3Core.IAMNC": {
      "environmentVariables": {
        "ENABLE_API_VERSION": "TRUE",
        "ENABLE_API_TIMESTAMP": "TRUE"
      }
    }
  }
}
```

### Docker / Kubernetes
```yaml
env:
  - name: ENABLE_API_VERSION
    value: "TRUE"
  - name: ENABLE_API_TIMESTAMP
    value: "TRUE"
```

## 程式碼使用範例

```csharp
// 使用預設版本 1.0（如果環境變數啟用）
return Ok(ApiResponseVM<UserDto>.Ok("查詢成功", userData));

// 指定特定版本號（如果環境變數啟用）
return Ok(ApiResponseVM<UserDto>.Ok("查詢成功", userData, apiVersion: "2.0"));

// 錯誤回應
return BadRequest(ApiResponseVM<object>.Fail("操作失敗", errorCode: "ERR001"));
```

## 注意事項

1. **預設關閉**: 如果未設定環境變數或設定為非 "TRUE" 的值，則 `apiVersion` 和 `timestamp` 欄位將不會出現在 JSON 回應中
2. **獨立控制**: 兩個欄位可以獨立開啟/關閉
3. **向後相容**: 現有程式碼不需要修改，即可支援這個功能
4. **JSON 序列化**: 使用 `JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)` 確保關閉時不會序列化空值

## 建議使用時機

### 適合啟用的情境
- 開發測試環境
- 需要追蹤 API 版本變更的專案
- 需要記錄回應時間以便除錯
- 前端需要驗證 API 版本相容性

### 不建議啟用的情境
- 生產環境（如果有規範限制）
- 需要最小化回應大小的高流量 API
- 有嚴格的回應格式規範要求
