using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class PickupAddress
{
    [JsonProperty("name1")]
    public string Name1 { get; set; } = string.Empty;

    [JsonProperty("name2")]
    public string? Name2 { get; set; }

    [JsonProperty("name3")]
    public string? Name3 { get; set; }

    [JsonProperty("street")]
    public string Street { get; set; } = string.Empty;

    [JsonProperty("houseNo")]
    public string? HouseNo { get; set; }

    [JsonProperty("houseNoExt")]
    public string? HouseNoExt { get; set; }

    [JsonProperty("zipCode")]
    public string ZipCode { get; set; } = string.Empty;

    [JsonProperty("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("countryCode")]
    public string CountryCode { get; set; } = string.Empty;

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}