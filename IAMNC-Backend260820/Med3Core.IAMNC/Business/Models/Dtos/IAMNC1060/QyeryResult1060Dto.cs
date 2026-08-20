using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060
{
    /// <summary>
    /// 查詢代理人基本設定資料回傳結果 DTO
    /// </summary>
    public class QyeryResult1060Dto
    {
        /// <summary>
        /// RowId 資料列識別碼
        /// </summary>
        public string Row_Id { get; set; } = string.Empty;

        /// <summary>
        /// <para>業務類別，多選</para>
        /// <para>RowId：資料列識別碼</para>
        /// <para>查詢/新增不會有</para>
        /// <para>更新一定會有</para>
        /// </summary>
        public List<FunIds?> FunId { get; set; } = [];

        [JsonIgnore]
        public string FunctionId { get; set; } = string.Empty;

        [JsonIgnore]
        public string FunctionName { get; set; } = string.Empty;

        /// <summary>申請人代號</summary>
        public string ReviewUserId { get; set; } = string.Empty;

        /// <summary>申請人名字</summary>
        public string ReviewUserName { get; set; } = string.Empty;

        /// <summary>代理人ID</summary>
        public string AgentUserId { get; set; } = string.Empty;

        /// <summary>代理人</summary>
        public string AgentUserName { get; set; } = string.Empty;

        /// <summary>代理日期起日(轉成民國年月日)</summary>
        public string? ValidSDate { get; set; }

        /// <summary>代理日期迄日(轉成民國年月日)</summary>
        public string? ValidEDate { get; set; }

        /// <summary>建立者科別ID</summary>
        public string OuId { get; set; }

        /// <summary>建立者科別名稱</summary>
        public string OuName { get; set; }

        /// <summary>建立日期(轉成民國年月日)</summary>
        public string CreateDate { get; set; }

        /// <summary>建立人員</summary>
        public string CreateUserId { get; set; }

        /// <summary>建立人員名稱</summary>
        public string CreateUserName { get; set; }

        /// <summary>異動日期(轉成民國年月日)</summary>
        public string TxtDate { get; set; }

        /// <summary>異動人員</summary>
        public string TxtUserId { get; set; }

        /// <summary>異動人員名稱</summary>
        public string TxtUserName { get; set; }
    }
}
