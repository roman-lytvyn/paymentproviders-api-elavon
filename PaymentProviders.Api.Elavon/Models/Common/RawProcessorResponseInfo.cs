using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Raw processor response information</summary>
public class RawProcessorResponseInfo
{
    [JsonProperty("processorResponseCode")]
    public string? ProcessorResponseCode { get; set; }

    [JsonProperty("processorResponseMessage")]
    public string? ProcessorResponseMessage { get; set; }

    [JsonProperty("addressVerificationResponseCode")]
    public string? AddressVerificationResponseCode { get; set; }

    [JsonProperty("processorSchemeData")]
    public string? ProcessorSchemeData { get; set; }
}
