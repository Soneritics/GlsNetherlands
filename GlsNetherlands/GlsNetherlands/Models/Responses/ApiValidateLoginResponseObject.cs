using Newtonsoft.Json;

namespace GlsNetherlands.Models.Responses;

public class ApiValidateLoginResponseObject : ApiResponseObject
{
    [JsonProperty("customers")]
    public List<Customer> Customers { get; set; } = [];
}