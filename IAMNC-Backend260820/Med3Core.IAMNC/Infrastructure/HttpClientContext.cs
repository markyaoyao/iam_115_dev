using Med3Core.IAMNC.Infrastructure.Extensions;
using Med3Core.IAMNC.Infrastructure.Interface;
using static Med3Core.IAMNC.Domain.Enums.HttpKey;

namespace Med3Core.IAMNC.Infrastructure
{
    public class HttpClientContext(IHttpClientFactory factory) : IHttpClientContext
    {
        public HttpClient CreateHttpClient(HttpKeys key) => factory.CreateClient(key.GetDescription());
    }
}