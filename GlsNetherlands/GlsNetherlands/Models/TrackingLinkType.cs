using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum TrackingLinkType
{
    [EnumMember(Value = "u")]
    Url,

    [EnumMember(Value = "q")]
    Qr
}