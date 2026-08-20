using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2050Service
    {
        Task<ApiResponseVM<InitData2050Dto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType);

        Task<ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>> GetUsersOfSameUnitByUnit(IAMNC2050QueryUnitDto query);
        Task<ApiResponseVM<ApprovalSuccessResponse>> InserCopyPermissions(InsertCopyPermissionsDto requestDto, LoginContext loginContext);
    }
}
