using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class ApiValidateLoginResponseObject : ApiResponseObject
{
    [JsonProperty("customers")]
    public List<ApiCustomer> Customers { get; set; } = [];
}