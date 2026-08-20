namespace Med3Core.IAMNC.Business.Queries.IAMNC1031
{
    public class AvailableFunctionsQuery
    {
        public required string SystemId { get; set; }
        public required string FirstFolderId { get; set; }
        public string? RoleId { get; set; }
        public List<string>? SelectedFunctions { get; set; } = [];
    }

    public class GetFunctionsQuery
    {
        public required string SystemId { get; set; }
        public string? BusCode { get; set; }
        public string? RoleId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class SelectedFunBtnQuery
    {
        public List<string> SelectedFunList { get; set; }
        public List<string>? List { get; set; }
        public string SystemId { get; set; }
    }
}