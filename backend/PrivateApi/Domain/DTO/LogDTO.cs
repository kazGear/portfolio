using System.Text.Json.Serialization;

namespace PrivateApi.Domain.DTO
{
    public class LogDTO
    {
        [JsonPropertyName("Log")]
        public IEnumerable<BattleLogDTO> Memory { get; set; }
    }
}
