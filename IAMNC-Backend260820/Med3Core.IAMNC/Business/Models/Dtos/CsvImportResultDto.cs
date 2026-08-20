namespace Med3Core.IAMNC.Business.Models.Dtos
{
    /// <summary>
    /// CSV 匯入結果 DTO
    /// </summary>
    public class CsvImportResultDto
    {
        public int TotalRecords { get; set; }
        public int SuccessRecords { get; set; }
        public int FailedRecords { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    /// <summary>
    /// CSV 記錄 DTO
    /// </summary>
    public class CsvRecordDto
    {
        public string SystemId { get; set; } = string.Empty;          // 系統
        public string BusCode { get; set; } = string.Empty;          // 子系統代碼
        public string FunctionId { get; set; } = string.Empty;        // 程式功能代號
        public string FunctionName { get; set; } = string.Empty;      // 程式功能名稱
        public string FunCategory { get; set; } = string.Empty;      // 程式功能類別
        public string FunctionVisible { get; set; } = string.Empty;   // 顯示與否
        public string ProgramPath { get; set; } = string.Empty;       // 程式功能路徑
        public string ParentFunctionId { get; set; } = string.Empty;  // 父程式功能代號
        public string SortOrder { get; set; } = string.Empty;         // 排序編號
        public string TargetUserMark { get; set; } = string.Empty;    // 使用對象註記
        public string RemoteCallFlag { get; set; } = string.Empty;    // 遠端呼叫註記
        public string IsSingleAuth { get; set; } = string.Empty;      // 單一授權
        public string FunDesc { get; set; } = string.Empty;      // 程式功能說明
    }
}
