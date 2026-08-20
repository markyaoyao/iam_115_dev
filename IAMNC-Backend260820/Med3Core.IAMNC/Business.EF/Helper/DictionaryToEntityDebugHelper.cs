using NLog;

namespace Med3Core.IAMNC.Business.EF.Helper
{
    /// <summary>
    /// 用於診斷 Dictionary 到 Entity 轉換問題的輔助類別
    /// </summary>
    public static class DictionaryToEntityDebugHelper
    {
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// 診斷並記錄 Dictionary 欄位與 Entity 屬性的映射情況
        /// </summary>
        /// <typeparam name="T">目標 Entity 類型</typeparam>
        /// <param name="dict">來源 Dictionary</param>
        /// <param name="typeName">類型名稱（用於 Log）</param>
        public static void DiagnoseMappingIssues<T>(Dictionary<string, object> dict, string typeName = null) where T : new()
        {
            typeName = typeName ?? typeof(T).Name;
            var props = typeof(T).GetProperties();
            
            _logger.Info("========== 開始診斷 " + typeName + " 的欄位映射 ==========");
            _logger.Info($"Dictionary 中共有 {dict.Count} 個欄位");
            _logger.Info($"{typeName} 類別共有 {props.Length} 個屬性");
            
            // 列出所有 Dictionary 中的欄位
            _logger.Info("\n=== Dictionary 中的欄位清單 ===");
            foreach (var key in dict.Keys.OrderBy(k => k))
            {
                var value = dict[key];
                var valueType = value?.GetType().Name ?? "NULL";
                var valueStr = value?.ToString() ?? "NULL";
                if (valueStr.Length > 50) valueStr = valueStr.Substring(0, 50) + "...";
                _logger.Info($"  [{key}] = {valueStr} ({valueType})");
            }
            
            // 檢查每個屬性是否能找到對應的欄位
            _logger.Info("\n=== 屬性映射檢查 ===");
            foreach (var prop in props.OrderBy(p => p.Name))
            {
                string propNameUpper = prop.Name.ToUpper();
                bool foundDirect = dict.ContainsKey(propNameUpper);
                bool foundInMapping = false;
                string matchedKey = null;
                
                if (!foundDirect)
                {
                    // 檢查映射表
                    var mappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "JOINT_TRAIL_MARK", "JOINTREVEIWMARK" },
                        { "MULTI_USER_MARK", "MULTIUSERMARK" },
                        { "NEXT_OU_ID", "NEXTREVIEWOUID" },
                        { "AGENT_BRANCH_CODE", "AGENTBRANCHCODE" },
                        { "AGENT_USER_ID", "AGENTUSERID" },
                        { "AGENT_OU_ID", "AGENTOU ID" },
                        { "REVIEW_USER_ID", "REVIEWUSERID" },
                        { "REVIEW_OU_ID", "REVIEWOUID" },
                        { "REVIEW_BRANCH_CODE", "REVIEWBRANCHCODE" },
                        { "REVIEW_MARK", "REVIEWMARK" },
                        { "REVIEW_DESC", "REVIEWDESC" },
                        { "EXECURE_MARK", "EXECUREMARK" },
                        { "NEXT_REVIEW_ID", "NEXTREVIEWID" },
                        { "NEXT_APPRO_LEVEL", "NEXTAPPROLEVEL" },
                        { "NEXT_BRANCH_CODE", "NEXTBRANCHCODE" }
                    };
                    
                    foreach (var mapping in mappings)
                    {
                        if (mapping.Value.Equals(propNameUpper, StringComparison.OrdinalIgnoreCase))
                        {
                            if (dict.ContainsKey(mapping.Key))
                            {
                                foundInMapping = true;
                                matchedKey = mapping.Key;
                                break;
                            }
                        }
                    }
                }
                
                string status;
                if (foundDirect)
                {
                    status = $"? 直接匹配 [{propNameUpper}]";
                }
                else if (foundInMapping)
                {
                    status = $"? 透過映射 [{matchedKey}] -> [{prop.Name}]";
                }
                else
                {
                    status = $"? 找不到對應欄位 (查找: {propNameUpper})";
                }
                
                _logger.Info($"  {prop.Name} ({prop.PropertyType.Name}): {status}");
            }
            
            // 列出 Dictionary 中未被使用的欄位
            _logger.Info("\n=== Dictionary 中未被使用的欄位 ===");
            var usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in props)
            {
                string propNameUpper = prop.Name.ToUpper();
                if (dict.ContainsKey(propNameUpper))
                {
                    usedKeys.Add(propNameUpper);
                }
            }
            
            foreach (var key in dict.Keys.OrderBy(k => k))
            {
                if (!usedKeys.Contains(key))
                {
                    _logger.Info($"  [{key}] = {dict[key]}");
                }
            }
            
            _logger.Info("========== 診斷 " + typeName + " 完成 ==========\n");
        }
    }
}
