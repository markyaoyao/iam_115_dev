namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1050
{
    /// <summary>
    /// IAMNC1050 使用者資料維護初始化資料 DTO
    /// </summary>
    public class IAMNC1050InitDataDto
    {
        /// <summary>
        /// 使用者ID最小長度
        /// </summary>
        public int IdMinLen { get; set; } = new();

        /// <summary>
        /// 密碼最小長度
        /// </summary>
        public int PassMinLen { get; set; } = new();

        /// <summary>
        /// 密碼不可同帳號或名稱
        /// </summary>
        public string PassNoSameIdName { get; set; } = string.Empty;

        /// <summary>
        /// 密碼不可含特殊字元
        /// </summary>
        public string PassNoSpecChar { get; set; } = string.Empty;

        /// <summary>
        /// 密碼必須文數字混合
        /// </summary>
        public string PassMixCharNum { get; set; } = string.Empty;

        /// <summary>
        /// 分區別清單 (PXX.908)
        /// </summary>
        public List<OptionDto> BranchCodeList { get; set; } = new();

        /// <summary>
        /// 使用者身分別清單 (IAM.004)
        /// </summary>
        public List<OptionDto> UserKindList { get; set; } = new();

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto> OrganizationList { get; set; } = new();

        /// <summary>
        /// 印表機群組清單
        /// </summary>
       // public List<OptionDto> PrinterGroupList { get; set; } = new();
    }
}