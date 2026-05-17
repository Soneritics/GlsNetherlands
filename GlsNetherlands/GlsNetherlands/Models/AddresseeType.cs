using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum AddresseeType
{
    [EnumMember(Value = "b")]
    Business,

    [EnumMember(Value = "p")]
    Private
}