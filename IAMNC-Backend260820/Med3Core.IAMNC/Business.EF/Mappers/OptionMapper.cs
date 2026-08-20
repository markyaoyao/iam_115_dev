using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class OptionMapper
    {
        public static OptionDto MapFrom(PxxtCodeEntity data)
        {
            return new OptionDto
            {
                Value = data.CODE ?? string.Empty,
                Label = string.IsNullOrEmpty(data.CODE_CNAME) ? (data.CODE ?? string.Empty) : data.CODE_CNAME,
            };
        }

        public static List<OptionDto> MapFrom(IEnumerable<PxxtCodeEntity> dataList)
        {
            return dataList?.Select(MapFrom).ToList() ?? new List<OptionDto>();
        }
    }
}