using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models.Requests;

public class ConfirmLabelRequest
{
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;

    [JsonProperty("shippingSystemName")]
    public string? ShippingSystemName { get; set; }

    [JsonProperty("shippingSystemVersion")]
    public string? ShippingSystemVersion { get; set; }

    [JsonProperty("shiptype")]
    [JsonConverter(typeof(StringEnumConverter))]
    public ShipType? Shiptype { get; set; }

    [JsonProperty("unitNo")]
    public string UnitNo { get; set; } = string.Empty;

    [JsonProperty("shippingDate")]
    public DateTime? ShippingDate { get; set; }
}
