using System.Text.Json.Serialization;

namespace PrivateApi.Contracts
{
    public class LogDTO
    {
        [JsonPropertyName("Log")]
        public IEnumerable<BattleLogDTO> Memory { get; set; }
    }
}
