using System.Diagnostics;
using NLog;

namespace Med3Core.IAMNC.Business.EF.Helper
{
    public class DictionaryToEntityHelper : IDictionaryToEntityHelper
    {
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();
        
        // 定義資料庫欄位名與 DTO 屬性名的映射（資料庫欄位 -> DTO屬性）
        private static readonly Dictionary<string, string> FieldNameMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // ApplyFlowCtrlDto 基本欄位映射
            { "APPLY_NO", "APPLYNO" },
            { "SEQ_NO", "SEQNO" },
            { "STEP_NO", "STEPNO" },
            { "FORM_TYPE", "FORMTYPE" },
            { "FLOW_STATUS", "FLOWSTATUS" },
            { "APPLY_TYPE", "APPLYTYPE" },
            { "APPLY_DESC", "APPLYDESC" },
            { "APPLY_DATE", "APPLYDATE" },
            
            // Agent 相關欄位
            { "AGENT_BRANCH_CODE", "AGENTBRANCHCODE" },
            { "AGENT_USER_ID", "AGENTUSERID" },
            { "AGENT_OU_ID", "AGENTOUID" },
            
            // Review 相關欄位
            { "REVIEW_USER_ID", "REVIEWUSERID" },
            { "REVIEW_OU_ID", "REVIEWOUID" },
            { "REVIEW_BRANCH_CODE", "REVIEWBRANCHCODE" },
            { "REVIEW_DATE", "REVIEWDATE" },
            { "REVIEW_MARK", "REVIEWMARK" },
            { "REVIEW_DESC", "REVIEWDESC" },
            
            // 特殊標記欄位
            { "JOINT_TRAIL_MARK", "JOINTREVEIWMARK" },
            { "MULTI_USER_MARK", "MULTIUSERMARK" },
            { "EXECURE_MARK", "EXECUREMARK" },
            
            // 審核者相關欄位
            { "APPRO_LEVEL", "APPROLEVEL" },
            
            // Next Review 相關欄位
            { "NEXT_REVIEW_ID", "NEXTREVIEWID" },
            { "NEXT_APPRO_LEVEL", "NEXTAPPROLEVEL" },
            { "NEXT_OU_ID", "NEXTREVIEWOUID" },
            { "NEXT_BRANCH_CODE", "NEXTBRANCHCODE" },
            
            // 其他欄位
            { "PROXY_ID", "PROXYID" },
            { "CREATE_USER", "CREATEUSER" },
            { "CREATE_DATE", "CREATEDATE" },
            { "TXT_USER", "TXTUSER" },
            { "TXT_DATE", "TXTDATE" },
            { "TXT_MARK", "TXTMARK" }
        };

        public T Convert<T>(Dictionary<string, object> dict) where T : new()
        {
            var entity = new T();
            var props = typeof(T).GetProperties();
            var typeName = typeof(T).Name;
            
            foreach (var prop in props)
            {
                string propNameUpper = prop.Name.ToUpper();
                object value = null;
                bool found = false;
                string matchedKey = null;

                // 1. 先嘗試直接匹配屬性名
                if (dict.TryGetValue(propNameUpper, out value))
                {
                    found = true;
                    matchedKey = propNameUpper;
                }
                // 2. 再嘗試使用映射表查找
                else
                {
                    foreach (var mapping in FieldNameMappings)
                    {
                        if (mapping.Value.Equals(propNameUpper, StringComparison.OrdinalIgnoreCase))
                        {
                            if (dict.TryGetValue(mapping.Key, out value))
                            {
                                found = true;
                                matchedKey = mapping.Key;
                                break;
                            }
                        }
                    }
                }

                if (found && value != null && value != DBNull.Value)
                {
                    try
                    {
                        var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        var valueStr = value.ToString();

                        if (propType == typeof(string))
                        {
                            prop.SetValue(entity, valueStr);
                        }
                        else if (propType == typeof(int))
                        {
                            if (int.TryParse(valueStr, out var intValue))
                            {
                                prop.SetValue(entity, intValue);
                            }
                            else
                            {
                                _logger.Warn($"[{typeName}.{prop.Name}] 無法轉換為 int: '{valueStr}'");
                            }
                        }
                        else if (propType == typeof(decimal))
                        {
                            if (decimal.TryParse(valueStr, out var decimalValue))
                            {
                                prop.SetValue(entity, decimalValue);
                            }
                            else
                            {
                                _logger.Warn($"[{typeName}.{prop.Name}] 無法轉換為 decimal: '{valueStr}'");
                            }
                        }
                        else if (propType == typeof(DateTime))
                        {
                            if (DateTime.TryParse(valueStr, out var dateValue))
                            {
                                prop.SetValue(entity, dateValue);
                            }
                            else
                            {
                                _logger.Warn($"[{typeName}.{prop.Name}] 無法轉換為 DateTime: '{valueStr}'");
                            }
                        }
                        else if (propType == typeof(bool))
                        {
                            // 支援 'Y'/'N' 字串轉 bool
                            if (valueStr.Equals("Y", StringComparison.OrdinalIgnoreCase) || 
                                valueStr.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                                valueStr.Equals("True", StringComparison.OrdinalIgnoreCase))
                            {
                                prop.SetValue(entity, true);
                            }
                            else if (valueStr.Equals("N", StringComparison.OrdinalIgnoreCase) || 
                                     valueStr.Equals("0", StringComparison.OrdinalIgnoreCase) ||
                                     valueStr.Equals("False", StringComparison.OrdinalIgnoreCase))
                            {
                                prop.SetValue(entity, false);
                            }
                            else if (bool.TryParse(valueStr, out var boolValue))
                            {
                                prop.SetValue(entity, boolValue);
                            }
                            else
                            {
                                _logger.Warn($"[{typeName}.{prop.Name}] 無法轉換為 bool: '{valueStr}'");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex, $"[{typeName}.{prop.Name}] 屬性賦值失敗，DB欄位:{matchedKey}, 值:{value}");
                    }
                }
            }
            
            return entity;
        }
    }
}