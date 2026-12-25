using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

public class EncryptedData
{
    [JsonProperty("keySerialNumber")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? KeySerialNumber { get; set; }

    /// <seealso cref="DeviceFormat"/>
    [JsonProperty("deviceFormat")]
    public string? DeviceFormat { get; set; }
}
