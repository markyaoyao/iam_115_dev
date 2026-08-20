using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Domain.Entity.IAMNC2060
{
    public class IAMNC2060InitDataDto
    {
        public UserWithOrgIdDto UserInfo { get; set; } = null;

        /// <summary>
        /// 主管資訊
        /// </summary>
        public MgrInfoEntity MgrInfo { get; set; } = null;
        /// <summary>
        /// 分區別清單 (PXX.908)
        /// </summary>
        public List<OptionDto>? BranchCodeList { get; set; } = new();

        /// <summary>
        /// 組織單位清單
        /// </summary>
        //public List<OptionDto>? OrganizationList { get; set; } = new();

        /// <summary>
        /// 取得片語列表
        /// </summary>
        public List<OptionDto>? PhraseList { get; set; } = new();
    }
}
