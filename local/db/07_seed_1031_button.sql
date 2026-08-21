-- ============================================================
-- IAMNC1031 按鈕功能權限 —— 本機開發用種子資料（IAMCO_* 模型）
--
-- 1031 已改為使用與 IAMNC1030S01 相同的資料模型，三張權限表的主鍵前四欄
-- 就是 IAMCO_ROLE 的主鍵，這就是兩支畫面的對應關係：
--
--   IAMCO_ROLE           PK: AP_ID + ROLE_TYPE + OU_ID + ROLE_ID          ← 1030S01 維護
--   IAMCO_ROLE_FUN       PK: 上述四欄 + FUN_ID                            角色功能權限資料檔
--   IAMCO_ROLE_FUN_BTN   PK: 上述五欄 + BTN_ID                            角色功能按鍵資料檔
--   IAMCO_ROLE_FUN_DATA  PK: 上述五欄 + SUB_SYS + DATA_TYPE               角色功能資料權限檔（本次未做）
--
-- 相關規格書：doc/IAMCO_ROLE.xlsx、doc/IAMCO_ROLE_FUN.xlsx、
--             doc/IAMCO_ROLE_FUN_BTN.xlsx（欄位定義的依據）
--
-- 按鈕定義取自 IAMCO_FUN_BTN，那是 1020「程式對應按鈕匯入」維護的正規關聯表
-- （範例檔 public/ExcelSample/1020_程式對應按鈕匯入.csv，
--   欄位為 *應用系統代號,*程式功能代號,*功能按鍵代號,*功能按鍵名稱,*排序）。
-- 這正是「角色與程式功能已用匯入方式新增」的使用情境。
--
-- ⚠ Oracle NULL 陷阱：SQL 有 NVL(F.USED_BY,' ') <> 'H' 與 F.SUB_SYS = :busCode，
--   USED_BY 已用 NVL 包住，但 SUB_SYS 為 NULL 時永遠不等於任何值、該列會被靜默濾掉，
--   所以種子資料一律給 SUB_SYS='IAM'。
-- ============================================================

-- ---------- 0) 先清掉本檔自己建的資料，讓腳本可以重複執行 ----------
-- 只刪本檔負責的鍵，不動 06_seed.sql 建立的基礎資料
DELETE FROM NHI_ADMIN.IAMCO_ROLE_FUN_BTN WHERE AP_ID = 'MED3';
DELETE FROM NHI_ADMIN.IAMCO_ROLE_FUN     WHERE AP_ID = 'MED3';
DELETE FROM NHI_ADMIN.IAMCO_ROLE         WHERE AP_ID = 'MED3' AND ROLE_TYPE = '2';
DELETE FROM NHI_ADMIN.IAMCO_FUN_BTN      WHERE AP_ID = 'MED3'
   AND ( FUN_ID IN ('IAMNC1031S01','IAMNC1040S01','IAMNC1050S01','IAMNC2010S01')
      OR (FUN_ID IN ('IAMNC1020S01','IAMNC1030S01') AND BTN_ID IN ('Import','Export')) );
DELETE FROM NHI_ADMIN.IAMCO_FUN          WHERE AP_ID = 'MED3'
   AND FUN_ID IN ('IAMNC1031S01','IAMNC1040S01','IAMNC1050S01','IAMNC2010S01');

-- ---------- 1) 程式功能：補齊子系統代號與使用對象註記 ----------
-- 06_seed.sql 已建了 4 筆 IAMCO_FUN，這裡補上 1031 查詢會用到的欄位
UPDATE NHI_ADMIN.IAMCO_FUN
   SET SUB_SYS  = 'IAM',
       USED_BY  = 'B',      -- 空值=全署、H=署本部、B=分區業務組（doc/IAMCO_FUN.xlsx）
       IS_VISIBLE = 'Y'
 WHERE AP_ID = 'MED3';

-- 再加幾支功能，讓清單有足夠列數可測分頁與捲動
INSERT INTO NHI_ADMIN.IAMCO_FUN
      (AP_ID, FUN_ID, FUN_NAME, FUN_PATH, PARENT_FUN_ID, FUN_DESC, OU_ID,
       SUB_SYS, USED_BY, IS_VISIBLE, IS_SINGLE_AUTH, SORT_ORDER, AUDIT_TYPE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, fnm, '/iamnc0000/' || LOWER(fid), 'IAMNC0000000', fnm, 'BS00D',
       'IAM', 'B', 'Y', 'N', so, '2',
       SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1031S01' fid, '角色功能權限設定' fnm, 5 so FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     '組織單位維護',       6    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     '使用者資料維護',     7    FROM dual UNION ALL
  SELECT 'IAMNC2010S01',     '權限申請作業',       8    FROM dual
);

-- ---------- 2) 按鈕定義（IAMCO_FUN_BTN，1020 匯入維護的表）----------
-- 06_seed.sql 已為原本 3 支功能各建 4 顆按鈕，這裡補新增功能的按鈕，
-- 並給部分功能較多按鈕，讓畫面看得出每支功能按鈕數不同
INSERT INTO NHI_ADMIN.IAMCO_FUN_BTN
      (AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, bid, bnm, so, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1031S01' fid, 'Query'  bid, '查詢'   bnm, 1 so FROM dual UNION ALL
  SELECT 'IAMNC1031S01',     'Add',        '新增',      2    FROM dual UNION ALL
  SELECT 'IAMNC1031S01',     'Edit',       '修改',      3    FROM dual UNION ALL
  SELECT 'IAMNC1031S01',     'Delete',     '刪除',      4    FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     'Query',      '查詢',      1    FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     'Add',        '新增',      2    FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     'Edit',       '修改',      3    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'Query',      '查詢',      1    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'Add',        '新增',      2    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'Edit',       '修改',      3    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'Delete',     '刪除',      4    FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'ResetPwd',   '密碼重設',   5    FROM dual UNION ALL
  SELECT 'IAMNC2010S01',     'Query',      '查詢',      1    FROM dual UNION ALL
  SELECT 'IAMNC2010S01',     'Add',        '新增',      2    FROM dual
);

-- 1020/1030 這兩支再各補一顆匯入/匯出，讓按鈕數有差異
INSERT INTO NHI_ADMIN.IAMCO_FUN_BTN
      (AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', fid, bid, bnm, so, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1020S01' fid, 'Import' bid, '匯入' bnm, 5 so FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Import',     '匯入',     5    FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Export',     '匯出',     6    FROM dual
);

-- ---------- 3) 角色（IAMCO_ROLE，1030S01 維護的同一張表）----------
-- 06_seed.sql 已建 3 筆 ROLE_TYPE='1' 的角色，這裡補 ROLE_TYPE='2' 的單位自訂角色，
-- 才能驗證「同一個 ROLE_ID 在不同 OU_ID 下是不同角色」——這正是舊 IAMNO_* 模型
-- 只用 (SYSTEM_CODE, ROLE_ID) 兩段鍵無法表達、因而必須遷移的原因。
INSERT INTO NHI_ADMIN.IAMCO_ROLE
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, ROLE_NAME, ROLE_DESC, BRANCH_CODE,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', ou, rid, rnm, rnm, '0', SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  --      組織單位   角色代號         角色名稱
  SELECT 'BS00D' ou, 'DEPT_ADMIN' rid, '資訊組-單位管理員' rnm FROM dual UNION ALL
  SELECT 'BS00D',    'DEPT_USER',      '資訊組-單位人員'       FROM dual UNION ALL
  SELECT 'BH00D',    'DEPT_ADMIN',     '企劃組-單位管理員'     FROM dual UNION ALL
  SELECT 'BH00D',    'DEPT_USER',      '企劃組-單位人員'       FROM dual
);

-- ---------- 4) 角色已授權功能（IAMCO_ROLE_FUN）----------
-- 使用情境：角色與程式功能已用匯入方式新增完成，接著才是設定按鈕權限
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_ADMIN', F.FUN_ID, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN F
WHERE F.AP_ID = 'MED3' AND F.PARENT_FUN_ID <> 'ROOT';

-- 查詢人員只授權兩支
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_QUERY', F.FUN_ID, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN F
WHERE F.AP_ID = 'MED3' AND F.FUN_ID IN ('IAMNC1020S01', 'IAMNC1030S01');

-- 兩個單位自訂角色：同 ROLE_ID、不同 OU_ID，授權不同功能
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', 'BS00D', 'DEPT_ADMIN', F.FUN_ID, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN F
WHERE F.AP_ID = 'MED3' AND F.FUN_ID IN ('IAMNC1040S01', 'IAMNC1050S01', 'IAMNC2010S01');

INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', 'BH00D', 'DEPT_ADMIN', F.FUN_ID, SYSDATE, 'SA', SYSDATE, 'SA'
FROM NHI_ADMIN.IAMCO_FUN F
WHERE F.AP_ID = 'MED3' AND F.FUN_ID IN ('IAMNC1010S01', 'IAMNC1020S01');

-- ---------- 5) 已勾選的按鈕權限（IAMCO_ROLE_FUN_BTN）----------
-- 刻意只給部分，畫面才看得出勾/未勾的差異
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN_BTN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_ADMIN', fid, bid, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1020S01' fid, 'Query'  bid FROM dual UNION ALL
  SELECT 'IAMNC1020S01',     'Add'        FROM dual UNION ALL
  SELECT 'IAMNC1020S01',     'Edit'       FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Query'      FROM dual UNION ALL
  SELECT 'IAMNC1030S01',     'Add'        FROM dual UNION ALL
  SELECT 'IAMNC1010S01',     'Query'      FROM dual
);

-- 查詢人員只有查詢權
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN_BTN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '1', 'BS00D', 'IAM_QUERY', fid, 'Query', SYSDATE, 'SA', SYSDATE, 'SA'
FROM (SELECT 'IAMNC1020S01' fid FROM dual UNION ALL SELECT 'IAMNC1030S01' FROM dual);

-- 資訊組的 DEPT_ADMIN 有較完整的權限
INSERT INTO NHI_ADMIN.IAMCO_ROLE_FUN_BTN
      (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
       CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER)
SELECT 'MED3', '2', 'BS00D', 'DEPT_ADMIN', fid, bid, SYSDATE, 'SA', SYSDATE, 'SA'
FROM (
  SELECT 'IAMNC1040S01' fid, 'Query' bid FROM dual UNION ALL
  SELECT 'IAMNC1040S01',     'Add'       FROM dual UNION ALL
  SELECT 'IAMNC1050S01',     'Query'     FROM dual
);

COMMIT;

-- ---------- 檢查 ----------
SELECT 'IAMCO_FUN'           AS "資料表", COUNT(*) AS "筆數" FROM NHI_ADMIN.IAMCO_FUN
UNION ALL SELECT 'IAMCO_FUN_BTN(按鈕定義)', COUNT(*) FROM NHI_ADMIN.IAMCO_FUN_BTN
UNION ALL SELECT 'IAMCO_ROLE',             COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE
UNION ALL SELECT 'IAMCO_ROLE(自訂ROLE_TYPE=2)', COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE WHERE ROLE_TYPE='2'
UNION ALL SELECT 'IAMCO_ROLE_FUN',         COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE_FUN
UNION ALL SELECT 'IAMCO_ROLE_FUN_BTN',     COUNT(*) FROM NHI_ADMIN.IAMCO_ROLE_FUN_BTN;
