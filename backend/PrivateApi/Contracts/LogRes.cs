using System.Text.Json.Serialization;

namespace PrivateApi.Contracts
{
    public class LogRes
    {
        [JsonPropertyName("Log")]
        public IEnumerable<BattleLogRes> Memory { get; set; }
    }
}
