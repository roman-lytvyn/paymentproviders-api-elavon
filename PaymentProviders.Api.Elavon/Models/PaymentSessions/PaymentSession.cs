using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A payment session securely collects payment details from the shopper using our hosted payment page and sends them directly to our platform, allowing the merchant to minimize PCI DSS scope.</summary>
public class PaymentSession
{
    /// <summary>PaymentSession Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>PaymentSession Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Expiration timestamp</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>URL that shoppers will use</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Order Resource URL for which payment is being requested</summary>
    [JsonProperty("order")]
    public string? Order { get; set; }

    /// <summary>Used to specify the payment methods allowed to be shown in the hosted payments page.</summary>
    /// <seealso cref="PaymentMethod"/>
    [JsonProperty("allowedPaymentMethods")]
    public List<string>? AllowedPaymentMethods { get; set; }

    /// <summary>The allowed origins of the payment methods listed in the allowedPaymentMethods field.</summary>
    /// <seealso cref="PaymentMethodOrigin"/>
    [JsonProperty("allowedPaymentMethodOrigins")]
    public List<string>? AllowedPaymentMethodOrigins { get; set; }

    /// <summary>PaymentLink Resource URL</summary>
    [JsonProperty("paymentLink")]
    public string? PaymentLink { get; set; }

    /// <summary>Sales Tax</summary>
    [JsonProperty("salesTax")]
    public NonNegativeAmountAndCurrency? SalesTax { get; set; }

    /// <summary>tip</summary>
    [JsonProperty("tip")]
    public NonNegativeAmountAndCurrency? Tip { get; set; }

    /// <summary>ForexAdvice Resource URL</summary>
    [JsonProperty("forexAdvice")]
    public string? ForexAdvice { get; set; }

    /// <summary>Surcharge Advice Resource URL</summary>
    [JsonProperty("surchargeAdvice")]
    public string? SurchargeAdvice { get; set; }

    /// <summary>Transaction Resource URL</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>HostedCard Resource URL</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>StoredCard Resource URL</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>HostedAchPayment Resource URL</summary>
    [JsonProperty("hostedAchPayment")]
    public string? HostedAchPayment { get; set; }

    /// <summary>StoredAchPayment Resource URL</summary>
    [JsonProperty("storedAchPayment")]
    public string? StoredAchPayment { get; set; }

    /// <summary>GooglePayPayment obtained through the create Google Pay payment API call. Required for 'ecommerce' 'sale' transactions.</summary>
    [JsonProperty("googlePayPayment")]
    public string? GooglePayPayment { get; set; }

    /// <summary>ApplePayPayment obtained through the create Apple Pay payment API call. Required for 'ecommerce' 'sale' transactions.</summary>
    [JsonProperty("applePayPayment")]
    public string? ApplePayPayment { get; set; }

    /// <summary>PazePayment obtained through the create Paze payment API call. Required for 'ecommerce' 'sale' transactions.</summary>
    [JsonProperty("pazePayment")]
    public string? PazePayment { get; set; }

    /// <summary>BLIK object containing a six-digit code. This value is not returned.</summary>
    [JsonProperty("blik")]
    public Blik? Blik { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>Market segment</summary>
    /// <seealso cref="MarketSegment"/>
    [JsonProperty("marketSegment")]
    public string? MarketSegment { get; set; }

    /// <summary>Information related to lodging market segment.</summary>
    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    /// <summary>Account information required for MCC 6012/6050/6051 merchants</summary>
    [JsonProperty("debtorAccount")]
    public DebtorAccount? DebtorAccount { get; set; }

    /// <summary>Additional data that's only needed for 3-D Secure version 2 processing.</summary>
    [JsonProperty("threeDSecure")]
    public ThreeDSecure? ThreeDSecure { get; set; }

    /// <summary>Shopper's email address, useful for fraud detection and to provide a receipt</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }

    /// <summary>Billing contact details that will be used by default for the hosted card</summary>
    [JsonProperty("billTo")]
    public Contact? BillTo { get; set; }

    /// <summary>Shipping contact details</summary>
    [JsonProperty("shipTo")]
    public Contact? ShipTo { get; set; }

    /// <summary>Hosted payments page type indicates the type of hosted payments page for the payment session, defaults to fullPageRedirect</summary>
    /// <seealso cref="HppType"/>
    [JsonProperty("hppType")]
    public string? HppType { get; set; }

    /// <summary>URL to redirect to after payment details are collected. Required for hppType = fullPageRedirect. Must be null for lightbox and HPF.</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>URL to redirect to if the shopper cancels. Required for hppType = fullPageRedirect. Must be null for lightbox and HPF.</summary>
    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    /// <summary>Origin where the hosted payment page will be embedded. Required if using the lightbox. Multiple origin URLs are allowed. Each URL must be separated by a space and each URL must follow the regex.</summary>
    [JsonProperty("originUrl")]
    public string? OriginUrl { get; set; }

    /// <summary>Default IETF language tag, a tag that represents language names and countries, to be used in the Hosted Payment Page, such as en-GB meaning 'English (Great Britain)'.</summary>
    [JsonProperty("defaultLanguageTag")]
    public string? DefaultLanguageTag { get; set; }

    /// <summary>The IETF language tag optionally chosen by the shopper in the Hosted Payment Page, which may vary from the defaultLanguageTag.</summary>
    [JsonProperty("shopperLanguageTag")]
    public string? ShopperLanguageTag { get; set; }

    /// <summary>The type of interaction with the shopper that generated this payment session. - ecommerce : The shopper generated this transaction with an ecommerce interaction. - mailOrder : The shopper generated this transaction with a mail order. - telephoneOrder : The shopper generated this transaction with a telephone Order. - merchantInitiated : A merchant generated this transaction without shopper involvement. - inPerson : The shopper generated the transaction in-person with a physical payment method (e.g. POS terminal).</summary>
    /// <seealso cref="ShopperInteraction"/>
    [JsonProperty("shopperInteraction")]
    public string? ShopperInteraction { get; set; }

    /// <summary>Determines whether or not a Hosted Payment Page will perform an end to end transaction. If set to 'true', information a cardholder submits into a hosted payment form will automatically be used to create a Transaction resource. If set to 'false', the information submitted through the hosted payment form will automatically be used to generate a HostedCard resource. This value defaults to false. For more information on using the hosted payment form, see the integration guide. In addition, if set to 'false', then digital wallets are not prompted in the hosted payments page (HPP).</summary>
    [JsonProperty("doCreateTransaction")]
    public bool? DoCreateTransaction { get; set; }

    /// <summary>This value will be passed along to any transaction created later in the payment flow. See doCapture on transaction</summary>
    [JsonProperty("doCapture")]
    public bool? DoCapture { get; set; }

    /// <summary>Determines whether or not the HPP will perform 3-D secure validation.</summary>
    [JsonProperty("doThreeDSecure")]
    public bool? DoThreeDSecure { get; set; }

    /// <summary>Determines whether or not the HPP will perform fraud detection.</summary>
    [JsonProperty("doFraudDetection")]
    public bool? DoFraudDetection { get; set; }

    /// <summary>Determines whether or not the HPP will perform fraud training.</summary>
    [JsonProperty("doFraudTraining")]
    public bool? DoFraudTraining { get; set; }

    /// <summary>Determines whether or not the HPP will be reset</summary>
    [JsonProperty("doReset")]
    public bool? DoReset { get; set; }

    /// <summary>If true, the authorized total for the transaction can be adjusted.</summary>
    [JsonProperty("isTotalAdjustable")]
    public bool? IsTotalAdjustable { get; set; }

    /// <summary>When 'true', a shopper must be provided. The HPP will force the use of a stored payment method: customer will either pick an existing one (if applicable) or the payment information they enter will get saved to the associated shopper. When 'false', HPP will not present any existing stored payment methods to the customer and the customer will not be asked if they would like to save the payment method to their profile. When 'null' or not provided, if a shopper is associated with the payment session, the user will have the option to select from any stored payment methods attached to their shopper record. They will also be able to enter new payment information and optionally save it to their profile.</summary>
    [JsonProperty("useStoredPaymentMethod")]
    public bool? UseStoredPaymentMethod { get; set; }

    /// <summary>AFS/FSG Pay Defense fraud detection information</summary>
    [JsonProperty("fraudDetection")]
    public FraudDetection? FraudDetection { get; set; }

    /// <summary>Order reference label</summary>
    [JsonProperty("orderReferenceLabel")]
    public string? OrderReferenceLabel { get; set; }

    /// <summary>Optional invoice number</summary>
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Who or what created the payment session?</summary>
    [JsonProperty("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>Previous transactions</summary>
    [JsonProperty("previousTransactions")]
    public List<Transaction>? PreviousTransactions { get; set; }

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
