# 本機開發環境（macOS）

外部（非署內）環境跑 IAMNC 三個服務所需的一切，全部集中在這個資料夾。

**設計原則：專案原始碼一行都沒有為了本機而改。**
所有本機差異只存在於這裡的環境變數與腳本；內部環境不會執行 `local/` 底下的東西，
因此程式碼原封不動搬回署內仍然可以執行。

---

## 服務串接

```
Frontend :5174  ──►  BFF :7267 /iamncbff/*  ──►  Backend :7266 /iamncapi/*  ──►  Oracle
  vite --mode localhost     express                ASP.NET Core 8              NHI_ADMIN@localhost:1680/XEPDB
```

前端與 BFF 的本機分支判斷是專案本來就寫好的，不需要另外設定：
- [request.js:5](../IAMNC-Frontend260820/src/api/modules/request.js#L5)：`VITE_API_URL` 含 `localhost` 就加 `/iamncbff` 前綴
- [iamController.js:70](../IAMNC-BFF_260820/src/controllers/iam/iamController.js#L70)：後端網址含 `localhost` 就用 `/iamncapi` 前綴轉發

---

## 啟動步驟

```bash
# 0) 設定連線資訊（第一次）
cp local/.env.local.example local/.env.local

# 1) 起 Kafka（不能省略，原因見下方「為什麼一定要 Kafka」）
docker compose -f local/docker-compose.yml up -d

# 2) 建資料庫（會清空並重建 NHI_ADMIN schema）
./local/db/run.sh

# 3) 三個服務各開一個終端機
./local/run-backend.sh     # http://localhost:7266/iamncapi/swagger
./local/run-bff.sh         # http://localhost:7267/iamncbff/health
./local/run-frontend.sh    # http://localhost:5174
```

登入頁在 localhost 會出現快速登入按鈕，或按「顯示MockLogin」用任意 User ID 進入
（走 [auth.js](../IAMNC-Frontend260820/src/stores/auth.js) 的 `mockLogin`，是專案原本就有的本機登入路徑）。
種子資料建了 `SA` 與 `B150441` 兩個帳號。

---

## 為什麼一定要 Kafka

`Med3Core.Log.Common` 內嵌的 nlog.config 有一條全域規則：

```xml
<logger name="*" minlevel="Debug" writeTo="defaultlog,defaultlog_kafka" />
```

**每一筆 log 都會寫進 Kafka**。broker 不存在時每次寫入會卡住約 2 秒，
API 回應時間隨查詢筆數線性惡化。實測：

| 端點 | 無 broker | 有 broker |
|---|---:|---:|
| `IAMNC1030N01/roles/init-data` | 31.07 s | 0.39 s |
| `IAMNC1020N01/functions/init-data` | 69.16 s | 0.79 s |
| `IAMNC1030N01/roles/{...}` 單筆 | 6.08 s | 0.13 s |
| `swagger/v1/swagger.json`（不查 DB） | 0.60 s | 0.60 s |

前端 axios 的 timeout 是 20 秒，所以沒有 broker 時畫面會直接顯示
「初始化資料載入失敗」／「初始化資料格式錯誤」——**那不是程式壞掉，是 Kafka 沒起來**。
`run-backend.sh` 會先檢查 9092 埠，沒開就直接擋下並提示。

---

## 本機與署內的差異一覽

| 項目 | 署內 | 本機 | 怎麼處理 |
|---|---|---|---|
| DB 連線字串 | DBCCC + Keycloak 動態取得 | 環境變數直連 | `USE_DIRECT_CONNECTION=true`，是[專案原本就有的開關](../IAMNC-Backend260820/Med3Core.IAMNC/Infrastructure/ConnectionService.cs#L47) |
| 日誌路徑 | `/app/logs` | `/tmp/iamnc/logs` | `logDirectory` 環境變數（預設值是 Windows 的 `D:\Logs`） |
| 檔案目錄 | `/app/Template` | `/tmp/iamnc/*` | `TemplateFileDirctory`／`AttachmentFileDirctory` |
| Kafka | 署內 broker | Docker 單機 broker | `local/docker-compose.yml` |
| OTLP / Jaeger | 署內收集器 | 填 localhost 佔位 | [Program.cs:108](../IAMNC-Backend260820/Med3Core.IAMNC/Program.cs#L108) 未設 `OTLP_ENDPOINT` 會直接 throw，所以一定要給值 |
| Redis / KMS / APIM / S3 | 署內服務 | 填 localhost 佔位 | 1010/1020/1030 不會用到；其他模組呼叫時會失敗，屬預期 |
| npm 套件來源 | 內部 Nexus | 公開 registry | `npm install --no-package-lock`，見下 |

---

## 前端安裝的兩個旗標

`run-frontend.sh` 用 `npm install --force --no-package-lock`，兩者都不會改動任何進版控的檔案：

- **`--force`**：`package.json` 把 `@rollup/rollup-linux-x64-gnu` 放在 `dependencies`（Docker build 需要），
  該套件標記 `os=linux / cpu=x64`，在 macOS 會噴 `EBADPLATFORM`。
  不改 `package.json`——改了會破壞署內的 Docker build。
- **`--no-package-lock`**：`package-lock.json` 是署內產生的，663 筆 `resolved` 指向內部 Nexus
  `http://192.168.84.147:8081/...`，在外網一律 `ETIMEDOUT`。
  這個旗標讓 npm 略過 lockfile 直接依 `package.json` 解析，且**不會改寫 lockfile**。

---

## 目前已知、與本機環境無關的問題

這些是程式本身的狀況，署內應該也會發生，留給後續開發處理：

1. **IAMNC1030 的 `InitData` 沒有回傳 `UserInfo`**
   [IAMNC1030N01Service.cs:86](../IAMNC-Backend260820/Med3Core.IAMNC/Business.EF/Service/IAMNC1030N01Service.cs#L86)
   只組了 `SystemList`／`BranchCodeList`／`OrganizationList`，`UserInfo` 永遠是 `null`
   （對照 IAMNC1020 的 init-data 有正常回傳 userInfo）。
   結果是前端拿不到登入者的 `ouId`，按「查詢」時後端回
   `The OuId field is required.`，角色列表查不出資料。

2. **`IAMNO_RLE_USER_ROLE` 疑似拼字錯誤**
   [IAMNC3001N01Repository.cs:61](../IAMNC-Backend260820/Med3Core.IAMNC/Repository/IAMNC3001N01Repository.cs#L61)
   `FROM IAMNO_RLE_USER_ROLE`，看起來應該是 `IAMNO_REL_USER_ROLE`；
   同一段 SQL 還寫著 `SELECT X`，這個方法目前必定拋錯。
   本機照原樣建了這張表，執行到會得到 `ORA-00904`，正好把問題顯出來。

---

## 檔案說明

| 檔案 | 用途 |
|---|---|
| `.env.local.example` | 連線設定樣板，複製成 `.env.local`（後者不進版控） |
| `docker-compose.yml` | 本機 Kafka broker |
| `run-backend.sh` | 匯出本機環境變數後 `dotnet run --no-launch-profile` |
| `run-bff.sh` / `run-frontend.sh` | 前端與 BFF 啟動 |
| `db/` | 建表與種子資料，見 [db/README.md](db/README.md) |
| `secrets-original/` | 洗掉前的原始設定檔備份，**不進版控**，回推署內時用來還原 |
