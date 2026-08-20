using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2050N01Repository
    {
        Task<PagedEntityResult<UserSameOuid1060Dto>> GetUsersAsync(IAMNC2050QueryUnitDto query);

        Task<bool> InserCopyPermissions(string applyNo, InsertCopyPermissionsDto request, ApplyFlowCtrlDto reviewFlow, LoginContext loginContext);
    }
}
