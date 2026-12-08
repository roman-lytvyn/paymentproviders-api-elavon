using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>This captures all the card information that is encrypted within a transaction that uses Google Pay as a form of payment. This cannot be used in conjunction with an Apple Pay payment. It may also be used when creating a payment session. Pass in the encrypted Google Pay string in the token variable and get the decrypted value in the form of a card object. The only field to pass in the card field in the request is the Contact info.</summary>
public class GooglePayPaymentInput
{
    /// <summary>Account Resource URL.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Only the Contact billTo info can be provided alongside the token. This is optional, but it does provide a more complete response with the decrypted Google Pay payment info.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>The encrypted payment data that is to be decrypted to gather the card info within.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
