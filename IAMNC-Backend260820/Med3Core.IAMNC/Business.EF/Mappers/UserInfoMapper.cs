using NhiCore.IAMNC.Business.Models;

namespace NhiCore.IAMNC.Business.EF.Mappers
{
    public class UserInfoMapper
    {
        public static UserInfoDto MapFrom(Dictionary<string, object> dict)
        {
            return new UserInfoDto
            {
                UserId = dict.TryGetValue("USER_ID", out var userId) ? userId?.ToString() : null,
                UserName = dict.TryGetValue("USER_NAME", out var userName) ? userName?.ToString() : null,
                OrgLevelId = dict.TryGetValue("ORG_LEVEL_ID", out var orgLevelId) ? orgLevelId?.ToString() : null,
                OuId = dict.TryGetValue("HR_OU_ID", out var hrOuId) ? hrOuId?.ToString() : null,
                OuName = dict.TryGetValue("HR_OU_NAME", out var hrOuName) ? hrOuName?.ToString() : null
            };
        }
    }
}