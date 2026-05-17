using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum ShipType
{
    [EnumMember(Value = "p")]
    P,

    [EnumMember(Value = "f")]
    F
}