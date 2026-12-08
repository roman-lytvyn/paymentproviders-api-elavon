using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An item in an order.</summary>
public class OrderItem
{
    /// <summary>Total for this item, accounting for quantity</summary>
    [JsonProperty("total")]
    public AmountAndCurrency? Total { get; set; }

    /// <summary>Description of the item</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Cost of an individual unit in the order.</summary>
    [JsonProperty("unitPrice")]
    public AmountAndCurrency? UnitPrice { get; set; }

    /// <summary>The number of units being purchased.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Optional reference provided by the merchant.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Type, optional and defaults to 'unknown.'</summary>
    /// <seealso cref="OrderItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
