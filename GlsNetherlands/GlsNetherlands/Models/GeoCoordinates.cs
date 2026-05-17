using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class GeoCoordinates
{
    [JsonProperty("lat")]
    public double Lat { get; set; }

    [JsonProperty("lng")]
    public double Lng { get; set; }
}
