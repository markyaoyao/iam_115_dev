using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1040Service
    {
        Task<ApiResponseVM<InitData1040Dto>> InitData();
        Task<ApiResponseVM<object>> GetOrganizationInfo(string branchCode, string? ouId, string? ouName, int pageIndex, int pageSize);
        Task<ApiResponseVM<bool>> CreateOrganization(OrganizationQuery qurey, LoginContext loginContext);
        Task<ApiResponseVM<bool>> UpdateOrganization(OrganizationQuery qurey, LoginContext loginContext);
        Task<ApiResponseVM<bool>> DeleteOrganization(string branchCode, string ouId, LoginContext loginContext);
    }
}