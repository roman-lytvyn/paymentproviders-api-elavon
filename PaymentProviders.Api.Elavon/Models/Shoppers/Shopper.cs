using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Details for a Shopper that the Merchant wants to remember for later use. Other resources may then reference this shopper.</summary>
public class Shopper
{
    /// <summary>Shopper Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Shopper Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Deletion timestamp</summary>
    [JsonProperty("deletedAt")]
    public string? DeletedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>StoredCard Resource URL StoredCard to which all payments will be billed and which must belong to the provided Shopper</summary>
    [JsonProperty("defaultStoredCard")]
    public string? DefaultStoredCard { get; set; }

    /// <summary>Default stored ACH payment</summary>
    [JsonProperty("defaultStoredAchPayment")]
    public string? DefaultStoredAchPayment { get; set; }

    /// <summary>Name</summary>
    [JsonProperty("fullName")]
    public string? FullName { get; set; }

    /// <summary>Additional info that the Merchant may wish to provide about the Shopper</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Company</summary>
    [JsonProperty("company")]
    public string? Company { get; set; }

    /// <summary>Primary address that can be offered as a default for shipping and/or billing</summary>
    [JsonProperty("primaryAddress")]
    public Address? PrimaryAddress { get; set; }

    /// <summary>Primary phone</summary>
    [JsonProperty("primaryPhone")]
    public string? PrimaryPhone { get; set; }

    /// <summary>Alternate phone</summary>
    [JsonProperty("alternatePhone")]
    public string? AlternatePhone { get; set; }

    /// <summary>Fax</summary>
    [JsonProperty("fax")]
    public string? Fax { get; set; }

    /// <summary>Email</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
