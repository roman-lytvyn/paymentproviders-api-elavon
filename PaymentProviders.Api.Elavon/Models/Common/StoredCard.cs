using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A Card that is stored for a Shopper and may be used for recurring payments.</summary>
public class StoredCard
{
    /// <summary>StoredCard Resource URL (self link).</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>StoredCard Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp.</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Deletion timestamp.</summary>
    [JsonProperty("deletedAt")]
    public string? DeletedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>Shopper interaction, defaults to 'ecommerce'</summary>
    /// <seealso cref="ShopperInteraction"/>
    [JsonProperty("shopperInteraction")]
    public string? ShopperInteraction { get; set; }

    /// <summary>HostedCard Resource URL The hosted card details to use when initializing this stored card.</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>Card details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>Credential on file type, used with cards in a wallet, defaults to 'unScheduled'</summary>
    /// <seealso cref="CredentialOnFileType"/>
    [JsonProperty("credentialOnFileType")]
    public string? CredentialOnFileType { get; set; }

    /// <summary>Represents card verification results</summary>
    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }

    /// <summary>Payment Method Link Resource URL.</summary>
    [JsonProperty("paymentMethodLink")]
    public string? PaymentMethodLink { get; set; }

    /// <summary>Payment Method Session Resource URL.</summary>
    [JsonProperty("paymentMethodSession")]
    public string? PaymentMethodSession { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
