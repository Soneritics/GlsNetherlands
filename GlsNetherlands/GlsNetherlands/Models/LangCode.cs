using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum LangCode
{
    [EnumMember(Value = "nl")]
    Nl,

    [EnumMember(Value = "en")]
    En
}
