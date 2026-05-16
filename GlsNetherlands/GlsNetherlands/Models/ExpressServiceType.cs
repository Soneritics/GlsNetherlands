using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum ExpressServiceType
{
    None,
    T9,
    T10,
    T12,
    T17,
    S9,
    S10,
    S12,
    S17
}