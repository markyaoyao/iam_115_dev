using static Med3Core.IAMNC.Domain.Enums.HttpKey;

namespace Med3Core.IAMNC.Infrastructure.Interface
{
    public interface IHttpClientContext
    {
        HttpClient CreateHttpClient(HttpKeys key);

    }
}