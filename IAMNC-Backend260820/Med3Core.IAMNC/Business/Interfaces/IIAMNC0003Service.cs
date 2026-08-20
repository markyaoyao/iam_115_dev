using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC0003;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IEACC1101.Common;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC0003Service
    {
        Task<ApiResponseVM<List<BullientDataDto>>> GetBullientData(BullientDataQuery query);
        Task<ApiResponseVM<DownloadFileDto>?> DownloadFile(DownloadFileQuery attSeq);
        Task<ApiResponseVM<List<PopNotificationsDataDto>>> GetPopNotificationsData(PopNotificationsQuery query);
        Task<ApiResponseVM<ApprovalSuccessResponse>> UpdatePopNotifications(UpdatePopNotificationsQuery req);
    }
}
