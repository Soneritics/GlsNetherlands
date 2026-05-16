using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class NotificationEmail
{
    [JsonProperty("sendMail")]
    public bool? SendMail { get; set; }

    [JsonProperty("senderName")]
    public string? SenderName { get; set; }

    [JsonProperty("senderReplyAddress")]
    public string? SenderReplyAddress { get; set; }

    [JsonProperty("senderContactName")]
    public string? SenderContactName { get; set; }

    [JsonProperty("senderPhoneNo")]
    public string? SenderPhoneNo { get; set; }

    [JsonProperty("emailSubject")]
    public string? EmailSubject { get; set; }

    [JsonProperty("emailAddressCC")]
    public string? EmailAddressCC { get; set; }

    [JsonProperty("emailAddressBCC")]
    public string? EmailAddressBCC { get; set; }
}