using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1010Service
    {
        Task<ApiResponseVM<object>> GetSystemInfo(string? systemId, string? systemName, int pageIndex, int pageSize);
        Task<ApiResponseVM<SystemDetailDto>> GetSystemDetail(string systemId, string systemName);
        Task<ApiResponseVM<bool>> CreateSystem(SystemQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> UpdateSystem(string systemId, SystemQuery query, LoginContext loginContext);
        Task<ApiResponseVM<bool>> DeleteSystem(string systemId, LoginContext loginContext);
    }
}