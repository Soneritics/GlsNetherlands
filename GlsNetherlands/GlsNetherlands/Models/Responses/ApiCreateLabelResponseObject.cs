using Newtonsoft.Json;

namespace GlsNetherlands.Models.Responses;

public class ApiCreateLabelResponseObject : ApiResponseObject
{
    [JsonProperty("shipmentTrackingLink")]
    public string? ShipmentTrackingLink { get; set; }

    [JsonProperty("labels")]
    public string? Labels { get; set; }

    [JsonProperty("units")]
    public List<ApiUnit>? Units { get; set; }
}