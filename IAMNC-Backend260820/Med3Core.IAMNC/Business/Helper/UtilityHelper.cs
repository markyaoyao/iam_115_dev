namespace Med3Core.IAMNC.Business.EF.Helper
{
    /// <summary>
    /// 日期格式轉換輔助類別
    /// </summary>
    public static class UtilityHelper
    {
        /// <summary>
        /// 將民國年日期字串轉換為西元年日期字串
        /// </summary>
        /// <param name="rocDate">民國年日期，格式為 yyy/MM/dd，例如 115/01/02</param>
        /// <returns>西元年日期字串，格式為 yyyyMMdd（8碼），例如 20260102；格式不符時回傳 null</returns>
        /// <example>
        /// DateHelper.ConvertRocToAd("115/01/02") // 回傳 "20260102"
        /// DateHelper.ConvertRocToAd("100/12/31") // 回傳 "20111231"
        /// DateHelper.ConvertRocToAd(null)        // 回傳 null
        /// DateHelper.ConvertRocToAd("20260102")  // 回傳 null（非民國格式）
        /// </example>
        public static string? ConvertRocToAd(string? rocDate)
        {
            if (string.IsNullOrWhiteSpace(rocDate))
                return string.Empty;
            try
            {
                // 格式：yyy/MM/dd，拆分為 3 段
                var parts = rocDate.Trim().Split('/');
                if (parts.Length != 3)
                    return string.Empty;

                if (!int.TryParse(parts[0], out int rocYear))
                    return string.Empty;

                int adYear = rocYear + 1911;



                // 確保月份與日期補零至兩碼
                string month = parts[1].PadLeft(2, '0');
                string day = parts[2].PadLeft(2, '0');

                return $"{adYear}{month}{day}";
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}