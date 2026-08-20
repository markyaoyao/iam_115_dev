namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class PagedListDto<T>
    {
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public List<T> Items { get; set; }

    }
}