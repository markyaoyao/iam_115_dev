using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC2030
{
    public class IAMNC2030InitDataDto
    {
        public UserWithOrgIdDto UserInfo { get; set; } = null;
        /// <summary>
        ///  主管資訊 (IAM.001)
        /// </summary>
        public List<MgrInfoEntity> MgrInfo { get; set; } = null;
        /// <summary>
        /// 分區別清單 (PXX.908)
        /// </summary>
        public List<OptionDto>? BranchCodeList { get; set; } = new();

        /// <summary>
        /// 使用者身分別清單 (IAM.004)
        /// </summary>
        public List<OptionDto>? UserKindList { get; set; } = new();

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OrganizationList { get; set; } = new();

        /// <summary>
        /// 印表機群組清單
        /// </summary>
        public List<OptionDto>? PrinterGroupList { get; set; } = new();
    }
}
