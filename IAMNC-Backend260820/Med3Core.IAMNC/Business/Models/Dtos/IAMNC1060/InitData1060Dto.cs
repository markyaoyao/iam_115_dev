namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060
{
    /// <summary>
    /// IAMNC1060 代理人設定資料維護初始化資料 DTO
    /// </summary>
    public class InitData1060Dto
    {
        /// <summary>
        /// 業務類型清單
        /// </summary>
        public List<OptionDto> FunctionIdList { get; set; } = [];

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OuIdList { get; set; } = new();
    }

    public class UserSameOuid1060Dto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string BranchCode { get; set; }
        public string OuId { get; set; }
        public string OuName { get; set; }
    }
}
