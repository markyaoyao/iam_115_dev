using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2020N01Repository
    {
        Task<IEnumerable<UserRoleMappingEntity>> GetUserRoleMapping(string branchCode, string userId, string ouId, string systemId);
        Task<IEnumerable<AuthorizedRolesEntity>> GetAuthorizedRoles(string systemId, string branchCode, string userId);
        Task<IEnumerable<RoleFunctionEntity>> GetRoleFunctionMapping(RoleFunMappingQuery query);
        Task<IEnumerable<FunctionPermissionEntity>> GetFunctionPermission(RoleFunMappingQuery query);
        Task<ApplicationLastReviewEntity?> GetApplicationLastReview(string applyNo);
        Task<bool> InsertRolePermissionApplication(string applyNo, ApprovalRequestDto request, ReviewFlowCtrl reviewFlow);
        Task<PagedEntityResult<ApplicationListEntity>> QueryApplicationRecords(ApplicationsQueryEntity entity);
    }
}