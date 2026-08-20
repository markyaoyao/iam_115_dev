namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class FunctionSearchDto
    {
        public string FunctionId { get; set; } 
        public string FunctionName { get; set; } 
        public string SortOrder { get; set; }
        public bool IsVisible { get; set; } 
        public string TargetUserMark { get; set; }
        public string RemoteCallFlag { get; set; }
    }
}
