using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IEACC1101.Common;
using Med3Core.IEACC1101.Common.Business.Queries;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text;
using static Med3Core.IAMNC.Domain.Enums.FileEnum;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC4010N01Service : IIAMNC4010Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC4010N01Repository _repository;
        private readonly IDateExtentions _dateExtentions;
        private readonly FileAccessManagerFactory _fileAccessManagerFactory;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC4010N01Service");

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
        public IAMNC4010N01Service(FileAccessManagerFactory fileAccessManagerFactory, IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonService IAMCommonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IIAMNC4010N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper, IDateExtentions dateExtentions)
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
        /// 取得系統列表
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<OptionDto>>> GetSystemList()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemList");

                        var result = await _commonService.GetSystemList();

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", result);
                    },
                    "取得系統列表完成",
                    "取得系統列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetSystemList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<List<OptionDto>>.Fail("GetSystemList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 讀取公告清單
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetBulletinsList(BulletinQuery req)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBulletinsList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetBulletinsList");

                        // 若之後需要並行查多資源，可比照你的範例用 Task.WhenAll
                        var records = await _repository.GetBulletinsList(req);
                        int totalCount = records.Count;

                        if (totalCount == 0)
                        {
                            return ApiResponseVM<object>.Ok("查無相關資料", new List<BulletinListItemDto>());
                        }
                        else
                        {
                            var pageIndex = req.PageIndex;
                            var pageSize = req.PageSize;

                            var item = records.Skip((req.PageIndex - 1) * req.PageSize).Take(req.PageSize).ToList();

                            var result = new PagedListDto<BulletinListItemDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = item
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取 讀取公告清單完成",
                    "讀取 讀取公告清單失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetBulletinsList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetBulletinsList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 讀取單筆公告清單
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<BulletinsEntity>> GetBulletins(string msgseq)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBulletins",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetBulletins");

                        var result = await _repository.GetBulletins(msgseq);

                        if (result != null)
                        {
                            result.FileList = await _repository.GetBulletinsAtt(msgseq);
                        }

                        var systemList = await _commonService.GetSystemList();

                        result.ApName = systemList?.FirstOrDefault(x => x.Value == result.ApId).Label;

                        return ApiResponseVM<BulletinsEntity>.Ok("Success", result);
                    },
                    "讀取單筆公告清單完成",
                    "讀取單筆公告清單失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetBulletins 發生例外: {0}", ex.ToString());
                return ApiResponseVM<BulletinsEntity>.Fail("GetBulletins 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 新增公告事項
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> InsertBulletiInfoAsync(BulletinInsertEntity bulletin)
        {
            try
            {
                // 取得公告事項序號
                string msgseq = await _repository.GetMsgSeq();
                string AttSeq = "";
                var UsrID = bulletin.TxtUsrId;

                List<BulletinAttachmentEntity> FileList = new List<BulletinAttachmentEntity>();
                if (bulletin.Files1 != null)
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        FileNo = bulletin.FileNo1,
                        FileName = bulletin.FileName1,
                        Files = bulletin.Files1
                    });
                }

                if (bulletin.Files2 != null)
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        FileNo = bulletin.FileNo2,
                        FileName = bulletin.FileName2,
                        Files = bulletin.Files2
                    });
                }


                if (bulletin.Files3 != null)
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        FileNo = bulletin.FileNo3,
                        FileName = bulletin.FileName3,
                        Files = bulletin.Files3
                    });
                }


                if (bulletin.Files4 != null)
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        FileNo = bulletin.FileNo4,
                        FileName = bulletin.FileName4,
                        Files = bulletin.Files4
                    });
                }

                int t = 0;
                var now = DateTime.Now;
                string sYmd = (_dateExtentions.ConverToRocYear(DateTime.Now)).Replace("/", "");
                string sHms = now.ToString("HHmmss");
                string caseSeqNo = string.Format($"{UsrID}_{sYmd}{sHms}");
                //上傳檔案
                foreach (var item in FileList)
                {
                    t++;
                    var ext = Path.GetExtension(item.Files.FileName);

                    // 優先使用 item.FileName（前端傳來的已編碼檔名），否則使用檔案本身的名稱
                    string rawFileName = !string.IsNullOrEmpty(item.FileName)
                        ? item.FileName
                        : item.Files.FileName;

                    // 處理檔案名稱（解碼、清理、編碼轉換）
                    string processedFileName = ProcessFileName(rawFileName);


                    var fd = new CreateFileQuery
                    {
                        AcctNo = FileEnums.AccNo.GetName(),
                        StorModel = "1",
                        GroupId = FileEnums.Group.GetName(),
                        BusCode = "IAM",
                        FuncCode = "IAMNC4010",
                        HospId = "",
                        CaseSeqNo = caseSeqNo,
                        //FileFormat = ext.TrimStart('.'),
                        FileFormat = Path.GetExtension(processedFileName).TrimStart('.'),

                        FileReserveDays = 0,
                        FIleStream = item.Files.OpenReadStream(),
                        FileName = processedFileName
                    };

                    var result_file = await _commonService.UploadFiles(fd);
                    if (!result_file.Success)
                        return ApiResponseVM<ApprovalSuccessResponse>.Fail("上傳檔案失敗");

                    item.AttSeq = result_file.Data.ObjKey;
                    //item.AttSeq = caseSeqNo + "_" + t.ToString();
                }

                //新增
                var insertResult = await _repository.InsertBulletiInfo(msgseq, bulletin, FileList);

                if (insertResult)
                {
                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = msgseq,
                        ThisFlowOrder = ""
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增公告事項失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增公告事項失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 更新公告事項
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> UpdateBulletiInfoAsync(BulletinUpdateEntity bulletin)
        {
            try
            {
                var UsrID = bulletin.TxtUsrId;

                List<BulletinAttachmentEntity> FileList = new List<BulletinAttachmentEntity>();
                if (bulletin.Files1 != null || !string.IsNullOrEmpty(bulletin.AttSeq1))
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        AttSeq = bulletin.AttSeq1,
                        FileNo = bulletin.FileNo1,
                        FileName = bulletin.FileName1,
                        Files = bulletin.Files1
                    });
                }

                if (bulletin.Files2 != null || !string.IsNullOrEmpty(bulletin.AttSeq2))
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        AttSeq = bulletin.AttSeq2,
                        FileNo = bulletin.FileNo2,
                        FileName = bulletin.FileName2,
                        Files = bulletin.Files2
                    });
                }

                if (bulletin.Files3 != null || !string.IsNullOrEmpty(bulletin.AttSeq3))
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        AttSeq = bulletin.AttSeq3,
                        FileNo = bulletin.FileNo3,
                        FileName = bulletin.FileName3,
                        Files = bulletin.Files3
                    });
                }

                if (bulletin.Files4 != null || !string.IsNullOrEmpty(bulletin.AttSeq4))
                {
                    FileList.Add(new BulletinAttachmentEntity
                    {
                        AttSeq = bulletin.AttSeq4,
                        FileNo = bulletin.FileNo4,
                        FileName = bulletin.FileName4,
                        Files = bulletin.Files4
                    });
                }

                int t = 0;
                var now = DateTime.Now;
                string sYmd = (_dateExtentions.ConverToRocYear(DateTime.Now)).Replace("/", "");
                string sHms = now.ToString("HHmmss");
                string caseSeqNo = string.Format($"{UsrID}_{sYmd}{sHms}");

                //上傳檔案
                foreach (var item in FileList)
                {
                    if (string.IsNullOrEmpty(item.AttSeq))
                    {
                        t++;
                        //var ext = Path.GetExtension(item.Files.FileName);

                        // 優先使用 item.FileName（前端傳來的已編碼檔名），否則使用檔案本身的名稱
                        string rawFileName = !string.IsNullOrEmpty(item.FileName)
                            ? item.FileName
                            : item.Files.FileName;

                        // 使用私有方法處理檔案名稱（解碼、清理、UTF-8轉換）
                        string processedFileName = ProcessFileName(rawFileName);

                        var fd = new CreateFileQuery
                        {
                            AcctNo = FileEnums.AccNo.GetName(),
                            StorModel = "1",
                            GroupId = FileEnums.Group.GetName(),
                            BusCode = "IAM",
                            FuncCode = "IAMNC4010",
                            HospId = "",
                            CaseSeqNo = caseSeqNo,
                            //FileFormat = ext.TrimStart('.'),
                            FileFormat = Path.GetExtension(processedFileName).TrimStart('.'),
                            FileReserveDays = 0,
                            FIleStream = item.Files.OpenReadStream(),
                            FileName = processedFileName
                        };

                        var result_file = await _commonService.UploadFiles(fd);
                        if (!result_file.Success)
                            return ApiResponseVM<ApprovalSuccessResponse>.Fail("上傳檔案失敗");

                        item.AttSeq = result_file.Data.ObjKey;
                    }
                }

                var insertResult = await _repository.UpdateBulletiInfo(bulletin, FileList);

                if (insertResult)
                {
                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = bulletin.MsgSeq,
                        ThisFlowOrder = ""
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("更新公告事項失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("更新公告事項失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 刪除公告事項
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> DeleteBulletiInfoAsync(string msgseq)
        {
            try
            {
                var insertResult = await _repository.DeleteBulletiInfo(msgseq);

                if (insertResult)
                {
                    return ApiResponseVM<bool>.Ok("Success", insertResult);
                }

                return ApiResponseVM<bool>.Fail("更新公告事項失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<bool>.Fail("更新公告事項失敗 : " + ex.Message);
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
