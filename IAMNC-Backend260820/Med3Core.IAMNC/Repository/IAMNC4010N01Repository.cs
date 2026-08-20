using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC4010N01Repository : IIAMNC4010N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2050N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC4010N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC2050N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 公告事項序號
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetMsgSeq()
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetMsgSeq");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"     SELECT IAMNO_BULLETIN_SEQ.Nextval AS MSGSEQ FROM DUAL ");

                return dict.FirstOrDefault()?["MSGSEQ"]?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetMsgSeq failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 讀取公告清單
        /// </summary>
        public async Task<List<BulletinListItemDto>> GetBulletinsList(BulletinQuery data)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetBulletinsListAsync");
            try
            {
                string baseSql = "";

                if (data.TypeName == "PUBLIC")
                {
                    baseSql = @"
                                SELECT 
                                    C.MSG_SEQ AS MsgSeq
                                    ,C.SYSTEM_CODE AS ApId
                                    ,D.CODE_CNAME AS ApName
                                    ,C.DISPLAY_TYPE AS DisplayType
                                    ,C.SUBJECT AS Subject
                                    ,C.VALID_S_DATE AS ValidSDate
                                    ,C.VALID_E_DATE AS ValidEDate
                                    ,C.TXT_DATE AS TxtDate
                                    ,C.IS_TOP AS IsTop
                                    ,C.TOP_ORDER AS TopOrder
                                FROM IAMNO_BULLETIN C, ICMCO_CODE D
                                WHERE C.SYSTEM_CODE = D.CODE
                                    AND D.SUB_SYS   = 'IWP'
                                    AND D.DATA_TYPE = '000'
                                    AND D.VALID_S_DATE <= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                    AND D.VALID_E_DATE >= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                    AND D.TXT_STATUS <> '3'
                                    AND (D.CODE, D.VALID_S_DATE) IN 
                                    (
                                        SELECT 
                                        CODE
                                        ,MAX(VALID_S_DATE)
                                        FROM ICMCO_CODE
                                        WHERE SUB_SYS   = 'IWP'
                                        AND DATA_TYPE = '000'
                                        AND VALID_S_DATE <= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                        AND VALID_E_DATE >= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                        AND TXT_STATUS <> '3'
                                        GROUP BY CODE
                                    )
                            ";
                }
                else if (!string.IsNullOrWhiteSpace(data.TypeName) && data.TypeName != "PUBLIC")
                {
                    baseSql = @"
                                SELECT 
                                    A.MSG_SEQ AS MsgSeq
                                    ,A.SYSTEM_CODE AS ApId
                                    ,B.SYSTEM_NAME AS ApName
                                    ,A.DISPLAY_TYPE AS DisplayType
                                    ,A.SUBJECT AS Subject
                                    ,A.VALID_S_DATE AS ValidSDate
                                    ,A.VALID_E_DATE AS ValidEDate
                                    ,A.TXT_DATE AS TxtDate
                                    ,A.IS_TOP AS IsTop
                                    ,A.TOP_ORDER AS TopOrder
                                FROM IAMNO_BULLETIN a ,IAMNO_APPLICATION b
                                WHERE a.SYSTEM_CODE = B.SYSTEM_CODE
                            ";
                }
                else
                {
                    baseSql = @"
                                SELECT A.*
                                FROM (
                                    SELECT 
                                        C.MSG_SEQ AS MsgSeq
                                        ,C.SYSTEM_CODE AS ApId
                                        ,D.CODE_CNAME AS ApName
                                        ,C.DISPLAY_TYPE AS DisplayType
                                        ,C.SUBJECT AS Subject
                                        ,A.VALID_S_DATE AS ValidSDate
                                        ,A.VALID_E_DATE AS ValidEDate
                                        ,A.TXT_DATE AS TxtDate
                                        ,C.IS_TOP AS IsTop
                                        ,C.TOP_ORDER AS TopOrder
                                    FROM IAMNO_BULLETIN C, ICMCO_CODE D
                                    WHERE C.SYSTEM_CODE = D.CODE
                                        AND D.SUB_SYS   = 'IWP'
                                        AND D.DATA_TYPE = '000'
                                        AND D.VALID_S_DATE <= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                        AND D.VALID_E_DATE >= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                        AND D.TXT_STATUS <> '3'
                                        AND (D.CODE, D.VALID_S_DATE) IN 
                                        (
                                            SELECT 
                                                CODE
                                                ,MAX(VALID_S_DATE)
                                            FROM ICMCO_CODE
                                            WHERE SUB_SYS   = 'IWP'
                                                AND DATA_TYPE = '000'
                                                AND VALID_S_DATE <= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                                AND VALID_E_DATE >= TO_DATE(TO_CHAR(SYSDATE,'YYYYMMDD'),'YYYYMMDD')
                                                AND TXT_STATUS <> '3'
                                            GROUP BY CODE
                                        )
                                    UNION
                                    SELECT 
                                        A.MSG_SEQ AS MsgSeq
                                        ,A.SYSTEM_CODE AS ApId
                                        ,B.SYSTEM_NAME AS ApName
                                        ,A.DISPLAY_TYPE AS DisplayType
                                        ,A.SUBJECT AS Subject
                                        ,A.VALID_S_DATE AS ValidSDate
                                        ,A.VALID_E_DATE AS ValidEDate
                                        ,A.TXT_DATE AS TxtDate
                                        ,A.IS_TOP AS IsTop
                                        ,A.TOP_ORDER AS TopOrder
                                    FROM IAMNO_BULLETIN A ,IAMNO_APPLICATION B
                                    WHERE A.SYSTEM_CODE = B.SYSTEM_CODE
                                ) A
                                WHERE 1 = 1
                            ";
                }

                var sql = $@"
                            SELECT 
                                A.MsgSeq
                                ,A.ApId
                                ,A.ApName
                                ,A.DisplayType
                                ,A.Subject
                                ,GIAM_TO_CDATE(A.ValidSDate) AS ValidSDate
                                ,GIAM_TO_CDATE(A.ValidEDate) AS ValidEDate
                                ,GIAM_TO_CDATE(A.TxtDate) AS TxtDate
                                ,A.IsTop
                                ,A.TopOrder
                            FROM ( {baseSql} ) A 
                            WHERE 1=1";

                var parameters = new List<OracleParameter>();

                sql += @" AND A.DisplayType = DECODE(:displaytype, '1','1', '2','2', 'X','X', A.DisplayType) ";
                parameters.Add(new OracleParameter("displaytype", data.Implement));  // ddlImplement.SelectedValue

                //系統別
                if (!string.IsNullOrWhiteSpace(data.TypeName) && data.TypeName != "PUBLIC")
                {
                    sql += " AND A.ApId = :apid";
                    parameters.Add(new OracleParameter("apid", data.TypeName));
                }

                // 公告起迄日
                if (!string.IsNullOrWhiteSpace(data.ValidateStart) && !string.IsNullOrWhiteSpace(data.ValidateEnd))
                {
                    sql += @"   AND (
                                    A.ValidSDate BETWEEN :validsdate AND :validedate
                                    OR A.ValidEDate BETWEEN:validsdate AND :validedate
                                )
                        ";
                    parameters.Add(new OracleParameter("validsdate", _dateExtentions.ConverToGregorianYear(data.ValidateStart)));
                    parameters.Add(new OracleParameter("validedate", _dateExtentions.ConverToGregorianYear(data.ValidateEnd)));
                }

                // 是否有效：系統日需落在有效區間
                if (data.OnlyCurrentValid)
                {
                    sql += " AND SYSDATE BETWEEN A.ValidSDate AND A.ValidEDate";
                }

                // 排序方式
                if (string.Equals(data.DisplayOrder, "A", StringComparison.OrdinalIgnoreCase))
                {
                    sql += " ORDER BY A.TxtDate DESC";
                }
                else
                {
                    sql += " ORDER BY A.IsTop, A.TxtDate, A.TopOrder";
                }

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetBulletinsListAsync");

                return dictList.Select(d => _entityHelper.Convert<BulletinListItemDto>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetBulletinsListAsync 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 讀取單筆資料
        /// </summary>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        public async Task<BulletinsEntity?> GetBulletins(string msgseq)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetBulletinsAsync");
            try
            {
                const string sql = @" 
                                        select 
                                            MSG_SEQ AS MsgSeq
                                            ,SYSTEM_CODE AS ApId
                                            ,SUBJECT AS Subject
                                            ,CONTENT AS Content
                                            ,GIAM_TO_CDATE(VALID_S_DATE) AS ValidSDate
                                            ,GIAM_TO_CDATE(VALID_E_DATE) AS ValidEDate
                                            ,DISPLAY_TYPE AS DisplayType
                                            ,IS_TOP AS IsTop
                                            ,TOP_ORDER AS TopOrder
                                            ,GIAM_TO_CDATE(TXT_DATE) AS TxtDate
                                            ,TXT_USER_ID AS TxtUsrId
                                            ,PROC_URL AS ProcUrl
                                            ,URL_BUTTON_NAME AS UrlButtonName
                                            ,LIMIT_READ_MARK AS LimitReadMark
                                            ,CLOSE_COUNTDOWN AS CloseCountdown
                                        FROM IAMNO_BULLETIN 
                                        WHERE (MSG_SEQ = :msgseq) ";

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("msgseq", msgseq));

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetBulletinsAsync");

                return dictList.Select(d => _entityHelper.Convert<BulletinsEntity>(d)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetBulletinsAsync 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得檔案
        /// </summary>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        public async Task<List<BulletinAttachmentEntity>> GetBulletinsAtt(string msgseq)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetBulletinsAttAsync");
            try
            {
                const string sql = @" 
                                    SELECT
                                        MSG_SEQ AS MsgSeq
                                        ,ATT_SEQ AS AttSeq
                                        ,FILE_NO AS FileNo
                                        ,FILE_NAME AS FileName
                                    FROM IAMNO_BULLETIN_ATT 
                                    WHERE (msg_seq = :msgseq) ";

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("msgseq", msgseq));

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetBulletinsAttAsync");

                return dictList.Select(d => _entityHelper.Convert<BulletinAttachmentEntity>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetBulletinsAttAsync 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增公告事項
        /// </summary>
        /// <param name="msgseq"></param>
        /// <param name="request"></param>
        /// <param name="reviewFlow"></param>
        /// <returns></returns>
        public async Task<bool> InsertBulletiInfo(string msgseq, BulletinInsertEntity bulletin, List<BulletinAttachmentEntity> bulletinatt)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertBulletiInfoAsync");
            using (ScopeContext.PushProperty("InsertBulletiInfoAsync", "新增公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await InsertBullet(conn, tran, msgseq, bulletin);

                        foreach (var item in bulletinatt)
                            await InsertBulletAtt(conn, tran, msgseq, item);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertBulletiInfoAsync 新增公告事項 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新公告事項
        /// </summary>
        /// <param name="msgseq"></param>
        /// <param name="request"></param>
        /// <param name="reviewFlow"></param>
        /// <returns></returns>
        public async Task<bool> UpdateBulletiInfo(BulletinUpdateEntity bulletin, List<BulletinAttachmentEntity> bulletinatt)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateBulletiInfoAsync");
            using (ScopeContext.PushProperty("UpdateBulletiInfoAsync", "更新公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await UpdateBullet(conn, tran, bulletin);
                        await DeleteBulletAtt(conn, tran, bulletin.MsgSeq);

                        foreach (var item in bulletinatt)
                            await InsertBulletAtt(conn, tran, bulletin.MsgSeq, item);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateBulletiInfoAsync 更新公告事項 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除公告事項
        /// </summary>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        public async Task<bool> DeleteBulletiInfo(string msgseq)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateBulletiInfoAsync");
            using (ScopeContext.PushProperty("UpdateBulletiInfoAsync", "更新公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await DeleteBulletAtt(conn, tran, msgseq);
                        await DeleteBulletUserCter(conn, tran, msgseq);
                        await DeleteBullet(conn, tran, msgseq);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateBulletiInfoAsync 更新公告事項 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增主檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="msgseq"></param>
        /// <param name="bulletin"></param>
        /// <returns></returns>
        private async Task InsertBullet(OracleConnection connection, OracleTransaction transaction, string msgseq, BulletinInsertEntity bulletin)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertBulletinAsync");

            try
            {
                const string sql = @"
                                INSERT INTO IAMNO_BULLETIN (
                                    MSG_SEQ
                                    ,SYSTEM_CODE
                                    ,SUBJECT
                                    ,CONTENT
                                    ,VALID_S_DATE
                                    ,VALID_E_DATE
                                    ,DISPLAY_TYPE
                                    ,IS_TOP
                                    ,TOP_ORDER
                                    ,TXT_DATE
                                    ,TXT_USER_ID
                                    ,PROC_URL
                                    ,URL_BUTTON_NAME
                                    ,LIMIT_READ_MARK
                                    ,CLOSE_COUNTDOWN
                                )
                                VALUES (
                                    :msgseq,
                                    :apid,
                                    :subject,
                                    :content,
                                    :validsdate,
                                    :validedate,
                                    :displaytype,
                                    :istop,
                                    :toptoder,
                                    SYSDATE,
                                    :txtuserid,
                                    :procurl,
                                    :urlbuttonname,
                                    :limitreadmark,
                                    :closecountdown
                                )";

                var param = new
                {
                    msgseq = msgseq,                 // 公告流水號 (PK)
                    apid = bulletin.ApId,                   // 系統別
                    subject = bulletin.Subject,                // 公告主旨
                    content = bulletin.Content,                // 公告內容
                    validsdate = _dateExtentions.ConverToGregorianYear(bulletin.ValidSDate),             // yyyy/MM/dd
                    validedate = _dateExtentions.ConverToGregorianYear(bulletin.ValidEDate),             // yyyy/MM/dd
                    displaytype = bulletin.DisplayType,            // 呈現方式代碼
                    istop = (string.IsNullOrEmpty(bulletin.IsTop) ? "N" : "Y"),                  // 是否置頂 ('Y'/'N')
                    toptoder = bulletin.TopOrder,               // 置頂排序
                    txtuserid = bulletin.TxtUsrId,               // 建立者ID
                    procurl = bulletin.ProcUrl,                // 作業連結網址
                    urlbuttonname = bulletin.UrlButtonName,          // 連結按鈕名稱
                    limitreadmark = bulletin.LimitReadMark,          // 公告閱讀對象限制註記
                    closecountdown = bulletin.CloseCountdown          // 關閉視窗倒數秒數
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertBulletinAsync 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增檔案
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="msgseq"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private async Task InsertBulletAtt(OracleConnection connection, OracleTransaction transaction, string msgseq, BulletinAttachmentEntity data)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteBulletAttinAsync");

            try
            {
                const string sql = @"   INSERT INTO IAMNO_BULLETIN_ATT 
                                        (
                                            MSG_SEQ 
                                            ,ATT_SEQ 
                                            ,FILE_NO 
                                            ,FILE_NAME
                                        ) 
                                        VALUES
                                        (
                                            :msgseq 
                                            ,:attseq 
                                            ,:fileno 
                                            ,:filename
                                        )";

                var param = new
                {
                    msgseq = msgseq,
                    attseq = data.AttSeq,
                    fileno = data.FileNo,
                    filename = data.FileName
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteBulletAttinAsync 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 刪除IAMNO_BULLETIN_ATT
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        private async Task DeleteBulletAtt(OracleConnection connection, OracleTransaction transaction, string msgseq)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteBulletAttinAsync");

            try
            {
                const string sql = @" DELETE FROM IAMNO_BULLETIN_ATT WHERE MSG_SEQ = :msgseq";

                var param = new
                {
                    msgseq = msgseq,
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteBulletAttinAsync 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 刪除IAMNO_BULLETIN_USER_CTRL
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        private async Task DeleteBulletUserCter(OracleConnection connection, OracleTransaction transaction, string msgseq)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteBulletAttinAsync");

            try
            {
                const string sql = @" DELETE FROM IAMNO_BULLETIN_USER_CTRL WHERE MSG_SEQ = :msgseq";

                var param = new
                {
                    msgseq = msgseq,
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteBulletAttinAsync 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 刪除IAMNO_BULLETIN
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="msgseq"></param>
        /// <param name="attseq"></param>
        /// <returns></returns>
        private async Task DeleteBullet(OracleConnection connection, OracleTransaction transaction, string msgseq, string? attseq = null)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteBulletinAsync");

            try
            {
                string sql = @" DELETE FROM IAMNO_BULLETIN WHERE MSG_SEQ = :msgseq";

                if (!string.IsNullOrEmpty(attseq))
                {
                    sql += @" and ATT_SEQ=:attseq";
                }

                var param = new
                {
                    msgseq = msgseq,
                    attseq = attseq
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteBulletinAsync 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 更新IAMNO_BULLETIN
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task UpdateBullet(OracleConnection connection, OracleTransaction transaction, BulletinUpdateEntity entity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateBulletinAsync");

            try
            {
                const string sql = @" 
                                    UPDATE IAMNO_BULLETIN
                                       SET SUBJECT = :subject,
                                           CONTENT = :content,
                                           DISPLAY_TYPE = :displaytype,
                                           VALID_S_DATE = :validsdate,
                                           VALID_E_DATE = :validedate,
                                           IS_TOP = :istop,
                                           TOP_ORDER = :toporder,
                                           SYSTEM_CODE = :apid,
                                           TXT_USER_ID = :txtusrid,
                                           TXT_DATE = SYSDATE,
                                           PROC_URL = :procurl,
                                           URL_BUTTON_NAME  = :urlbuttonname,
                                           LIMIT_READ_MARK  = :limitreadmark,
                                           CLOSE_COUNTDOWN  = :closecountdown
                                     WHERE MSG_SEQ = :msgseq
                                    ";

                var param = new
                {
                    subject = entity.Subject,
                    content = entity.Content,
                    displaytype = entity.DisplayType,
                    validsdate = _dateExtentions.ConverToGregorianYear(entity.ValidSDate),    // yyyy/MM/dd
                    validedate = _dateExtentions.ConverToGregorianYear(entity.ValidEDate),    // yyyy/MM/dd
                    istop = (string.IsNullOrEmpty(entity.IsTop) ? "N" : "Y"),
                    toporder = entity.TopOrder,
                    apid = entity.ApId,
                    txtusrid = entity.TxtUsrId,
                    procurl = entity.ProcUrl,
                    urlbuttonname = entity.UrlButtonName,
                    limitreadmark = entity.LimitReadMark,
                    closecountdown = entity.CloseCountdown,
                    msgseq = entity.MsgSeq
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateBulletinAsync 寫入失敗");
                throw;
            }
        }
    }
}
