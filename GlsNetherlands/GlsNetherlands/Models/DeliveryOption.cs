using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class DeliveryOption
{
    [JsonProperty("service")]
    public string? Service { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("expectedDeliveryDate")]
    public string? ExpectedDeliveryDate { get; set; }

    [JsonProperty("expectedDeliveryTime")]
    public string? ExpectedDeliveryTime { get; set; }
}
