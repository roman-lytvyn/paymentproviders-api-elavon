using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class PinEncryptedData
{
    [JsonProperty("encryptedData")]
    public string? EncryptedData { get; set; }

    [JsonProperty("keySerialNumber")]
    public string? KeySerialNumber { get; set; }

    [JsonProperty("deviceFormat")]
    public string? DeviceFormat { get; set; }
}
