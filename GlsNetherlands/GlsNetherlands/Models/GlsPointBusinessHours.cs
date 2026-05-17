using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class GlsPointBusinessHours
{
    [JsonProperty("dayOfWeek")]
    public string? DayOfWeek { get; set; }

    [JsonProperty("openTime")]
    public string? OpenTime { get; set; }

    [JsonProperty("breakStartTime")]
    public string? BreakStartTime { get; set; }

    [JsonProperty("breakEndTime")]
    public string? BreakEndTime { get; set; }

    [JsonProperty("secondBreakStartTime")]
    public string? SecondBreakStartTime { get; set; }

    [JsonProperty("secondBreakEndTime")]
    public string? SecondBreakEndTime { get; set; }

    [JsonProperty("closedTime")]
    public string? ClosedTime { get; set; }
}
