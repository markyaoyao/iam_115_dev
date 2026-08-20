using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Infrastructure.Models
{
    public class GCacheField
    {
        [JsonPropertyName("table")]
        public string Table { get; set; }
        [JsonPropertyName("fields")]
        public List<string> Fields { get; set; }
        [JsonPropertyName("eq")]
        public Dictionary<string, object> Equal { get; set; }
        [JsonPropertyName("lt")]
        public Dictionary<string, int> LittleThan { get; set; }
        [JsonPropertyName("gt")]
        public Dictionary<string, int> GreaterThan { get; set; }
    }
}