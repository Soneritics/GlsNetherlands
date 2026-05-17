using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum ExpressServiceType
{
    [EnumMember(Value = "none")]
    None,

    [EnumMember(Value = "t9")]
    T9,

    [EnumMember(Value = "t10")]
    T10,

    [EnumMember(Value = "t12")]
    T12,

    [EnumMember(Value = "t17")]
    T17,

    [EnumMember(Value = "s9")]
    S9,

    [EnumMember(Value = "s10")]
    S10,

    [EnumMember(Value = "s12")]
    S12,

    [EnumMember(Value = "s17")]
    S17
}