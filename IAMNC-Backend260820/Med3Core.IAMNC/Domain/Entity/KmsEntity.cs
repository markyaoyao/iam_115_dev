using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Domain.Entity
{
    public class KmsEntity
    {
        [JsonPropertyName("result")]
        public int Result { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("encryted_data")]
        public string[] EncrytedData { get; set; }
        [JsonPropertyName("decryted_data")]
        public string[] DecrytedData { get; set; }
    }
}