using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>This captures all of the components necessary for processing a payment with the Apple Pay digital wallet. The payment token contains the encrypted payment data needed for transaction processing along with the elements needed for decryption. This cannot be used in conjunction with a Google Pay payment. It may also be used when creating a payment session. The only fields of the request to pass in the Card field is the Contact info, if available.</summary>
public class ApplePayPaymentInput
{
    /// <summary>Account Resource URL.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Only the Contact billTo info can be provided alongside the token. This is optional, but it does provide a more complete response with the decrypted Apple Pay payment info.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>The Apple transaction id, encrypted payment data and data elements used for decryption.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
