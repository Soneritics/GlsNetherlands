using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum LabelResultType
{
    [EnumMember(Value = "zpl")]
    Zpl,

    [EnumMember(Value = "zplUtf8")]
    ZplUtf8,

    [EnumMember(Value = "zpl300")]
    Zpl300,

    [EnumMember(Value = "zpl300Utf8")]
    Zpl300Utf8,

    [EnumMember(Value = "pdf")]
    Pdf,

    [EnumMember(Value = "pdfRoutingOnly")]
    PdfRoutingOnly,

    [EnumMember(Value = "zplRoutingOnly")]
    ZplRoutingOnly,

    [EnumMember(Value = "zplUtf8RoutingOnly")]
    ZplUtf8RoutingOnly,

    [EnumMember(Value = "zpl300RoutingOnly")]
    Zpl300RoutingOnly,

    [EnumMember(Value = "zpl300Utf8RoutingOnly")]
    Zpl300Utf8RoutingOnly,

    [EnumMember(Value = "pdfA6U")]
    PdfA6U,

    [EnumMember(Value = "pdfA6S")]
    PdfA6S,

    [EnumMember(Value = "pdf2A4")]
    Pdf2A4,

    [EnumMember(Value = "pdf4A4")]
    Pdf4A4,

    [EnumMember(Value = "none")]
    None
}