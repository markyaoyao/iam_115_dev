using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Med3Core.IAMNC.Business.Queries.IAMNC1060
{
    /// <summary>
    /// 代理人設定查詢 DTO
    /// </summary>
    public class IAMNC1060QueryDto
    {
        /// <summary>
        /// 分區
        /// </summary>
        public string? BranchCode { get; set; }

        /// <summary>
        /// 業務類別，多選
        /// RowId：資料列識別碼
        /// 查詢/新增不會有
        /// 更新一定會有
        /// </summary>
        public List<FunIds?> FunId { get; set; } = [];

        /// <summary>
        /// 申請人代號
        /// </summary>
        public string? ReviewUserId { get; set; }

        /// <summary>
        /// 申請人名稱
        /// </summary>
        public string? ReviewUserName { get; set; }

        /// <summary>
        /// 代理人代號
        /// </summary>
        public string? AgentUserId { get; set; }

        /// <summary>
        /// 代理人名稱
        /// </summary>
        public string? AgentUserName { get; set; }

        /// <summary>
        /// 代理日期起日
        /// </summary>
        public string? SDate { get; set; }

        /// <summary>
        /// 代理日期迄日
        /// </summary>
        public string? EDate { get; set; }

        /// <summary>
        /// 代理日期
        /// </summary>
        public string? Date { get; set; }

        /// <summary>
        /// 1060: 只要查詢該登入帳號的資料
        /// 1061: 查詢所有資料
        /// </summary>   
        [Required]
        public string Mode { get; set; }

        /// <summary>
        /// 單位科別代碼
        /// </summary>
        public string? OuId { get; set; }

        /// <summary>
        /// 目前所在頁面。預設為1
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每頁頁數
        /// </summary>
        public int PageSize { get; set; }
    }

    public class FunIds
    {
        /// <summary>
        /// 資料列識別碼
        /// 查詢/新增，不會有
        /// 更新一定會有
        /// </summary>
        [DefaultValue("AAAqnXACRAAAk7fAAE")]
        public string? Row_Id { get; set; }

        /// <summary>
        /// 功能代碼
        /// IAMNC0101
        /// </summary>
        [DefaultValue("IAM2050")]
        [Required]
        public string? FunId { get; set; }

        /// <summary>
        /// 功能代碼名稱
        /// 複製他人權限
        /// </summary>
        public string? FunName { get; set; }
    }

    /// <summary>
    /// 尋找同科的代理人設定查詢 DTO
    /// </summary>
    public class IAMNC1060QueryUnitDto
    {
        /// <summary>
        /// 分區別
        /// </summary>
        //[DefaultValue("1")]
        //public string BranchCode { get; set; }

        /// <summary>
        /// 科別
        /// </summary>
        [DefaultValue("BSL0D")]
        [Required]
        public List<string?> OuId { get; set; }

        public string? UserId { get; set; }

        /// <summary>
        /// 目前所在頁面。預設為1
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每頁頁數
        /// </summary>
        public int PageSize { get; set; }
    }

}
