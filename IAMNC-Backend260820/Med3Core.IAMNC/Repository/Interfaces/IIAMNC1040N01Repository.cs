using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1040N01Repository
    {
        Task<PagedEntityResult<OrganizationEntity>> GetOrganizationInfo(string branchCode, string? ouId, string? ouName, int pageIndex, int pageSize);
        Task<bool> CreateOrganization(OrganizationQuery query, string loginUserId);
        Task<bool> UpdateOrganization(OrganizationQuery query, string loginUserId);
        Task<bool> DeleteOrganization(string branchCode, string ouId);
        Task<bool> InsertOrganizationLog(OrganizationQuery query, string loginUserId, string txtMark);
        Task<bool> CheckOuIdExists(string branchCode, string ouId);
    }
}