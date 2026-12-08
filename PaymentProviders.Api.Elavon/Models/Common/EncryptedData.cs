using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class EncryptedData
{
    [JsonProperty("keySerialNumber")]
    public dynamic? KeySerialNumber { get; set; }

    /// <seealso cref="DeviceFormat"/>
    [JsonProperty("deviceFormat")]
    public string? DeviceFormat { get; set; }
}
