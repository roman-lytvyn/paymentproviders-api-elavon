using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An order details what a shopper is paying for</summary>
public class OrderInput
{
    /// <summary>Total for all items</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Description, which appears on the dashboard and might appear on receipts</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Line items, 64 max</summary>
    [JsonProperty("items")]
    public List<OrderItem>? Items { get; set; }

    /// <summary>Shipping contact details</summary>
    [JsonProperty("shipTo")]
    public Contact? ShipTo { get; set; }

    /// <summary>Shopper's email address</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }

    /// <summary>Optional reference provided by the shopper, such as a purchase order</summary>
    [JsonProperty("shopperReference")]
    public string? ShopperReference { get; set; }

    /// <summary>Optional order reference which we'll display in the merchant dashboard.</summary>
    [JsonProperty("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
