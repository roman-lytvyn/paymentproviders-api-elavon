using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Debit steering</summary>
public class DebitSteering
{
    /// <summary>Visa debit steering preference</summary>
    /// <seealso cref="DebitSteeringPreference"/>
    [JsonProperty("visa")]
    public string? Visa { get; set; }

    /// <summary>Mastercard debit steering preference</summary>
    /// <seealso cref="DebitSteeringPreference"/>
    [JsonProperty("masterCard")]
    public string? MasterCard { get; set; }

    /// <summary>Discover debit steering preference</summary>
    /// <seealso cref="DebitSteeringPreference"/>
    [JsonProperty("discover")]
    public string? Discover { get; set; }

    /// <summary>American Express debit steering preference</summary>
    /// <seealso cref="DebitSteeringPreference"/>
    [JsonProperty("americanExpress")]
    public string? AmericanExpress { get; set; }
}
