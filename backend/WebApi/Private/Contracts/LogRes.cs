using System.Text.Json.Serialization;

namespace WebApi.Private.Contracts
{
    public class LogRes
    {
        [JsonPropertyName("log")]
        public IEnumerable<BattleLogRes> Memory { get; set; }
    }
}
