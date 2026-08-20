using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC0003;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;
using System.Transactions;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC0003N01Repository : IIAMNC0003N01Repository
    {
        protected static readonly NLog.Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC0003N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC0003N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC0003N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public async Task<List<BullientDataDto>> GetBullientData(BullientDataQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetBullientData");
            try
            {

                StringBuilder sql = new();
                //var parameters = new DynamicParameters();

                var parameters = new List<OracleParameter>();

                //displayType呈現方式，1.公告列表（預設）、2.POPUP視窗
                sql.Append(@"
                            SELECT 
                                a.MSG_SEQ	as	MsgSeq,
                                a.SYSTEM_CODE	as	SystemCode,
                                a.SUBJECT	as	Subject,
                                a.CONTENT	as	EncodeContent,
                                GIAM_TO_CDATE(a.VALID_S_DATE)	as	ValidStrartDate,
                                GIAM_TO_CDATE(a.VALID_E_DATE)	as	ValidEndDate,
                                a.DISPLAY_TYPE	as	DisplayType,
                                a.IS_TOP	as	IsTop,
                                a.TOP_ORDER	as	TopOrder,
                                GIAM_TO_CDATE(a.TXT_DATE)	as	TxtDate,
                                a.TXT_USER_ID	as	TxtUserId,
                                a.PROC_URL	as	ProcessUrl,
                                a.URL_BUTTON_NAME	as	UrlButtonName,
                                a.LIMIT_READ_MARK	as	LimitReadMark,
                                a.CLOSE_COUNTDOWN	as	CloseCountdown,
                                decode(a.system_code,'PUBLIC','通用公告',b.system_name) System_name,
                                GIAM_TO_CDATE(b.EFFECTIVE_S_DATE)	as	EffectiveStartDate,
                                GIAM_TO_CDATE(b.EFFECTIVE_E_DATE)	as	EffectiveEndDate
                            FROM IAMNO_BULLETIN a,IAMNO_APPLICATION b 
                            WHERE a.system_code = b.system_code 
                                AND  (a.system_code='PUBLIC' OR a.system_code=:systemCode)     
                                -- AND  a.display_type=DECODE('1','',a.display_type,'1')   ");

                parameters.Add(new OracleParameter("systemCode", query.SystemCode));

                if (query.IsCurrentActive)
                {
                    sql.Append(@"AND a.valid_s_date <= sysdate
                                    AND a.valid_e_date >= TRUNC(sysdate)");
                }
                else
                {
                    sql.Append(@"AND  a.valid_s_date >= TO_DATE(:startBullientDate, 'yyyy-mm-dd')--:公告有效起日");
                    parameters.Add(new OracleParameter("startBullientDate", query.StartBullientDate));
                }

                //排序
                if (query.OrderType == "1")
                {
                    sql.Append(@" ORDER BY A.IS_TOP,A.TOP_ORDER ,A.TXT_DATE DESC ");
                }
                else
                {
                    sql.Append(@" ORDER BY A.TXT_DATE  ");
                }

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "GetBullientData ");

                return dictList.Select(d => _entityHelper.Convert<BullientDataDto>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB GetBullientData 讀取失敗");

                throw;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MsgSeq"></param>
        /// <returns></returns>
        public async Task<List<AttachmentFile>> GetAttachmentFile(int MsgSeq)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAttachmentFile");
            try
            {

                StringBuilder sql = new();
                var parameters = new List<OracleParameter>();

                sql.Append(@"
                        SELECT 
                            b.MSG_SEQ AS MsgSeq,
                            b.ATT_SEQ AS AttSeq,
                            b.FILE_NAME AS FileName,
                            b.FILE_NO AS FileNo
                        FROM  IAMNO_BULLETIN_ATT b    
                        WHERE b.msg_seq = :MsgSeq  ");

                parameters.Add(new OracleParameter("MsgSeq", MsgSeq));

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "GetAttachmentFile ");

                return dictList.Select(d => _entityHelper.Convert<AttachmentFile>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB GetAttachmentFile 讀取失敗");

                throw;
            }

        }

        // <summary>
        /// 
        /// </summary>
        /// <param name="MsgSeq"></param>
        /// <returns></returns>
        public async Task<List<PopNotificationsDataDto>> GetPopNotificationsData(PopNotificationsQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetPopNotificationsData");
            try
            {
                StringBuilder sql = new();
                var parameters = new List<OracleParameter>();

                sql.Append(@"
                            Select * 
                            FROM ( 
                                SELECT MSG_SEQ as MsgSeq,
                                    system_code as SystemCode, 
                                    SUBJECT as Subject,
                                    CONTENT as EncodeContent,
                                    TOP_ORDER as TopOrder, 
                                    LIMIT_READ_MARK as LimitReadMark,
                                    PROC_URL as ProcessUrl, 
                                    URL_BUTTON_NAME as UrlButtonName, 
                                    decode(URL_BUTTON_NAME,NULL,'N','Y') BottonMark 
                                FROM IAMNO_BULLETIN 
                                WHERE (SYSTEM_CODE='PUBLIC' OR SYSTEM_CODE='MED3')   --:systemCode
                                    AND DISPLAY_TYPE IN ('2', 'X')
                                    AND VALID_S_DATE <= sysdate
                                    AND VALID_E_DATE >= TRUNC(sysdate)
                                    AND (
                                        CASE WHEN LIMIT_READ_MARK IS NULL THEN 1
                                        WHEN LIMIT_READ_MARK='U' 
                                        AND ( 
                                            Select 
                                                count(*) 
                                            From IAMNO_BULLETIN_USER_CTRL
                                            WHERE USER_ID = :UserId
		                                        --AND BRANCH_CODE = :BRANCH_CODE : paras.Add(IACGVarLib.gLoginBranchCode)            
                                                AND DISPLAY_OFF_MARK = 'N'
                                                AND MSG_SEQ = IAMNO_BULLETIN.MSG_SEQ
                                                AND rownum = 1
                                        ) > 0 THEN 1
                                        ELSE 0
	                                    END ) =1   
                                ORDER BY VALID_S_DATE DESC 
                                )
                            ");

                parameters.Add(new OracleParameter("UserId", query.UserId));

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "GetAttachmentFile ");

                return dictList.Select(d => _entityHelper.Convert<PopNotificationsDataDto>(d)).ToList();

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB GetPopNotificationsData 讀取失敗");

                throw;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MsgSeq"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePopNotifications(UpdatePopNotificationsQuery req)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdatePopNotifications");
            try
            {

                return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    StringBuilder sql = new();
                    var parameters = new List<OracleParameter>();

                    sql.Append(@"
                          UPDATE IAMNO_BULLETIN_USER_CTRL 
                             SET  READ_TIMES = READ_TIMES + 1 ,
                                  LAST_READ_TIME = sysdate ,
                                  FIRST_READ_TIME = decode(FIRST_READ_TIME, NULL, sysdate, FIRST_READ_TIME)
                            WHERE MSG_SEQ = :MsgSeq    
                             AND USER_ID = :UserId   ");

                    parameters.Add(new OracleParameter("MsgSeq", req.MsgSeq));
                    parameters.Add(new OracleParameter("UserId", req.UserId));

                    await conn.ExecuteAsync(sql.ToString(), parameters, tran);
                });

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _logger.LogError(ex, $"UpdatePopNotifications 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }

        }
    }
}
