using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC4020N01Repository : IIAMNC4020N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC4010N01Repository> _logger;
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
        public IAMNC4020N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC4010N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 查詢作業畫面使用規定說明設定列表
        /// </summary>
        /// <param name="msgseq"></param>
        /// <returns></returns>
        public async Task<List<ProcDescListEntity>> GetProcDescList(string systemCode, string? proccode)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetProcDescList");
            try
            {
                string sql = @" 
                                    SELECT
                                        SYSTEM AS SystemCode,
                                        PROC_CODE AS ProcCode,
                                        PROC_DESC AS ProcDesc,
                                        FILE_NAME AS FileName,
                                        OBJECT_KEY AS ObjectKey
                                    FROM IAMNO_PROC_DESC 
                                    WHERE SYSTEM = :syscode ";

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("syscode", systemCode));

                if (!string.IsNullOrEmpty(proccode))
                {
                    sql += @" AND PROC_CODE = :proccode";
                    parameters.Add(new OracleParameter("proccode", proccode));
                }


                sql += @" ORDER BY SYSTEM ,PROC_CODE";

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetProcDescList");

                return dictList.Select(d => _entityHelper.Convert<ProcDescListEntity>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetProcDescList 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增公告事項
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<bool> InsertProcDesciInfo(ProcDescQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertBulletiInfoAsync");
            using (ScopeContext.PushProperty("InsertBulletiInfoAsync", "新增公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await InsertProcDesc(conn, tran, query);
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
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<bool> UpdateProcDesciInfo(ProcDescQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateProcDesciInfo");
            using (ScopeContext.PushProperty("UpdateProcDesciInfo", "新增公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await UpdateProcDesc(conn, tran, query);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateProcDesciInfo 更新公告事項 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除公告事項
        /// </summary>
        /// <param name="SysyemCode"></param>
        /// <param name="ProcCode"></param>
        /// <returns></returns>
        public async Task<bool> DeleteProcDesciInfo(string SysyemCode ,string ProcCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateProcDesciInfo");
            using (ScopeContext.PushProperty("UpdateProcDesciInfo", "刪除公告事項"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await DeleteProcDesc(conn, tran, SysyemCode, ProcCode);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateProcDesciInfo 刪除公告事項 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增主檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task InsertProcDesc(OracleConnection connection, OracleTransaction transaction, ProcDescQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertBulletinAsync");

            try
            {
                const string sql = @"
                                INSERT INTO IAMNO_PROC_DESC (
                                    SYSTEM,
                                    PROC_CODE,
                                    PROC_DESC,
                                    FILE_NAME,
                                    OBJECT_KEY,
                                    TXT_DATE,
                                    TXT_USER_ID
                                )
                                VALUES (
                                    :systemcode,
                                    :proccode,
                                    :procdesc,
                                    :filename,
                                    :objectkey,
                                    SYSDATE,
                                    :txtuserid
                                )";

                var param = new
                {
                    systemcode = query.systemCode,                
                    proccode = query.procCode,              
                    procdesc = query.procDesc,            
                    filename = query.fileName,           
                    objectkey = query.objectKey,    
                    txtuserid = query.loginUserId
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
        /// 更新主檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task UpdateProcDesc(OracleConnection connection, OracleTransaction transaction, ProcDescQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateProcDesc");

            try
            {
                const string sql = @"
                                UPDATE IAMNO_PROC_DESC
                                SET
                                    PROC_DESC = :procdesc
                                    ,FILE_NAME = :filename
                                    ,OBJECT_KEY = :objectkey
                                    ,TXT_DATE = SYSDATE
                                    ,TXT_USER_ID = :txtuserid
                                WHERE SYSTEM = :systemcode  
                                    AND PROC_CODE = :proccode";

                var param = new
                {
                    systemcode = query.systemCode,
                    proccode = query.procCode,
                    procdesc = query.procDesc,
                    filename = query.fileName,
                    objectkey = query.objectKey,
                    txtuserid = query.loginUserId
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateProcDesc 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 刪除主檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task DeleteProcDesc(OracleConnection connection, OracleTransaction transaction, string SysyemCode, string ProcCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteProcDesc");

            try
            {
                const string sql = @"
                                DELETE IAMNO_PROC_DESC
                                WHERE SYSTEM = :systemcode  
                                    AND PROC_CODE = :proccode";

                var param = new
                {
                    systemcode = SysyemCode,
                    proccode = ProcCode,
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB DeleteProcDesc 寫入失敗");
                throw;
            }
        }
    }
}
