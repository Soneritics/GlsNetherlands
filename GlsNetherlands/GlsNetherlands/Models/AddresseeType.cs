using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum AddresseeType
{
    [JsonProperty("b")]
    Business,

    [JsonProperty("p")]
    Private
}