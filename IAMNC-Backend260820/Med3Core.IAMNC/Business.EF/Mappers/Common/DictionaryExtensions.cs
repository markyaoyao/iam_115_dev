namespace Med3Core.IAMNC.Business.EF.Mappers.Common
{
    public static class DictionaryExtensions
    {
        /// <summary>
        /// 取出字串，若不存在則為 null。
        /// </summary>
        public static string? GetString(this Dictionary<string, object> source, string key)
        {
            return source.TryGetValue(key, out var value)
                ? value?.ToString()
                : null;
        }

        /// <summary>
        /// 取出字串，若不存在則為空字串。
        /// </summary>
        public static string GetStringOrEmpty(this Dictionary<string, object> source, string key)
        {
            return source.TryGetValue(key, out var value)
                ? value?.ToString() ?? string.Empty
                : string.Empty;
        }

        /// <summary>
        /// 嘗試解析為日期字串格式 yyyy/MM/dd，若格式不正確則為 null。
        /// </summary>
        public static string? GetFormattedDate(this Dictionary<string, object> source, string key)
        {
            if (source.TryGetValue(key, out var value) && value != null)
            {
                if (DateTime.TryParse(value.ToString(), out var dt))
                {
                    return dt.ToString("yyyy/MM/dd");
                }
            }
            return null;
        }
    }
}
