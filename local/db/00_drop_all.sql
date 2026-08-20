-- ============================================================
-- 清空 NHI_ADMIN schema 內所有物件（只影響本機開發用的 NHI_ADMIN，
-- 不會動到 MARK_WEB 底下其他專案的資料表）
-- 用途：DDL 有調整時重建，確保資料庫狀態與 local/db/*.sql 完全一致
-- ============================================================
BEGIN
  FOR t IN (SELECT table_name FROM user_tables) LOOP
    EXECUTE IMMEDIATE 'DROP TABLE "' || t.table_name || '" CASCADE CONSTRAINTS PURGE';
  END LOOP;
  FOR s IN (SELECT sequence_name FROM user_sequences) LOOP
    EXECUTE IMMEDIATE 'DROP SEQUENCE "' || s.sequence_name || '"';
  END LOOP;
  FOR v IN (SELECT view_name FROM user_views) LOOP
    EXECUTE IMMEDIATE 'DROP VIEW "' || v.view_name || '"';
  END LOOP;
END;
/

SELECT COUNT(*) AS "剩餘資料表" FROM user_tables;
