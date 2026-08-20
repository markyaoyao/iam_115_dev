namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080
{
    public class InitData1080Dto
    {
        /// <summary>
        /// 轉調/離職類別清單
        /// </summary>
        public List<OptionDto> LeaveKindList { get; set; } = [];

        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OuIdList { get; set; } = new();
    }
}
