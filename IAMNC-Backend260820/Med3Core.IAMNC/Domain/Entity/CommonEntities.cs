namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 程式路徑實體
    /// </summary>
    public class ProgramPathEntity
    {
        public string FUN_ID { get; set; } = string.Empty;
        public string FUN_NAME { get; set; } = string.Empty;
        public string? PRG_PATH { get; set; }
        public string? PARENT_FUN_ID { get; set; }
    }
}