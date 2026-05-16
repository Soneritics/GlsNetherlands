using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GlsNetherlands.Models;

public class Services
{
    [JsonProperty("addresseeOnlyService")]
    public bool? AddresseeOnlyService { get; set; }

    [JsonProperty("expressService")]
    [JsonConverter(typeof(StringEnumConverter))]
    public ExpressServiceType ExpressService { get; set; }

    [JsonProperty("expressConfirmSMS")]
    public string? ExpressConfirmSMS { get; set; }

    [JsonProperty("economyParcel")]
    public bool? EconomyParcel { get; set; }

    [JsonProperty("letterBoxParcel")]
    public bool? LetterBoxParcel { get; set; }

    [JsonProperty("shopDeliveryService")]
    public bool? ShopDeliveryService { get; set; }

    [JsonProperty("shopDeliveryParcelShopId")]
    public string? ShopDeliveryParcelShopId { get; set; }

    [JsonProperty("shopDeliveryPlusService")]
    public bool? ShopDeliveryPlusService { get; set; }

    [JsonProperty("shopReturnService")]
    public bool? ShopReturnService { get; set; }

    [JsonProperty("saturdayService")]
    public bool? SaturdayService { get; set; }
}