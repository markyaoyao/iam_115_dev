namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class CheckDeletePreviewDto
    {
        public int TotalCount { get; set; }
        public List<FunctionDeleteItemDto> FunctionsToDelete { get; set; }
    }
}