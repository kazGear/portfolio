using System.Text.Json.Serialization;

namespace PrivateApi.Contracts
{
    public class LogRes
    {
        [JsonPropertyName("log")]
        public IEnumerable<BattleLogRes> Memory { get; set; }
    }
}
