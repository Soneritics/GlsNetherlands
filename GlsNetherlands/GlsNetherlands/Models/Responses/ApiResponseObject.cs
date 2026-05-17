using Newtonsoft.Json;

namespace GlsNetherlands.Models.Responses;

public class ApiResponseObject
{
    [JsonProperty("error")]
    public bool Error { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("errors")]
    public Dictionary<string, List<string>>? Errors { get; set; }

    [JsonProperty("transactionId")]
    public Guid? TransactionId { get; set; }
}