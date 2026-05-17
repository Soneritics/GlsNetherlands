using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models.Requests;

public class GetParcelShopsRequest
{
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("zipCode")]
    public string ZipCode { get; set; } = string.Empty;

    [JsonProperty("street")]
    public string? Street { get; set; }

    [JsonProperty("houseNo")]
    public string? HouseNo { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("amountOfShops")]
    public int AmountOfShops { get; set; } = 10;

    [JsonProperty("shippingDate")]
    public DateTime? ShippingDate { get; set; }

    [JsonProperty("langCode")]
    [JsonConverter(typeof(StringEnumConverter))]
    public LangCode? LangCode { get; set; }

    [JsonProperty("glsPointType")]
    [JsonConverter(typeof(StringEnumConverter))]
    public GlsPointsRequestType? GlsPointType { get; set; }
}
