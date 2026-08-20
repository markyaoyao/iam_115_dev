namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class MyPrtQueDataListResponseDto
    {
        /// <summary>
        /// 回傳值
        /// 00：表示WEB API 呼叫成功
        /// 01：連線數過多，請稍後再試
        /// 02：系統發生異常
        /// 03：欄位檢核錯誤
        /// </summary>
        public string? RtnCode { get; set; }

        /// <summary>
        /// 回傳錯誤訊息(回傳值00時為NULL)
        /// </summary>
        public string? RtnMsg { get; set; }

        /// <summary>
        /// 電子郵件序號(回傳值非0時為NULL)
        /// </summary>
        public string? CaseNo { get; set; }
    }
}
