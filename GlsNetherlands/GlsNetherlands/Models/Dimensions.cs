using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class Dimensions
{
    [JsonProperty("length")]
    public int Length { get; set; }

    [JsonProperty("width")]
    public int Width { get; set; }

    [JsonProperty("height")]
    public int Height { get; set; }
}