using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Deferred authorization configuration and limits.</summary>
public class DeferredAuthorization
{
    /// <summary>Indicates whether deferred authorization is enabled.</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Indicates whether deferred authorization is enabled.</summary>
    [JsonProperty("maximumTransactionTotal")]
    public AmountAndCurrency? MaximumTransactionTotal { get; set; }

    /// <summary>Maximum aggregate dollar amount.</summary>
    [JsonProperty("maximumOverallTotal")]
    public AmountAndCurrency? MaximumOverallTotal { get; set; }

    /// <summary>Maximum number of transactions.</summary>
    [JsonProperty("maximumTransactionCount")]
    public long? MaximumTransactionCount { get; set; }

    /// <summary>Maximum number of days a transaction can be retained on the device.</summary>
    [JsonProperty("transactionRetentionDays")]
    public long? TransactionRetentionDays { get; set; }
}
