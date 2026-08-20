namespace Med3Core.IAMNC.Business.Queries
{
    public class SystemQuery
    {
        public required string SystemId { get; set; }
        public required string SystemName { get; set; }
        public string SystemVersion { get; set; }
        public required string SystemPrgPath { get; set; }  // IAMCO_APP.AP_PATH 為 NOT NULL
        public string? SystemIconPath { get; set; }
        public string? SystemDesc { get; set; }

        public string? ActivateStartDate { get; set; } //2026.5.5 啟用日期開始
        public string? ActivateEndDate { get; set; } //2026.5.5 啟用日期結束



    }
}