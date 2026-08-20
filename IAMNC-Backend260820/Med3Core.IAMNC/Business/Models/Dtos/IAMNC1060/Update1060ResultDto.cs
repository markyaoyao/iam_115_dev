using Med3Core.IAMNC.Business.Queries.IAMNC1060;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060
{

    /// <summary>
    /// 新增/更新完成後，回傳目前有在 IAMCO_AGENT 的 FunId 列表
    /// </summary>
    public class Update1060ResultDto
    {
        public string? Row_Id { get; set; } = string.Empty;

        public List<FunIds?> FunIds { get; set; } = [];
    }
}
