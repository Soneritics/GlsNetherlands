using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class GlsPointVacation
{
    [JsonProperty("start")]
    public string? Start { get; set; }

    [JsonProperty("end")]
    public string? End { get; set; }
}
