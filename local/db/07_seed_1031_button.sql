-- ============================================================
-- IAMNC1031 按鈕功能權限 —— 本機開發用種子資料
--
-- 為什麼要有這支：1031 用的是 IAMNO_* 家族，跟 1020/1030 匯入寫的 IAMCO_* 不同，
-- 而且 1031 需要的兩樣資料「沒有任何匯入程式會產生」（見 local/db/README.md 的說明）：
--   1. IAMNO_ROLE            全專案沒有任何程式碼會寫這張表
--   2. IAMNO_FUNCTION 的 CODE_CNAME / CODE_ENAME
--                            1020 匯入有寫 IAMNO_FUNCTION，但 INSERT 欄位清單裡沒有這兩欄
-- 署內這些是既有資料（推測由 IPM 或資料轉檔載入），外部環境只能直接補。
--
-- 資料形狀的依據（都可在程式碼查證，沒有自行發明）：
--   Repository/IAMNC1031N01Repository.cs
--     GetSelectedFunctionsByPermissions  IAMNO_REL_ROLE_FUN A
--                                        LEFT JOIN IAMNO_FUNCTION B  ON SYSTEM_CODE, FUN_ID
--                                        LEFT JOIN IAMNO_REL_FUN_BTN C ON SYSTEM_CODE, ROLE_ID, FUN_ID
--                                        WHERE A.SYSTEM_CODE=:systemId AND A.ROLE_ID=:roleId
--                                          AND B.BUS_CODE=:busCode
--     GetButtonPermissionsByFunctionIds  SELECT F.CODE_CNAME AS PermissionsId,
--                                               F.CODE_ENAME AS PermissionsName
--                                        FROM IAMNO_FUNCTION F
--                                        WHERE SYSTEM_CODE=:systemCode AND PARENT_FUN_ID<>'ROOT'
--     GetFunctionsByPermissions          LEFT JOIN ICMCO_CODE IC ON IC.SUB_SYS='IPM'
--                                          AND IC.DATA_TYPE='990' AND F.FUN_ID=IC.CODE
--                                        WHERE ... AND F.TARGET_USER_MARK <> 'H'
--     GetFunctionsBusCode                SELECT DISTINCT BUS_CODE FROM IAMNO_FUNCTION
--   Business.EF/Service/IAMNC1031N01Service.cs 步驟6
--     按鈕定義是「分隔字串」：CODE_CNAME 存代號、CODE_ENAME 存名稱，
--     分隔符 '|' 優先、否則 ','，兩邊數量不一致會被記 Warn 並整筆略過。
--
-- ⚠ 兩個 Oracle NULL 陷阱（本機一定要給值，否則畫面查無資料）：
--   TARGET_USER_MARK <> 'H'  →  欄位是 NULL 時整個條件為 NULL，該列被濾掉
--   BUS_CODE = :busCode      →  NULL 永遠不等於任何值
--   種子資料因此一律給 BUS_CODE='IAM'、TARGET_USER_MARK='B'。
--
-- 按鈕代號沿用專案自己的慣例（public/ExcelSample/1020_程式對應按鈕匯入.csv 的
-- 範例列是 "IAM,IAMNC0101S01,Add,新增,1"），即 PascalCase 英文動詞 + 中文名稱。
-- 實際署內用哪些代號要以正式資料為準，這裡是測試值。
-- ============================================================

-- ---------- 1) 補齊既有功能的欄位，並補上按鈕定義 ----------
-- 06_seed.sql 已從 IAMCO_FUN 建了 4 筆 IAMNO_FUNCTION，但沒有 BUS_CODE 等欄位
UPDATE NHI_ADMIN.IAMNO_FUNCTION
   SET BUS_CODE            = 'IAM',
       TARGET_USER_MARK    = 'B',
       SENSITIVE_FUN_FLAG  = 'N',
       FUN_VISIBLE         = 'Y'
 WHERE SYSTEM_CODE = 'MED3';

-- 按鈕定義：CODE_CNAME=代號清單、CODE_ENAME=名稱清單，兩邊筆數必須一致
UPDATE NHI_ADMIN.IAMNO_FUNCTION
   SET CODE_CNAME = 'Query|Add|Edit|Delete',
       CODE_ENAME = '查詢|新增|修改|刪除'
 WHERE SYSTEM_CODE = 'MED3' AND FUN_ID = 'IAMNC1010S01';

UPDATE NHI_ADMIN.IAMNO_FUNCTION
   SET CODE_CNAME = 'Query|Add|Edit|Delete|Import',
       CODE_ENAME = '查詢|新增|修改|刪除|匯入'
 WHERE SYSTEM_CODE = 'MED3' AND FUN_ID = 'IAMNC1020S01';

UPDATE NHI_ADMIN.IAMNO_FUNCTION
   SET CODE_CNAME = 'Query|Add|Edit|Delete|Import|Export',
       CODE_ENAME = '查詢|新增|修改|刪除|匯入|匯出'
 WHERE SYSTEM_CODE = 'MED3' AND FUN_ID = 'IAMNC1030S01';

-- ---------- 2) 再加幾支功能，讓清單有足夠列數可測分頁與捲動 ----------
INSERT INTO NHI_ADMIN.IAMNO_FUNCTION
      (SYSTEM_CODE, BUS_CODE, FUN_ID, FUN_NAME, FUN_DESC, PARENT_FUN_ID,
       FUN_VISIBLE, TARGET_USER_MARK, SENSITIVE_FUN_FLAG, SORT_ORDER,
       CODE_CNAME, CODE_ENAME,
       CREATE_DATE, CREATE_USER_ID, TXT_DATE, TXT_USER_ID)
SELECT 'MED3', 'IAM', fid, fnm, fnm, 'IAMNC0000000',
       'Y', 'B', sens, so, cc, ce,
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1031S01' fid, '角色功能權限設定' fnm, 'N' sens, 5 so,
         'Query|Add|Edit|Delete'          cc, '查詢|新增|修改|刪除'      ce FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     '組織單位維護',       'N',     6,
         'Query|Add|Edit|Delete',              '查詢|新增|修改|刪除'          FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     '使用者資料維護',     'Y',     7,
         'Query|Add|Edit|Delete|ResetPwd',     '查詢|新增|修改|刪除|密碼重設'  FROM dual UNION ALL
  SELECT 'IAMNC2010S01',     '權限申請作業',       'N',     8,
         'Query|Add|Edit',                     '查詢|新增|修改'               FROM dual
);

-- ---------- 3) ICMCO_CODE：S01 設定畫面走這條 JOIN 取按鈕定義 ----------
-- GetFunctionsByPermissions 是 LEFT JOIN ICMCO_CODE IC
--   ON IC.SUB_SYS='IPM' AND IC.DATA_TYPE='990' AND F.FUN_ID = IC.CODE
-- 內容與 IAMNO_FUNCTION 的 CODE_CNAME/CODE_ENAME 保持一致，兩支畫面才不會兜不起來
INSERT INTO NHI_ADMIN.ICMCO_CODE
      (SUB_SYS, DATA_TYPE, CODE, CODE_CNAME, CODE_ENAME,
       VALID_S_DATE, VALID_E_DATE, BRANCH_CODE, TXT_STATUS, EXE_TIME, TXT_USR_ID)
SELECT 'IPM', '990', F.FUN_ID, F.CODE_CNAME, F.CODE_ENAME,
       TO_DATE('20200101','YYYYMMDD'), TO_DATE('29991231','YYYYMMDD'),
       '0', '1', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMNO_FUNCTION F
WHERE F.SYSTEM_CODE = 'MED3'
  AND F.CODE_CNAME IS NOT NULL;

-- ---------- 4) 角色（1031 的角色下拉來源）----------
-- IAMCommonRepository.GetRoles：SELECT ROLE_ID, ROLE_NAME, ROLE_KIND, ROLE_DESC,
--   MGR_OU_ID, MGR_BRANCH_CODE, CREATE_USER_ID FROM IAMNO_ROLE WHERE SYSTEM_CODE=:systemId
--
-- 這裡有兩個不同的欄位，畫面上是兩層篩選，不要混淆：
--   ROLE_TYPE  角色類別  1=系統預設角色、2=自訂角色（規格書 doc/IAMCO_ROLE.xlsx
--                        寫的是「1-系統預設角色、2-自訂單位角色」）
--                        GetDefaultRoles 就是用 WHERE ROLE_TYPE = '1' 篩出預設角色
--   ROLE_KIND  角色種類  只存在於 IAMNO_ROLE，新的 IAMCO_ROLE 規格書沒有這一欄
--
-- ⚠ ROLE_KIND 要放「可讀的分類名稱」，不能放代碼。
--   前端 handleRoleKindListData 是 ['全部類別', ...roleKindList] 直接把值當顯示文字用，
--   沒有代碼轉名稱的機制，塞 '1' 進去下拉就會顯示一個「1」。
INSERT INTO NHI_ADMIN.IAMNO_ROLE
      (SYSTEM_CODE, ROLE_ID, ROLE_NAME, ROLE_KIND, ROLE_TYPE, ROLE_DESC,
       MGR_OU_ID, MGR_BRANCH_CODE, SENSITIVE_ROLE_MARK, AUTH_MARK, APPLY_MARK,
       CREATE_DATE, CREATE_USER_ID, TXT_DATE, TXT_USER_ID)
SELECT 'MED3', rid, rnm, kind, rtype, rnm,
       'BS00D', '0', 'N', 'Y', 'Y',
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  --      角色代號          角色名稱        角色種類(ROLE_KIND)  角色類別(ROLE_TYPE)
  SELECT 'IAM_ADMIN' rid, '權限管理員' rnm, '系統管理類' kind, '1' rtype FROM dual UNION ALL
  SELECT 'IAM_USER',      '一般使用者',     '業務作業類',      '2'       FROM dual UNION ALL
  SELECT 'IAM_QUERY',     '查詢人員',       '查詢統計類',      '2'       FROM dual UNION ALL
  SELECT 'IAM_AUDIT',     '稽核人員',       '查詢統計類',      '2'       FROM dual UNION ALL
  SELECT 'IAM_OPERATOR',  '作業人員',       '業務作業類',      '2'       FROM dual
);

-- ---------- 5) 角色已授權功能（使用情境：已用匯入方式新增完成）----------
-- IAMNO_REL_ROLE_FUN 由 1031 的 updateByPermissions 寫入，
-- 欄位比照 Repository 的 INSERT：SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE
INSERT INTO NHI_ADMIN.IAMNO_REL_ROLE_FUN (SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE)
SELECT 'MED3', 'IAM_ADMIN', F.FUN_ID, 'SA', SYSDATE
FROM NHI_ADMIN.IAMNO_FUNCTION F
WHERE F.SYSTEM_CODE = 'MED3' AND F.PARENT_FUN_ID <> 'ROOT';

-- 查詢人員只授權其中兩支，讓兩個角色的結果有差異可比對
INSERT INTO NHI_ADMIN.IAMNO_REL_ROLE_FUN (SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE)
SELECT 'MED3', 'IAM_QUERY', F.FUN_ID, 'SA', SYSDATE
FROM NHI_ADMIN.IAMNO_FUNCTION F
WHERE F.SYSTEM_CODE = 'MED3' AND F.FUN_ID IN ('IAMNC1020S01', 'IAMNC1030S01');

-- ---------- 6) 已勾選的按鈕權限（刻意只給部分，畫面才看得出勾/未勾差異）----------
-- IAMNO_REL_FUN_BTN 由 updateByPermissions 寫入：
--   ( SYSTEM_CODE, ROLE_ID, FUN_ID, BTN_ID, TXT_USER_ID, TXT_DATE )
-- Service 用 "FunId|BtnId" 比對 HashSet 決定 IsChecked
INSERT INTO NHI_ADMIN.IAMNO_REL_FUN_BTN (SYSTEM_CODE, ROLE_ID, FUN_ID, BTN_ID, TXT_USER_ID, TXT_DATE)
SELECT 'MED3', 'IAM_ADMIN', fid, bid, 'SA', SYSDATE
FROM (
  SELECT 'IAMNC1020S01' fid, 'Query'  bid FROM dual UNION ALL
  SELECT 'IAMNC1020S01',     'Add'        FROM dual UNION ALL
  SELECT 'IAMNC1020S01',     'Edit'       FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Query'      FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Add'        FROM dual UNION ALL
  SELECT 'IAMNC1010S01',     'Query'      FROM dual
);

-- 查詢人員只有查詢權
INSERT INTO NHI_ADMIN.IAMNO_REL_FUN_BTN (SYSTEM_CODE, ROLE_ID, FUN_ID, BTN_ID, TXT_USER_ID, TXT_DATE)
SELECT 'MED3', 'IAM_QUERY', fid, 'Query', 'SA', SYSDATE
FROM (SELECT 'IAMNC1020S01' fid FROM dual UNION ALL SELECT 'IAMNC1030S01' FROM dual);

COMMIT;

-- ---------- 檢查 ----------
SELECT 'IAMNO_ROLE'          AS "資料表", COUNT(*) AS "筆數" FROM NHI_ADMIN.IAMNO_ROLE
UNION ALL SELECT 'IAMNO_FUNCTION',        COUNT(*) FROM NHI_ADMIN.IAMNO_FUNCTION
UNION ALL SELECT 'IAMNO_FUNCTION(有按鈕定義)', COUNT(*) FROM NHI_ADMIN.IAMNO_FUNCTION WHERE CODE_CNAME IS NOT NULL
UNION ALL SELECT 'ICMCO_CODE(IPM/990)',   COUNT(*) FROM NHI_ADMIN.ICMCO_CODE WHERE SUB_SYS='IPM' AND DATA_TYPE='990'
UNION ALL SELECT 'IAMNO_REL_ROLE_FUN',    COUNT(*) FROM NHI_ADMIN.IAMNO_REL_ROLE_FUN
UNION ALL SELECT 'IAMNO_REL_FUN_BTN',     COUNT(*) FROM NHI_ADMIN.IAMNO_REL_FUN_BTN;
