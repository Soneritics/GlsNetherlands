using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

public class DeliveryAddress : PickupAddress
{
    [JsonProperty("addresseeType")]
    [JsonConverter(typeof(StringEnumConverter))]
    public AddresseeType AddresseeType { get; set; }
}