using System.Text.Json.Serialization;

namespace WebApi.Private.Contracts
{
    public class FetchLoginUsersReq
    {
        [JsonPropertyName("userName")]
        public string UserName { get; set; }
        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
