using Med3Core.IAMNC.Infrastructure.Models;

namespace Med3Core.IAMNC.Infrastructure.Interface
{
    public interface IGCacheContext
    {
        Task<GCacheResponse<Dictionary<string, T>>?> Call<T>(GCacheField fields);
    }
}
