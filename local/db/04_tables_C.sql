-- ============================================================
-- C 級資料表：其餘模組（2010–4030、ApplyFlow、ReviewFlow）
-- 欄位由程式碼 SQL 回推，來源標記：
--   INSERT = 出現在 INSERT 欄位清單（最可靠）
--   UPDATE = 出現在 UPDATE SET
--   ALIAS  = 以「別名.欄位」形式出現
--   BARE   = 單表語句中的裸欄位（可能有誤判，寧可多建不可少建）
-- 型別優先採用 doc/*.xlsx 中同名欄位的定義。
-- ============================================================

-- IAMCO_AGENT
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_AGENT (
  AGENT_USER   VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  CREATE_DATE  DATE,                                      -- 建立日期  (BARE,INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (BARE,INSERT)
  LOG_USER_ID  VARCHAR2(255),                             -- [型別推測]  (BARE)
  P_ROW_ID     VARCHAR2(255),                             -- [型別推測]  (BARE)
  TXT_DATE     DATE,                                      -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (BARE)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (BARE,INSERT,UPDATE)
  TYPE_ID      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (BARE,INSERT)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
);

-- IAMCO_AGENT_LOG
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_AGENT_LOG (
  AGENT_USER   VARCHAR2(255),                             -- [型別推測]  (INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (INSERT)
  LOG_DATE     DATE,                                      -- 本次異動日期  (INSERT)
  LOG_USER     VARCHAR2(15),                              -- 本次異動人員  (INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (INSERT)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (INSERT)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (INSERT)
  TYPE_ID      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (INSERT)
);

-- IAMCO_AGENT_TYPE
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_AGENT_TYPE (
  CREATE_DATE DATE,                                       -- 建立日期  (ALIAS,BARE,INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (ALIAS,BARE,INSERT)
  LABEL       VARCHAR2(255),                              -- [型別推測]  (BARE)
  LOG_USER_ID VARCHAR2(255),                              -- [型別推測]  (BARE)
  TXT_DATE    DATE,                                       -- 異動日期  (ALIAS,BARE,INSERT,UPDATE)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (BARE)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (ALIAS,BARE,INSERT,UPDATE)
  TYPE_CODE   VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  TYPE_ID     VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  TYPE_NAME   VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  USER_ID     VARCHAR2(255),                              -- [型別推測]  (BARE)
  VALUE       VARCHAR2(255)                               -- [型別推測]  (BARE)
);

-- IAMCO_AGENT_TYPE_LOG
--   來源：從程式碼 SQL 回推（10 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_AGENT_TYPE_LOG (
  CREATE_DATE DATE,                                       -- 建立日期  (INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (INSERT)
  LOG_DATE    DATE,                                       -- 本次異動日期  (INSERT)
  LOG_USER    VARCHAR2(15),                               -- 本次異動人員  (INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (INSERT)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (INSERT)
  TYPE_CODE   VARCHAR2(255),                              -- [型別推測]  (INSERT)
  TYPE_ID     VARCHAR2(255),                              -- [型別推測]  (INSERT)
  TYPE_NAME   VARCHAR2(255)                               -- [型別推測]  (INSERT)
);

-- IAMCO_APPLY_ACCT_RESET
--   來源：從程式碼 SQL 回推（14 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_ACCT_RESET (
  APPLY_NO     VARCHAR2(255),                             -- [型別推測]  (ALIAS,INSERT)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (INSERT)
  EXT_ACCOUT   VARCHAR2(255),                             -- [型別推測]  (INSERT)
  EXT_LOGIN    VARCHAR2(255),                             -- [型別推測]  (INSERT)
  LOGIN_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  LOGIN_S_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (INSERT)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (INSERT)
  UN_LOCK      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE,INSERT)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (INSERT)
);

-- IAMCO_APPLY_ACCT_RESET_LOG
--   來源：從程式碼 SQL 回推（17 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_ACCT_RESET_LOG (
  APPLY_NO     VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (INSERT)
  EXT_ACCOUT   VARCHAR2(255),                             -- [型別推測]  (INSERT)
  EXT_LOGIN    VARCHAR2(255),                             -- [型別推測]  (INSERT)
  LOGIN_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  LOGIN_S_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  LOG_DATE     DATE,                                      -- 本次異動日期  (INSERT)
  LOG_USER     VARCHAR2(15),                              -- 本次異動人員  (INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (INSERT)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (INSERT)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (INSERT)
  UN_LOCK      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (INSERT)
  VALID_E_DATE DATE,                                      -- [型別依命名推測]  (INSERT)
  VALID_S_DATE DATE                                       -- [型別依命名推測]  (INSERT)
);

-- IAMCO_APPLY_BATCH_LOG
--   來源：從程式碼 SQL 回推（6 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_BATCH_LOG (
  APPLY_NO       VARCHAR2(255),                           -- [型別推測]  (INSERT)
  BATCH_ID       VARCHAR2(255),                           -- [型別推測]  (INSERT)
  MESSAGE        VARCHAR2(255),                           -- [型別推測]  (INSERT)
  REVIEW_DATE    DATE,                                    -- [型別依命名推測]  (INSERT)
  REVIEW_USER_ID VARCHAR2(255),                           -- [型別推測]  (INSERT)
  SUCCESS        VARCHAR2(255)                            -- [型別推測]  (INSERT)
);

-- IAMCO_APPLY_FLOW
--   來源：從程式碼 SQL 回推（62 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_FLOW (
  AGENT_BRANCH_CODE     VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  AGENT_OU_ID           VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  AGENT_USER_ID         VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  APPLY_BRANCH_CODE     VARCHAR2(255),                    -- [型別推測]  (BARE)
  APPLY_DATE            DATE,                             -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  APPLY_DESC            VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  APPLY_NO              VARCHAR2(255),                    -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_OU_ID           VARCHAR2(255),                    -- [型別推測]  (BARE)
  APPLY_TYPE            VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  APPLY_USER_ID         VARCHAR2(255),                    -- [型別推測]  (BARE)
  APPRO_LEVEL           VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  COPY_OU_ID            VARCHAR2(255),                    -- [型別推測]  (BARE)
  COPY_USER_ID          VARCHAR2(255),                    -- [型別推測]  (BARE)
  CREATE_DATE           DATE,                             -- 建立日期  (BARE,INSERT)
  CREATE_USER           VARCHAR2(15),                     -- 建立人員  (BARE,INSERT)
  CTR                   VARCHAR2(255),                    -- [型別推測]  (BARE)
  DECIDE_DATE           DATE,                             -- [型別依命名推測]  (BARE)
  DECIDE_MARK           VARCHAR2(255),                    -- [型別推測]  (BARE)
  EDATE                 VARCHAR2(255),                    -- [型別推測]  (BARE)
  EXECURE_MARK          VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  FLOW_STATUS           VARCHAR2(255),                    -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  FORM_TYPE             VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  GIAM_TO_CDATE         VARCHAR2(255),                    -- [型別推測]  (BARE)
  ID_ENABLE             VARCHAR2(255),                    -- [型別推測]  (BARE)
  JOINT_REVIEW_MARK     VARCHAR2(255),                    -- [型別推測]  (BARE)
  JOINT_TRAIL_MARK      VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  MGR_ID                VARCHAR2(255),                    -- [型別推測]  (BARE)
  MGR_USER_ID           VARCHAR2(255),                    -- [型別推測]  (BARE)
  MULTI_USER_MARK       VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  NEXT_APPRO_LEVEL      VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  NEXT_BRANCH_CODE      VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  NEXT_OU_ID            VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  NEXT_REVIEW_ID        VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  NEXT_REVIEW_ORDER     NUMBER(10),                       -- [型別依命名推測]  (BARE)
  PRINTER_GROUP         VARCHAR2(255),                    -- [型別推測]  (BARE)
  PROXY_ID              VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  RESET_PWD_MARK        VARCHAR2(255),                    -- [型別推測]  (BARE)
  REVIEW_BRANCH_CODE    VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  REVIEW_DATE           DATE,                             -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  REVIEW_DESC           VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  REVIEW_MARK           VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  REVIEW_MGR_ID         VARCHAR2(255),                    -- [型別推測]  (BARE)
  REVIEW_OU_ID          VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  REVIEW_USER_ID        VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  SDATE                 VARCHAR2(255),                    -- [型別推測]  (BARE)
  SEQ_NO                NUMBER(10),                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  STEP_NO               VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  SUBMIT_BRANCH_CODE    VARCHAR2(255),                    -- [型別推測]  (BARE)
  SUBMIT_OU_ID          VARCHAR2(255),                    -- [型別推測]  (BARE)
  SUBMIT_USER_ID        VARCHAR2(255),                    -- [型別推測]  (BARE)
  TXT_DATE              DATE,                             -- 異動日期  (INSERT,UPDATE)
  TXT_USER              VARCHAR2(15),                     -- 異動人員  (INSERT,UPDATE)
  USER_DESC             VARCHAR2(255),                    -- [型別推測]  (BARE)
  USER_ID               VARCHAR2(255),                    -- [型別推測]  (BARE)
  USER_KIND             VARCHAR2(255),                    -- [型別推測]  (BARE)
  USER_NAME             VARCHAR2(255),                    -- [型別推測]  (BARE)
  USER_ROLE_BRANCH_CODE VARCHAR2(255),                    -- [型別推測]  (BARE)
  VALID_E_DATE          DATE,                             -- [型別依命名推測]  (BARE)
  VALID_S_DATE          DATE,                             -- [型別依命名推測]  (BARE)
  WLIST_E_DATE          DATE,                             -- [型別依命名推測]  (BARE)
  WLIST_MARK            VARCHAR2(255),                    -- [型別推測]  (BARE)
  WLIST_S_DATE          DATE                              -- [型別依命名推測]  (BARE)
);

-- IAMCO_APPLY_FLOW_LOG
--   來源：從程式碼 SQL 回推（33 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_FLOW_LOG (
  AGENT_BRANCH_CODE  VARCHAR2(255),                       -- [型別推測]  (INSERT)
  AGENT_OU_ID        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  AGENT_USER_ID      VARCHAR2(255),                       -- [型別推測]  (INSERT)
  APPLY_DATE         DATE,                                -- [型別依命名推測]  (INSERT)
  APPLY_DESC         VARCHAR2(255),                       -- [型別推測]  (INSERT)
  APPLY_NO           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  APPLY_TYPE         VARCHAR2(255),                       -- [型別推測]  (INSERT)
  APPRO_LEVEL        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  CREATE_DATE        DATE,                                -- 建立日期  (INSERT)
  CREATE_USER        VARCHAR2(15),                        -- 建立人員  (INSERT)
  EXECURE_MARK       VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FLOW_STATUS        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  FORM_TYPE          VARCHAR2(255),                       -- [型別推測]  (INSERT)
  JOINT_TRAIL_MARK   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  LOG_DATE           DATE,                                -- 本次異動日期  (INSERT)
  LOG_USER           VARCHAR2(15),                        -- 本次異動人員  (INSERT)
  MULTI_USER_MARK    VARCHAR2(255),                       -- [型別推測]  (INSERT)
  NEXT_APPRO_LEVEL   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  NEXT_BRANCH_CODE   VARCHAR2(255),                       -- [型別推測]  (INSERT)
  NEXT_OU_ID         VARCHAR2(255),                       -- [型別推測]  (INSERT)
  NEXT_REVIEW_ID     VARCHAR2(255),                       -- [型別推測]  (INSERT)
  PROXY_ID           VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REVIEW_BRANCH_CODE VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REVIEW_DATE        DATE,                                -- [型別依命名推測]  (INSERT)
  REVIEW_DESC        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REVIEW_MARK        VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REVIEW_OU_ID       VARCHAR2(255),                       -- [型別推測]  (INSERT)
  REVIEW_USER_ID     VARCHAR2(255),                       -- [型別推測]  (INSERT)
  SEQ_NO             NUMBER(10),                          -- [型別依命名推測]  (INSERT)
  STEP_NO            VARCHAR2(255),                       -- [型別推測]  (INSERT)
  TXT_DATE           DATE,                                -- 異動日期  (INSERT)
  TXT_MARK           VARCHAR2(10),                        -- 紀錄類型  (INSERT)
  TXT_USER           VARCHAR2(15)                         -- 異動人員  (INSERT)
);

-- IAMCO_APPLY_PERM_COPY
--   來源：從程式碼 SQL 回推（15 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_PERM_COPY (
  APPLY        VARCHAR2(255),                             -- [型別推測]  (BARE)
  APPLY_NO     VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE,INSERT)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (ALIAS,BARE,INSERT)
  COPY_TYPE    VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE,INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (ALIAS,BARE,INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (ALIAS,BARE,INSERT)
  CROSS        VARCHAR2(255),                             -- [型別推測]  (BARE)
  FROM_USER_ID VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE,INSERT)
  LOG_USER_ID  VARCHAR2(255),                             -- [型別推測]  (BARE)
  OU_ID        VARCHAR2(5),                               -- 需求單位  (ALIAS,BARE,INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (ALIAS,BARE,INSERT)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (BARE)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (ALIAS,BARE,INSERT)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_NAME    VARCHAR2(255)                              -- [型別推測]  (BARE)
);

-- IAMCO_APPLY_PERM_COPY_LOG
--   來源：從程式碼 SQL 回推（13 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_PERM_COPY_LOG (
  APPLY_NO     VARCHAR2(255),                             -- [型別推測]  (INSERT)
  AP_ID        VARCHAR2(10),                              -- 應用系統代號  (INSERT)
  COPY_TYPE    VARCHAR2(255),                             -- [型別推測]  (INSERT)
  CREATE_DATE  DATE,                                      -- 建立日期  (INSERT)
  CREATE_USER  VARCHAR2(15),                              -- 建立人員  (INSERT)
  FROM_USER_ID VARCHAR2(255),                             -- [型別推測]  (INSERT)
  LOG_DATE     DATE,                                      -- 本次異動日期  (INSERT)
  LOG_USER     VARCHAR2(15),                              -- 本次異動人員  (INSERT)
  OU_ID        VARCHAR2(5),                               -- 需求單位  (INSERT)
  TXT_DATE     DATE,                                      -- 異動日期  (INSERT)
  TXT_MARK     VARCHAR2(10),                              -- 紀錄類型  (INSERT)
  TXT_USER     VARCHAR2(15),                              -- 異動人員  (INSERT)
  USER_ID      VARCHAR2(255)                              -- [型別推測]  (INSERT)
);

-- IAMCO_APPLY_USER
--   來源：從程式碼 SQL 回推（30 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_APPLY_USER (
  APPLY_NO      VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  APPRO_LEVEL   VARCHAR2(255),                            -- [型別推測]  (BARE,INSERT)
  AP_ID         VARCHAR2(10),                             -- 應用系統代號  (BARE,INSERT)
  BRANCH_CODE   VARCHAR2(1),                              -- 業務組別  (BARE,INSERT)
  CREATE_DATE   DATE,                                     -- 建立日期  (INSERT)
  CREATE_USER   VARCHAR2(15),                             -- 建立人員  (INSERT)
  DECIDE_DATE   DATE,                                     -- [型別依命名推測]  (UPDATE)
  DECIDE_MARK   VARCHAR2(255),                            -- [型別推測]  (UPDATE)
  EDATE         VARCHAR2(255),                            -- [型別推測]  (ALIAS)
  GIAM_TO_CDATE VARCHAR2(255),                            -- [型別推測]  (BARE)
  MGR_ID        VARCHAR2(255),                            -- [型別推測]  (BARE,INSERT)
  MGR_USER_ID   VARCHAR2(255),                            -- [型別推測]  (ALIAS)
  OU_ID         VARCHAR2(5),                              -- 需求單位  (ALIAS,BARE,INSERT)
  PIN_CODE      VARCHAR2(255),                            -- [型別推測]  (BARE)
  PRINTER_GROUP VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  PRSN_ID       VARCHAR2(255),                            -- [型別推測]  (BARE)
  SDATE         VARCHAR2(255),                            -- [型別推測]  (ALIAS)
  TXT_DATE      DATE,                                     -- 異動日期  (INSERT,UPDATE)
  TXT_USER      VARCHAR2(15),                             -- 異動人員  (INSERT)
  TXT_USER_ID   VARCHAR2(255),                            -- [型別推測]  (UPDATE)
  USER_DESC     VARCHAR2(255),                            -- [型別推測]  (ALIAS)
  USER_EMAIL    VARCHAR2(255),                            -- [型別推測]  (BARE,INSERT)
  USER_ID       VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_KIND     VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_NAME     VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  VALID_E_DATE  DATE,                                     -- [型別依命名推測]  (BARE,INSERT)
  VALID_S_DATE  DATE,                                     -- [型別依命名推測]  (BARE,INSERT)
  WLIST_E_DATE  DATE,                                     -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  WLIST_MARK    VARCHAR2(255),                            -- [型別推測]  (ALIAS,BARE,INSERT)
  WLIST_S_DATE  DATE                                      -- [型別依命名推測]  (ALIAS,BARE,INSERT)
);

-- IAMCO_RULE_ACCT
--   來源：從程式碼 SQL 回推（10 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_RULE_ACCT (
  AP_ID                 VARCHAR2(10),                     -- 應用系統代號  (BARE,INSERT)
  CREATE_DATE           DATE,                             -- 建立日期  (INSERT)
  CREATE_USER           VARCHAR2(15),                     -- 建立人員  (INSERT)
  ID_DISABLE_IN_DAYS    NUMBER(10),                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  ID_LOCK_IN_CONT_TIMES NUMBER(10),                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  ID_UNLOCK_IN_MINS     VARCHAR2(255),                    -- [型別推測]  (BARE,INSERT,UPDATE)
  PASS_CHANGE_IN_DAYS   NUMBER(10),                       -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  TXT_DATE              DATE,                             -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_USER              VARCHAR2(15),                     -- 異動人員  (BARE,INSERT,UPDATE)
  USER_ID_MIN_LEN       NUMBER(10)                        -- [型別依命名推測]  (BARE,INSERT,UPDATE)
);

-- IAMCO_RULE_ACCT_LOG
--   來源：從程式碼 SQL 回推（13 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_RULE_ACCT_LOG (
  AP_ID                 VARCHAR2(10),                     -- 應用系統代號  (INSERT)
  CREATE_DATE           DATE,                             -- 建立日期  (INSERT)
  CREATE_USER           VARCHAR2(15),                     -- 建立人員  (INSERT)
  ID_DISABLE_IN_DAYS    NUMBER(10),                       -- [型別依命名推測]  (INSERT)
  ID_LOCK_IN_CONT_TIMES NUMBER(10),                       -- [型別依命名推測]  (INSERT)
  ID_UNLOCK_IN_MINS     VARCHAR2(255),                    -- [型別推測]  (INSERT)
  LOG_DATE              DATE,                             -- 本次異動日期  (INSERT)
  LOG_USER              VARCHAR2(15),                     -- 本次異動人員  (INSERT)
  PASS_CHANGE_IN_DAYS   NUMBER(10),                       -- [型別依命名推測]  (INSERT)
  TXT_DATE              DATE,                             -- 異動日期  (INSERT)
  TXT_MARK              VARCHAR2(10),                     -- 紀錄類型  (INSERT)
  TXT_USER              VARCHAR2(15),                     -- 異動人員  (INSERT)
  USER_ID_MIN_LEN       NUMBER(10)                        -- [型別依命名推測]  (INSERT)
);

-- IAMCO_RULE_LWOD
--   來源：從程式碼 SQL 回推（9 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_RULE_LWOD (
  LWOD                 VARCHAR2(255),                     -- [型別推測]  (BARE,UPDATE)
  PASS_MIN_LEN         NUMBER(10),                        -- [型別依命名推測]  (BARE,UPDATE)
  PASS_MIX_CHAR_NUM    VARCHAR2(255),                     -- [型別推測]  (BARE,UPDATE)
  PASS_NO_DEFAULT      VARCHAR2(255),                     -- [型別推測]  (BARE,UPDATE)
  PASS_NO_SAME_ID_NAME VARCHAR2(255),                     -- [型別推測]  (BARE,UPDATE)
  PASS_NO_SAME_TIMES   NUMBER(10),                        -- [型別依命名推測]  (BARE,UPDATE)
  PASS_NO_SPEC_CHAR    VARCHAR2(255),                     -- [型別推測]  (BARE,UPDATE)
  TXT_DATE             DATE,                              -- 異動日期  (BARE,UPDATE)
  TXT_USER             VARCHAR2(15)                       -- 異動人員  (BARE,UPDATE)
);

-- IAMCO_RULE_LWOD_LOG
--   來源：從程式碼 SQL 回推（14 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_RULE_LWOD_LOG (
  CREATE_DATE          DATE,                              -- 建立日期  (INSERT)
  CREATE_USER          VARCHAR2(15),                      -- 建立人員  (INSERT)
  LOG_DATE             DATE,                              -- 本次異動日期  (INSERT)
  LOG_USER             VARCHAR2(15),                      -- 本次異動人員  (INSERT)
  LWOD                 VARCHAR2(255),                     -- [型別推測]  (INSERT)
  PASS_MIN_LEN         NUMBER(10),                        -- [型別依命名推測]  (INSERT)
  PASS_MIX_CHAR_NUM    VARCHAR2(255),                     -- [型別推測]  (INSERT)
  PASS_NO_DEFAULT      VARCHAR2(255),                     -- [型別推測]  (INSERT)
  PASS_NO_SAME_ID_NAME VARCHAR2(255),                     -- [型別推測]  (INSERT)
  PASS_NO_SAME_TIMES   NUMBER(10),                        -- [型別依命名推測]  (INSERT)
  PASS_NO_SPEC_CHAR    VARCHAR2(255),                     -- [型別推測]  (INSERT)
  TXT_DATE             DATE,                              -- 異動日期  (INSERT)
  TXT_MARK             VARCHAR2(10),                      -- 紀錄類型  (INSERT)
  TXT_USER             VARCHAR2(15)                       -- 異動人員  (INSERT)
);

-- IAMCO_USER_EXTER
--   來源：從程式碼 SQL 回推（17 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_EXTER (
  CREATE_DATE    DATE,                                    -- 建立日期  (BARE,INSERT)
  CREATE_USER    VARCHAR2(15),                            -- 建立人員  (ALIAS,BARE,INSERT)
  LEAVE_DATE     DATE,                                    -- [型別依命名推測]  (BARE,INSERT,UPDATE)
  LEAVE_KIND     VARCHAR2(255),                           -- [型別推測]  (BARE,INSERT,UPDATE)
  LOG_USER_ID    VARCHAR2(255),                           -- [型別推測]  (BARE)
  OLD_LEAVE_DATE DATE,                                    -- [型別依命名推測]  (BARE)
  OLD_LEAVE_KIND VARCHAR2(255),                           -- [型別推測]  (BARE)
  OLD_OU_ID      VARCHAR2(255),                           -- [型別推測]  (BARE)
  OU_ID          VARCHAR2(5),                             -- 需求單位  (BARE,INSERT,UPDATE)
  PROC_DATE      DATE,                                    -- [型別依命名推測]  (BARE)
  PROC_MARK      VARCHAR2(255),                           -- [型別推測]  (BARE)
  PROC_USER      VARCHAR2(255),                           -- [型別推測]  (BARE)
  P_ROW_ID       VARCHAR2(255),                           -- [型別推測]  (BARE)
  TXT_DATE       DATE,                                    -- 異動日期  (ALIAS,BARE,INSERT,UPDATE)
  TXT_MARK       VARCHAR2(10),                            -- 紀錄類型  (BARE)
  TXT_USER       VARCHAR2(15),                            -- 異動人員  (BARE,INSERT,UPDATE)
  USER_ID        VARCHAR2(255)                            -- [型別推測]  (BARE,INSERT)
);

-- IAMCO_USER_EXTER_LOG
--   來源：從程式碼 SQL 回推（14 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMCO_USER_EXTER_LOG (
  CREATE_DATE DATE,                                       -- 建立日期  (INSERT)
  CREATE_USER VARCHAR2(15),                               -- 建立人員  (INSERT)
  LEAVE_DATE  DATE,                                       -- [型別依命名推測]  (INSERT)
  LEAVE_KIND  VARCHAR2(255),                              -- [型別推測]  (INSERT)
  LOG_DATE    DATE,                                       -- 本次異動日期  (INSERT)
  LOG_USER    VARCHAR2(15),                               -- 本次異動人員  (INSERT)
  OU_ID       VARCHAR2(5),                                -- 需求單位  (INSERT)
  PROC_DATE   DATE,                                       -- [型別依命名推測]  (INSERT)
  PROC_MARK   VARCHAR2(255),                              -- [型別推測]  (INSERT)
  PROC_USER   VARCHAR2(255),                              -- [型別推測]  (INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (INSERT)
  TXT_MARK    VARCHAR2(10),                               -- 紀錄類型  (INSERT)
  TXT_USER    VARCHAR2(15),                               -- 異動人員  (INSERT)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (INSERT)
);

-- IAMNO_BPM_USER_ORG
--   來源：從程式碼 SQL 回推（12 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_BPM_USER_ORG (
  BRANCH_CODE  VARCHAR2(1),                               -- 業務組別  (ALIAS)
  HR_OU_ID     VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE)
  HR_OU_NAME   VARCHAR2(255),                             -- [型別推測]  (ALIAS)
  MGR_ID       VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE)
  MGR_NAME     VARCHAR2(255),                             -- [型別推測]  (ALIAS)
  NOCYCLE      VARCHAR2(255),                             -- [型別推測]  (BARE)
  ORG_LEVEL_ID VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE)
  ORG_NAME     VARCHAR2(255),                             -- [型別推測]  (ALIAS)
  OU_ID        VARCHAR2(5),                               -- 需求單位  (ALIAS)
  OU_NAME      VARCHAR2(255),                             -- [型別推測]  (ALIAS)
  USER_ID      VARCHAR2(255),                             -- [型別推測]  (ALIAS,BARE)
  USER_NAME    VARCHAR2(255)                              -- [型別推測]  (ALIAS)
);

-- IAMNO_BULLETIN
--   來源：從程式碼 SQL 回推（26 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_BULLETIN (
  CLOSE_COUNTDOWN  VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  CODE             VARCHAR2(255),                         -- [型別推測]  (BARE)
  CODE_CNAME       VARCHAR2(255),                         -- [型別推測]  (BARE)
  CONTENT          VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  DATA_TYPE        VARCHAR2(4),                           -- 資料類別  (BARE)
  DISPLAY_TYPE     VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  EFFECTIVE_E_DATE DATE,                                  -- [型別依命名推測]  (BARE)
  EFFECTIVE_S_DATE DATE,                                  -- [型別依命名推測]  (BARE)
  GIAM_TO_CDATE    VARCHAR2(255),                         -- [型別推測]  (BARE)
  IS_TOP           VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  IWP              VARCHAR2(255),                         -- [型別推測]  (BARE)
  LIMIT_READ_MARK  VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  MED3             VARCHAR2(255),                         -- [型別推測]  (BARE)
  MSG_SEQ          NUMBER(10),                            -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  PROC_URL         VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SUBJECT          VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SUB_SYS          VARCHAR2(10),                          -- 子系統代號  (BARE)
  SYSTEM_CODE      VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SYSTEM_NAME      VARCHAR2(255),                         -- [型別推測]  (BARE)
  TOP_ORDER        NUMBER(10),                            -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  TXT_DATE         DATE,                                  -- 異動日期  (ALIAS,BARE,INSERT,UPDATE)
  TXT_STATUS       VARCHAR2(255),                         -- [型別推測]  (BARE)
  TXT_USER_ID      VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  URL_BUTTON_NAME  VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  VALID_E_DATE     DATE,                                  -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  VALID_S_DATE     DATE                                   -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
);

-- IAMNO_BULLETIN_ATT
--   來源：從程式碼 SQL 回推（6 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_BULLETIN_ATT (
  ATT_SEQ          NUMBER(10),                            -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  EFFECTIVE_E_DATE DATE,                                  -- [型別依命名推測]  (ALIAS)
  EFFECTIVE_S_DATE DATE,                                  -- [型別依命名推測]  (ALIAS)
  FILE_NAME        VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT)
  FILE_NO          VARCHAR2(255),                         -- [型別推測]  (ALIAS,BARE,INSERT)
  MSG_SEQ          NUMBER(10)                             -- [型別依命名推測]  (ALIAS,BARE,INSERT)
);

-- IAMNO_BULLETIN_USER_CTRL
--   來源：從程式碼 SQL 回推（8 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_BULLETIN_USER_CTRL (
  BRANCH_CODE      VARCHAR2(1),                           -- 業務組別  (BARE)
  DISPLAY_OFF_MARK VARCHAR2(255),                         -- [型別推測]  (BARE)
  FIRST_READ_TIME  DATE,                                  -- [型別依命名推測]  (BARE,UPDATE)
  LAST_READ_TIME   DATE,                                  -- [型別依命名推測]  (BARE,UPDATE)
  MSG_SEQ          NUMBER(10),                            -- [型別依命名推測]  (BARE)
  READ_TIMES       NUMBER(10),                            -- [型別依命名推測]  (BARE,UPDATE)
  USER_ID          VARCHAR2(255),                         -- [型別推測]  (BARE)
  VALID_S_DATE     DATE                                   -- [型別依命名推測]  (BARE)
);

-- IAMNO_DELEGATE
--   來源：從程式碼 SQL 回推（5 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_DELEGATE (
  AGENT_USER_ID  VARCHAR2(255),                           -- [型別推測]  (ALIAS)
  REVIEW_ORDER   NUMBER(10),                              -- [型別依命名推測]  (ALIAS)
  REVIEW_USER_ID VARCHAR2(255),                           -- [型別推測]  (ALIAS)
  VALID_E_DATE   DATE,                                    -- [型別依命名推測]  (ALIAS)
  VALID_S_DATE   DATE                                     -- [型別依命名推測]  (ALIAS)
);

-- IAMNO_JOINT_REVIEW_LIST
--   來源：從程式碼 SQL 回推（17 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_JOINT_REVIEW_LIST (
  ADD_TIME            DATE,                               -- [型別依命名推測]  (INSERT)
  APPLY_NO            VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  AUTH_OU_ID          VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  DECIDE_MARK         VARCHAR2(255),                      -- [型別推測]  (INSERT,UPDATE)
  EXEC_BRANCH_CODE    VARCHAR2(255),                      -- [型別推測]  (INSERT,UPDATE)
  EXEC_OU_ID          VARCHAR2(255),                      -- [型別推測]  (INSERT,UPDATE)
  EXEC_USER_ID        VARCHAR2(255),                      -- [型別推測]  (INSERT,UPDATE)
  FORM_TYPE           VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  REVIEW_BRANCH_CODE  VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  REVIEW_COMMENT      VARCHAR2(255),                      -- [型別推測]  (INSERT,UPDATE)
  REVIEW_DATE         DATE,                               -- [型別依命名推測]  (ALIAS,INSERT,UPDATE)
  REVIEW_MGR_ID       VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  REVIEW_ORDER        NUMBER(10),                         -- [型別依命名推測]  (ALIAS,INSERT)
  REVIEW_ORG_LEVEL_ID VARCHAR2(255),                      -- [型別推測]  (INSERT)
  REVIEW_OU_ID        VARCHAR2(255),                      -- [型別推測]  (ALIAS,INSERT)
  TXT_DATE            DATE,                               -- 異動日期  (INSERT,UPDATE)
  TXT_USER_ID         VARCHAR2(255)                       -- [型別推測]  (INSERT,UPDATE)
);

-- IAMNO_PROC_DESC
--   來源：從程式碼 SQL 回推（7 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_PROC_DESC (
  FILE_NAME   VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  OBJECT_KEY  VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  PROC_CODE   VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  PROC_DESC   VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT,UPDATE)
  SYSTEM      VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (BARE,INSERT,UPDATE)
  TXT_USER_ID VARCHAR2(255)                               -- [型別推測]  (BARE,INSERT,UPDATE)
);

-- IAMNO_REVIEW_FLOW_CTRL
--   來源：從程式碼 SQL 回推（71 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_FLOW_CTRL (
  APPLY_BRANCH_CODE       VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_DATE              DATE,                           -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  APPLY_DESC              VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_NO                VARCHAR2(255),                  -- [型別推測]  (BARE)
  APPLY_OU_ID             VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_TYPE              VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_USER_ID           VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  BUS_CODE                VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  COPY_MODE               VARCHAR2(255),                  -- [型別推測]  (BARE)
  COPY_OU_ID              VARCHAR2(255),                  -- [型別推測]  (BARE)
  COPY_USER_ID            VARCHAR2(255),                  -- [型別推測]  (BARE)
  CREATE_DATE             DATE,                           -- 建立日期  (INSERT)
  CREATE_USER_ID          VARCHAR2(255),                  -- [型別推測]  (INSERT)
  CTR                     VARCHAR2(255),                  -- [型別推測]  (BARE)
  DECIDE_DATE             DATE,                           -- [型別依命名推測]  (BARE)
  DECIDE_MARK             VARCHAR2(255),                  -- [型別推測]  (BARE)
  EDATE                   VARCHAR2(255),                  -- [型別推測]  (BARE)
  EXEC_BRANCH_CODE        VARCHAR2(255),                  -- [型別推測]  (INSERT,UPDATE)
  EXEC_USER_ID            VARCHAR2(255),                  -- [型別推測]  (BARE,INSERT,UPDATE)
  FLOW_MSG                VARCHAR2(255),                  -- [型別推測]  (INSERT,UPDATE)
  FLOW_PROC_NO            VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  FLOW_RTN_NO             VARCHAR2(255),                  -- [型別推測]  (INSERT,UPDATE)
  FLOW_VERSION            VARCHAR2(255),                  -- [型別推測]  (INSERT)
  FORM_TYPE               VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  GIAM_TO_CDATE           VARCHAR2(255),                  -- [型別推測]  (BARE)
  IAM                     VARCHAR2(255),                  -- [型別推測]  (BARE)
  ID_ENABLE               VARCHAR2(255),                  -- [型別推測]  (BARE)
  JOINT_REVIEW_MARK       VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  LOGININ                 VARCHAR2(255),                  -- [型別推測]  (INSERT)
  LOGININBRANCHCODE       VARCHAR2(255),                  -- [型別推測]  (INSERT)
  MEMO                    VARCHAR2(255),                  -- [型別推測]  (ALIAS,INSERT,UPDATE)
  MGR_OU_ID               VARCHAR2(255),                  -- [型別推測]  (BARE)
  MGR_USER_ID             VARCHAR2(255),                  -- [型別推測]  (BARE)
  MULTI_USER_MARK         VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  NEXT_REVIEW_BRANCH_CODE VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  NEXT_REVIEW_MGR_ID      VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  NEXT_REVIEW_ORDER       NUMBER(10),                     -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  NEXT_STEP_NO            VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  OU_ID                   VARCHAR2(5),                    -- 需求單位  (BARE)
  PRINTER_GROUP           VARCHAR2(255),                  -- [型別推測]  (BARE)
  RESET_PWD_MARK          VARCHAR2(255),                  -- [型別推測]  (BARE)
  REVIEW_BRANCH_CODE      VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  REVIEW_DATE             DATE,                           -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  REVIEW_MGR_ID           VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  REVIEW_ORDER            NUMBER(10),                     -- [型別依命名推測]  (ALIAS,BARE,INSERT,UPDATE)
  REVIEW_ORDER_LEVEL_ID   VARCHAR2(255),                  -- [型別推測]  (UPDATE)
  REVIEW_ORG_LEVEL_ID     VARCHAR2(255),                  -- [型別推測]  (BARE,INSERT,UPDATE)
  REVIEW_STATUS           VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  RIGHT_DESC              VARCHAR2(255),                  -- [型別推測]  (BARE)
  RIGHT_ID                VARCHAR2(255),                  -- [型別推測]  (BARE)
  RIGHT_KIND              VARCHAR2(255),                  -- [型別推測]  (BARE)
  RIGHT_NAME              VARCHAR2(255),                  -- [型別推測]  (BARE)
  RIGHT_TYPE              VARCHAR2(255),                  -- [型別推測]  (BARE)
  SDATE                   VARCHAR2(255),                  -- [型別推測]  (BARE)
  STEP_NO                 VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  SUBMIT_BRANCH_CODE      VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  SUBMIT_ORG_LEVEL_ID     VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  SUBMIT_OU_ID            VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  SUBMIT_USER_ID          VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  SYSTEM_CODE             VARCHAR2(255),                  -- [型別推測]  (BARE)
  TXT_DATE                DATE,                           -- 異動日期  (INSERT,UPDATE)
  TXT_SOURCE_ID           VARCHAR2(255),                  -- [型別推測]  (INSERT,UPDATE)
  TXT_USER_ID             VARCHAR2(255),                  -- [型別推測]  (INSERT,UPDATE)
  USER_DESC               VARCHAR2(255),                  -- [型別推測]  (BARE)
  USER_ID                 VARCHAR2(255),                  -- [型別推測]  (BARE)
  USER_KIND               VARCHAR2(255),                  -- [型別推測]  (BARE)
  USER_NAME               VARCHAR2(255),                  -- [型別推測]  (BARE)
  USER_ROLE_BRANCH_CODE   VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  WLIST_E_DATE            DATE,                           -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  WLIST_MARK              VARCHAR2(255),                  -- [型別推測]  (ALIAS,BARE,INSERT)
  WLIST_S_DATE            DATE                            -- [型別依命名推測]  (ALIAS,BARE,INSERT)
);

-- IAMNO_REVIEW_FUN_BTN
--   來源：從程式碼 SQL 回推（7 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_FUN_BTN (
  APPLY_NO    VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  BTN_ID      VARCHAR2(30),                               -- 功能按鍵代號  (BARE,INSERT)
  FUN_ID      VARCHAR2(30),                               -- 程式功能代號  (BARE,INSERT)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (BARE,INSERT)
  SYSTEM_CODE VARCHAR2(255),                              -- [型別推測]  (BARE,INSERT)
  TXT_DATE    DATE,                                       -- 異動日期  (BARE,INSERT)
  TXT_USER_ID VARCHAR2(255)                               -- [型別推測]  (BARE,INSERT)
);

-- IAMNO_REVIEW_PROC_REC
--   來源：從程式碼 SQL 回推（43 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_PROC_REC (
  ADD_TIME             DATE,                              -- [型別依命名推測]  (ALIAS,BARE,INSERT)
  AGENT_USER_ID        VARCHAR2(255),                     -- [型別推測]  (BARE)
  APPLY_DATE           DATE,                              -- [型別依命名推測]  (BARE)
  APPLY_NO             VARCHAR2(255),                     -- [型別推測]  (ALIAS,BARE,INSERT)
  BRANCH_CODE          VARCHAR2(1),                       -- 業務組別  (BARE)
  BUS_CODE             VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  CODE_CNAME           VARCHAR2(255),                     -- [型別推測]  (BARE)
  DECIDE_MARK          VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  EXEC_BRANCH_CODE     VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  EXEC_OU_ID           VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  EXEC_OU_NAME         VARCHAR2(255),                     -- [型別推測]  (BARE)
  EXEC_USER_ID         VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  EXEC_USER_NAME       VARCHAR2(255),                     -- [型別推測]  (BARE)
  FLOW_VERSION         VARCHAR2(255),                     -- [型別推測]  (INSERT)
  FORM_TYPE            VARCHAR2(255),                     -- [型別推測]  (BARE)
  GIAM_TO_CDATE        VARCHAR2(255),                     -- [型別推測]  (BARE)
  IAM                  VARCHAR2(255),                     -- [型別推測]  (BARE)
  JOINT_REVIEW_MARK    VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  JOINT_REVIEW_REASON  VARCHAR2(255),                     -- [型別推測]  (INSERT)
  MEMO                 VARCHAR2(255),                     -- [型別推測]  (INSERT)
  NEXT_REVIEW_MGR_ID   VARCHAR2(255),                     -- [型別推測]  (BARE)
  NEXT_REVIEW_ORDER    NUMBER(10),                        -- [型別依命名推測]  (BARE)
  OU_ID                VARCHAR2(5),                       -- 需求單位  (BARE)
  OU_NAME              VARCHAR2(255),                     -- [型別推測]  (BARE)
  PXX                  VARCHAR2(255),                     -- [型別推測]  (BARE)
  REVIEW_BRANCH_CODE   VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  REVIEW_COMMENT       VARCHAR2(255),                     -- [型別推測]  (ALIAS,BARE,INSERT)
  REVIEW_DATE          DATE,                              -- [型別依命名推測]  (BARE,INSERT)
  REVIEW_MGR_ID        VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  REVIEW_MGR_NAME      VARCHAR2(255),                     -- [型別推測]  (BARE)
  REVIEW_ORDER         NUMBER(10),                        -- [型別依命名推測]  (BARE,INSERT)
  REVIEW_ORDER_TYPE    VARCHAR2(255),                     -- [型別推測]  (INSERT)
  REVIEW_ORG_LEVEL_ID  VARCHAR2(255),                     -- [型別推測]  (INSERT)
  REVIEW_OU_ID         VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  REVIRW_OU_NAME       VARCHAR2(255),                     -- [型別推測]  (BARE)
  SEND_HIGHER_APPROVAL VARCHAR2(255),                     -- [型別推測]  (INSERT)
  STEP_NO              VARCHAR2(255),                     -- [型別推測]  (BARE,INSERT)
  SUBMIT_BRANCH_CODE   VARCHAR2(255),                     -- [型別推測]  (BARE)
  TXT_DATE             DATE,                              -- 異動日期  (INSERT)
  TXT_SOURCE_ID        VARCHAR2(255),                     -- [型別推測]  (INSERT)
  TXT_USER_ID          VARCHAR2(255),                     -- [型別推測]  (INSERT)
  USER_ID              VARCHAR2(255),                     -- [型別推測]  (BARE)
  USER_NAME            VARCHAR2(255)                      -- [型別推測]  (BARE)
);

-- IAMNO_REVIEW_REG_CONF
--   來源：從程式碼 SQL 回推（8 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_REG_CONF (
  BATCH_NO      VARCHAR2(255),                            -- [型別推測]  (BARE)
  CREATE_DATE   DATE,                                     -- 建立日期  (BARE)
  EDATE         VARCHAR2(255),                            -- [型別推測]  (BARE)
  GIAM_TO_CDATE VARCHAR2(255),                            -- [型別推測]  (BARE)
  MSG_SEQ       NUMBER(10),                               -- [型別依命名推測]  (BARE)
  MSG_SQL       VARCHAR2(255),                            -- [型別推測]  (BARE)
  PGM_PROC_DATE DATE,                                     -- [型別依命名推測]  (BARE)
  SDATE         VARCHAR2(255)                             -- [型別推測]  (BARE)
);

-- IAMNO_REVIEW_RGT_MST
--   來源：從程式碼 SQL 回推（26 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_RGT_MST (
  APPLY_DATE      DATE,                                   -- [型別依命名推測]  (INSERT)
  APPLY_DESC      VARCHAR2(255),                          -- [型別推測]  (ALIAS,INSERT)
  APPLY_NO        VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_STATUS    VARCHAR2(255),                          -- [型別推測]  (INSERT,UPDATE)
  APPLY_TYPE      VARCHAR2(255),                          -- [型別推測]  (INSERT)
  BRANCH_CODE     VARCHAR2(1),                            -- 業務組別  (INSERT)
  CREATE_DATE     DATE,                                   -- 建立日期  (INSERT)
  CREATE_USER_ID  VARCHAR2(255),                          -- [型別推測]  (INSERT)
  DECIDE_DATE     DATE,                                   -- [型別依命名推測]  (ALIAS,INSERT,UPDATE)
  DECIDE_MARK     VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  DECIDE_USER_ID  VARCHAR2(255),                          -- [型別推測]  (ALIAS,UPDATE)
  FORM_TYPE       VARCHAR2(255),                          -- [型別推測]  (INSERT)
  FUN_CNT         NUMBER(10),                             -- [型別依命名推測]  (ALIAS,INSERT)
  MGR_REVIEW_DATE DATE,                                   -- [型別依命名推測]  (ALIAS,UPDATE)
  MGR_USER_ID     VARCHAR2(255),                          -- [型別推測]  (ALIAS,UPDATE)
  MULTI_USER_MARK VARCHAR2(255),                          -- [型別推測]  (ALIAS,INSERT)
  PM_REVIEW_DATE  DATE,                                   -- [型別依命名推測]  (ALIAS)
  PM_USER_ID      VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  REMOVE_MARK     VARCHAR2(255),                          -- [型別推測]  (ALIAS,BARE,INSERT,UPDATE)
  REVIEW_DATE     DATE,                                   -- [型別依命名推測]  (ALIAS)
  REVIEW_USER_ID  VARCHAR2(255),                          -- [型別推測]  (ALIAS)
  ROLE_CNT        NUMBER(10),                             -- [型別依命名推測]  (ALIAS,INSERT)
  SYSTEM_CODE     VARCHAR2(255),                          -- [型別推測]  (INSERT)
  TXT_DATE        DATE,                                   -- 異動日期  (INSERT,UPDATE)
  TXT_USER_ID     VARCHAR2(255),                          -- [型別推測]  (INSERT,UPDATE)
  USER_ID         VARCHAR2(255)                           -- [型別推測]  (ALIAS,INSERT)
);

-- IAMNO_REVIEW_ROLE_FUN
--   來源：從程式碼 SQL 回推（16 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_ROLE_FUN (
  APPLY_NO           VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  APPLY_REMOVE_MARK  VARCHAR2(255),                       -- [型別推測]  (UPDATE)
  APPLY_TYPE         VARCHAR2(255),                       -- [型別推測]  (INSERT)
  DATA_TXT_MARK      VARCHAR2(255),                       -- [型別推測]  (INSERT)
  DATA_TYPE          VARCHAR2(4),                         -- 資料類別  (BARE,INSERT)
  FORM_TYPE          VARCHAR2(255),                       -- [型別推測]  (INSERT)
  MGR_OU_ID          VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  REVIEW_REMOVE_MARK VARCHAR2(255),                       -- [型別推測]  (UPDATE)
  RIGHT_DESC         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  RIGHT_ID           VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  RIGHT_KIND         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  RIGHT_NAME         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  RIGHT_TYPE         VARCHAR2(255),                       -- [型別推測]  (ALIAS,BARE,INSERT)
  SYSTEM_CODE        VARCHAR2(255),                       -- [型別推測]  (BARE,INSERT)
  TXT_DATE           DATE,                                -- 異動日期  (INSERT,UPDATE)
  TXT_USER_ID        VARCHAR2(255)                        -- [型別推測]  (INSERT,UPDATE)
);

-- IAMNO_REVIEW_USER
--   來源：從程式碼 SQL 回推（23 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_USER (
  ADD_TIME        DATE,                                   -- [型別依命名推測]  (INSERT)
  APPLY_DATE      DATE,                                   -- [型別依命名推測]  (INSERT)
  APPLY_NO        VARCHAR2(255),                          -- [型別推測]  (INSERT)
  APPLY_TYPE      VARCHAR2(255),                          -- [型別推測]  (INSERT)
  BRANCH_CODE     VARCHAR2(1),                            -- 業務組別  (INSERT)
  DECIDE_DATE     DATE,                                   -- [型別依命名推測]  (UPDATE)
  DECIDE_MARK     VARCHAR2(255),                          -- [型別推測]  (UPDATE)
  EDATE           VARCHAR2(255),                          -- [型別推測]  (INSERT)
  FORM_TYPE       VARCHAR2(255),                          -- [型別推測]  (INSERT)
  MULTI_USER_MARK VARCHAR2(255),                          -- [型別推測]  (INSERT)
  OU_ID           VARCHAR2(5),                            -- 需求單位  (INSERT)
  PRINTER_GROUP   VARCHAR2(255),                          -- [型別推測]  (INSERT)
  RESET_PWD_MARK  VARCHAR2(255),                          -- [型別推測]  (INSERT)
  SDATE           VARCHAR2(255),                          -- [型別推測]  (INSERT)
  TXT_DATE        DATE,                                   -- 異動日期  (INSERT,UPDATE)
  TXT_USER_ID     VARCHAR2(255),                          -- [型別推測]  (INSERT,UPDATE)
  USER_DESC       VARCHAR2(255),                          -- [型別推測]  (INSERT)
  USER_ID         VARCHAR2(255),                          -- [型別推測]  (INSERT)
  USER_KIND       VARCHAR2(255),                          -- [型別推測]  (INSERT)
  USER_NAME       VARCHAR2(255),                          -- [型別推測]  (INSERT)
  WLIST_E_DATE    DATE,                                   -- [型別依命名推測]  (INSERT)
  WLIST_MARK      VARCHAR2(255),                          -- [型別推測]  (INSERT)
  WLIST_S_DATE    DATE                                    -- [型別依命名推測]  (INSERT)
);

-- IAMNO_REVIEW_USER_LIST
--   來源：從程式碼 SQL 回推（13 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_REVIEW_USER_LIST (
  ADD_TIME       DATE,                                    -- [型別依命名推測]  (INSERT)
  APPLY_NO       VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  BRANCH_CODE    VARCHAR2(1),                             -- 業務組別  (ALIAS,BARE,INSERT)
  FORM_TYPE      VARCHAR2(255),                           -- [型別推測]  (INSERT)
  GIAM_TO_CDATE  VARCHAR2(255),                           -- [型別推測]  (BARE)
  MAIN_USER_MARK VARCHAR2(255),                           -- [型別推測]  (INSERT)
  OU_ID          VARCHAR2(5),                             -- 需求單位  (BARE)
  OU_NAME        VARCHAR2(255),                           -- [型別推測]  (BARE)
  SYSTEM_CODE    VARCHAR2(255),                           -- [型別推測]  (INSERT)
  TXT_DATE       DATE,                                    -- 異動日期  (INSERT)
  TXT_USER_ID    VARCHAR2(255),                           -- [型別推測]  (INSERT)
  USER_ID        VARCHAR2(255),                           -- [型別推測]  (ALIAS,BARE,INSERT)
  USER_NAME      VARCHAR2(255)                            -- [型別推測]  (BARE)
);

-- IAMNO_RLE_USER_ROLE
--   來源：從程式碼 SQL 回推（3 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_RLE_USER_ROLE (
  BRANCH_CODE VARCHAR2(1),                                -- 業務組別  (BARE)
  ROLE_ID     VARCHAR2(30),                               -- 角色代號  (BARE)
  USER_ID     VARCHAR2(255)                               -- [型別推測]  (BARE)
);

-- IAMNO_SUPPORT_USER
--   來源：從程式碼 SQL 回推（7 欄）。未建 PK，主鍵無法可靠回推。
CREATE TABLE NHI_ADMIN.IAMNO_SUPPORT_USER (
  EDATE           VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT)
  SDATE           VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT)
  SUP_BRANCH_CODE VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT)
  TXT_DATE        DATE,                                   -- 異動日期  (INSERT)
  TXT_USR_ID      VARCHAR2(255),                          -- [型別推測]  (INSERT)
  USER_DESC       VARCHAR2(255),                          -- [型別推測]  (BARE,INSERT)
  USER_ID         VARCHAR2(255)                           -- [型別推測]  (BARE,INSERT)
);
