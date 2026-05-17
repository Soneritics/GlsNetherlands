using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models.Requests;

public class CreateLabelRequest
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

    [JsonProperty("customerNo")]
    public string? CustomerNo { get; set; }

    [JsonProperty("customerSubjectName")]
    public string? CustomerSubjectName { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("trackingLinkType")]
    [JsonConverter(typeof(StringEnumConverter))]
    public TrackingLinkType? TrackingLinkType { get; set; }

    [JsonProperty("units")]
    public List<Unit>? Units { get; set; }

    [JsonProperty("labelType")]
    [JsonConverter(typeof(StringEnumConverter))]
    public LabelResultType? LabelType { get; set; }

    [JsonProperty("labelA4StartPosition")]
    public int? LabelA4StartPosition { get; set; }

    [JsonProperty("labelA4MoveXMm")]
    public int? LabelA4MoveXMm { get; set; }

    [JsonProperty("labelA4MoveYMm")]
    public int? LabelA4MoveYMm { get; set; }

    [JsonProperty("notificationEmail")]
    public NotificationEmail? NotificationEmail { get; set; }

    [JsonProperty("returnRoutingData")]
    public bool? ReturnRoutingData { get; set; }

    [JsonProperty("addresses")]
    public DeliveryAddresses? Addresses { get; set; }

    [JsonProperty("shippingDate")]
    public DateTime? ShippingDate { get; set; }

    [JsonProperty("services")]
    public Services? Services { get; set; }
}
