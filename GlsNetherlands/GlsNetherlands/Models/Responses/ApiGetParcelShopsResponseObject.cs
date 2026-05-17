using Newtonsoft.Json;

namespace GlsNetherlands.Models.Responses;

public class ApiGetParcelShopsResponseObject : ApiResponseObject
{
    [JsonProperty("parcelShops")]
    public List<GlsPoint>? ParcelShops { get; set; }
}
