-- ============================================================
-- 序號物件
-- 來源：程式碼中出現 .nextval 的兩個 sequence
-- ============================================================

-- 申請單號流水號
--   用法：IAMNC2020N01Repository
--   LPAD(IAMNO_APPLY_SEQ_NO.nextval, 8, '0')  → 補零成 8 碼接在申請單號後
CREATE SEQUENCE NHI_ADMIN.IAMNO_APPLY_SEQ_NO
  START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;

-- 公告訊息流水號
--   用法：SELECT IAMNO_BULLETIN_SEQ.Nextval AS MSGSEQ FROM DUAL
CREATE SEQUENCE NHI_ADMIN.IAMNO_BULLETIN_SEQ
  START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;
