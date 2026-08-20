using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public partial class IAMNC2020N01Repository
    {
        /// <summary>
        /// 日期字串解析輔助方法
        /// </summary>
        private static string ParseDateString(string dateStr)
        {
            if (string.IsNullOrEmpty(dateStr))
                return DateTime.Now.ToString("yyyyMMdd");

            if (DateTime.TryParse(dateStr, out DateTime date))
            {
                return date.ToString("yyyyMMdd");
            }

            // 如果已經是 yyyyMMdd 格式,移除分隔符號
            return dateStr.Replace("/", "").Replace("-", "");
        }
        

        /// <summary>
        /// SQL200 - 取得角色權限申請表紀錄明細
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>
        /// <remarks>
        /// ⚠️ 已過時：此方法查詢欄位不完整（缺少 DECIDE_DATE, SDATE, EDATE 等欄位）
        /// 建議改用 IAMNCFlowLibRepository.GetApplicationDetailByKey(applyNo) 取得完整資料
        /// </remarks>
        //[Obsolete("請使用 IAMNCFlowLibRepository.GetApplicationDetailByKey 代替，該方法提供更完整的欄位資料")]
        //public async Task<ApplicationDetailEntity?> GetApplicationDetailsByCondition(ApplicationsQueryEntity entity, string loginUserId)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicationDetailsByCondition");
        //    try
        //    {
        //        // 日期格式處理
        //        string applySDateStr = ParseDateString(entity.ApplySDate);
        //        string applyEDateStr = ParseDateString(entity.ApplyEDate);

        //        var sb = new StringBuilder();
        //        var parameters = new List<OracleParameter>();

        //        sb.AppendLine("SELECT M.FLOW_PROC_NO AS APPLY_NO");
        //        sb.AppendLine("     , M.FORM_TYPE");
        //        sb.AppendLine("     , M.APPLY_TYPE");
        //        sb.AppendLine("     , M.APPLY_DATE");
        //        sb.AppendLine("     , M.APPLY_DESC");
        //        sb.AppendLine("     , M.SUBMIT_BRANCH_CODE");
        //        sb.AppendLine("     , M.SUBMIT_USER_ID");
        //        sb.AppendLine("     , M.SUBMIT_OU_ID");
        //        sb.AppendLine("     , M.MULTI_USER_MARK");
        //        sb.AppendLine("     , M.NEXT_REVIEW_ORDER");
        //        sb.AppendLine("     , M.APPLY_USER_ID");
        //        sb.AppendLine("     , M.APPLY_OU_ID");
        //        sb.AppendLine("     , M.APPLY_BRANCH_CODE");
        //        sb.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL M");
        //        sb.AppendLine("     , IAMNO_REVIEW_USER U");
        //        sb.AppendLine(" WHERE M.FORM_TYPE = 'U'");
        //        sb.AppendLine("   AND M.BUS_CODE = 'IAM'");
        //        sb.AppendLine("   AND M.FLOW_PROC_NO = U.APPLY_NO");

        //        // 分區代碼 (必填)
        //        sb.AppendLine("   AND M.SUBMIT_BRANCH_CODE = :branchCode");
        //        parameters.Add(new OracleParameter("branchCode", entity.BranchCode));

        //        // 登入使用者 (必填)
        //        sb.AppendLine("   AND M.SUBMIT_USER_ID = :loginUserId");
        //        parameters.Add(new OracleParameter("loginUserId", loginUserId));

        //        // 申請類型 (選填)
        //        if (!string.IsNullOrEmpty(entity.ApplyType))
        //        {
        //            sb.AppendLine("   AND M.APPLY_TYPE = :applyType");
        //            parameters.Add(new OracleParameter("applyType", entity.ApplyType));
        //        }

        //        // 申請日期範圍
        //        sb.AppendLine("   AND M.APPLY_DATE >= TO_DATE(:applySDate, 'yyyyMMdd')");
        //        sb.AppendLine("   AND M.APPLY_DATE <= TO_DATE(:applyEDate, 'yyyyMMdd')");
        //        parameters.Add(new OracleParameter("applySDate", applySDateStr));
        //        parameters.Add(new OracleParameter("applyEDate", applyEDateStr));

        //        // 申請單號 (選填,模糊查詢)
        //        if (!string.IsNullOrEmpty(entity.ApplyNo))
        //        {
        //            sb.AppendLine("   AND M.FLOW_PROC_NO LIKE :applyNo");
        //            parameters.Add(new OracleParameter("applyNo", $"%{entity.ApplyNo}%"));
        //        }

        //        var dict = await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString(), parameters.ToArray());

        //        return dict?.Select(_entityHelper.Convert<ApplicationDetailEntity>).FirstOrDefault();
        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
        //        _logger.LogError(ex, $"GetApplicationDetailsByCondition failed Message:{ex.Message},Inner:{ex.InnerException}");
        //        throw;
        //    }
        //}

        /// <summary>
        /// 查詢使用者角色權限申請紀錄 (包含分頁和總筆數，返回列表資料)
        /// </summary>
        /// <param name="entity">查詢條件</param>
        /// <param name="loginUserId">登入使用者ID</param>
        /// <returns>分頁結果,包含總筆數和申請單列表</returns>
        public async Task<PagedEntityResult<ApplicationListEntity>> QueryApplicationRecords(ApplicationsQueryEntity entity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-QueryApplicationRecords");
            try
            {
                // 日期格式處理
                string applySDateStr = ParseDateString(entity.ApplySDate);
                string applyEDateStr = ParseDateString(entity.ApplyEDate);

                var sb = new StringBuilder();
                var parameters = new List<OracleParameter>();

                sb.AppendLine("SELECT M.FLOW_PROC_NO AS APPLY_NO");
                sb.AppendLine("     , GIAM_TO_CDATE(M.APPLY_DATE) AS APPLY_DATE");
                sb.AppendLine("     , M.SUBMIT_USER_ID");
                sb.AppendLine("     , M.SUBMIT_OU_ID");
                sb.AppendLine("     , M.SUBMIT_BRANCH_CODE");
                sb.AppendLine("     , M.NEXT_REVIEW_ORDER");
                sb.AppendLine("     , GIAM_TO_CDATE(U.DECIDE_DATE) AS DECIDE_DATE");
                sb.AppendLine("     , U.DECIDE_MARK");
                sb.AppendLine("     , COUNT(*) OVER() AS TOTAL_COUNT");
                sb.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL M");
                sb.AppendLine("     , IAMNO_REVIEW_USER U");
                sb.AppendLine(" WHERE M.FORM_TYPE = 'U'");
                sb.AppendLine("   AND M.BUS_CODE = 'IAM'");
                sb.AppendLine("   AND M.FLOW_PROC_NO = U.APPLY_NO");

                // 分區代碼 (必填)
                sb.AppendLine("   AND M.SUBMIT_BRANCH_CODE = :branchCode");
                parameters.Add(new OracleParameter("branchCode", entity.BranchCode));

                // 登入使用者 (必填)
                sb.AppendLine("   AND M.SUBMIT_USER_ID = :loginUserId");
                parameters.Add(new OracleParameter("loginUserId", entity.UserId));

                // 申請類型 (選填)
                if (!string.IsNullOrEmpty(entity.ApplyType))
                {
                    sb.AppendLine("   AND M.APPLY_TYPE = :applyType");
                    parameters.Add(new OracleParameter("applyType", entity.ApplyType));
                }

                // 申請日期範圍
                sb.AppendLine("   AND M.APPLY_DATE >= TO_DATE(:applySDate, 'yyyyMMdd')");
                sb.AppendLine("   AND M.APPLY_DATE <= TO_DATE(:applyEDate, 'yyyyMMdd')");
                parameters.Add(new OracleParameter("applySDate", applySDateStr));
                parameters.Add(new OracleParameter("applyEDate", applyEDateStr));

                // 申請單號 (選填,模糊查詢)
                if (!string.IsNullOrEmpty(entity.ApplyNo))
                {
                    sb.AppendLine("   AND M.FLOW_PROC_NO LIKE :applyNo");
                    parameters.Add(new OracleParameter("applyNo", $"%{entity.ApplyNo}%"));
                }

                // 只查未核定
                if (!entity.IsApproved)
                {
                    sb.AppendLine("   AND U.DECIDE_DATE IS NULL");
                }

                sb.AppendLine(" ORDER BY M.APPLY_DATE DESC, M.FLOW_PROC_NO DESC");
                
                // 計算 OFFSET 值 (避免在 SQL 中使用算術運算)
                int offsetRows = (entity.PageIndex - 1) * entity.PageSize;
                
                sb.AppendLine("OFFSET :offsetRows ROWS");
                sb.AppendLine(" FETCH NEXT :pageSize ROWS ONLY");

                parameters.Add(new OracleParameter("offsetRows", offsetRows));
                parameters.Add(new OracleParameter("pageSize", entity.PageSize));

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString(), parameters.ToArray());

                int totalCount = 0;
                if (dictList != null && dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                {
                    totalCount = Convert.ToInt32(totalObj);
                }

                var applications = dictList?
                    .Select(dict => _entityHelper.Convert<ApplicationListEntity>(dict))
                    .ToList() ?? new List<ApplicationListEntity>();

                return new PagedEntityResult<ApplicationListEntity>
                {
                    TotalCount = totalCount,
                    Entity = applications
                };
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"QueryApplicationRecords failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }
    }
}