using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Domain.Entity.IAMNC2040
{
    public class IAMNC2040InitDataDto
    {
        public UserWithOrgIdDto UserInfo { get; set; } = null;

        /// <summary>
        /// 分區別清單 (PXX.908)
        /// </summary>
        public List<OptionDto>? BranchCodeList { get; set; } = new();

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OrganizationList { get; set; } = new();
    }
}
