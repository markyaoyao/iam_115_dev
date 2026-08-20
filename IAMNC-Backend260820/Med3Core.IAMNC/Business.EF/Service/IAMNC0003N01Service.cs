using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC0003;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IEACC1101.Common;
using Med3Core.IEACC1101.Common.Business.Queries;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Domain.Enums.FileEnum;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC0003N01Service : IIAMNC0003Service
    {
        private readonly IIAMNC0003N01Repository _repository;
        private readonly IIAMCommonService _commonService;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC0003N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="repository">IAMNC0003N01Repository資料庫存取介面</param>
        public IAMNC0003N01Service(IIAMNC0003N01Repository repository, IIAMCommonService commonService)
        {
            _repository = repository;
            _commonService = commonService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<BullientDataDto>>> GetBullientData(BullientDataQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetBullientData");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBullientData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetBullientData");

                        var bullientDataDtoList = await _repository.GetBullientData(query);

                        foreach (var bullientDataDto in bullientDataDtoList)
                        {
                            //取得附件
                            bullientDataDto.AttachmentFiles = (List<AttachmentFile>?)await _repository.GetAttachmentFile(bullientDataDto.MsgSeq);
                        }

                        return ApiResponseVM<List<BullientDataDto>>.Ok("Success", bullientDataDtoList);
                    },
                    "取得 完成",
                    "取得 表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetBullientData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        public async Task<ApiResponseVM<DownloadFileDto>?> DownloadFile(DownloadFileQuery attSeq)
        {
            try
            {
                var fd = new FileDownloadQuery
                {
                    AcctNo = FileEnums.AccNo.GetName(),
                    ObjKey = attSeq.AttSeq
                };

                var result_file = await _commonService.GetFiles(fd);
                if (result_file.Data.RtnCode != "00" || !result_file.Success || result_file.Data.File == null)
                    return ApiResponseVM<DownloadFileDto>.Fail("下載檔案失敗");

                if (result_file.Data.File.CanSeek)
                    result_file.Data.File.Position = 0;

                using var ms = new MemoryStream();
                result_file.Data.File.CopyTo(ms);
                var bytes = ms.ToArray();

                DownloadFileDto files = new DownloadFileDto();
                files.File = Convert.ToBase64String(bytes);

                return ApiResponseVM<DownloadFileDto>.Ok("Success", files);
            }
            catch (Exception ex)
            {
                return ApiResponseVM<DownloadFileDto>.Fail("下載檔案失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<PopNotificationsDataDto>>> GetPopNotificationsData(PopNotificationsQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetPopNotificationsData");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPopNotificationsData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPopNotificationsData");

                        var bullientDataDtoList = await _repository.GetPopNotificationsData(query);

                        return ApiResponseVM<List<PopNotificationsDataDto>>.Ok("Success", bullientDataDtoList);
                    },
                    "取得 完成",
                    "取得 表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetPopNotificationsData 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> UpdatePopNotifications(UpdatePopNotificationsQuery req)
        {
            try
            {
                var insertResult = await _repository.UpdatePopNotifications(req);

                if (insertResult)
                {
                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = req.MsgSeq,
                        ThisFlowOrder = "",
                        ThisFlowOrderName = ""
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("更新 失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("更新 失敗 : " + ex.Message);
            }

        }
    }
}
