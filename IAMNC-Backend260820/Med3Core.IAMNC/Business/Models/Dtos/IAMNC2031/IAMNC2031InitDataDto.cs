namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC2031
{
    public class IAMNC2031InitDataDto
    {
        public UserWithOrgIdDto UserInfo { get; set; } = null;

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
