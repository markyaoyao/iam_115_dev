using Microsoft.OpenApi.Extensions;
using System.ComponentModel;

namespace Med3Core.IAMNC.Infrastructure.Extensions
{
    /// <summary>
    /// enum的擴充方法
    /// </summary>

    public static class EnumExtension
    {
        /// <summary>
        /// 取得Enum的說明
        /// </summary>
        /// <param name="enumVulue"></param>
        /// <returns>回傳描述或null</returns>
        public static string? GetDescription(this Enum enumVulue)
        {
            var descriptionAttribute = enumVulue.GetAttributeOfType<DescriptionAttribute>();
            if (descriptionAttribute != null)
            {
                return descriptionAttribute.Description;
            }
            return null;
        }
    }
}