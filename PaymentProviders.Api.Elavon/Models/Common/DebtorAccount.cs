using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Account information required for MCC 6012/6050/6051 merchants</summary>
public class DebtorAccount
{
    /// <summary>Date Of Birth in <c>YYYYMMDD</c> format</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Account number</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>Zip/Postal code. Required for UK Merchants.</summary>
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>Last Name</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }
}
