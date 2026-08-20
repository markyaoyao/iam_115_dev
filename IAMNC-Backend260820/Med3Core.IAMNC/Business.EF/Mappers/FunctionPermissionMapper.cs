using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class FunctionPermissionMapper
    {
        public static List<FunctionPermissionDto> MapFrom(IEnumerable<FunctionPermissionEntity> data)
        {
            return data.Select(row =>
            {
                var funId = row.FUN_ID ?? string.Empty;
                var funName = row.FUN_NAME ?? string.Empty;
                var flag = row.SENSITIVE_FUN_FLAG;

                return new FunctionPermissionDto
                {
                    FunctionName = $"{funId}-{funName}".Trim('-'),
                    IsSensitive = flag == "Y"
                };
            }).ToList();
        }
    }
}