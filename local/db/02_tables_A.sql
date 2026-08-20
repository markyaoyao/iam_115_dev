-- ============================================================
-- A 級資料表（9 張）：欄位規格直接取自 doc/*.xlsx 規格書
-- 型態對照  V->VARCHAR2   N->NUMBER   D->DATE
-- NULL 欄   N=NOT NULL   Y=可為空
-- 主鍵欄有值 -> PRIMARY KEY；僅副鍵欄有值 -> 建索引（LOG 表）
-- ============================================================

-- IAMCO_FUN  程式功能資料檔
--   來源：doc/IAMCO_FUN.xlsx（欄位規格完整，A 級信心度）
CREATE TABLE NHI_ADMIN.IAMCO_FUN (
  AP_ID          VARCHAR2(10)   NOT NULL,                                   -- 應用系統代號
  FUN_ID         VARCHAR2(30)   NOT NULL,                                   -- 程式功能代號
  FUN_NAME       VARCHAR2(100)  NOT NULL,                                   -- 程式功能名稱
  FUN_PATH       VARCHAR2(50)   NOT NULL,                                   -- 程式功能路徑
  PARENT_FUN_ID  VARCHAR2(30)   NOT NULL,                                   -- 父功能代號(上一層) / 最頂層default="ROOT" 主要是功能選單的歸屬(但是要考慮第一層的建立)與Internet、VPN的建置
  FUN_DESC       VARCHAR2(255) ,                                            -- 程式功能說明
  OU_ID          VARCHAR2(5)   ,                                            -- 需求單位
  MGR_OU_ID0     VARCHAR2(5)   ,                                            -- 暑本部之權責單位
  MGR_OU_ID1     VARCHAR2(5)   ,                                            -- 臺北業務組之權屬單位
  MGR_OU_ID2     VARCHAR2(5)   ,                                            -- 北區業務組之權屬單位
  MGR_OU_ID3     VARCHAR2(5)   ,                                            -- 中區業務組之權屬單位
  MGR_OU_ID4     VARCHAR2(5)   ,                                            -- 南區業務組之權屬單位
  MGR_OU_ID5     VARCHAR2(5)   ,                                            -- 高屏業務組之權屬單位
  MGR_OU_ID6     VARCHAR2(5)   ,                                            -- 東區業務組之權屬單位
  USED_BY        VARCHAR2(1)   ,                                            -- 使用對象註記 / 空值:全署同仁、H:署本部同仁、B:分區業務組同仁
  IS_SINGLE_AUTH VARCHAR2(1)   ,                                            -- 是否為可單一授權功能 / Y:是/其他:不是(Table Column 保留但是畫面欄位不用顯示)
  IS_VISIBLE     VARCHAR2(1)   ,                                            -- 是否顯示註記 / Y:顯示/N:隱藏功能(是否顯示於功能選單註記)
  REMOTE_CALL    VARCHAR2(20)  ,                                            -- 遠端程式呼叫介面 / 空白:新版.NET程式、LA-座落於各分區(含總局)之舊ASP程式、 IJ-IDC JAVA程式、,IN-IDC .NET程式、HJ-HC JAVA程式、HN-IDC .NET程
  REMOTE_SUB_SYS VARCHAR2(10)  ,                                            -- 遠端系統代碼
  REMOTE_FUN_ID  VARCHAR2(30)  ,                                            -- 遠端功能代碼
  SORT_ORDER     NUMBER(5)     ,                                            -- 排序
  AUDIT_TYPE     VARCHAR2(1)    NOT NULL,                                   -- 同仁稽核型態 / 整合IPM(但是畫面欄位要確認) 0-不留Log、1-留Log(原因預設)、2-留Log(留原因)、3-留Log(不留原因)
  AUDIT_LEVEL    VARCHAR2(2)   ,                                            -- 稽核層級
  AUDIT_REASON   VARCHAR2(255) ,                                            -- 稽核預設原因
  AUDIT_EXPAND1  VARCHAR2(255) ,                                            -- 稽核擴充欄位一
  AUDIT_EXPAND2  VARCHAR2(255) ,                                            -- 稽核擴充欄位二
  AUDIT_EXPAND3  VARCHAR2(255) ,                                            -- 稽核擴充欄位三
  SUB_SYS        VARCHAR2(10)  ,                                            -- 子系統代號 / AP_ID='MED3'一定要填寫
  MGR_DATA       VARCHAR2(1)   ,                                            -- 資料控管註記 / Y:要控管/其他:不用控管(控管下拉選單的資料) ICMNC0130(代碼資料作業)、ICMNC0601(檔案下載範本定義作業)、RGBxxxx(還在了解中)
  RENAME_SYS     VARCHAR2(50)  ,                                            -- 系統別欄位對應名稱 / 資料權限使用(說明SUB_SYS中文描述)
  RENAME_DATA    VARCHAR2(50)  ,                                            -- 資料類別欄位對應名稱 / 資料權限使用(說明DATA_TYPE中文描述)
  DATA_SOURCE    VARCHAR2(255) ,                                            -- 資料來源記錄說明 / 系統別=ICMCO_CODE(PXX,986) ICMNC0130=ICMCO_CODETYPE、ICMNC0601=ICMCO_DLTEMPLATE_DEF
  CREATE_DATE    DATE           DEFAULT SYSDATE NOT NULL,                   -- 建立日期 / YYYMMDD HHMISS
  CREATE_USER    VARCHAR2(15)   NOT NULL,                                   -- 建立人員
  TXT_DATE       DATE           NOT NULL,                                   -- 異動日期 / YYYMMDD HHMISS
  TXT_USER       VARCHAR2(15)   NOT NULL,                                   -- 異動人員 / SYS:程式異動
  CONSTRAINT PK_IAMCO_FUN PRIMARY KEY (AP_ID, FUN_ID)
);

-- IAMCO_ROLE  角色資料檔
--   來源：doc/IAMCO_ROLE.xlsx（欄位規格完整，A 級信心度）
CREATE TABLE NHI_ADMIN.IAMCO_ROLE (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  ROLE_NAME   VARCHAR2(100)  NOT NULL,                                      -- 角色名稱
  BRANCH_CODE VARCHAR2(1)    DEFAULT '0' NOT NULL,                          -- 業務組別 / 預設是 0:署本部; ROLE_TYPE=2時，必填
  ROLE_DESC   VARCHAR2(255) ,                                               -- 角色說明
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  CONSTRAINT PK_IAMCO_ROLE PRIMARY KEY (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID)
);

-- IAMCO_ROLE_FUN  角色功能權限資料檔
--   來源：doc/IAMCO_ROLE_FUN.xlsx（欄位規格完整，A 級信心度）
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  CONSTRAINT PK_IAMCO_ROLE_FUN PRIMARY KEY (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID)
);

-- IAMCO_ROLE_FUN_BTN  角色功能按鍵資料檔
--   來源：doc/IAMCO_ROLE_FUN_BTN.xlsx（欄位規格完整，A 級信心度）
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN_BTN (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  BTN_ID      VARCHAR2(30)   NOT NULL,                                      -- 功能按鍵代號
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  CONSTRAINT PK_IAMCO_ROLE_FUN_BTN PRIMARY KEY (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID)
);

-- IAMCO_ROLE_FUN_BTN_LOG  角色功能按鍵資料紀錄檔
--   來源：doc/IAMCO_ROLE_FUN_BTN_LOG.xlsx（欄位規格完整，A 級信心度）
--   註：規格書只標副鍵未標主鍵（LOG 表每次異動追加快照），故不建 PK，改建索引
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN_BTN_LOG (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  BTN_ID      VARCHAR2(30)   NOT NULL,                                      -- 功能按鍵代號
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  TXT_MARK    VARCHAR2(10)   NOT NULL,                                      -- 紀錄類型 / I:新增;U更新;D刪除
  LOG_USER    VARCHAR2(15)   NOT NULL,                                      -- 本次異動人員
  LOG_DATE    DATE           NOT NULL                                       -- 本次異動日期
);
CREATE INDEX NHI_ADMIN.IX_IAMCO_ROLE_FUN_BTN_LOG_1 ON NHI_ADMIN.IAMCO_ROLE_FUN_BTN_LOG (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID, LOG_DATE);

-- IAMCO_ROLE_FUN_DATA  角色功能資料權限檔
--   來源：doc/IAMCO_ROLE_FUN_DATA.xlsx（欄位規格完整，A 級信心度）
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN_DATA (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  SUB_SYS     VARCHAR2(4)    NOT NULL,                                      -- 子系統代號
  DATA_TYPE   VARCHAR2(4)    NOT NULL,                                      -- 資料類別
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  CONSTRAINT PK_IAMCO_ROLE_FUN_DATA PRIMARY KEY (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE)
);

-- IAMCO_ROLE_FUN_DATA_LOG  角色功能資料權限紀錄檔
--   來源：doc/IAMCO_ROLE_FUN_DATA_LOG.xlsx（欄位規格完整，A 級信心度）
--   註：規格書只標副鍵未標主鍵（LOG 表每次異動追加快照），故不建 PK，改建索引
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN_DATA_LOG (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  SUB_SYS     VARCHAR2(4)    NOT NULL,                                      -- 子系統代號
  DATA_TYPE   VARCHAR2(4)    NOT NULL,                                      -- 資料類別
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  TXT_MARK    VARCHAR2(10)   NOT NULL,                                      -- 紀錄類型
  LOG_USER    VARCHAR2(15)   NOT NULL,                                      -- 本次異動人員
  LOG_DATE    DATE           NOT NULL                                       -- 本次異動日期
);
CREATE INDEX NHI_ADMIN.IX_IAMCO_ROLE_FUN_DATA_LOG_1 ON NHI_ADMIN.IAMCO_ROLE_FUN_DATA_LOG (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE, LOG_DATE);

-- IAMCO_ROLE_FUN_LOG  角色對應程式功能記錄檔
--   來源：doc/IAMCO_ROLE_FUN_LOG.xlsx（欄位規格完整，A 級信心度）
--   註：規格書只標副鍵未標主鍵（LOG 表每次異動追加快照），故不建 PK，改建索引
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_FUN_LOG (
  AP_ID       VARCHAR2(10)   NOT NULL,                                      -- 應用系統代號
  ROLE_TYPE   VARCHAR2(1)    DEFAULT '1' NOT NULL,                          -- 角色類型 / 1-系統預設角色、2-自訂單位角色
  OU_ID       VARCHAR2(5)    DEFAULT 'BSL0D' NOT NULL,                      -- 組織單位
  ROLE_ID     VARCHAR2(30)   NOT NULL,                                      -- 角色代號
  FUN_ID      VARCHAR2(30)   NOT NULL,                                      -- 程式功能代號
  CREATE_DATE DATE           DEFAULT SYSDATE NOT NULL,                      -- 建立日期
  CREATE_USER VARCHAR2(15)   NOT NULL,                                      -- 建立人員
  TXT_DATE    DATE           DEFAULT SYSDATE NOT NULL,                      -- 異動日期
  TXT_USER    VARCHAR2(15)   NOT NULL,                                      -- 異動人員
  TXT_MARK    VARCHAR2(10)   NOT NULL,                                      -- 紀錄類型 / I:新增;U更新;D刪除
  LOG_USER    VARCHAR2(15)   NOT NULL,                                      -- 本次異動人員
  LOG_DATE    DATE           NOT NULL                                       -- 本次異動日期
);
CREATE INDEX NHI_ADMIN.IX_IAMCO_ROLE_FUN_LOG_1 ON NHI_ADMIN.IAMCO_ROLE_FUN_LOG (AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, LOG_DATE);

-- IAMCO_ROLE_LOG  角色紀錄表
--   來源：doc/IAMCO_ROLE_LOG.xlsx（欄位規格完整，A 級信心度）
--   註：規格書只標副鍵未標主鍵（LOG 表每次異動追加快照），故不建 PK，改建索引
CREATE TABLE NHI_ADMIN.IAMCO_ROLE_LOG (
  AP_ID       VARCHAR2(10)  ,                                               -- 應用系統代號
  ROLE_ID     VARCHAR2(30)  ,                                               -- 角色代號
  ROLE_NAME   VARCHAR2(100) ,                                               -- 角色名稱
  ROLE_TYPE   VARCHAR2(1)   ,                                               -- 角色類型
  BRANCH_CODE VARCHAR2(1)   ,                                               -- 業務組別
  OU_ID       VARCHAR2(5)   ,                                               -- 組織單位
  ROLE_DESC   VARCHAR2(255) ,                                               -- 角色說明
  CREATE_DATE DATE          ,                                               -- 建立日期
  CREATE_USER VARCHAR2(15)  ,                                               -- 建立人員
  TXT_DATE    DATE          ,                                               -- 異動日期
  TXT_USER    VARCHAR2(15)  ,                                               -- 異動人員
  TXT_MARK    VARCHAR2(10)  ,                                               -- 紀錄類型 / I:新增;U更新;D刪除
  LOG_USER    VARCHAR2(15)   NOT NULL,                                      -- 本次異動人員
  LOG_DATE    DATE           NOT NULL                                       -- 本次異動日期
);
CREATE INDEX NHI_ADMIN.IX_IAMCO_ROLE_LOG_1 ON NHI_ADMIN.IAMCO_ROLE_LOG (AP_ID, ROLE_ID, ROLE_TYPE, OU_ID, LOG_DATE);
