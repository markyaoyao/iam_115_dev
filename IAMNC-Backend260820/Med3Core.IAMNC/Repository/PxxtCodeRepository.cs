using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Infrastructure.Models;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.OracleTracing.Tracing;
using NLog;
using Oracle.ManagedDataAccess.Client;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics;
using Med3Core.IAMNC.Repository.ReviewFlow;
using Med3Core.Oth.Common.Interfaces;
using Med3Core.IAMNC.Business.EF.Helper;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    public class PxxtCodeRepository : IPxxtCodeRepository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IGCacheContext _gCacheContext;

        public PxxtCodeRepository(IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IGCacheContext gCacheContext)
        {
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _gCacheContext = gCacheContext;
        }

        public async Task<List<PxxtCodeEntity>?> GetPxxtCodesAsync(string subSys, string dataType)
        {
            //var pxxtCodes = await PutPxxtCodesInCache(subSys, dataType);
            var pxxtCodes = await PutPxxtCodesInICMCO(subSys, dataType);

            if (pxxtCodes.Count > 0)
            {
                return pxxtCodes?[dataType]?.OrderBy(x => x.CODE).ToList();
            }

            return new List<PxxtCodeEntity>();
        }

        public async Task<Dictionary<string, List<PxxtCodeEntity>>?> GetAllPxxtCodesInSubSysAsync(string subSys)
        {
            return await PutPxxtCodesInCache(subSys);
        }

        private async Task<Dictionary<string, List<PxxtCodeEntity>>?> PutPxxtCodesInCache(string subSys, string? dataType = null)
        {
            try
            {
                Dictionary<string, object> equals = new() { { "SUB_SYS", subSys } };
                if (!string.IsNullOrEmpty(dataType))
                {
                    equals.Add("DATA_TYPE", dataType);
                }
                int sysDate = int.Parse(DateTime.Now.ToString("yyyyMMdd"));
                GCacheField fields = new()
                {
                    Table = "ICMCO_CODE",
                    Fields = ["DATA_TYPE", "CODE", "CODE_CNAME"],
                    Equal = equals,
                    LittleThan = new Dictionary<string, int> { { "VALID_S_DATE", sysDate } },
                    GreaterThan = new Dictionary<string, int> { { "VALID_E_DATE", sysDate } }
                };

                var gCache = await _gCacheContext.Call<PxxtCodeEntity>(fields);
                if (!gCache.Success)
                {
                    throw new Exception(gCache.Message);
                }
                List<PxxtCodeEntity> entities = [];
                foreach (var item in gCache?.Data ?? [])
                {
                    entities.Add(item.Value);
                }
                Dictionary<string, List<PxxtCodeEntity>>? pxxtCodes = [];

                foreach (var entity in entities ?? [])
                {
                    if (!pxxtCodes.TryAdd(entity.DATA_TYPE, [entity]))
                    {
                        pxxtCodes[entity.DATA_TYPE].Add(entity);
                    }
                }
                return pxxtCodes;
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "PutPxxtCodesInCache 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        private async Task<Dictionary<string, List<PxxtCodeEntity>>?> PutPxxtCodesInICMCO(string subSys, string? dataType = null)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetBulletinsListAsync");
            try
            {              
                var sql = $@"
                            SELECT 
                            SUB_SYS
                            ,DATA_TYPE
                            ,CODE
                            ,CODE_CNAME
                            ,CODE_ENAME
                            ,VALID_S_DATE
                            ,VALID_E_DATE
                            ,BRANCH_CODE
                            FROM ICMCO_CODE
                            WHERE SUB_SYS = :subsys
                ";
                var parameters = new List<OracleParameter>{
                    new OracleParameter("subsys", subSys)
                };

                if (!string.IsNullOrEmpty(dataType))
                {
                    sql += @" AND DATA_TYPE = :datatype ";
                    parameters.Add(new OracleParameter("datatype", dataType));
                }

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters);

                var entities = dictList.Select(d => _entityHelper.Convert<PxxtCodeEntity>(d)).ToList();

                Dictionary<string, List<PxxtCodeEntity>>? pxxtCodes = [];

                foreach (var entity in entities ?? [])
                {
                    if (!pxxtCodes.TryAdd(entity.DATA_TYPE, [entity]))
                    {
                        pxxtCodes[entity.DATA_TYPE].Add(entity);
                    }
                }
                return pxxtCodes;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                //_logger.LogError(ex, $"GetBulletinsListAsync 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }
    }
}
