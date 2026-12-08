using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>ACH Payment details</summary>
public class AchPayment
{
    /// <summary>Bank routing number. Must be 9 digits.</summary>
    [JsonProperty("bankRoutingNumber")]
    public string? BankRoutingNumber { get; set; }

    /// <summary>Bank account number. Must be 5 to 16 digits.</summary>
    [JsonProperty("bankAccountNumber")]
    public string? BankAccountNumber { get; set; }

    /// <summary>Bank account number token.</summary>
    [JsonProperty("bankAccountToken")]
    public ValueToken? BankAccountToken { get; set; }

    /// <summary>ACH fingerprint</summary>
    [JsonProperty("achFingerprint")]
    public string? AchFingerprint { get; set; }

    /// <summary>Last 4 digits of the bank account number.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>ACH account type</summary>
    /// <seealso cref="AchAccountType"/>
    [JsonProperty("achAccountType")]
    public string? AchAccountType { get; set; }

    /// <summary>The ACH account name</summary>
    [JsonProperty("accountName")]
    public string? AccountName { get; set; }
}
