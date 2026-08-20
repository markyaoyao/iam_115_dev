using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IEACC1101.Common;
using Med3Core.IEACC1101.Common.Business.Queries;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using static Med3Core.IAMNC.Domain.Enums.FileEnum;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC4020N01Service : IIAMNC4020Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC4020N01Repository _repository;
        private readonly IDateExtentions _dateExtentions;
        private readonly FileAccessManagerFactory _fileAccessManagerFactory;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC4020N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="IAMCommonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="IAMCommon">IAM共用資料庫存取介面</param>
        /// <param name="repository">IAMNC2020N01資料庫存取介面</param>
        /// <param name="oracleContext">Oracle資料庫連線</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC4020N01Service(FileAccessManagerFactory fileAccessManagerFactory, IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonService IAMCommonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IIAMNC4020N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper, IDateExtentions dateExtentions)
        {
            _fileAccessManagerFactory = fileAccessManagerFactory;
            _commonService = commonService;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 取得醫療子系統列表
        /// </summary>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<OptionDto>>> GetSystemCodeList()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemCodeList");

                        var result = await _commonService.GetSystemCodeList();

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", result);
                    },
                    "取得醫療子系統列表完成",
                    "取得醫療子系統列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetSystemList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<List<OptionDto>>.Fail("GetSystemList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 取得作業畫面代碼列表
        /// </summary>
        /// <param name="syscode"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<OptionDto>>> GetProcCodeList(string systemCode)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetProcCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetProcCodeList");

                        var result = await _commonService.GetProcCodeList(systemCode);

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", result);
                    },
                    "取得作業代碼列表完成",
                    "取得作業代碼列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetProcCodeList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<List<OptionDto>>.Fail("GetProcCodeList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 查詢作業畫面使用規定說明設定清單
        /// </summary>
        /// <param name="syscode"></param>
        /// <param name="proccode"></param>
        /// <param name="PageIndex"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetProcDescList(string systemCode, string? procCode, int pageIndex, int pageSize)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetProcDescList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetProcDescList");

                        var records = await _repository.GetProcDescList(systemCode, procCode);                       

                        int totalCount = records.Count;

                        if (totalCount == 0)
                        {
                            return ApiResponseVM<object>.Ok("查無相關資料", new List<ProcDescListEntity>());
                        }
                        else
                        {

                            var items = records.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

                            var sys = await _commonService.GetSystemCodeList();
                            var proc = await _commonService.GetProcCodeList(systemCode);

                            foreach (var item in items)
                            {
                                item.systemName = sys.FirstOrDefault(x => x.Value == systemCode)?.Label;
                                item.procName = proc.FirstOrDefault(x => x.Value == item.procCode)?.Label;
                            }

                            var result = new PagedListDto<ProcDescListEntity>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = items
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取 查詢作業畫面使用規定說明設定清單完成",
                    "讀取 查詢作業畫面使用規定說明設定清單失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetProcDescList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetProcDescList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 新增作業畫面使用規定說明設定
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ProcDescSuccessRespons>> InsertProcDesciInfo(ProcDescQuery req)
        {
            try
            {
                var records = await _repository.GetProcDescList(req.systemCode, req.procCode);

                if (records.Count > 0)
                {
                    return ApiResponseVM<ProcDescSuccessRespons>.Fail("新增作業畫面使用規定說明設定失敗：此作業已存在");
                }

                //上傳檔案
                if (req.files != null)
                {
                    foreach (var file in req.files)
                    {
                        var now = DateTime.Now;
                        string sYmd = (_dateExtentions.ConverToRocYear(DateTime.Now)).Replace("/", "");
                        string sHms = now.ToString("HHmmss");
                        string caseSeqNo = string.Format($"{req.loginUserId}_{sYmd}{sHms}");

                        //req.fileName = file.FileName;

                        //var ext = Path.GetExtension(file.FileName);

                        string rawFileName = string.IsNullOrEmpty(req.fileName)
                            ? file.FileName
                            : req.fileName;

                        // 處理檔案名稱（解碼、清理、編碼轉換）
                        string processedFileName = ProcessFileName(rawFileName);
                        // 更新 req.fileName
                        req.fileName = processedFileName;

                        var fd = new CreateFileQuery
                        {
                            AcctNo = FileEnums.AccNo.GetName(),
                            StorModel = "1",
                            GroupId = FileEnums.Group.GetName(),
                            BusCode = "IAM",
                            FuncCode = "IAMNC4020",
                            HospId = "",
                            CaseSeqNo = caseSeqNo,
                            //FileFormat = file.FileName.TrimStart('.'),
                            FileFormat = Path.GetExtension(req.fileName).TrimStart('.'),

                            FileReserveDays = 0,
                            FIleStream = file.OpenReadStream(),
                            FileName = file.FileName
                        };

                        var result_file = await _commonService.UploadFiles(fd);
                        if (!result_file.Success)
                            return ApiResponseVM<ProcDescSuccessRespons>.Fail("上傳檔案失敗");

                        req.objectKey = result_file.Data.ObjKey;

                        //新增
                        var insertResult = await _repository.InsertProcDesciInfo(req);

                        if (insertResult)
                        {
                            ProcDescSuccessRespons response = new ProcDescSuccessRespons()
                            {
                                ObjectKey = req.objectKey,
                            };

                            return ApiResponseVM<ProcDescSuccessRespons>.Ok("Success", response);
                        }
                    }
                }
                return ApiResponseVM<ProcDescSuccessRespons>.Fail("新增作業畫面使用規定說明設定失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ProcDescSuccessRespons>.Fail("新增作業畫面使用規定說明設定失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 更新作業畫面使用規定說明設定
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ProcDescSuccessRespons>> UpdateProcDesciInfo(ProcDescQuery req)
        {
            try
            {
                var now = DateTime.Now;
                string sYmd = (_dateExtentions.ConverToRocYear(DateTime.Now)).Replace("/", "");
                string sHms = now.ToString("HHmmss");
                string caseSeqNo = string.Format($"{req.loginUserId}_{sYmd}{sHms}");
               
                //上傳檔案
                if (string.IsNullOrEmpty(req.objectKey))
                {
                    if (req.files != null)
                    {
                        foreach (var file in req.files)
                        {
                            string rawFileName = string.IsNullOrEmpty(req.fileName)
                                ? file.FileName 
                                : req.fileName;

                            // 處理檔案名稱（解碼、清理、編碼轉換）
                            string processedFileName = ProcessFileName(rawFileName);
                            // 更新 req.fileName
                            req.fileName = processedFileName;

                            //req.fileName = file.FileName;
                            var fd = new CreateFileQuery
                            {
                                AcctNo = FileEnums.AccNo.GetName(),
                                StorModel = "1",
                                GroupId = FileEnums.Group.GetName(),
                                BusCode = "IAM",
                                FuncCode = "IAMNC4020",
                                HospId = "",
                                CaseSeqNo = caseSeqNo,
                                //FileFormat = req.fileName.TrimStart('.'),
                                FileFormat = Path.GetExtension(req.fileName).TrimStart('.'),
                                FileReserveDays = 14,
                                FIleStream = file.OpenReadStream(),
                                FileName = req.fileName
                            };

                            var result_file = await _commonService.UploadFiles(fd);
                            if (!result_file.Success)
                                return ApiResponseVM<ProcDescSuccessRespons>.Fail("上傳檔案失敗");

                            req.objectKey = result_file.Data.ObjKey;

                        }
                    }
                }

                //req.objectKey = caseSeqNo;
                var updateResult = await _repository.UpdateProcDesciInfo(req);

                if (updateResult)
                {
                    ProcDescSuccessRespons response = new ProcDescSuccessRespons()
                    {
                        ObjectKey = req.objectKey
                    };

                    return ApiResponseVM<ProcDescSuccessRespons>.Ok("Success", response);
                }
                return ApiResponseVM<ProcDescSuccessRespons>.Fail("更新作業畫面使用規定說明設定失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ProcDescSuccessRespons>.Fail("更新作業畫面使用規定說明設定失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 刪除作業畫面使用規定說明設定
        /// </summary>
        /// <param name="SysyemCode"></param>
        /// <param name="ProcCode"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> DeleteProcDesciInfo(string SysyemCode, string ProcCode)
        {
            try
            {
                var deleteResult = await _repository.DeleteProcDesciInfo(SysyemCode, ProcCode);

                if (deleteResult)
                {
                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = "",
                        ThisFlowOrder = ""
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("刪除作業畫面使用規定說明設定失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("刪除作業畫面使用規定說明設定失敗 : " + ex.Message);
            }
        }


        /// <summary>
        /// 處理並解碼檔案名稱
        /// 處理前端 encodeURIComponent() 編碼的檔案名稱，清理非法字元，確保 UTF-8 編碼
        /// </summary>
        /// <param name="rawFileName">原始檔案名稱（可能已編碼）</param>
        /// <returns>處理後的檔案名稱</returns>
        private string ProcessFileName(string rawFileName)
        {
            if (string.IsNullOrEmpty(rawFileName))
            {
                return string.Empty;
            }

            try
            {
                // 步驟 1：URL 解碼
                string decodedFileName;
                try
                {
                    decodedFileName = Uri.UnescapeDataString(rawFileName);
                    _nLogger.Debug("URL 解碼成功 - 原始: {Raw}, 解碼: {Decoded}", rawFileName, decodedFileName);
                }
                catch (Exception ex)
                {
                    _nLogger.Warn(ex, "URL 解碼失敗，使用原始檔名: {FileName}", rawFileName);
                    decodedFileName = rawFileName;
                }

                // 步驟 2：清理非法字元（移除控制字元）
                string cleanFileName = Regex.Replace(decodedFileName, @"[\u0000-\u001F\u007F-\u009F]", "");
                if (cleanFileName != decodedFileName)
                {
                    _nLogger.Debug("清理非法字元 - 解碼: {Decoded}, 清理: {Clean}", decodedFileName, cleanFileName);
                }

                // 步驟 3：確保使用 UTF-8 編碼
                string utf8FileName;
                try
                {
                    utf8FileName = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(cleanFileName));
                }
                catch (Exception ex)
                {
                    _nLogger.Warn(ex, "UTF-8 編碼轉換失敗，使用清理後的檔名: {FileName}", cleanFileName);
                    utf8FileName = cleanFileName;
                }

                // 記錄最終結果
                _nLogger.Info("檔案名稱處理完成 - 原始: {Raw}, 最終: {Final}", rawFileName, utf8FileName);

                return utf8FileName;
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "處理檔案名稱時發生未預期的錯誤，使用原始檔名: {FileName}", rawFileName);
                return rawFileName;
            }
        }

    }
}
