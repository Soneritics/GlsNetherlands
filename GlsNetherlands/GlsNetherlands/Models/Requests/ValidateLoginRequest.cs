using Newtonsoft.Json;

namespace GlsNetherlands.Models.Requests;

public class ValidateLoginRequest
{
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;
}