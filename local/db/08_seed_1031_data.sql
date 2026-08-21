-- ============================================================
-- IAMNC1031 資料功能權限 —— 本機開發用種子資料
--
-- 機制（依 doc/IAMCO_FUN.xlsx 規格書，逐項可查證）：
--   IAMCO_FUN.MGR_DATA = 'Y'   標記這支功能「要控管資料」
--                              規格書舉例：ICMNC0130(代碼資料作業)、
--                                          ICMNC0601(檔案下載範本定義作業)
--   IAMCO_FUN.DATA_SOURCE      可選資料的來源說明
--                              規格書範例：
--                                select SUB_SYS, DATA_TYPE, DATA_TYPE_NAME from ICMCO_CODETYPE
--                              並註明 ICMNC0130=ICMCO_CODETYPE、ICMNC0601=ICMCO_DLTEMPLATE_DEF
--   IAMCO_FUN.RENAME_SYS       SUB_SYS 在畫面上的顯示名稱（預設「系統別」）
--   IAMCO_FUN.RENAME_DATA      DATA_TYPE 在畫面上的顯示名稱（預設「資料類別」）
--   IAMCO_ROLE_FUN_DATA        該角色在該功能下可操作哪些 (SUB_SYS, DATA_TYPE)
--
-- ⚠ 本機與署內的差異，詳見 local/回推署內注意事項.md
--   1. ICMCO_CODETYPE 屬 ICM 子系統，不在本專案 70 張表內，
--      本檔在本機建一張同名同結構的替身，讓後端查詢與署內完全一致。
--   2. IAMCO_FUN.MGR_DATA 目前被 IAMNC1020N01Service.cs:341 寫死為 'N'
--      （註解：畫面不顯示，一律存 N（SA 2026-08-18 指示）），
--      所以沒有任何功能會被標記為要控管。本檔直接以 UPDATE 設為 'Y' 供開發測試，
--      不動 1020 的程式碼。
-- ============================================================

-- ---------- 0) 可重複執行 ----------
DELETE FROM NHI_ADMIN.IAMCO_ROLE_FUN_DATA WHERE AP_ID = 'MED3';
DELETE FROM NHI_ADMIN.IAMCO_FUN WHERE AP_ID = 'MED3' AND FUN_ID IN ('ICMNC0130S01','ICMNC0601S01');

-- ---------- 1) 本機替身：ICMCO_CODETYPE ----------
-- 欄位取自 doc/IAMCO_FUN.xlsx 的 DATA_SOURCE 範例
--   select SUB_SYS, DATA_TYPE, DATA_TYPE_NAME from ICMCO_CODETYPE
-- 署內這張表已存在（屬 ICM 子系統），本機才需要自己建。
DECLARE
  n NUMBER;
BEGIN
  SELECT COUNT(*) INTO n FROM user_tables WHERE table_name = 'ICMCO_CODETYPE';
  IF n = 0 THEN
    EXECUTE IMMEDIATE '
      CREATE TABLE NHI_ADMIN.ICMCO_CODETYPE (
        SUB_SYS        VARCHAR2(4)  NOT NULL,
        DATA_TYPE      VARCHAR2(4)  NOT NULL,
        DATA_TYPE_NAME VARCHAR2(100),
        CONSTRAINT PK_ICMCO_CODETYPE PRIMARY KEY (SUB_SYS, DATA_TYPE)
      )';
  END IF;
END;
/

DELETE FROM NHI_ADMIN.ICMCO_CODETYPE;

INSERT INTO NHI_ADMIN.ICMCO_CODETYPE (SUB_SYS, DATA_TYPE, DATA_TYPE_NAME)
SELECT s, d, n FROM (
  SELECT 'IAM' s, '527' d, '分區別'       n FROM dual UNION ALL
  SELECT 'IAM',    '003',   '遠端呼叫註記'    FROM dual UNION ALL
  SELECT 'IAM',    '005',   '使用對象註記'    FROM dual UNION ALL
  SELECT 'ICM',    '101',   '醫令類別'       FROM dual UNION ALL
  SELECT 'ICM',    '102',   '給付類別'       FROM dual UNION ALL
  SELECT 'ICM',    '103',   '案件分類'       FROM dual UNION ALL
  SELECT 'HMA',    '201',   '醫事機構類別'    FROM dual UNION ALL
  SELECT 'HMA',    '202',   '特約類別'       FROM dual
);

-- ---------- 2) 新增兩支「要控管資料」的功能 ----------
-- 就是規格書點名的那兩支
INSERT INTO NHI_ADMIN.IAMCO_FUN
      (AP_ID, FUN_ID, FUN_NAME, FUN_PATH, PARENT_FUN_ID, FUN_DESC, OU_ID,
       SUB_SYS, USED_BY, IS_VISIBLE, IS_SINGLE_AUTH, SORT_ORDER, AUDIT_TYPE,
       MGR_DATA, RENAME_SYS, RENAME_DATA, DATA_SOURCE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, fnm, '/iamnc0000/' || LOWER(fid), 'IAMNC0000000', fnm, 'BS00D',
       'IAM', 'B', 'Y', 'N', so, '2',
       'Y', rsys, rdata, dsrc,
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'ICMNC0130S01' fid, '代碼資料作業' fnm, 9 so,
         '系統別' rsys, '資料類別' rdata,
         'select SUB_SYS, DATA_TYPE, DATA_TYPE_NAME from ICMCO_CODETYPE' dsrc FROM dual UNION ALL
  -- ICMNC0601 的來源 ICMCO_DLTEMPLATE_DEF 規格書沒有給欄位定義，
  -- 後端白名單目前只支援 ICMCO_CODETYPE，這支會回空清單並記 Warn（預期行為）
  SELECT 'ICMNC0601S01',     '檔案下載範本定義作業', 10,
         '系統別',          '範本類別',
         'select SUB_SYS, DATA_TYPE, TEMPLATE_NAME from ICMCO_DLTEMPLATE_DEF'  FROM dual
);

-- 這兩支功能也要有按鈕定義，才能同時測按鈕頁簽
INSERT INTO NHI_ADMIN.IAMCO_FUN_BTN
      (AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, bid, bnm, so, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'ICMNC0130S01' fid, 'Query' bid, '查詢' bnm, 1 so FROM dual UNION ALL
  SELECT 'ICMNC0130S01',     'Add',       '新增',     2    FROM dual UNION ALL
  SELECT 'ICMNC0130S01',     'Edit',      '修改',     3    FROM dual UNION ALL
  SELECT 'ICMNC0601S01',     'Query',     '查詢',     1    FROM dual UNION ALL
  SELECT 'ICMNC0601S01',     'Edit',      '修改',     2    FROM dual
);

-- ---------- 3) 把這兩支功能授權給角色 ----------
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_ADMIN', fid, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (SELECT 'ICMNC0130S01' fid FROM dual UNION ALL SELECT 'ICMNC0601S01' FROM dual);

INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', 'BS00D', 'DEPT_ADMIN', 'ICMNC0130S01', SYSDATE, 'SA', SYSDATE, 'SA' FROM dual;

-- ---------- 4) 既有的資料權限（IAMCO_ROLE_FUN_DATA）----------
-- IAM_ADMIN 在代碼資料作業下，可維護 IAM 的三種資料類別
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN_DATA
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_ADMIN', 'ICMNC0130S01', s, d,
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAM' s, '527' d FROM dual UNION ALL
  SELECT 'IAM',    '003'   FROM dual UNION ALL
  SELECT 'ICM',    '101'   FROM dual
);

-- 資訊組的 DEPT_ADMIN 只能維護一種，用來驗證四段角色鍵有正確區隔
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN_DATA
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', 'BS00D', 'DEPT_ADMIN', 'ICMNC0130S01', 'HMA', '201',
       SYSDATE, 'SA', SYSDATE, 'SA' FROM dual;

COMMIT;

-- ---------- 檢查 ----------
SELECT 'ICMCO_CODETYPE(替身)'  AS "資料表", COUNT(*) AS "筆數" FROM NHI_ADMIN.ICMCO_CODETYPE
UNION ALL SELECT 'IAMCO_FUN(MGR_DATA=Y)', COUNT(*) FROM NHI_ADMIN.IAMCO_FUN WHERE AP_ID='MED3' AND MGR_DATA='Y'
UNION ALL SELECT 'IAMCO_ROLE_FUN_DATA',   COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE_FUN_DATA;
