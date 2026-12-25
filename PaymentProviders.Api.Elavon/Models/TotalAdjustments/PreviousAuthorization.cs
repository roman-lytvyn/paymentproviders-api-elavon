using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Information about a previous authorization associated with the transaction. This object provides details used for reconciliation, auditing, and issuer reference.</summary>
public class PreviousAuthorization
{
    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>The total amount authorized for the transaction.</summary>
    [JsonProperty("total")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Total { get; set; }

    /// <summary>The transaction total in the card issuer’s currency.</summary>
    [JsonProperty("issuerTotal")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? IssuerTotal { get; set; }

    /// <summary>The authorization code returned by the card issuer for the transaction.</summary>
    [JsonProperty("authorizationCode")]
    public string? AuthorizationCode { get; set; }
}
