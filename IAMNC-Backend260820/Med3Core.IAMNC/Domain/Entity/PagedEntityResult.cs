namespace Med3Core.IAMNC.Domain.Entity
{
    public class PagedEntityResult<T>
    {
        public int TotalCount { get; set; }
        public IEnumerable<T>? Entity { get; set; }
    }
}