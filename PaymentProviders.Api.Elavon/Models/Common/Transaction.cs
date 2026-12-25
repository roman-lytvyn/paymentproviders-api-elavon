using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A payment transaction. Create a 'sale' transaction to take payment. Create a 'void' transaction and reference a parent 'sale' transaction to attempt to reverse a transaction that hasn't yet settled. If settled, a 'refund' transaction should be created instead. Check the 'isAuthorized' field to see whether or not the transaction was authorized, regardless of type. If not authorized, check the 'failures' array to determine why.</summary>
public class Transaction
{
    /// <summary>Transaction Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Transaction Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Transaction's expiration timestamp</summary>
    [JsonProperty("authorizationExpiresAt")]
    public string? AuthorizationExpiresAt { get; set; }

    /// <summary>Refundable until timestamp</summary>
    [JsonProperty("refundableUntil")]
    public string? RefundableUntil { get; set; }

    /// <summary>Type of transaction</summary>
    /// <seealso cref="TransactionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <seealso cref="ProcessorDirective"/>
    [JsonProperty("processorDirective")]
    public string? ProcessorDirective { get; set; }

    /// <summary>Payment method, such as a card issued by a bank or a local payment method.</summary>
    /// <seealso cref="PaymentMethod"/>
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    /// <summary>The origin of the payment method, which may differ from the payment method if, for example, a third party wallet (e.g. Apple Pay) originated a card payment method.</summary>
    /// <seealso cref="PaymentMethodOrigin"/>
    [JsonProperty("paymentMethodOrigin")]
    public string? PaymentMethodOrigin { get; set; }

    /// <seealso cref="PaymentMethodQualifier"/>
    [JsonProperty("paymentMethodQualifier")]
    public string? PaymentMethodQualifier { get; set; }

    /// <summary>Provided by the API caller to help identify how the transaction is submitted, defaults to 'directApiCall'.</summary>
    /// <seealso cref="Source"/>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Terminal Resource URL</summary>
    [JsonProperty("terminal")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? Terminal { get; set; }

    /// <summary>Transaction total</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The sum of all refunds against this transaction</summary>
    [JsonProperty("totalRefunded")]
    public PositiveAmountAndCurrency? TotalRefunded { get; set; }

    /// <summary>Total in the target currency</summary>
    [JsonProperty("issuerTotal")]
    public AmountAndCurrency? IssuerTotal { get; set; }

    /// <summary>Tip amount.</summary>
    [JsonProperty("tip")]
    public NonNegativeAmountAndCurrency? Tip { get; set; }

    /// <summary>Sales Tax</summary>
    [JsonProperty("salesTax")]
    public NonNegativeAmountAndCurrency? SalesTax { get; set; }

    /// <summary>The currency exchange rate (1 unit of total currency = 11.89 units of issuer currency)</summary>
    [JsonProperty("conversionRate")]
    public string? ConversionRate { get; set; }

    /// <summary>The markup percent. A value of 0.0399 means 3.99%</summary>
    [JsonProperty("markupRate")]
    public string? MarkupRate { get; set; }

    /// <summary>Markup Rate Annotation</summary>
    /// <seealso cref="MarkupRateAnnotation"/>
    [JsonProperty("markupRateAnnotation")]
    public string? MarkupRateAnnotation { get; set; }

    /// <summary>Rate provider name</summary>
    [JsonProperty("rateProviderName")]
    public string? RateProviderName { get; set; }

    /// <summary>ForexAdvice Resource URL</summary>
    [JsonProperty("forexAdvice")]
    public string? ForexAdvice { get; set; }

    /// <summary>Surcharge information if surchargeAdvice or refundSurchargeAdvice was created for the transaction.</summary>
    [JsonProperty("surcharge")]
    public Surcharge? Surcharge { get; set; }

    /// <summary>Transaction Resource URL of the parent Transaction</summary>
    [JsonProperty("parentTransaction")]
    public string? ParentTransaction { get; set; }

    /// <summary>Description, which appears on the dashboard and might appear on receipts</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Dynamic overrides of what might appear on a shopper's statement</summary>
    [JsonProperty("shopperStatement")]
    public ShopperStatement? ShopperStatement { get; set; }

    /// <summary>Account information required for MCC 6012/6050/6051 merchants</summary>
    [JsonProperty("debtorAccount")]
    public DebtorAccount? DebtorAccount { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Optional reference provided by the shopper, such as a purchase order</summary>
    [JsonProperty("shopperReference")]
    public string? ShopperReference { get; set; }

    /// <summary>Optional identifier provided by the merchant/integrator to represent the shopper.</summary>
    [JsonProperty("purchaserReference")]
    public string? PurchaserReference { get; set; }

    /// <summary>Reference assigned by the processor</summary>
    [JsonProperty("processorReference")]
    public string? ProcessorReference { get; set; }

    /// <summary>Reference assigned by the card issuer</summary>
    [JsonProperty("issuerReference")]
    public string? IssuerReference { get; set; }

    /// <summary>Reference assigned by the card scheme.</summary>
    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    /// <summary>Optional order reference which we'll display in the merchant dashboard. We'll automatically copy this from a 'sale'</summary>
    [JsonProperty("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>Optional invoice number.</summary>
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Market segment for this transaction, to be sent on to processor</summary>
    /// <seealso cref="MarketSegment"/>
    [JsonProperty("marketSegment")]
    public string? MarketSegment { get; set; }

    /// <summary>The type of interaction with the shopper that generated this payment session. - ecommerce : The shopper generated this transaction with an ecommerce interaction. - mailOrder : The shopper generated this transaction with a mail order. - telephoneOrder : The shopper generated this transaction with a telephone Order. - merchantInitiated : A merchant generated this transaction without shopper involvement. - inPerson : The shopper generated the transaction in-person with a physical payment method (e.g. POS terminal).</summary>
    /// <seealso cref="ShopperInteraction"/>
    [JsonProperty("shopperInteraction")]
    public string? ShopperInteraction { get; set; }

    /// <summary>Shopper Resource URL Shopper, if applicable.</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>Shipping contact details</summary>
    [JsonProperty("shipTo")]
    public Contact? ShipTo { get; set; }

    /// <summary>Optional shipping date.</summary>
    [JsonProperty("shippingDate")]
    public string? ShippingDate { get; set; }

    /// <summary>Shopper's email address, useful for fraud detection and to provide a receipt</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }

    /// <summary>Shopper's IP address, useful for fraud detection</summary>
    [JsonProperty("shopperIpAddress")]
    public string? ShopperIpAddress { get; set; }

    /// <summary>Shopper's IETF language tag, useful for localising the receipt</summary>
    [JsonProperty("shopperLanguageTag")]
    public string? ShopperLanguageTag { get; set; }

    /// <summary>Shopper's time zone, specified by the IANA Time Zone Database name</summary>
    [JsonProperty("shopperTimeZone")]
    public string? ShopperTimeZone { get; set; }

    /// <summary>Order Resource URL</summary>
    [JsonProperty("order")]
    public string? Order { get; set; }

    /// <summary>Subscription Resource URL</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }

    /// <summary>Credential on file type, used with cards in a wallet, if applicable. - *installment* - a series of scheduled transactions where a single purchase amount is divided into multiple fixed payments processed over a defined period of time (e.g. paying for a large purchase in several monthly installments) - *subscription* - a series of scheduled transactions with a fixed amount (e.g. monthly membership to access a service or application features) - *recurring* - a series of scheduled transactions with a variable amount (e.g. monthly payments to a utility company where the amount varies depending on usage) - *unscheduled* - for unscheduled transactions, such as when a cardholder makes unscheduled transactions using the same credentials or when a merchant may need to create unscheduled transactions using a customer's card stored on file.</summary>
    /// <seealso cref="CredentialOnFileType"/>
    [JsonProperty("credentialOnFileType")]
    public string? CredentialOnFileType { get; set; }

    /// <summary>Value returned when creating an initial transaction for an integrator-managed card. This should be saved and set for succeeding transactions with the same integrator-managed card.</summary>
    [JsonProperty("credentialOnFileData")]
    public string? CredentialOnFileData { get; set; }

    /// <summary>Card Details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>HostedCard Resource URL obtained through the Create HostedCard API call, not returned. Required for 'ecommerce' 'sale' transactions.</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>HsmCard Resource URL obtained through the card present API call, not returned.</summary>
    [JsonProperty("hsmCard")]
    public string? HsmCard { get; set; }

    /// <summary>StoredCard Resource URL</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>ACH payment details</summary>
    [JsonProperty("achPayment")]
    public AchPayment? AchPayment { get; set; }

    /// <summary>StoredAchPayment Resource URL</summary>
    [JsonProperty("storedAchPayment")]
    public string? StoredAchPayment { get; set; }

    /// <summary>HostedAchPayment Resource URL</summary>
    [JsonProperty("hostedAchPayment")]
    public string? HostedAchPayment { get; set; }

    /// <summary>Information when using a hardware terminal.</summary>
    [JsonProperty("deviceInteraction")]
    public DeviceInteraction? DeviceInteraction { get; set; }

    /// <summary>Information about location of interaction.</summary>
    [JsonProperty("pointOfInteraction")]
    public PointOfInteraction? PointOfInteraction { get; set; }

    /// <summary>Information related to lodging market segment.</summary>
    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    /// <summary>Information related to account fund transfers</summary>
    [JsonProperty("fundsTransfer")]
    public FundsTransfer? FundsTransfer { get; set; }

    /// <summary>PaymentLink Resource URL</summary>
    [JsonProperty("paymentLink")]
    public string? PaymentLink { get; set; }

    /// <summary>PaymentSession Resource URL</summary>
    [JsonProperty("paymentSession")]
    public string? PaymentSession { get; set; }

    /// <summary>Additional data that's only needed for 3-D Secure version 2 processing.</summary>
    [JsonProperty("threeDSecure")]
    public ThreeDSecure? ThreeDSecure { get; set; }

    /// <summary>Who or what created the transaction? When created in Elavon's virtual terminal, this will be the email address of the currently logged in user. When created otherwise, the integrator may optionally provide any value that helps answer this question.</summary>
    [JsonProperty("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>Custom string from the integrator for passing along to the processor in the ROC text field during authorization and settlement.</summary>
    [JsonProperty("customReportingData")]
    public string? CustomReportingData { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }

    /// <summary>If true, the transaction was authorized but has been held for review. While this is true, no further processing will occur for this transaction. All held transactions can be reviewed by the merchant in their dashboard. To approve with the API, update this field to false. To decline instead, create a 'void' transaction.</summary>
    [JsonProperty("isHeldForReview")]
    public bool? IsHeldForReview { get; set; }

    /// <summary>If true, the authorized total for the transaction can be adjusted.</summary>
    [JsonProperty("isTotalAdjustable")]
    public bool? IsTotalAdjustable { get; set; }

    /// <summary>If false, authorize only; if true (default), authorize and capture funds for settlement</summary>
    [JsonProperty("doCapture")]
    public bool? DoCapture { get; set; }

    [JsonProperty("doAutoCaptureAfter")]
    public DoAutoCaptureAfter? DoAutoCaptureAfter { get; set; }

    /// <summary>Send receipt to shopper's email address. Default value is based on the merchant's back office configuration.</summary>
    [JsonProperty("doSendReceipt")]
    public bool? DoSendReceipt { get; set; }

    /// <summary>Point of Sale Signature</summary>
    [JsonProperty("signature")]
    public Signature? Signature { get; set; }

    /// <summary>Indicates whether a transaction is authorized. Transactions of type 'sale' are authorized by the gateway, the processor, and the issuer. Transactions of type 'void' and 'refund' are authorized by the gateway.</summary>
    [JsonProperty("isAuthorized")]
    public bool? IsAuthorized { get; set; }

    /// <summary>Partial Authorization Information</summary>
    [JsonProperty("partialAuthorization")]
    public PartialAuthorization? PartialAuthorization { get; set; }

    /// <summary>Authorization code</summary>
    [JsonProperty("authorizationCode")]
    public string? AuthorizationCode { get; set; }

    /// <summary>Issuer response code</summary>
    [JsonProperty("issuerResponseCode")]
    public string? IssuerResponseCode { get; set; }

    /// <summary>Verification results, if available</summary>
    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }

    /// <summary>Raw response data from the processor.</summary>
    [JsonProperty("rawProcessorResponseInfo")]
    public RawProcessorResponseInfo? RawProcessorResponseInfo { get; set; }

    /// <summary>Current state</summary>
    /// <seealso cref="TransactionState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Batch Resource URL. The Batch in which this Transaction was settled.</summary>
    [JsonProperty("batch")]
    public string? Batch { get; set; }

    /// <summary>ManualBatch Resource URL. The Manual Batch the transaction belongs to.</summary>
    [JsonProperty("manualBatch")]
    public string? ManualBatch { get; set; }

    /// <summary>Processor Batch reference txn is settled in.</summary>
    [JsonProperty("processorBatchReference")]
    public string? ProcessorBatchReference { get; set; }

    /// <summary>AFS/FSG Pay Defense fraud detection information for the transaction. Must be null for Void or Refund.</summary>
    [JsonProperty("fraudDetection")]
    public FraudDetection? FraudDetection { get; set; }

    /// <summary>Indicates whether this transaction is a deferred authorization.</summary>
    [JsonProperty("isDeferred")]
    public bool? IsDeferred { get; set; }

    /// <summary>Indicates whether the authorization can be retried by the gateway.</summary>
    [JsonProperty("isRetryable")]
    public bool? IsRetryable { get; set; }

    /// <summary>Client reference for this transaction.</summary>
    [JsonProperty("clientReference")]
    public string? ClientReference { get; set; }

    /// <summary>Transaction Resource URL(s) related to this Transaction (e.g. refunds)</summary>
    [JsonProperty("relatedTransactions")]
    public List<string>? RelatedTransactions { get; set; }

    /// <summary>TotalAdjustment Resource URL. The most recent authorized total adjustment applied to this transaction.</summary>
    [JsonProperty("latestAuthorizedTotalAdjustment")]
    public string? LatestAuthorizedTotalAdjustment { get; set; }

    /// <summary>Additional information returned by the card scheme or issuer that provides guidance on how a transaction result should be handled, including any restrictions or recommended actions for subsequent transactions. This may indicate if and when to try the transaction, or if there are restrictions on card usage.</summary>
    /// <seealso cref="TransactionAdvice"/>
    [JsonProperty("advices")]
    public List<string>? Advices { get; set; }

    /// <summary>Failure details, if the transaction was not authorized</summary>
    [JsonProperty("failures")]
    public List<Failure>? Failures { get; set; }

    /// <summary>History</summary>
    [JsonProperty("history")]
    public List<HistoryEntry>? History { get; set; }
}
