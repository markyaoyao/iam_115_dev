-- ============================================================
-- B 級資料表：IAMNC1010/1020/1030 與共用 Repository 直接相依
-- 欄位由程式碼 SQL 回推，來源標記：
--   INSERT = 出現在 INSERT 欄位清單（最可靠）
--   UPDATE = 出現在 UPDATE SET
--   ALIAS  = 以「別名.欄位」形式出現
--   BARE   = 單表語句中的裸欄位（可能有誤判，寧可多建不可少建）
-- 型別優先採用 doc/*.xlsx 中同名欄位的定義。
-- ============================================================

-- IAMCO_APP
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APP (
  AP_DESC      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (BARE,INSERT)
  AP_LOGO      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  AP_NAME      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  AP_PATH      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  AP_VER       VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  CREATE_DATE  DATE,                                      -- 建立日期  (BARE,INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (BARE,INSERT)
  LOG_USER_ID  VARCHAR2(255),                             -- [型別推測]  (BARE)
  SYSTEM_CODE  VARCHAR2(255),                             -- [型別推測]  (BARE)
  TXT_DATE     DATE,                                      -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (BARE)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (BARE,INSERT,UPDATE)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
);

-- IAMCO_APP_LOG
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APP_LOG (
  AP_DESC      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (INSERT)
  AP_LOGO      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_NAME      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_PATH      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_VER       VARCHAR2(255),                             -- [型別推測]  (INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (INSERT)
  LOG_DATE     DATE,                                      -- 本次異動日期  (INSERT)
  LOG_USER     VARCHAR2(15),                              -- 本次異動人員  (INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (INSERT)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (INSERT)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (INSERT)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (INSERT)
);

-- IAMCO_FUN_BTN
--   來源：從程式碼 SQL 回推（11 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_FUN_BTN (
  AP_ID       VARCHAR2(10),                               -- 應用系統代號  (BARE,INSERT)
  BTN_ID      VARCHAR2(30),                               -- 功能按鍵代號  (BARE,INSERT)
  BTN_NAME    VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  CREATE_DATE DATE,                                       -- 建立日期  (BARE,INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (BARE,INSERT)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (BARE,INSERT)
  LOG_USER_ID VARCHAR2(255),                              -- [型別推測]  (BARE)
  SORT_ORDER  NUMBER(5),                                  -- 排序  (BARE,INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (BARE,INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (BARE)
  TXT_USER    VARCHAR2(15)                                -- 異動人員  (BARE,INSERT)
);

-- IAMCO_FUN_BTN_LOG
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_FUN_BTN_LOG (
  AP_ID       VARCHAR2(10),                               -- 應用系統代號  (INSERT)
  BTN_ID      VARCHAR2(30),                               -- 功能按鍵代號  (INSERT)
  BTN_NAME    VARCHAR2(255),                              -- [型別推測]  (INSERT)
  CREATE_DATE DATE,                                       -- 建立日期  (INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (INSERT)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (INSERT)
  LOG_DATE    DATE,                                       -- 本次異動日期  (INSERT)
  LOG_USER    VARCHAR2(15),                               -- 本次異動人員  (INSERT)
  SORT_ORDER  NUMBER(5),                                  -- 排序  (INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (INSERT)
  TXT_USER    VARCHAR2(15)                                -- 異動人員  (INSERT)
);

-- IAMCO_FUN_LOG
--   來源：從程式碼 SQL 回推（39 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_FUN_LOG (
  AP_ID          VARCHAR2(10),                            -- 應用系統代號  (INSERT)
  AUDIT_EXPAND1  VARCHAR2(255),                           -- 稽核擴充欄位一  (INSERT)
  AUDIT_EXPAND2  VARCHAR2(255),                           -- 稽核擴充欄位二  (INSERT)
  AUDIT_EXPAND3  VARCHAR2(255),                           -- 稽核擴充欄位三  (INSERT)
  AUDIT_LEVEL    VARCHAR2(2),                             -- 稽核層級  (INSERT)
  AUDIT_REASON   VARCHAR2(255),                           -- 稽核預設原因  (INSERT)
  AUDIT_TYPE     VARCHAR2(1),                             -- 同仁稽核型態  (INSERT)
  CREATE_DATE    DATE,                                    -- 建立日期  (INSERT)
  CREATE_USER    VARCHAR2(15),                            -- 建立人員  (INSERT)
  DATA_SOURCE    VARCHAR2(255),                           -- 資料來源記錄說明  (INSERT)
  FUN_DESC       VARCHAR2(255),                           -- 程式功能說明  (INSERT)
  FUN_ID         VARCHAR2(30),                            -- 程式功能代號  (INSERT)
  FUN_NAME       VARCHAR2(100),                           -- 程式功能名稱  (INSERT)
  FUN_PATH       VARCHAR2(50),                            -- 程式功能路徑  (INSERT)
  IS_SINGLE_AUTH VARCHAR2(1),                             -- 是否為可單一授權功能  (INSERT)
  IS_VISIBLE     VARCHAR2(1),                             -- 是否顯示註記  (INSERT)
  LOG_DATE       DATE,                                    -- 本次異動日期  (INSERT)
  LOG_USER       VARCHAR2(15),                            -- 本次異動人員  (INSERT)
  MGR_DATA       VARCHAR2(1),                             -- 資料控管註記  (INSERT)
  MGR_OU_ID0     VARCHAR2(5),                             -- 暑本部之權責單位  (INSERT)
  MGR_OU_ID1     VARCHAR2(5),                             -- 臺北業務組之權屬單位  (INSERT)
  MGR_OU_ID2     VARCHAR2(5),                             -- 北區業務組之權屬單位  (INSERT)
  MGR_OU_ID3     VARCHAR2(5),                             -- 中區業務組之權屬單位  (INSERT)
  MGR_OU_ID4     VARCHAR2(5),                             -- 南區業務組之權屬單位  (INSERT)
  MGR_OU_ID5     VARCHAR2(5),                             -- 高屏業務組之權屬單位  (INSERT)
  MGR_OU_ID6     VARCHAR2(5),                             -- 東區業務組之權屬單位  (INSERT)
  OU_ID          VARCHAR2(5),                             -- 需求單位  (INSERT)
  PARENT_FUN_ID  VARCHAR2(30),                            -- 父功能代號(上一層)  (INSERT)
  REMOTE_CALL    VARCHAR2(20),                            -- 遠端程式呼叫介面  (INSERT)
  REMOTE_FUN_ID  VARCHAR2(30),                            -- 遠端功能代碼  (INSERT)
  REMOTE_SUB_SYS VARCHAR2(10),                            -- 遠端系統代碼  (INSERT)
  RENAME_DATA    VARCHAR2(50),                            -- 資料類別欄位對應名稱  (INSERT)
  RENAME_SYS     VARCHAR2(50),                            -- 系統別欄位對應名稱  (INSERT)
  SORT_ORDER     NUMBER(5),                               -- 排序  (INSERT)
  SUB_SYS        VARCHAR2(10),                            -- 子系統代號  (INSERT)
  TXT_DATE       DATE,                                    -- 異動日期  (INSERT)
  TXT_MARK       VARCHAR2(10),                            -- 紀錄類型  (INSERT)
  TXT_USER       VARCHAR2(15),                            -- 異動人員  (INSERT)
  USED_BY        VARCHAR2(1)                              -- 使用對象註記  (INSERT)
);

-- IAMCO_UNIT
--   來源：從程式碼 SQL 回推（13 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_UNIT (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (ALIAS,BARE,INSERT)
  CREATE_DATE DATE,                                       -- 建立日期  (ALIAS,INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (ALIAS,INSERT)
  FSTART      VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  LABEL       VARCHAR2(255),                              -- [型別推測]  (BARE)
  MGR_USER_ID VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (ALIAS,BARE,INSERT)
  OU_KIND     VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  OU_NAME     VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SORT_ORDER  NUMBER(5),                                  -- 排序  (BARE,INSERT,UPDATE)
  TXT_DATE    DATE,                                       -- 異動日期  (ALIAS,BARE,INSERT,UPDATE)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (ALIAS,BARE,INSERT,UPDATE)
  VALUE       VARCHAR2(255)                               -- [型別推測]  (BARE)
);

-- IAMCO_UNIT_LOG
--   來源：從程式碼 SQL 回推（14 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_UNIT_LOG (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (INSERT)
  CREATE_DATE DATE,                                       -- 建立日期  (INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (INSERT)
  FSTART      VARCHAR2(255),                              -- [型別推測]  (INSERT)
  LOG_DATE    DATE,                                       -- 本次異動日期  (INSERT)
  LOG_USER    VARCHAR2(15),                               -- 本次異動人員  (INSERT)
  MGR_USER_ID VARCHAR2(255),                              -- [型別推測]  (INSERT)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (INSERT)
  OU_KIND     VARCHAR2(255),                              -- [型別推測]  (INSERT)
  OU_NAME     VARCHAR2(255),                              -- [型別推測]  (INSERT)
  SORT_ORDER  NUMBER(5),                                  -- 排序  (INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (INSERT)
  TXT_USER    VARCHAR2(15)                                -- 異動人員  (INSERT)
);

-- IAMCO_USER
--   來源：從程式碼 SQL 回推（46 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER (
  APPLY_NO       VARCHAR2(255),                           -- [型別推測]  (BARE)
  APPLY_USER     VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  APPRO_LEVEL    VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  BRANCH_CODE    VARCHAR2(1),                             -- 業務組別  (ALIAS,BARE,INSERT)
  CHG_PSWD       VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE)
  CON_FAULT      VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  CREATE_DATE    DATE,                                    -- 建立日期  (ALIAS,BARE,INSERT)
  CREATE_USER    VARCHAR2(15),                            -- 建立人員  (ALIAS,BARE,INSERT)
  EMP_ID         VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  FROM_USER_ID   VARCHAR2(255),                           -- [型別推測]  (BARE)
  IDENABLED      VARCHAR2(255),                           -- [型別推測]  (UPDATE)
  ID_ENABLE      VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  ID_LOCK_STATE  VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  ISUNLOCKING    VARCHAR2(255),                           -- [型別推測]  (UPDATE)
  LAST_CHANPSWD  VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  LAST_SUCCLOGIN VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  LEAVE_DATE     DATE,                                    -- [型別依命名推測]  (ALIAS,BARE,UPDATE)
  MGR            VARCHAR2(255),                           -- [型別推測]  (BARE)
  MGR_ID         VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  MGR_USER_ID    VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  NEED_CHANPSWD  VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  NONCON_FAULT   VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  OU_ID          VARCHAR2(5),                             -- 需求單位  (ALIAS,BARE,INSERT,UPDATE)
  PASSWORD       VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  PIN_CODE       VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE)
  PRINTER_GROUP  VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  PRSN_ID        VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  PSWD           VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  PSWD_ALLRIGHT  VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  PSWD_SALT      VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SYSTEM_CODE    VARCHAR2(255),                           -- [型別推測]  (BARE,UPDATE)
  TEMP_PXXT_CODE VARCHAR2(255),                           -- [型別推測]  (BARE)
  TXT_DATE       DATE,                                    -- 異動日期  (ALIAS,BARE,INSERT,UPDATE)
  TXT_USER       VARCHAR2(15),                            -- 異動人員  (ALIAS,BARE,INSERT,UPDATE)
  TXT_USER_ID    VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_DESC      VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_EMAIL     VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  USER_ID        VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_KIND      VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  USER_NAME      VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  VALID_E_DATE   DATE,                                    -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  VALID_S_DATE   DATE,                                    -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  WLISTMARK      VARCHAR2(255),                           -- [型別推測]  (UPDATE)
  WLIST_E_DATE   DATE,                                    -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  WLIST_MARK     VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  WLIST_S_DATE   DATE                                     -- [型別依命名推測]  (BARE,INSERT,UPDATE)
);

-- IAMCO_USER_APP
--   來源：從程式碼 SQL 回推（21 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_APP (
  AP_ID            VARCHAR2(10),                          -- 應用系統代號  (ALIAS,BARE,INSERT)
  BRANCH_CODE      VARCHAR2(1),                           -- 業務組別  (ALIAS,BARE)
  CNT_FAULT        VARCHAR2(255),                         -- [型別推測]  (BARE)
  CREATE_DATE      DATE,                                  -- 建立日期  (BARE,INSERT)
  CREATE_USER      VARCHAR2(15),                          -- 建立人員  (BARE,INSERT)
  ID_LOCK_STATE    VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  LAST_FAILLOGIN   VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE)
  LAST_LOCK_DATE   DATE,                                  -- [型別依命名推測]  (ALIAS,BARE)
  LAST_LOCK_DT     VARCHAR2(255),                         -- [型別推測]  (BARE)
  LAST_SUCCLOGIN   VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE)
  LOGIN_KIND       VARCHAR2(255),                         -- [型別推測]  (BARE)
  OU_ID            VARCHAR2(5),                           -- 需求單位  (BARE)
  TXT_DATE         DATE,                                  -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_USER         VARCHAR2(15),                          -- 異動人員  (BARE,INSERT,UPDATE)
  USER_ID          VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT)
  VALID_E_DATE     DATE,                                  -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  VALID_S_DATE     DATE,                                  -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  WLIST_E_DATE     DATE,                                  -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  WLIST_MARK       VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  WLIST_S_DATE     DATE,                                  -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  YYYYMMDDHH24MISS VARCHAR2(255)                          -- [型別推測]  (BARE)
);

-- IAMCO_USER_APP_LOG
--   來源：從程式碼 SQL 回推（17 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_APP_LOG (
  AP_ID         VARCHAR2(10),                             -- 應用系統代號  (INSERT)
  CNT_FAULT     VARCHAR2(255),                            -- [型別推測]  (INSERT)
  CREATE_DATE   DATE,                                     -- 建立日期  (INSERT)
  CREATE_USER   VARCHAR2(15),                             -- 建立人員  (INSERT)
  ID_LOCK_STATE VARCHAR2(255),                            -- [型別推測]  (INSERT)
  LOGIN_KIND    VARCHAR2(255),                            -- [型別推測]  (INSERT)
  LOG_DATE      DATE,                                     -- 本次異動日期  (INSERT)
  LOG_USER      VARCHAR2(15),                             -- 本次異動人員  (INSERT)
  TXT_DATE      DATE,                                     -- 異動日期  (INSERT)
  TXT_MARK      VARCHAR2(10),                             -- 紀錄類型  (INSERT)
  TXT_USER      VARCHAR2(15),                             -- 異動人員  (INSERT)
  USER_ID       VARCHAR2(255),                            -- [型別推測]  (INSERT)
  VALID_E_DATE  DATE,                                     -- [型別依命名推測]  (INSERT)
  VALID_S_DATE  DATE,                                     -- [型別依命名推測]  (INSERT)
  WLIST_E_DATE  DATE,                                     -- [型別依命名推測]  (INSERT)
  WLIST_MARK    VARCHAR2(255),                            -- [型別推測]  (INSERT)
  WLIST_S_DATE  DATE                                      -- [型別依命名推測]  (INSERT)
);

-- IAMCO_USER_LOG
--   來源：從程式碼 SQL 回推（20 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_LOG (
  APPLY_USER    VARCHAR2(255),                            -- [型別推測]  (INSERT)
  APPRO_LEVEL   VARCHAR2(255),                            -- [型別推測]  (INSERT)
  BRANCH_CODE   VARCHAR2(1),                              -- 業務組別  (INSERT)
  CREATE_DATE   DATE,                                     -- 建立日期  (INSERT)
  CREATE_USER   VARCHAR2(15),                             -- 建立人員  (INSERT)
  LOG_DATE      DATE,                                     -- 本次異動日期  (INSERT)
  LOG_USER      VARCHAR2(15),                             -- 本次異動人員  (INSERT)
  MGR_ID        VARCHAR2(255),                            -- [型別推測]  (INSERT)
  OU_ID         VARCHAR2(5),                              -- 需求單位  (INSERT)
  PRINTER_GROUP VARCHAR2(255),                            -- [型別推測]  (INSERT)
  PRSN_ID       VARCHAR2(255),                            -- [型別推測]  (INSERT)
  PSWD          VARCHAR2(255),                            -- [型別推測]  (INSERT)
  PSWD_SALT     VARCHAR2(255),                            -- [型別推測]  (INSERT)
  TXT_DATE      DATE,                                     -- 異動日期  (INSERT)
  TXT_MARK      VARCHAR2(10),                             -- 紀錄類型  (INSERT)
  TXT_USER      VARCHAR2(15),                             -- 異動人員  (INSERT)
  USER_EMAIL    VARCHAR2(255),                            -- [型別推測]  (INSERT)
  USER_ID       VARCHAR2(255),                            -- [型別推測]  (INSERT)
  USER_KIND     VARCHAR2(255),                            -- [型別推測]  (INSERT)
  USER_NAME     VARCHAR2(255)                             -- [型別推測]  (INSERT)
);

-- IAMCO_USER_ROLE
--   來源：從程式碼 SQL 回推（11 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_ROLE (
  AP_ID       VARCHAR2(10),                               -- 應用系統代號  (BARE)
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (BARE)
  CREATE_DATE DATE,                                       -- 建立日期  (BARE)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (BARE)
  LOG_USER_ID VARCHAR2(255),                              -- [型別推測]  (BARE)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (BARE)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (BARE)
  TXT_DATE    DATE,                                       -- 異動日期  (BARE)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (BARE)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (BARE)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (BARE)
);

-- IAMCO_USER_ROLE_LOG
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_ROLE_LOG (
  AP_ID       VARCHAR2(10),                               -- 應用系統代號  (INSERT)
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (INSERT)
  CREATE_DATE DATE,                                       -- 建立日期  (INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (INSERT)
  LOG_DATE    DATE,                                       -- 本次異動日期  (INSERT)
  LOG_USER    VARCHAR2(15),                               -- 本次異動人員  (INSERT)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (INSERT)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (INSERT)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (INSERT)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (INSERT)
);

-- IAMNO_APPLICATION
--   來源：從程式碼 SQL 回推（4 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_APPLICATION (
  IS_VISIBLE  VARCHAR2(1),                                -- 是否顯示註記  (BARE)
  SYSTEM_CODE VARCHAR2(255),                              -- [型別推測]  (BARE)
  SYSTEM_DESC VARCHAR2(255),                              -- [型別推測]  (BARE)
  SYSTEM_NAME VARCHAR2(255)                               -- [型別推測]  (BARE)
);

-- IAMNO_FUNCTION
--   來源：從程式碼 SQL 回推（46 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_FUNCTION (
  AUDIT_REASON       VARCHAR2(255),                       -- 稽核預設原因  (BARE)
  AUDIT_TYPE         VARCHAR2(1),                         -- 同仁稽核型態  (BARE)
  BRANCH_CODE        VARCHAR2(1),                         -- 業務組別  (BARE)
  BUS_CODE           VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  CODE_CNAME         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE)
  CODE_ENAME         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE)
  CREATE_DATE        DATE,                                -- 建立日期  (BARE,INSERT)
  CREATE_USER_ID     VARCHAR2(255),                       -- [型別推測]  (BARE,INSERT)
  EMAIL              VARCHAR2(255),                       -- [型別推測]  (BARE)
  EXP_PATH           VARCHAR2(255),                       -- [型別推測]  (BARE)
  FUN_CATEGORY       VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  FUN_COLOR          VARCHAR2(255),                       -- [型別推測]  (BARE)
  FUN_DESC           VARCHAR2(255),                       -- 程式功能說明  (ALIAS,BARE,INSERT)
  FUN_ICON           VARCHAR2(255),                       -- [型別推測]  (BARE)
  FUN_ID             VARCHAR2(30),                        -- 程式功能代號  (ALIAS,BARE,INSERT)
  FUN_NAME           VARCHAR2(100),                       -- 程式功能名稱  (ALIAS,BARE,INSERT,UPDATE)
  FUN_TYPE           VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  FUN_VISIBLE        VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  IAM                VARCHAR2(255),                       -- [型別推測]  (BARE)
  IS_AUTH_FUNCTION   VARCHAR2(255),                       -- [型別推測]  (BARE)
  IS_SINGLE_AUTH     VARCHAR2(1),                         -- 是否為可單一授權功能  (BARE,INSERT)
  LOG_KIND           VARCHAR2(255),                       -- [型別推測]  (BARE)
  MGR_OU_ID          VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE)
  MGR_OU_ID1         VARCHAR2(5),                         -- 臺北業務組之權屬單位  (ALIAS,BARE)
  MGR_OU_ID2         VARCHAR2(5),                         -- 北區業務組之權屬單位  (ALIAS,BARE)
  MGR_OU_ID3         VARCHAR2(5),                         -- 中區業務組之權屬單位  (ALIAS,BARE)
  MGR_OU_ID4         VARCHAR2(5),                         -- 南區業務組之權屬單位  (ALIAS,BARE)
  MGR_OU_ID5         VARCHAR2(5),                         -- 高屏業務組之權屬單位  (ALIAS,BARE)
  MGR_OU_ID6         VARCHAR2(5),                         -- 東區業務組之權屬單位  (ALIAS,BARE)
  OU_ID              VARCHAR2(5),                         -- 需求單位  (BARE)
  PARENT_FUN_ID      VARCHAR2(30),                        -- 父功能代號(上一層)  (ALIAS,BARE,INSERT,UPDATE)
  PRG_ACTION         VARCHAR2(255),                       -- [型別推測]  (BARE)
  PRG_PATH           VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  REMOTE_BUS_CODE    VARCHAR2(255),                       -- [型別推測]  (BARE)
  REMOTE_CALL_FLAG   VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  REMOTE_FUN_CODE    VARCHAR2(255),                       -- [型別推測]  (BARE)
  ROLE_ID            VARCHAR2(30),                        -- 角色代號  (BARE)
  SENSITIVE_FUN_FLAG VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE)
  SINGLE_AUTH_FG     VARCHAR2(255),                       -- [型別推測]  (BARE)
  SINGLE_AUTH_FLAG   VARCHAR2(255),                       -- [型別推測]  (BARE)
  SORT_ORDER         NUMBER(5),                           -- 排序  (ALIAS,BARE,INSERT)
  SYSTEM_CODE        VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  TARGET_USER_MARK   VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  TXT_DATE           DATE,                                -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_USER_ID        VARCHAR2(255),                       -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_ID            VARCHAR2(255)                        -- [型別推測]  (BARE)
);

-- IAMNO_FUNCTION_LOG
--   來源：從程式碼 SQL 回推（38 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_FUNCTION_LOG (
  AUDIT_REASON       VARCHAR2(255),                       -- 稽核預設原因  (INSERT)
  AUDIT_TYPE         VARCHAR2(1),                         -- 同仁稽核型態  (INSERT)
  BUS_CODE           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  CREATE_DATE        DATE,                                -- 建立日期  (INSERT)
  CREATE_USER_ID     VARCHAR2(255),                       -- [型別推測]  (INSERT)
  EMAIL              VARCHAR2(255),                       -- [型別推測]  (INSERT)
  EXP_PATH           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FUN_CATEGORY       VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FUN_COLOR          VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FUN_DESC           VARCHAR2(255),                       -- 程式功能說明  (INSERT)
  FUN_ICON           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FUN_ID             VARCHAR2(30),                        -- 程式功能代號  (INSERT)
  FUN_NAME           VARCHAR2(100),                       -- 程式功能名稱  (INSERT)
  FUN_TYPE           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FUN_VISIBLE        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  IS_AUTH_FUNCTION   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  IS_SINGLE_AUTH     VARCHAR2(1),                         -- 是否為可單一授權功能  (INSERT)
  LOG_KIND           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  MGR_OU_ID          VARCHAR2(255),                       -- [型別推測]  (INSERT)
  MGR_OU_ID1         VARCHAR2(5),                         -- 臺北業務組之權屬單位  (INSERT)
  MGR_OU_ID2         VARCHAR2(5),                         -- 北區業務組之權屬單位  (INSERT)
  MGR_OU_ID3         VARCHAR2(5),                         -- 中區業務組之權屬單位  (INSERT)
  MGR_OU_ID4         VARCHAR2(5),                         -- 南區業務組之權屬單位  (INSERT)
  MGR_OU_ID5         VARCHAR2(5),                         -- 高屏業務組之權屬單位  (INSERT)
  MGR_OU_ID6         VARCHAR2(5),                         -- 東區業務組之權屬單位  (INSERT)
  OU_ID              VARCHAR2(5),                         -- 需求單位  (INSERT)
  PARENT_FUN_ID      VARCHAR2(30),                        -- 父功能代號(上一層)  (INSERT)
  PRG_ACTION         VARCHAR2(255),                       -- [型別推測]  (INSERT)
  PRG_PATH           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REMOTE_BUS_CODE    VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REMOTE_CALL_FLAG   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REMOTE_FUN_CODE    VARCHAR2(255),                       -- [型別推測]  (INSERT)
  SENSITIVE_FUN_FLAG VARCHAR2(255),                       -- [型別推測]  (INSERT)
  SORT_ORDER         NUMBER(5),                           -- 排序  (INSERT)
  SYSTEM_CODE        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  TARGET_USER_MARK   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  TXT_DATE           DATE,                                -- 異動日期  (INSERT)
  TXT_USER_ID        VARCHAR2(255)                        -- [型別推測]  (INSERT)
);

-- IAMNO_REL_FUN_BTN
--   來源：從程式碼 SQL 回推（6 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REL_FUN_BTN (
  BTN_ID      VARCHAR2(30),                               -- 功能按鍵代號  (ALIAS,INSERT)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (ALIAS,BARE,INSERT)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (ALIAS,BARE,INSERT)
  SYSTEM_CODE VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE,INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_USER_ID VARCHAR2(255)                               -- [型別推測]  (INSERT)
);

-- IAMNO_REL_ROLE_FUN
--   來源：從程式碼 SQL 回推（19 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REL_ROLE_FUN (
  BUS_CODE           VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  FUN_DESC           VARCHAR2(255),                       -- 程式功能說明  (BARE)
  FUN_ID             VARCHAR2(30),                        -- 程式功能代號  (ALIAS,BARE,INSERT)
  FUN_NAME           VARCHAR2(100),                       -- 程式功能名稱  (ALIAS,BARE)
  PARENT_FUN_ID      VARCHAR2(30),                        -- 父功能代號(上一層)  (ALIAS)
  PRG_PATH           VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  REMOTE_BUS_CODE    VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  REMOTE_CALL_FLAG   VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  REMOTE_FUN_CODE    VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  ROLE_ID            VARCHAR2(30),                        -- 角色代號  (ALIAS,BARE,INSERT)
  ROLE_NAME          VARCHAR2(100),                       -- 角色名稱  (BARE)
  SENSITIVE_FUN_FLAG VARCHAR2(255),                       -- [型別推測]  (BARE)
  SINGLE_AUTH_FLAG   VARCHAR2(255),                       -- [型別推測]  (ALIAS)
  SORT_ORDER         NUMBER(5),                           -- 排序  (ALIAS)
  SYSTEM_CODE        VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  TARGET_USER_MARK   VARCHAR2(255),                       -- [型別推測]  (BARE)
  TXT_DATE           DATE,                                -- 異動日期  (INSERT)
  TXT_USER_ID        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  USER_ID            VARCHAR2(255)                        -- [型別推測]  (ALIAS)
);

-- IAMNO_REL_USER_FUN
--   來源：從程式碼 SQL 回推（4 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REL_USER_FUN (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (ALIAS,BARE)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (ALIAS,BARE)
  SYSTEM_CODE VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (ALIAS,BARE)
);

-- IAMNO_REL_USER_ROLE
--   來源：從程式碼 SQL 回推（9 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REL_USER_ROLE (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (ALIAS,BARE,INSERT)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (BARE)
  IAM_EXM_A1  VARCHAR2(255),                              -- [型別推測]  (BARE)
  MED3        VARCHAR2(255),                              -- [型別推測]  (BARE)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (ALIAS,BARE,INSERT)
  SYSTEM_CODE VARCHAR2(255),                              -- [型別推測]  (ALIAS,BARE,INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_USER_ID VARCHAR2(255),                              -- [型別推測]  (INSERT)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (ALIAS,BARE,INSERT)
);

-- IAMNO_ROLE
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_ROLE (
  APPLY_MARK          VARCHAR2(255),                      -- [型別推測]  (BARE)
  AUTH_MARK           VARCHAR2(255),                      -- [型別推測]  (ALIAS,BARE)
  CREATE_DATE         DATE,                               -- 建立日期  (INSERT)
  CREATE_USER_ID      VARCHAR2(255),                      -- [型別推測]  (BARE,INSERT)
  MGR_BRANCH_CODE     VARCHAR2(255),                      -- [型別推測]  (BARE)
  MGR_OU_ID           VARCHAR2(255),                      -- [型別推測]  (BARE,INSERT)
  ROLE_DESC           VARCHAR2(255),                      -- 角色說明  (BARE,INSERT,UPDATE)
  ROLE_ID             VARCHAR2(30),                       -- 角色代號  (ALIAS,BARE,INSERT)
  ROLE_KIND           VARCHAR2(255),                      -- [型別推測]  (BARE,INSERT)
  ROLE_NAME           VARCHAR2(100),                      -- 角色名稱  (ALIAS,BARE,INSERT)
  ROLE_TYPE           VARCHAR2(1),                        -- 角色類型  (BARE,INSERT)
  SENSITIVE_ROLE_MARK VARCHAR2(255),                      -- [型別推測]  (ALIAS,BARE)
  SYSTEM_CODE         VARCHAR2(255),                      -- [型別推測]  (ALIAS,BARE,INSERT)
  TXT_DATE            DATE,                               -- 異動日期  (INSERT,UPDATE)
  TXT_USER_ID         VARCHAR2(255)                       -- [型別推測]  (INSERT,UPDATE)
);

-- IAMNO_UNIT
--   來源：從程式碼 SQL 回推（3 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_UNIT (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (ALIAS,BARE)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (ALIAS,BARE)
  OU_NAME     VARCHAR2(255)                               -- [型別推測]  (ALIAS)
);

-- IAMNO_USER
--   來源：從程式碼 SQL 回推（39 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_USER (
  APPLY_NO        VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  BRANCH_CODE     VARCHAR2(1),                            -- 業務組別  (ALIAS,BARE,INSERT)
  COPY_MODE       VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  COPY_OU_ID      VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  COPY_USER_ID    VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  DECIDE_DATE     DATE,                                   -- [型別依命名推測]  (ALIAS)
  DECIDE_MARK     VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  EDATE           VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE)
  GIAM_TO_CDATE   VARCHAR2(255),                          -- [型別推測]  (BARE)
  ID_ENABLE       VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  MGR_USER_ID     VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  MGR_USR_ID      VARCHAR2(255),                          -- [型別推測]  (BARE)
  MULTI_USER_MARK VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  NEED_CHANPSWD   VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT,UPDATE)
  OU_ID           VARCHAR2(5),                            -- 需求單位  (ALIAS,BARE,INSERT,UPDATE)
  PASSWORD        VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT,UPDATE)
  PRINTER_GROUP   VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  RESET_PWD_MARK  VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  ROLE_ID         VARCHAR2(30),                           -- 角色代號  (ALIAS)
  ROLE_NAME       VARCHAR2(100),                          -- 角色名稱  (ALIAS)
  SDATE           VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE)
  SUBMIT_USER_ID  VARCHAR2(255),                          -- [型別推測]  (INSERT)
  SYSTEM_CODE     VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  TXT_DATE        DATE,                                   -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_USER_ID     VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_DESC       VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  USER_EMAIL      VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  USER_ID         VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_KIND       VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  USER_NAME       VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  USR_DESC        VARCHAR2(255),                          -- [型別推測]  (BARE)
  USR_ID          VARCHAR2(255),                          -- [型別推測]  (BARE)
  USR_KIND        VARCHAR2(255),                          -- [型別推測]  (BARE)
  USR_NAME        VARCHAR2(255),                          -- [型別推測]  (BARE)
  VALID_E_DATE    DATE,                                   -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  VALID_S_DATE    DATE,                                   -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  WLIST_E_DATE    DATE,                                   -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  WLIST_MARK      VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  WLIST_S_DATE    DATE                                    -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
);

-- IAMNO_USER_POLICY
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_USER_POLICY (
  DEFAULT_PASS                VARCHAR2(255),              -- [型別推測]  (BARE)
  ID_DISABLE_IN_DAYS          NUMBER(10),                 -- [型別依命名推測]  (BARE)
  ID_DISABLE_IN_NONCONT_TIMES NUMBER(10),                 -- [型別依命名推測]  (BARE)
  ID_LOCK_IN_CONT_TIMES       NUMBER(10),                 -- [型別依命名推測]  (BARE)
  ID_MIN_LEN                  NUMBER(10),                 -- [型別依命名推測]  (BARE)
  ID_UNLOCK_IN_MINS           VARCHAR2(255),              -- [型別推測]  (BARE)
  PASS_CHANGE_IN_DAYS         NUMBER(10),                 -- [型別依命名推測]  (BARE)
  PASS_MIN_LEN                NUMBER(10),                 -- [型別依命名推測]  (BARE)
  PASS_MIX_CHAR_NUM           VARCHAR2(255),              -- [型別推測]  (BARE)
  PASS_NO_CHANGE              VARCHAR2(255),              -- [型別推測]  (BARE)
  PASS_NO_DEFAULT             VARCHAR2(255),              -- [型別推測]  (BARE)
  PASS_NO_SAME_ID_NAME        VARCHAR2(255),              -- [型別推測]  (BARE)
  PASS_NO_SAME_PAST_TIMES     NUMBER(10),                 -- [型別依命名推測]  (BARE)
  PASS_NO_SPEC_CHAR           VARCHAR2(255),              -- [型別推測]  (BARE)
  POLICY_ID                   VARCHAR2(255)               -- [型別推測]  (BARE)
);

-- ICMCO_CODE
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.ICMCO_CODE (
  BRANCH_CODE    VARCHAR2(1),                             -- 業務組別  (ALIAS,BARE,INSERT)
  CODE           VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  CODE_CNAME     VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  CODE_ENAME     VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  DATA_TYPE      VARCHAR2(4),                             -- 資料類別  (ALIAS,BARE,INSERT)
  EXE_TIME       DATE,                                    -- [型別依命名推測]  (INSERT)
  IAM            VARCHAR2(255),                           -- [型別推測]  (BARE)
  IRS            VARCHAR2(255),                           -- [型別推測]  (BARE)
  IWP            VARCHAR2(255),                           -- [型別推測]  (BARE)
  SUB_SYS        VARCHAR2(10),                            -- 子系統代號  (ALIAS,BARE,INSERT)
  TEMP_PXXT_CODE VARCHAR2(255),                           -- [型別推測]  (BARE)
  TXT_STATUS     VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT)
  TXT_USR_ID     VARCHAR2(255),                           -- [型別推測]  (INSERT)
  VALID_E_DATE   DATE,                                    -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  VALID_S_DATE   DATE                                     -- [型別依命名推測]  (ALIAS,BARE,INSERT)
);

-- PXXT_CODE
--   來源：從程式碼 SQL 回推（11 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.PXXT_CODE (
  ADD_TIME     DATE,                                      -- [型別依命名推測]  (BARE)
  APPLY_NO     VARCHAR2(255),                             -- [型別推測]  (BARE)
  CODE         VARCHAR2(255),                             -- [型別推測]  (BARE)
  CODE_CNAME   VARCHAR2(255),                             -- [型別推測]  (BARE)
  DATA_TYPE    VARCHAR2(4),                               -- 資料類別  (BARE)
  DECIDE_MARK  VARCHAR2(255),                             -- [型別推測]  (BARE)
  IAM          VARCHAR2(255),                             -- [型別推測]  (BARE)
  PXX          VARCHAR2(255),                             -- [型別推測]  (BARE)
  SUB_SYS      VARCHAR2(10),                              -- 子系統代號  (BARE)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (BARE)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (BARE)
);
