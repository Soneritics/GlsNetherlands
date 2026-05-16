using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

[JsonConverter(typeof(StringEnumConverter))]
public enum LabelResultType
{
    Zpl,
    ZplUtf8,
    Zpl300,
    Zpl300Utf8,
    Pdf,
    PdfRoutingOnly,
    ZplRoutingOnly,
    ZplUtf8RoutingOnly,
    Zpl300RoutingOnly,
    Zpl300Utf8RoutingOnly,
    PdfA6U,
    PdfA6S,
    Pdf2A4,
    Pdf4A4,
    None
}