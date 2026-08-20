using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class RoleFunctionMapper
    {
        public static List<RoleFunMappingDto> MapFrom(IEnumerable<RoleFunctionEntity> data)
        {
            return data
            .Where(row => !string.IsNullOrEmpty(row.ROLE_ID))
            .GroupBy(row => row.ROLE_ID)
            .Select(g => new RoleFunMappingDto
            {
                RoleId = g.Key ?? string.Empty,
                Functions = g.Select(row =>
                {
                    var funId = row.FUN_ID ?? string.Empty;
                    var funName = row.FUN_NAME ?? string.Empty;
                    var flag = row.SENSITIVE_FUN_FLAG;

                    return new FunctionPermission
                    {
                        FunctionName = $"{funId} {funName}".Trim(),
                        IsSensitive = flag == "Y"
                    };
                }).ToList()
            }).ToList();
        }
    }
}