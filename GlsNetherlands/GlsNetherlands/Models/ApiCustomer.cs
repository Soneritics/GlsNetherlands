using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class ApiCustomer
{
    [JsonProperty("apiCustomerNo")]
    public string ApiCustomerNo { get; set; } = string.Empty;

    [JsonProperty("subjects")]
    public List<ApiCustomerSubject> Subjects { get; set; } = [];
}