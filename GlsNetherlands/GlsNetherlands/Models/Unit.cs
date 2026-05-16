using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class Unit
{
    [JsonProperty("unitId")]
    public string? UnitId { get; set; }

    [JsonProperty("unitType")]
    public string? UnitType { get; set; }

    [JsonProperty("customerUnitReference")]
    public string? CustomerUnitReference { get; set; }

    [JsonProperty("weight")]
    public decimal Weight { get; set; }

    [JsonProperty("dimensions")]
    public Dimensions? Dimensions { get; set; }

    [JsonProperty("additionalInfo1")]
    public string? AdditionalInfo1 { get; set; }

    [JsonProperty("additionalInfo2")]
    public string? AdditionalInfo2 { get; set; }
}