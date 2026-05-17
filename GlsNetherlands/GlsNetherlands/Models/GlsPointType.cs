using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum GlsPointType
{
    [EnumMember(Value = "parcelShop")]
    ParcelShop,

    [EnumMember(Value = "parcelLocker")]
    ParcelLocker
}
