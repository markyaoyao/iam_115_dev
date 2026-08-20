namespace Med3Core.IAMNC.Domain.Enums
{
    /// <summary>
    /// 紀錄操作類型
    /// </summary>
    public static class LogKind
    {
        /// <summary>新增</summary>
        public const string Create = "I";

        /// <summary>更新</summary>
        public const string Update = "U";

        /// <summary>刪除</summary>
        public const string Delete = "D";

        /// <summary>
        /// 轉換，取得名稱
        /// </summary>
        /// <param name="value"></param>
        public static string GetName(string value)
        {
            return value switch
            {
                Create => nameof(Create),
                Update => nameof(Update),
                Delete => nameof(Delete),
                _ => "Unknown"
            };
        }

        public static string GetCode(string name)
        {
            return name switch
            {
                nameof(Create) => Create,
                nameof(Update) => Update,
                nameof(Delete) => Delete,
                _ => throw new ArgumentException($"Unknown LogKind: {name}")
            };
        }
    }
}
