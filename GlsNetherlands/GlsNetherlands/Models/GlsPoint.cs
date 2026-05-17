using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

public class GlsPoint
{
    [JsonProperty("parcelShopId")]
    public string? ParcelShopId { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("street")]
    public string? Street { get; set; }

    [JsonProperty("houseNo")]
    public string? HouseNo { get; set; }

    [JsonProperty("zipcode")]
    public string? Zipcode { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("webSite")]
    public string? WebSite { get; set; }

    [JsonProperty("info1")]
    public string? Info1 { get; set; }

    [JsonProperty("info2")]
    public string? Info2 { get; set; }

    [JsonProperty("mapsUrl")]
    public string? MapsUrl { get; set; }

    [JsonProperty("geoCoordinates")]
    public GeoCoordinates? GeoCoordinates { get; set; }

    [JsonProperty("businessHours")]
    public List<GlsPointBusinessHours>? BusinessHours { get; set; }

    [JsonProperty("distanceMeters")]
    public int? DistanceMeters { get; set; }

    [JsonProperty("distanceMinutes")]
    public int? DistanceMinutes { get; set; }

    [JsonProperty("vacations")]
    public List<GlsPointVacation>? Vacations { get; set; }

    [JsonProperty("deliveryOptions")]
    public List<DeliveryOptions>? DeliveryOptions { get; set; }

    [JsonProperty("type")]
    [JsonConverter(typeof(StringEnumConverter))]
    public GlsPointType? Type { get; set; }
}
