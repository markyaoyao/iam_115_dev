# 本機 Oracle Schema

70 張 IAMNC 資料表，建在 `localhost:1680/XEPDB` 的 **`NHI_ADMIN`** schema。

```bash
./local/db/run.sh                    # 砍掉重建整個 schema（含種子資料）
./local/db/run.sh 06_seed.sql        # 只重跑某一支
```

## 為什麼 schema 叫 NHI_ADMIN

程式裡的 SQL 幾乎都不帶 schema 前綴，**只有一處例外**：
[IAMCommonRepository.cs](../../IAMNC-Backend260820/Med3Core.IAMNC/Repository/IAMCommonRepository.cs)
的 `INSERT INTO NHI_ADMIN.IAMCO_USER_APP_LOG`。
本機 schema 取相同名稱，這行就不用改也能跑。

同一個 Oracle 實例底下的 `MARK_WEB` 有 291 張其他專案的表，
其中 `ICMCO_CODE`／`PXXT_CODE`／`IAMI_USER` 與本專案同名但欄位寬度不同，
所以獨立開一個 schema 完全隔離，`00_drop_all.sql` 也只會清掉 `NHI_ADMIN`。

## 檔案

| 檔案 | 內容 |
|---|---|
| `00_drop_all.sql` | 清空 NHI_ADMIN 所有物件 |
| `02_tables_A.sql` | 9 張，欄位規格取自 `doc/*.xlsx` |
| `03_tables_B.sql` | 26 張，1010/1020/1030 與共用 Repository 相依 |
| `04_tables_C.sql` | 35 張，其餘模組 |
| `05_sequences.sql` | 2 個序號物件 |
| `06_seed.sql` | 最小種子資料 |
| `run.sh` | 執行器 |

## 欄位是怎麼來的

**A 級（9 張）** — `doc/*.xlsx` 有完整規格（欄位／型態／長度／主鍵／NULL／初始值），直接轉 DDL。
型態對照 `V`→`VARCHAR2`、`N`→`NUMBER`、`D`→`DATE`。

**B/C 級（61 張，1081 欄）** — 從程式碼的 SQL 回推。作法是先移除 C# 註解
（有些表名只出現在「對應 VB: SELECT * FROM IAMI_FUNCTION」這種註解裡，實際程式並不查那張表，
`IAMI_FUNCTION`、`IAMI_REL_ROL_FUN`、`IAMCO_USER_APP_LOG_TEST` 就是這樣被排除的），
再把字串常值依序串起來還原成 SQL，然後依四種來源取欄位：

| 來源 | 說明 | 可靠度 |
|---|---|---|
| `INSERT` | 出現在 INSERT 欄位清單 | 高 |
| `UPDATE` | 出現在 UPDATE SET | 高 |
| `ALIAS` | 以「別名.欄位」形式出現 | 中 |
| `BARE` | 單表語句中的裸欄位 | 低，可能混入字串常值 |

1081 欄中有 **776 欄**來自 INSERT/UPDATE（高信心）。每個欄位的來源都標在 DDL 註解裡。

型別判定優先序：`doc/*.xlsx` 同名欄位的定義 → 命名規則（`_DATE` → DATE、排序/次數/長度 → NUMBER）
→ 預設 `VARCHAR2(255)`。標了 `[型別推測]` 的就是走到最後一層。
整個系統命名一致，所以第一層涵蓋了 353 欄。

## 刻意的取捨

- **B/C 級一律不建 PRIMARY KEY。** 主鍵組合無法從程式碼可靠回推，猜錯會讓 INSERT 直接失敗；
  本機開發缺主鍵不影響功能驗證。A 級的 5 張業務表有規格書，主鍵照建。
- **LOG 表一律不建主鍵。** 規格書上 LOG 表只標副鍵沒標主鍵——因為每次異動都追加一筆快照。
  若照業務鍵建 PK，同一筆資料改第二次就會撞鍵。已驗證：對同一個角色新增再修改，
  `IAMCO_ROLE_LOG` 正確留下 `I` 與 `U` 兩筆。
- **BARE 來源可能多建幾個不存在的欄位**（例如把 `COUNT(*) OVER() AS TOTAL_COUNT` 的別名當成欄位）。
  這些欄位可為空、沒人寫入，不影響執行；寧可多建也不要少建。
- 之後若遇到 `ORA-00904 invalid identifier`，就是某個欄位沒被任何 SQL 提到而漏建，補上即可。

## 中文編碼注意事項

`run.sh` 一定要用 `@檔案` 讓 SQLcl 自己讀檔，**不能把內容 pipe 進 stdin**——
走 stdin 時 SQLcl 會把中文當 Latin-1 處理，資料庫裡會存進二次編碼的亂碼。
驗證方式：

```sql
SELECT OU_NAME, LENGTHB(OU_NAME), LENGTH(OU_NAME) FROM NHI_ADMIN.IAMCO_UNIT;
-- 正確：資訊組 / 9 bytes / 3 chars
-- 錯誤：è³è¨çµ / 18 bytes / 9 chars
```

## 種子資料

依實際查詢寫成，讓 1010／1020／1030 三支畫面點得動：

| 資料表 | 筆數 | 用途 |
|---|---:|---|
| `IAMCO_APP` | 2 | 系統下拉（MED3、IAMNC） |
| `ICMCO_CODE` | 7 | 分區別下拉，`SUB_SYS='IAM'`／`DATA_TYPE='527'` |
| `IAMCO_UNIT` | 4 | 組室別，需 `FSTART='1'` 才查得到 |
| `IAMCO_USER` | 2 | `SA`（`GetLoginContext()` 的預設值）與 `B150441` |
| `IAMCO_FUN` | 4 | 程式功能，最頂層 `PARENT_FUN_ID='ROOT'` |
| `IAMCO_FUN_BTN` | 12 | 每支功能 4 個按鈕 |
| `IAMCO_ROLE` | 3 | 角色，`BRANCH_CODE='0'` 才對得上預設登入分區 |
| `IAMNO_FUNCTION` | 4 | 選單樹 |

## 補充

`IAMNO_RLE_USER_ROLE` 看起來是 `IAMNO_REL_USER_ROLE` 的拼字錯誤
（[IAMNC3001N01Repository.cs:61](../../IAMNC-Backend260820/Med3Core.IAMNC/Repository/IAMNC3001N01Repository.cs#L61)，
同段還有 `SELECT X`）。這裡照原樣建表，讓問題在執行時顯現而不是被掩蓋。

## IAMNC1031 按鈕功能權限（07_seed_1031_button.sql）

1031 用的是 **IAMNO_*** 家族，與 1020/1030 匯入寫入的 **IAMCO_*** 是兩套不同的表：

| 需要的資料 | 表 | 誰會寫 |
|---|---|---|
| 角色下拉 | `IAMNO_ROLE` | **全專案沒有任何程式會寫**（1030 匯入寫的是 IAMCO_ROLE） |
| 功能清單 | `IAMNO_FUNCTION` | 1020 匯入會寫（與 IAMCO_FUN 雙寫） |
| 按鈕定義 | `IAMNO_FUNCTION.CODE_CNAME` / `CODE_ENAME` | **1020 匯入的 INSERT 欄位清單沒有這兩欄** |
| 角色↔功能 | `IAMNO_REL_ROLE_FUN` | 1031 的 `updateByPermissions` |
| 角色↔按鈕 | `IAMNO_REL_FUN_BTN` | 1031 的 `updateByPermissions` |

結論：**匯入路徑無法產生 1031 開發所需的資料**，署內那兩樣是既有資料。
外部環境只能直接補，這支種子檔就是在補這個缺口。

**按鈕定義是分隔字串，不是關聯表**（依據 `IAMNC1031N01Service.cs` 步驟6）：
`CODE_CNAME` 存代號 `Query|Add|Edit`、`CODE_ENAME` 存名稱 `查詢|新增|修改`，
分隔符 `|` 優先否則 `,`，兩邊數量不一致整筆會被略過並記 Warn。
授權狀態則存在 `IAMNO_REL_FUN_BTN`，Service 以 `FunId|BtnId` 比對決定 `IsChecked`。

兩支畫面取按鈕定義的來源不同，種子資料兩邊都給且保持一致：
- S03 查詢：`IAMNO_FUNCTION.CODE_CNAME/CODE_ENAME`
- S01 設定：`LEFT JOIN ICMCO_CODE ON SUB_SYS='IPM' AND DATA_TYPE='990' AND FUN_ID=CODE`

⚠ **兩個 Oracle NULL 陷阱**：SQL 有 `TARGET_USER_MARK <> 'H'` 與 `BUS_CODE = :busCode`，
欄位為 NULL 時條件結果是 NULL，該列會被靜默濾掉、畫面顯示查無資料。
種子資料一律給 `BUS_CODE='IAM'`、`TARGET_USER_MARK='B'`。

按鈕代號沿用專案自己的慣例（`1020_程式對應按鈕匯入.csv` 範例列為 `IAM,IAMNC0101S01,Add,新增,1`），
即 PascalCase 英文動詞配中文名稱。實際署內代號要以正式資料為準。
