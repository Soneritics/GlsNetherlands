using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class ApiUnit
{
    [JsonProperty("unitNo")]
    public string? UnitNo { get; set; }

    [JsonProperty("trackTraceNo")]
    public string? TrackTraceNo { get; set; }
}