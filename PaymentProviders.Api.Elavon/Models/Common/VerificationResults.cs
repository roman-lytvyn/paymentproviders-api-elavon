using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Represents card verification results</summary>
public class VerificationResults
{
    /// <summary>Credit card holder name result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Credit card security code result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    /// <summary>Credit card billing address street result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("addressStreet")]
    public string? AddressStreet { get; set; }

    /// <summary>Credit card billing address postal code result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("addressPostalCode")]
    public string? AddressPostalCode { get; set; }

    /// <summary>Credit card 3-D secure authentication V2 result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("threeDSecureV2")]
    public string? ThreeDSecureV2 { get; set; }

    /// <summary>Credit card eWallet authentication result</summary>
    /// <seealso cref="Verification"/>
    [JsonProperty("cryptogramSecurity")]
    public string? CryptogramSecurity { get; set; }
}
