using Newtonsoft.Json;

namespace GlsNetherlands.Models;

public class RoutingData
{
    [JsonProperty("outboundSortFlag")]
    public string? OutboundSortFlag { get; set; }

    [JsonProperty("inboundSortFlag")]
    public string? InboundSortFlag { get; set; }

    [JsonProperty("finalCountry")]
    public string? FinalCountry { get; set; }

    [JsonProperty("finalLocation")]
    public string? FinalLocation { get; set; }

    [JsonProperty("tourNo")]
    public string? TourNo { get; set; }

    [JsonProperty("zipCode")]
    public string? ZipCode { get; set; }

    [JsonProperty("handlingInfo1")]
    public string? HandlingInfo1 { get; set; }

    [JsonProperty("originLocation")]
    public string? OriginLocation { get; set; }

    [JsonProperty("stationId")]
    public string? StationId { get; set; }

    [JsonProperty("printDateTime")]
    public string? PrintDateTime { get; set; }

    [JsonProperty("unitSequenceNo")]
    public string? UnitSequenceNo { get; set; }

    [JsonProperty("totalUnitCount")]
    public string? TotalUnitCount { get; set; }

    [JsonProperty("routingInfo")]
    public string? RoutingInfo { get; set; }

    [JsonProperty("applicationName")]
    public string? ApplicationName { get; set; }

    [JsonProperty("applicationVersion")]
    public string? ApplicationVersion { get; set; }

    [JsonProperty("primaryDataMatrixContent")]
    public string? PrimaryDataMatrixContent { get; set; }

    [JsonProperty("secondaryDataMatrixContent")]
    public string? SecondaryDataMatrixContent { get; set; }

    [JsonProperty("gpNo")]
    public string? GpNo { get; set; }

    [JsonProperty("serviceField1")]
    public string? ServiceField1 { get; set; }

    [JsonProperty("serviceField2")]
    public string? ServiceField2 { get; set; }

    [JsonProperty("custNo")]
    public string? CustNo { get; set; }

    [JsonProperty("contactId")]
    public string? ContactId { get; set; }

    [JsonProperty("gdprLine1")]
    public string? GdprLine1 { get; set; }

    [JsonProperty("gdprLine2")]
    public string? GdprLine2 { get; set; }
}
