using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;

namespace Med3Core.IAMNC.Domain.Entity.IAMNC2050
{
    public class IAMNC2050InitDataDto
    {
        public UserWithOrgIdDto UserInfo { get; set; } = null;

        /// <summary>
        /// 分區別清單
        /// </summary>
        public List<OptionDto>? BranchCodeList { get; set; } = new();

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OrganizationList { get; set; } = new();

        /// <summary>
        /// 使用者身分別清單
        /// </summary>
        public List<CopyOuIdEntity>? CopyOuIDList { get; set; } = new();

        /// <summary>
        /// 系統別清單
        /// </summary>
        public List<OptionDto> SystemList { get; set; } = new();
    }
}
