using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum GlsPointsRequestType
{
    [EnumMember(Value = "all")]
    All,

    [EnumMember(Value = "parcelShops")]
    ParcelShops,

    [EnumMember(Value = "parcelLockers")]
    ParcelLockers
}
