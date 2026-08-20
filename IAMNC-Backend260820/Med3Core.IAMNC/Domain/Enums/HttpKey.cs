using System.ComponentModel;

namespace Med3Core.IAMNC.Domain.Enums
{
    public static class HttpKey
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetBaseAddress(this HttpKeys key) => key switch
        {
            HttpKeys.KMS => "https://nhi3kongdp1.intra.nhi.gov.tw",
            HttpKeys.IAM => "https://nhi3kongdp1.intra.nhi.gov.tw",
            HttpKeys.ICM => "https://nhi3kongdp1.intra.nhi.gov.tw",
            HttpKeys.APIM => Environment.GetEnvironmentVariable("APIM_URL") ?? "https://med3apimddev.intra.nhi.gov.tw/",
            _ => throw new ArgumentOutOfRangeException(nameof(key), "已超出範圍，未設 Base Uri"),
        };
        public enum HttpKeys
        {
            /// <summary>
            /// 加解密
            /// </summary>
            [Description("KMS")]
            KMS,
            /// <summary>
            /// 加解密
            /// </summary>
            [Description("IAM")]
            IAM,
            /// <summary>
            /// 加解密
            /// </summary>
            [Description("ICM")]
            ICM,
            /// <summary>
            /// APIM Api
            /// </summary>
            [Description("APIM")]
            APIM,
        }
    }
}