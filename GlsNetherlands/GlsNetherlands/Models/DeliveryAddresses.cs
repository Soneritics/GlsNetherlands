using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class DeliveryAddresses
{
    [JsonProperty("pickupAddress")]
    public PickupAddress? PickupAddress { get; set; }

    [JsonProperty("deliveryAddress")]
    public DeliveryAddress? DeliveryAddress { get; set; }
}