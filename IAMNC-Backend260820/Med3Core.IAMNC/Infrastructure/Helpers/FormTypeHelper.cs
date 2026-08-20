namespace Med3Core.IAMNC.Infrastructure.Helpers
{
    public static class FormTypeHelper
    {
        private static readonly Dictionary<string, string> FormTypeMap = new()
        {
            { "M", "1" },
            { "E", "2" },
            { "C", "3" },
            { "R", "4" },
            { "A", "5" },
            { "U", "6" },
            { "D", "7" }
        };

        public static string ToConvFormType(string? applyType)
        {
            if (string.IsNullOrEmpty(applyType)) return "X";
            return FormTypeMap.TryGetValue(applyType.ToUpper(), out var value) ? value : "X";
        }
    }
}