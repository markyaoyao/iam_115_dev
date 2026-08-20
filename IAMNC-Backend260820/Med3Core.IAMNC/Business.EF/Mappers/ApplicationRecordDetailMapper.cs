using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApplicationRecordDetailMapper
    {
        public static ApplicationRecordDetailDto MapFrom(ApplicationDetailEntity data, IEnumerable<AppliedRolesEntity> appiedRoleEntities, List<UserWithOrgIdDto> userInfo)
        {
            return ApplicationMapperHelper.CreateBaseApplicationDto(
                data,
                appiedRoleEntities,
                userInfo,
                d => d.SUBMIT_USER_ID,
                d => d.SUBMIT_OU_ID,
                d => d.APPLY_USER_ID,
                d => d.APPLY_OU_ID,
                d => d.APPLY_NO,
                d => d.APPLY_TYPE,
                d => d.APPLY_DESC,
                d => d.APPLY_DATE,
                d => d.SUBMIT_BRANCH_CODE,
                d => d.APPLY_BRANCH_CODE,
                d => d.MULTI_USER_MARK,
                d => d.NEXT_REVIEW_ORDER,
                d => d.USER_ROLE_BRANCH_CODE
            );
        }
    }
}