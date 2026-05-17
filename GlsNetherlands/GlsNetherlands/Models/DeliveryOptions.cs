using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class DeliveryOptions : DeliveryOption
{
    [JsonProperty("subDeliveryOptions")]
    public List<DeliveryOption>? SubDeliveryOptions { get; set; }
}
