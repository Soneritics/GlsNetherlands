using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class Customer
{
    [JsonProperty("apiCustomerNo")]
    public string ApiCustomerNo { get; set; } = string.Empty;

    [JsonProperty("subjects")]
    public List<CustomerSubject> Subjects { get; set; } = [];
}