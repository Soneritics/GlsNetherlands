using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum ShipType
{
    [JsonProperty("p")]
    P,

    [JsonProperty("f")]
    F
}