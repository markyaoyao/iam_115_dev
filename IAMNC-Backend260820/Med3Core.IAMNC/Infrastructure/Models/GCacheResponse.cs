namespace Med3Core.IAMNC.Infrastructure.Models
{
    public class GCacheResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T Data { get; set; }
    }
}