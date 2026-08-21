-- ============================================================
-- 本機開發用最小種子資料
--
-- 依據實際查詢寫成，讓 IAMNC1010 / 1020 / 1030 三支畫面點得動：
--   IAMCO_APP    → IAMCommonRepository.GetSystemList()  系統下拉選單
--   ICMCO_CODE   → PxxtCodeRepository (SUB_SYS='IAM', DATA_TYPE='527')  分區別下拉
--   IAMCO_UNIT   → GetOrganizationList()  WHERE BRANCH_CODE=:b AND FSTART='1'
--   IAMCO_USER   → 登入者（BaseApiController.GetLoginContext 預設 loginUserId=SA）
--   IAMCO_FUN    → IAMNC1020 程式功能維護的資料來源
--   IAMCO_ROLE   → IAMNC1030 角色維護的資料來源
--   IAMNO_FUNCTION → MenuRepository 選單樹
-- ============================================================

-- ---------- 應用系統 ----------
INSERT INTO NHI_ADMIN.IAMCO_APP (AP_ID, AP_NAME, AP_VER, AP_PATH, AP_DESC,
       VALID_S_DATE, VALID_E_DATE, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
VALUES ('MED3', '醫療費用申報系統', '1.0', '/med3', '本機開發測試用',
       TO_DATE('20200101','YYYYMMDD'), TO_DATE('29991231','YYYYMMDD'), SYSDATE, 'SA', SYSDATE, 'SA');

INSERT INTO NHI_ADMIN.IAMCO_APP (AP_ID, AP_NAME, AP_VER, AP_PATH, AP_DESC,
       VALID_S_DATE, VALID_E_DATE, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
VALUES ('IAMNC', '醫療權限管理子系統', '1.0', '/iamnc0000', '本機開發測試用',
       TO_DATE('20200101','YYYYMMDD'), TO_DATE('29991231','YYYYMMDD'), SYSDATE, 'SA', SYSDATE, 'SA');

-- ---------- 分區別代碼 (SUB_SYS='IAM', DATA_TYPE='527') ----------
-- 對應 IAMCO_FUN 規格書的 MGR_OU_ID0~6：署本部 + 六個業務組
INSERT INTO NHI_ADMIN.ICMCO_CODE (SUB_SYS, DATA_TYPE, CODE, CODE_CNAME, CODE_ENAME,
       VALID_S_DATE, VALID_E_DATE, BRANCH_CODE, TXT_STATUS, EXE_TIME, TXT_USR_ID)
SELECT 'IAM', '527', c, n, n, TO_DATE('20200101','YYYYMMDD'), TO_DATE('29991231','YYYYMMDD'),
       c, '1', SYSDATE, 'SA'
FROM (
  SELECT '0' c, '署本部'     n FROM dual UNION ALL
  SELECT '1',   '臺北業務組'    FROM dual UNION ALL
  SELECT '2',   '北區業務組'    FROM dual UNION ALL
  SELECT '3',   '中區業務組'    FROM dual UNION ALL
  SELECT '4',   '南區業務組'    FROM dual UNION ALL
  SELECT '5',   '高屏業務組'    FROM dual UNION ALL
  SELECT '6',   '東區業務組'    FROM dual
);

-- ---------- 組室別 ----------
INSERT INTO NHI_ADMIN.IAMCO_UNIT (OU_ID, OU_NAME, BRANCH_CODE, FSTART, SORT_ORDER,
       OU_KIND, MGR_USER_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT ou, nm, '0', '1', so, '1', 'SA', SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'BS00D' ou, '資訊組'   nm, 1 so FROM dual UNION ALL
  SELECT 'BH00D',    '企劃組',      2    FROM dual UNION ALL
  SELECT 'BSL0D',    '醫務管理組',  3    FROM dual UNION ALL
  SELECT 'BSA0D',    '承保組',      4    FROM dual
);

-- ---------- 使用者 ----------
-- SA 是 GetLoginContext() 找不到 loginUserId 時的預設值，一定要有
-- B150441 來自 env/.env.dev 的 VITE_TEST_USER_ID
INSERT INTO NHI_ADMIN.IAMCO_USER (USER_ID, USER_NAME, BRANCH_CODE, OU_ID, USER_KIND,
       USER_EMAIL, APPRO_LEVEL, MGR_ID, ID_ENABLE, VALID_S_DATE, VALID_E_DATE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT uid_, nm, '0', 'BS00D', '1', uid_ || '@test.nhi.gov.tw', '1', 'SA', 'Y',
       TO_DATE('20200101','YYYYMMDD'), TO_DATE('29991231','YYYYMMDD'),
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'SA'      uid_, '系統管理員' nm FROM dual UNION ALL
  SELECT 'B150441',      '測試使用者'    FROM dual
);

-- ---------- 程式功能（IAMNC1020 用）----------
-- PARENT_FUN_ID 最頂層固定為 'ROOT'（見 IAMCO_FUN.xlsx 規格說明）
INSERT INTO NHI_ADMIN.IAMCO_FUN (AP_ID, FUN_ID, FUN_NAME, FUN_PATH, PARENT_FUN_ID,
       FUN_DESC, OU_ID, IS_VISIBLE, IS_SINGLE_AUTH, SORT_ORDER, AUDIT_TYPE, SUB_SYS,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, fnm, fpath, par, fnm, 'BS00D', 'Y', 'N', so, '2', 'IAM',
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC0000000' fid, '權限管理'         fnm, '/iamnc0000'             fpath, 'ROOT'         par, 1 so FROM dual UNION ALL
  SELECT 'IAMNC1010S01',     '應用系統資料維護',     '/iamnc0000/iamnc1010s01',     'IAMNC0000000',     2    FROM dual UNION ALL
  SELECT 'IAMNC1020S01',     '程式功能資料維護',     '/iamnc0000/iamnc1020s01',     'IAMNC0000000',     3    FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     '角色資料維護',         '/iamnc0000/iamnc1030s01',     'IAMNC0000000',     4    FROM dual
);

-- ---------- 程式功能按鍵 ----------
INSERT INTO NHI_ADMIN.IAMCO_FUN_BTN (AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', f.FUN_ID, b.bid, b.bnm, b.so, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN f
CROSS JOIN (
  -- 按鈕代號沿用專案慣例：public/ExcelSample/1020_程式對應按鈕匯入.csv
  -- 的範例列是 "IAM,IAMNC0101S01,Add,新增,1"，即 PascalCase 英文動詞
  SELECT 'Query'  bid, '查詢' bnm, 1 so FROM dual UNION ALL
  SELECT 'Add',        '新增',     2    FROM dual UNION ALL
  SELECT 'Edit',       '修改',     3    FROM dual UNION ALL
  SELECT 'Delete',     '刪除',     4    FROM dual
) b
WHERE f.FUN_ID <> 'IAMNC0000000';

-- ---------- 角色（IAMNC1030 用）----------
-- 主鍵為 (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID)
-- BRANCH_CODE 必填，且 QueryRoles 會用 a.BRANCH_CODE = :branchCode 過濾，
-- 這裡給 '0'（GetLoginContext() 的預設 branchCode），畫面才查得到資料
INSERT INTO NHI_ADMIN.IAMCO_ROLE (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, ROLE_NAME, ROLE_DESC,
       BRANCH_CODE, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', rid, rnm, rnm, '0', SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAM_ADMIN' rid, '權限管理員' rnm FROM dual UNION ALL
  SELECT 'IAM_USER',      '一般使用者'    FROM dual UNION ALL
  SELECT 'IAM_QUERY',     '查詢人員'      FROM dual
);

-- ---------- 角色對應功能 ----------
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_ADMIN', f.FUN_ID, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN f;

-- ---------- 使用者對應角色 ----------
INSERT INTO NHI_ADMIN.IAMCO_USER_ROLE (AP_ID, USER_ID, ROLE_ID, OU_ID, BRANCH_CODE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', 'SA', 'IAM_ADMIN', 'BS00D', '0', SYSDATE, 'SA', SYSDATE, 'SA' FROM dual;

-- ---------- 選單樹（MenuRepository 用 IAMNO_FUNCTION）----------
INSERT INTO NHI_ADMIN.IAMNO_FUNCTION (SYSTEM_CODE, FUN_ID, FUN_NAME, PARENT_FUN_ID,
       PRG_PATH, SORT_ORDER, FUN_VISIBLE, FUN_TYPE, BRANCH_CODE, OU_ID,
       CREATE_DATE, CREATE_USER_ID, TXT_DATE, TXT_USER_ID)
SELECT 'MED3', f.FUN_ID, f.FUN_NAME, f.PARENT_FUN_ID, f.FUN_PATH, f.SORT_ORDER,
       'Y', '1', '0', 'BS00D', SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN f;

-- ---------- 使用者對應功能 ----------
INSERT INTO NHI_ADMIN.IAMNO_REL_USER_FUN (USER_ID, FUN_ID)
SELECT 'SA', f.FUN_ID FROM NHI_ADMIN.IAMCO_FUN f;

COMMIT;

-- ---------- 檢查 ----------
SELECT 'IAMCO_APP'    AS "資料表", COUNT(*) AS "筆數" FROM NHI_ADMIN.IAMCO_APP
UNION ALL SELECT 'ICMCO_CODE',        COUNT(*) FROM NHI_ADMIN.ICMCO_CODE
UNION ALL SELECT 'IAMCO_UNIT',        COUNT(*) FROM NHI_ADMIN.IAMCO_UNIT
UNION ALL SELECT 'IAMCO_USER',        COUNT(*) FROM NHI_ADMIN.IAMCO_USER
UNION ALL SELECT 'IAMCO_FUN',         COUNT(*) FROM NHI_ADMIN.IAMCO_FUN
UNION ALL SELECT 'IAMCO_FUN_BTN',     COUNT(*) FROM NHI_ADMIN.IAMCO_FUN_BTN
UNION ALL SELECT 'IAMCO_ROLE',        COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE
UNION ALL SELECT 'IAMCO_ROLE_FUN',    COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE_FUN
UNION ALL SELECT 'IAMCO_USER_ROLE',   COUNT(*) FROM NHI_ADMIN.IAMCO_USER_ROLE
UNION ALL SELECT 'IAMNO_FUNCTION',    COUNT(*) FROM NHI_ADMIN.IAMNO_FUNCTION
UNION ALL SELECT 'IAMNO_REL_USER_FUN',COUNT(*) FROM NHI_ADMIN.IAMNO_REL_USER_FUN;
