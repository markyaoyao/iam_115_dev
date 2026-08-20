namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080
{
    /// <summary>
    /// 新增/修改 DTO
    /// </summary>
    public class IAMNC1080AddDto
    {
        /// <summary>轉調離職人員代號</summary>
        public string UserId { get; set; }

        /// <summary>轉調離職類別</summary>
        public string LeaveKind { get; set; }

        /// <summary>轉調離職日期</summary>
        public string LeaveDate { get; set; }

        /// <summary>轉調單位代號</summary>
        public string OuId { get; set; }
    }
}
