using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A PaymentLink contains the details necessary to complete a Transaction via HPP</summary>
public class PaymentLinkInput
{
    /// <summary>Account Resource URL. Defaults to merchant.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>URL to redirect a shopper to after collecting payment details.</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>The expiration timestamp. A payment link must expire within 1 year of its creation.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Cancel payment link. Defaults to false.</summary>
    [JsonProperty("doCancel")]
    public bool? DoCancel { get; set; }

    /// <summary>This value will be passed along to any transaction created later in the payment flow. See doCapture on transaction</summary>
    [JsonProperty("doCapture")]
    public bool? DoCapture { get; set; }

    /// <summary>If true, the authorized total for the transaction can be adjusted.</summary>
    [JsonProperty("isTotalAdjustable")]
    public bool? IsTotalAdjustable { get; set; }

    /// <summary>Descriptive text indicating the purpose of the PaymentLink</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Information related to lodging market segment.</summary>
    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    /// <summary>Total payment amount.</summary>
    [JsonProperty("total")]
    public AmountAndCurrency? Total { get; set; }

    /// <summary>Number of times the PaymentLink may be used to complete a Transaction</summary>
    [JsonProperty("conversionLimit")]
    public long? ConversionLimit { get; set; }

    /// <summary>Account information required for MCC 6012/6050/6051 merchants</summary>
    [JsonProperty("debtorAccount")]
    public DebtorAccount? DebtorAccount { get; set; }

    /// <summary>Optional order reference which we'll display in the merchant dashboard.</summary>
    [JsonProperty("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>Shopper's email address, useful for fraud detection and to provide a receipt</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>When 'true', a shopper must be provided. The HPP will force the use of a stored payment method: customer will either pick an existing one (if applicable) or the payment information they enter will get saved to the associated shopper. When 'false', HPP will not present any existing stored payment methods to the customer and the customer will not be asked if they would like to save the payment method to their profile. When 'null' or not provided, if a shopper is associated with the payment session, the user will have the option to select from any stored payment methods attached to their shopper record. They will also be able to enter new payment information and optionally save it to their profile.</summary>
    [JsonProperty("useStoredPaymentMethod")]
    public bool? UseStoredPaymentMethod { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom string from the integrator for passing along to the processor in the ROC text field during authorization and settlement.</summary>
    [JsonProperty("customReportingData")]
    public string? CustomReportingData { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
