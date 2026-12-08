using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A merchant may have multiple accounts</summary>
public class Account
{
    /// <summary>Account Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Account Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>List of processor accounts for this account</summary>
    [JsonProperty("processorAccounts")]
    public List<ProcessorAccount>? ProcessorAccounts { get; set; }

    /// <summary>Name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Optional Description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Trading as, operating as, doing business as, fictitious, or assumed name, which may be different than the legal name.</summary>
    [JsonProperty("tradeName")]
    public string? TradeName { get; set; }

    /// <summary>Business address</summary>
    [JsonProperty("businessAddress")]
    public string? BusinessAddress { get; set; }

    /// <summary>Business phone</summary>
    [JsonProperty("businessPhone")]
    public string? BusinessPhone { get; set; }

    /// <summary>Business email</summary>
    [JsonProperty("businessEmail")]
    public string? BusinessEmail { get; set; }

    /// <summary>Business website</summary>
    [JsonProperty("businessWebsite")]
    public string? BusinessWebsite { get; set; }

    /// <summary>PlanList Resource URL</summary>
    [JsonProperty("planList")]
    public string? PlanList { get; set; }

    /// <summary>Sales tax entry</summary>
    [JsonProperty("salesTaxEntry")]
    public SalesTaxEntry? SalesTaxEntry { get; set; }

    /// <summary>Signature verification</summary>
    [JsonProperty("signatureVerification")]
    public string? SignatureVerification { get; set; }

    /// <summary>Logo URL</summary>
    [JsonProperty("logoUrl")]
    public string? LogoUrl { get; set; }

    /// <summary>Auto-settle properties.</summary>
    [JsonProperty("autoSettleAt")]
    public AutoSettleAt? AutoSettleAt { get; set; }
}
