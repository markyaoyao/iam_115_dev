namespace Med3Core.IAMNC.Infrastructure.Interface
{
    public interface IDateExtentions
    {
        string? ConverToRocYear(DateTime? date);
        DateTime? ConverToGregorianYear(string? date);
        string? ConvertToROCDateString(string? dateString);
        string? ConvertROCToGregorianString(string? rocDateString);
        bool IsROCDateFormat(string? dateString);
        /// <summary>
        /// 確認是否為 ROC 日期格式，若是則轉換為西元日期格式，否則回傳 null
        /// </summary>
        /// <param name="dateString"></param>
        /// <returns></returns>
        string? CheckConvertToGregorianString(string? dateString);
    }
}
