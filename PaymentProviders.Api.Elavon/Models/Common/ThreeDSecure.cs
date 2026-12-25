using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>3-D Secure v2</summary>
public class ThreeDSecure
{
    /// <summary>A universally unique transaction identifier assigned by the directory server that maps authentications to authorizations, in IETF RFC 4122 format</summary>
    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }

    /// <summary>Often shortened to 'transStatus', a code to indicate the outcome of the shopper authentication Must be 'Y', 'N', 'U', or 'A'</summary>
    [JsonProperty("transactionStatus")]
    public string? TransactionStatus { get; set; }

    /// <summary>The reason provided for the transaction status. This value must be exactly two numeric digits.</summary>
    [JsonProperty("transStatusReason")]
    public string? TransStatusReason { get; set; }

    /// <summary>Often shortened to 'eci', a code to indicate the security level used to authenticate the shopper Must be '0', '1', '2', '5', '6', or '7', optionally with a leading zero</summary>
    [JsonProperty("electronicCommerceIndicator")]
    public string? ElectronicCommerceIndicator { get; set; }

    /// <summary>Proof of authentication provided by the access control server, 20 bytes Base64 encoded giving a 28 character value</summary>
    [JsonProperty("authenticationValue")]
    public string? AuthenticationValue { get; set; }

    /// <summary>Version provided by the access control server</summary>
    [JsonProperty("protocolVersion")]
    public string? ProtocolVersion { get; set; }
}
