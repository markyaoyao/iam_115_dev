namespace Med3Core.IAMNC.Domain.Enums
{
    public static class FileEnum
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetName(this FileEnums key) => key switch
        {
            FileEnums.AccNo => "NHI_IAM",
            FileEnums.Group => "IamFile",
            //FileEnums.AccNo => "NHI_IPA",
            //FileEnums.Group => "IpaRpt",
            _ => throw new ArgumentOutOfRangeException(nameof(key), "已超出範圍，未設 Base Uri"),
        };
        public enum FileEnums
        {
            /// <summary>
            /// 帳號
            /// </summary>
            AccNo,
            /// <summary>
            /// 權限群組
            /// </summary>
            Group,
        }
    }
}
