using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Infrastructure.Models;
using Med3Core.JTR.Common.Models.Dtos;
using Med3Core.JTR.Common.Services;

namespace Med3Core.IAMNC.Infrastructure
{
    public class GCacheContext(ApimService apimService) : IGCacheContext
    {
        public async Task<GCacheResponse<Dictionary<string, T>>?> Call<T>(GCacheField fields)
        {
            var requestDto = new TokenRequestDto
            {
                grant_type = Environment.GetEnvironmentVariable("grant_type"),
                scope = Environment.GetEnvironmentVariable("scope"),
                client_id = Environment.GetEnvironmentVariable("client_id"),
                client_secret = Environment.GetEnvironmentVariable("client_secret"),
                keycloakUrl = Environment.GetEnvironmentVariable("KeycloakUrl"),
            };
            var apimResponse = await apimService.CallApim<GCacheField, GCacheResponse<Dictionary<string, T>>?>("/dmpvj9501m01/cache/query", requestDto, fields);
            return apimResponse.Data;
        }
    }
}