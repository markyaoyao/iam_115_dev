namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 已選程式功能實體
    /// </summary>
    public class SelectedFunctionEntity
    {
        public string FunId { get; set; } = string.Empty;
        public string FunName { get; set; } = string.Empty;
        public string? TargetUserMark { get; set; }
    }
}
