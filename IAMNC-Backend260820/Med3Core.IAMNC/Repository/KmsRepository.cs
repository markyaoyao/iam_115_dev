using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.JTR.Common.Models.Dtos;
using Med3Core.JTR.Common.Services;

namespace Med3Core.IAMNC.Repository
{
    public class KmsRepository(ApimService apimService) : IKmsRepository
    {
        public async Task<string[]?> GetEncrypted(params string[] datas)
        {
            var data = await Call("/api/GetEncrypted", datas);
            return data.EncrytedData;
        }

        public async Task<string[]?> GetDecrypted(params string[] datas)
        {
            var data = await Call("/api/GetDecrypted", datas);
            for (int i = 0; i < data.DecrytedData.Length; i++)
            {
                // * -3005 解密錯誤
                if (data.DecrytedData[i].Contains("-3005"))
                {
                    data.DecrytedData[i] = string.Empty;
                }
            }
            return data.DecrytedData;   
        }

        public string MaskId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return id;
            }
            string sub = id[4..];
            return id.Replace(sub, "*".PadRight(sub.Length, '*'));
        }

        public string MaskName(string name)
        {
            string sub;
            if (name.Length > 3)
            {
                sub = name[1..(name.Length - 1)];
            }
            else
            {
                sub = name[1..];
            }
            return name.Replace(sub, "*".PadRight(sub.Length, '*'));
        }

        private async Task<KmsEntity?> Call(string uri, params string[] datas)
        {
            var requestDto = new TokenRequestDto
            {
                grant_type = Environment.GetEnvironmentVariable("grant_type"),
                scope = Environment.GetEnvironmentVariable("scope"),
                client_id = Environment.GetEnvironmentVariable("client_id"),
                client_secret = Environment.GetEnvironmentVariable("client_secret"),
                keycloakUrl = Environment.GetEnvironmentVariable("keycloakUrl"),
            };
            Dictionary<string, string[]> request = new() { { "id_data", datas } };
            var apimResponse = await apimService.CallApim<Dictionary<string, string[]>, KmsEntity?>(uri, requestDto, request);
            return apimResponse?.Data;
        }
    }
}
