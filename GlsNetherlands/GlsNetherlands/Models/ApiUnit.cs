using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class ApiUnit
{
    [JsonProperty("unitId")]
    public string? UnitId { get; set; }

    [JsonProperty("unitNo")]
    public string? UnitNo { get; set; }

    [JsonProperty("uniqueNo")]
    public string? UniqueNo { get; set; }

    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("routingData")]
    public RoutingData? RoutingData { get; set; }
}