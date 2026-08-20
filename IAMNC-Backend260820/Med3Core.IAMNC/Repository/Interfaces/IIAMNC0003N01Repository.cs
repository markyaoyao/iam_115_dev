using Med3Core.IAMNC.Business.Models.Dtos.IAMNC0003;
using Med3Core.IAMNC.Business.Queries.IAMNC0003;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC0003N01Repository
    {
        Task<List<BullientDataDto>> GetBullientData(BullientDataQuery query);
        Task<List<AttachmentFile>> GetAttachmentFile(int MsgSeq);
        Task<List<PopNotificationsDataDto>> GetPopNotificationsData(PopNotificationsQuery query);
        Task<bool> UpdatePopNotifications(UpdatePopNotificationsQuery req);
    }
}
