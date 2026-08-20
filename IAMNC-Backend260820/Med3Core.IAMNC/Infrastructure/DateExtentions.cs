using Med3Core.IAMNC.Infrastructure.Interface;
using System.Globalization;

namespace Med3Core.IAMNC.Infrastructure
{
    public class DateExtentions : IDateExtentions
    {
        /// <summary>
        /// 西元轉民國年
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public string? ConverToRocYear(DateTime? date)
        {
            if (date == null)
            {
                return null;
            }

            CultureInfo culture = new CultureInfo("zh-TW");
            culture.DateTimeFormat.Calendar = new TaiwanCalendar();
            return date.Value.ToLocalTime().ToString("yyy/MM/dd", culture);
        }

        /// <summary>
        /// 民國年轉西元
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public DateTime? ConverToGregorianYear(string? date)
        {
            if (string.IsNullOrEmpty(date))
            {
                return null;
            }

            CultureInfo culture = new CultureInfo("zh-TW");
            culture.DateTimeFormat.Calendar = new TaiwanCalendar();
            return DateTime.Parse(date, culture);
        }

        /// <summary>
        /// 將日期字串(yyyyMMdd)轉換為民國年格式(YYY/MM/DD)
        /// </summary>
        /// <param name="dateString">日期字串，格式為 yyyyMMdd</param>
        /// <returns>民國年格式的日期字串 YYY/MM/DD</returns>
        public string? ConvertToROCDateString(string? dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return null;
            }

            // 嘗試解析 yyyyMMdd 格式
            if (DateTime.TryParseExact(dateString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return ConverToRocYear(date);
            }

            // 如果已經是 yyyy/MM/dd 或其他格式，嘗試直接解析
            if (DateTime.TryParse(dateString, out DateTime parsedDate))
            {
                return ConverToRocYear(parsedDate);
            }

            return dateString; // 無法解析則返回原字串
        }

        /// <summary>
        /// 將民國年日期字串轉換為西元年 yyyyMMdd 格式字串（用於存入資料庫）
        /// </summary>
        /// <param name="rocDateString">民國年日期字串，可能格式：YYY/MM/dd, YYY-MM-dd, YYYMMDD</param>
        /// <returns>西元年格式字串 yyyyMMdd，若轉換失敗則返回 null</returns>
        public string? ConvertROCToGregorianString(string? rocDateString)
        {
            if (string.IsNullOrEmpty(rocDateString))
            {
                return null;
            }

            try
            {
                // 使用 ConverToGregorianYear 轉換成 DateTime
                var gregorianDate = ConverToGregorianYear(rocDateString);
                if (gregorianDate == null)
                {
                    return null;
                }

                // 轉換成 yyyyMMdd 格式字串（不含時間）
                return gregorianDate.Value.ToString("yyyyMMdd");
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 判斷日期字串是否為民國年格式
        /// </summary>
        /// <param name="dateString">日期字串</param>
        /// <returns>true=民國年格式, false=西元年格式或無法判斷</returns>
        public bool IsROCDateFormat(string? dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return false;
            }

            // 移除分隔符號
            var cleanDate = dateString.Replace("/", "").Replace("-", "").Trim();

            // 民國年格式通常是 3 位數年份（如 113/01/01 -> 1130101）
            // 西元年格式通常是 4 位數年份（如 2024/01/01 -> 20240101）
            if (cleanDate.Length == 7) // YYYMMDD (民國年)
            {
                return true;
            }

            // 如果有分隔符號，檢查年份部分
            if (dateString.Contains("/") || dateString.Contains("-"))
            {
                var parts = dateString.Split(new[] { '/', '-' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 1 && parts[0].Length == 3)
                {
                    return true; // 年份是 3 位數，很可能是民國年
                }
            }

            return false; // 預設為西元年
        }

        /// <summary>
        /// 對日期字串進行檢查，若為民國年格式則轉換為西元年 yyyyMMdd 格式字串（用於存入資料庫）
        /// </summary>
        /// <param name="DateString">民國年日期字串，可能格式：YYY/MM/dd, YYY-MM-dd, YYYMMDD</param>
        /// <returns>西元年格式字串 yyyyMMdd，若轉換失敗則返回 null</returns>
        public string? CheckConvertToGregorianString(string? dateString)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return null;
            }


            if (IsROCDateFormat(dateString))
            {
                return ConvertROCToGregorianString(dateString);
            }             
            else
            {
                // 嘗試解析 yyyyMMdd 格式
                if (DateTime.TryParseExact(dateString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date.ToString("yyyyMMdd");
                }
                // 如果已經是 yyyy/MM/dd 或其他格式，嘗試直接解析
                if (DateTime.TryParse(dateString, out DateTime parsedDate))
                {
                    return parsedDate.ToString("yyyyMMdd");
                }
                return null; // 無法解析則返回 null
            }

  
        }

    }
}