namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class BasicDataDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class BaseFunctionDateDto : BasicDataDto
    {
        public string? TargetUserMark { get; set; }
    }

    public class BaseUserRoleMappingDto : BasicDataDto
    {
        /// <summary>
        /// 組室別代碼
        /// </summary>
        public string? OuId { get; set; }
    }
}