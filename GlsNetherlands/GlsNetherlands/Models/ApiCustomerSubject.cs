using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class ApiCustomerSubject
{
    [JsonProperty("subjectName")]
    public string SubjectName { get; set; } = string.Empty;

    [JsonProperty("custNos")]
    public List<string> CustNos { get; set; } = [];
}