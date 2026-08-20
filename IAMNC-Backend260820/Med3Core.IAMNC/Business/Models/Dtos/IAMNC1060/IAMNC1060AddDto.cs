using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060
{
    /// <summary>
    /// IAMNC1060 代理人設定資料 新增 DTO
    /// </summary>
    public class IAMNC1060AddDto
    {
        /// <summary>
        /// <para>業務類別，多選</para>
        /// <para>RowId：資料列識別碼</para>
        /// <para>查詢/新增不會有</para>
        /// <para>更新一定會有</para>
        /// </summary>
        public List<FunIds?> FunId { get; set; } = [];

        /// <summary>申請人</summary>
        public string ReviewUserId { get; set; } = string.Empty;

        /// <summary>申請人姓名</summary>
        public string? ReviewUserName { get; set; } = string.Empty;

        /// <summary>代理人ID</summary>
        public string AgentUserId { get; set; } = string.Empty;

        /// <summary>代理人姓名</summary>
        public string? AgentUserName { get; set; } = string.Empty;

        /// <summary>代理日期起日(轉成民國年月日)</summary>
        public string? ValidSDate { get; set; }

        /// <summary>代理日期迄日(轉成民國年月日)</summary>
        public string? ValidEDate { get; set; }

        [JsonIgnore]
        public string? FunctionId { get; set; } = string.Empty;

        [JsonIgnore]
        public string? Row_Id { get; set; } = string.Empty;
    }
}
