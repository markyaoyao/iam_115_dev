using System;
using System.Collections.Generic;

namespace Med3Core.IAMNC.Infrastructure.Extensions
{
    /// <summary>
    /// 分區代碼相關擴充方法
    /// </summary>
    public static class BranchCodeExtensions
    {
        /// <summary>
        /// 分區代碼與字母對應表
        /// A=本局, B=臺北, C=北區, D=中區, E=南區, F=高屏, G=東區
        /// </summary>
        private static readonly Dictionary<char, string> BranchMapping = new Dictionary<char, string>
        {
            { 'A', "0" }, // 本局 (Headquarters)
            { 'B', "1" }, // 臺北業務組
            { 'C', "2" }, // 北區業務組
            { 'D', "3" }, // 中區業務組
            { 'E', "4" }, // 南區業務組
            { 'F', "5" }, // 高屏業務組
            { 'G', "6" }  // 東區業務組
        };

        /// <summary>
        /// 分區代碼與名稱對應表
        /// </summary>
        private static readonly Dictionary<string, string> BranchNameMapping = new Dictionary<string, string>
        {
            { "0", "本局" },
            { "1", "臺北業務組" },
            { "2", "北區業務組" },
            { "3", "中區業務組" },
            { "4", "南區業務組" },
            { "5", "高屏業務組" },
            { "6", "東區業務組" }
        };

        /// <summary>
        /// 從機關群組代碼取得分區代碼
        /// </summary>
        /// <param name="mgrouId">機關群組代碼，例如：AH20A, BH20A</param>
        /// <returns>分區代碼 (0-6)</returns>
        public static string GetBranchCode(this string mgrouId)
        {
            if (string.IsNullOrWhiteSpace(mgrouId))
            {
                return "0"; // 預設為本局
            }

            char firstChar = char.ToUpper(mgrouId[0]);

            if (BranchMapping.TryGetValue(firstChar, out var branchCode))
            {
                return branchCode;
            }

            // 無法判斷時預設為本局
            return "0";
        }

        /// <summary>
        /// 從機關群組代碼取得分區代碼（有錯誤處理）
        /// </summary>
        /// <param name="mgrouId">機關群組代碼</param>
        /// <param name="branchCode">分區代碼</param>
        /// <param name="defaultValue">預設值（預設為 "0"）</param>
        /// <returns>是否成功取得</returns>
        public static bool TryGetBranchCode(this string mgrouId, out string branchCode, string defaultValue = "0")
        {
            branchCode = defaultValue;

            if (string.IsNullOrWhiteSpace(mgrouId) || mgrouId.Length == 0)
            {
                return false;
            }

            char firstChar = char.ToUpper(mgrouId[0]);

            if (BranchMapping.TryGetValue(firstChar, out var code))
            {
                branchCode = code;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 取得分區名稱
        /// </summary>
        /// <param name="branchCode">分區代碼 (0-6)</param>
        /// <returns>分區名稱</returns>
        public static string GetBranchName(this string branchCode)
        {
            if (BranchNameMapping.TryGetValue(branchCode ?? "0", out var name))
            {
                return name;
            }
            return "未知分區";
        }

        /// <summary>
        /// 判斷是否為本局
        /// </summary>
        /// <param name="branchCode">分區代碼</param>
        /// <returns>是否為本局 (branchCode == "0" 或 null)</returns>
        public static bool IsHeadquarters(this string branchCode)
        {
            return string.IsNullOrEmpty(branchCode) || branchCode == "0";
        }

        /// <summary>
        /// 判斷是否為分區
        /// </summary>
        /// <param name="branchCode">分區代碼</param>
        /// <returns>是否為分區 (branchCode != "0" 且 != null)</returns>
        public static bool IsBranch(this string branchCode)
        {
            return !string.IsNullOrEmpty(branchCode) && branchCode != "0";
        }

        /// <summary>
        /// 從字母代碼取得分區代碼
        /// </summary>
        /// <param name="letter">字母代碼 (A-G)</param>
        /// <returns>分區代碼 (0-6)</returns>
        public static string FromLetter(char letter)
        {
            char upperLetter = char.ToUpper(letter);
            return BranchMapping.TryGetValue(upperLetter, out var code) ? code : "0";
        }

        /// <summary>
        /// 從分區代碼取得字母代碼
        /// </summary>
        /// <param name="branchCode">分區代碼 (0-6)</param>
        /// <returns>字母代碼 (A-G)</returns>
        public static char ToLetter(this string branchCode)
        {
            foreach (var kvp in BranchMapping)
            {
                if (kvp.Value == branchCode)
                {
                    return kvp.Key;
                }
            }
            return 'A'; // 預設本局
        }

        /// <summary>
        /// 從機關群組代碼取得分區字母
        /// </summary>
        /// <param name="mgrouId">機關群組代碼</param>
        /// <returns>分區字母 (A-G)</returns>
        public static char GetBranchLetter(this string mgrouId)
        {
            if (string.IsNullOrWhiteSpace(mgrouId))
            {
                return 'A'; // 預設為本局
            }

            return char.ToUpper(mgrouId[0]);
        }
    }
}
