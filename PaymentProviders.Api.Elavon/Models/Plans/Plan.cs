using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A plan provides a template for paying for something over time with multiple payments. See also subscriptions, which associates shoppers with plans.</summary>
public class Plan
{
    /// <summary>Plan Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Plan Resource ID assigned by server.</summary>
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

    /// <summary>PlanList [Resource URL] (#section/Overview/Values)</summary>
    [JsonProperty("planList")]
    public string? PlanList { get; set; }

    /// <summary>Name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Time period between bills</summary>
    [JsonProperty("billingInterval")]
    public BillingInterval? BillingInterval { get; set; }

    /// <summary>Total for each bill, except for any initial ones which might be different</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Sales Tax</summary>
    [JsonProperty("salesTax")]
    public NonNegativeAmountAndCurrency? SalesTax { get; set; }

    /// <summary>The total number of bills, if applicable</summary>
    [JsonProperty("billCount")]
    public long? BillCount { get; set; }

    /// <summary>Optional total override for initial bills to allow for trials, one-time initiation fees, etc.</summary>
    [JsonProperty("initialTotal")]
    public NonNegativeAmountAndCurrency? InitialTotal { get; set; }

    /// <summary>Optional sales tax override for initial bills</summary>
    [JsonProperty("initialSalesTax")]
    public NonNegativeAmountAndCurrency? InitialSalesTax { get; set; }

    /// <summary>The number of initial bills where initialTotal will be applied</summary>
    [JsonProperty("initialTotalBillCount")]
    public long? InitialTotalBillCount { get; set; }

    /// <summary>Dynamic overrides of what might appear on a shopper's statement</summary>
    [JsonProperty("shopperStatement")]
    public ShopperStatement? ShopperStatement { get; set; }

    /// <summary>Can shoppers be subscribed to this plan? Defaults to true</summary>
    [JsonProperty("isSubscribable")]
    public bool? IsSubscribable { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
