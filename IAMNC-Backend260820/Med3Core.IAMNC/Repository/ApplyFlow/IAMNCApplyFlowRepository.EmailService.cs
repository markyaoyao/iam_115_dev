using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.ApplyFlow
{
    public partial class IAMNCApplyFlowRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reviewOrder"></param>
        /// <param name="branchCode"></param>
        /// <param name="submitBranchCode"></param>
        /// <param name="roleId"></param>
        /// <param name="ouId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<string>> GetReviewRoleUsers(string reviewOrder, string branchCode, string submitBranchCode, string roleId, string ouId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetReviewRoleUsers");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @" SELECT DISTINCT A.USER_ID
                         FROM IAMNO_REL_USER_ROLE A
                         JOIN IAMNO_USER B
                           ON A.BRANCH_CODE = B.BRANCH_CODE
                          AND A.USER_ID = B.USER_ID
                        WHERE A.BRANCH_CODE = DECODE(:reviewOrder, 'A1', :submitBranchCode, :branchCode)
                          AND A.ROLE_ID = :roleId
                          AND B.OU_ID = DECODE(:reviewOrder, 'A1', :ouId, B.OU_ID)
                     ORDER BY A.USER_ID ",

                    new[]
                    {
                        new OracleParameter("reviewOrder", reviewOrder),
                        new OracleParameter("submitBranchCode", submitBranchCode),
                        new OracleParameter("branchCode", branchCode),
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("ouId", ouId),
                    });

                return dict
                    .Select(d => d["USER_ID"]?.ToString())
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Select(x => x!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetReviewRoleUsers failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }
    }
}
