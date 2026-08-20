using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1050;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1050N01Repository
    {
        Task<int> GetUserIdMinLength(string systemId);
        Task<bool> InsertUserWithDefaultRoles(UserEntity userEntity, List<UserAppEntity> userAppEntityList, List<OptionDto> defaultRoles, List<SupportUserEntity>? supportUserEntity = null);
        Task<PagedEntityResult<UserListEntity>> GetUsers(SearchUserQuery queryParams, LoginContext loginContext, bool blMgrRight = false);
        
        Task<PagedEntityResult<UserListEntity>> GetUsersByAppId(SearchUserQuery queryParams, LoginContext loginContext, bool blMgrRight = false);
        Task<UserAppEntity> GetUserAppSingle(string userId, string apId);
        Task<UserEntity> GetUserDetail(string branchCode, string userId);
        Task<IEnumerable<SupportUserEntity>> GetSupportBranchCodeByKey(string userId);
        Task<bool> CheckOrganizationPermission(string loginBranchCode, string loginUserId, string ouId);
        Task<bool> UpdateUserWithSupportBranch(UserEntity updateEntity, List<UserAppEntity> userAppEntityList, List<SupportUserEntity> supportUserEntity);       
        Task<bool> DeleteUserWithPermisson(string branchCode, string userId);
        
        Task<PasswordPolicyEntity?> GetPasswordPolicy(string policyId);
        Task<bool> ResetPassword(ResetPasswordEntity entity);
        Task<bool> BulkInsertUsers(List<UserImportDto> users);
        Task<bool> BulkInsertUserApps(List<UserAppImportDto> users);
        Task<IEnumerable<UserAppEntity>> GetUserApp(string userId);

        Task<bool> UpdateUser(UserEntity userEntity);
        Task<bool> UpdateUserrWithDefaultRoles(UserEntity userEntity, SubmitUserQuery query, LoginContext loginContext);
        Task<bool> InsertUserApp(UserAppEntity userapp);
        Task <bool> UpdateUserApp(UserAppEntity userapp);
        Task <bool> DeleteUserApp(string userId, string appId);

        Task<bool> CheckUserAppExist(string UserId, string ApId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userEntity"></param>
        /// <param name="operationType"></param>
        /// <returns></returns>        
        
        Task<bool> InsertUserLog(UserEntity userEntity, string operationType);

        Task<bool> InsertUserAppLog(UserAppEntity userapp, string operationType);
        Task<List<PrinterDto>> GetPrinterGroups(string branch_code);

        /// <summary>
        /// 組室別 API
        /// </summary>
        /// <param name="branchCode"></param>
        /// <param name="ouId"></param>
        /// <param name="ouName"></param>
        /// <returns></returns>
        Task<List<OptionDto>> GetOrganizationList(string branchCode, string? ouId, string? ouName);
    }
}