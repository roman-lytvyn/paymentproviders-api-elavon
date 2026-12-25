using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A merchant may have multiple processor accounts, although Elavon Payment Gateway currently only supports one. Each processor account tracks and processes transactions separately. For merchants with multiple stores, there might be a separate processor account for each store. As another example, the merchant may need to track ecommerce transactions separately from card-present transactions. Elavon Payment Gateway has plans of supporting more complex use cases where the merchant contracts with multiple payment processors.</summary>
public class ProcessorAccount
{
    /// <summary>ProcessorAccount Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>ProcessorAccount Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Reference assigned by the processor</summary>
    [JsonProperty("processorReference")]
    public string? ProcessorReference { get; set; }

    /// <summary>Legal name under which the merchant operates using this processor account.</summary>
    [JsonProperty("legalName")]
    public string? LegalName { get; set; }

    /// <summary>Friendly name assigned to processor account.</summary>
    [JsonProperty("friendlyName")]
    public string? FriendlyName { get; set; }

    /// <summary>Trading as, operating as, doing business as, fictitious, or assumed name, which may be different than the legal name</summary>
    [JsonProperty("tradeName")]
    public string? TradeName { get; set; }

    /// <summary>Business Address</summary>
    [JsonProperty("businessAddress")]
    public Address? BusinessAddress { get; set; }

    /// <summary>Business phone</summary>
    [JsonProperty("businessPhone")]
    public string? BusinessPhone { get; set; }

    /// <summary>Business email</summary>
    [JsonProperty("businessEmail")]
    public string? BusinessEmail { get; set; }

    /// <summary>Business website</summary>
    [JsonProperty("businessWebsite")]
    public string? BusinessWebsite { get; set; }

    /// <summary>Merchant category code (MCC), four-digit number from ISO 18245</summary>
    [JsonProperty("merchantCategoryCode")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>Market segment</summary>
    /// <seealso cref="MarketSegment"/>
    [JsonProperty("marketSegment")]
    public string? MarketSegment { get; set; }

    /// <summary>Region, (e.g., NA, EU) The region associated with the resource. Values are returned by the API in uppercase. Clients must treat enum values as case-sensitive.</summary>
    /// <seealso cref="Region"/>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>Business time zone id</summary>
    [JsonProperty("timeZoneId")]
    public string? TimeZoneId { get; set; }

    /// <summary>Currency to settle funds in. Uses ISO 4217 three-letter currency code.</summary>
    [JsonProperty("settlementCurrencyCode")]
    public string? SettlementCurrencyCode { get; set; }

    /// <summary>Language tag</summary>
    [JsonProperty("languageTag")]
    public string? LanguageTag { get; set; }

    /// <summary>Supported CardBrand(s)</summary>
    /// <seealso cref="CardBrand"/>
    [JsonProperty("supportedCardBrands")]
    public List<string>? SupportedCardBrands { get; set; }

    /// <summary>List of supported payment methods.</summary>
    /// <seealso cref="PaymentMethod"/>
    [JsonProperty("supportedPaymentMethods")]
    public List<string>? SupportedPaymentMethods { get; set; }

    /// <summary>List of supported payment method origins.</summary>
    /// <seealso cref="PaymentMethodOrigin"/>
    [JsonProperty("supportedPaymentMethodOrigins")]
    public List<string>? SupportedPaymentMethodOrigins { get; set; }

    /// <summary>Is this processor account DCC-enabled?</summary>
    [JsonProperty("isDccEnabled")]
    public bool? IsDccEnabled { get; set; }

    /// <summary>Is this processor account MCC-enabled?</summary>
    [JsonProperty("isMccEnabled")]
    public bool? IsMccEnabled { get; set; }

    /// <summary>Does this processor account support standalone refund?</summary>
    [JsonProperty("isStandaloneRefundEnabled")]
    public bool? IsStandaloneRefundEnabled { get; set; }

    /// <summary>Does this processor account support 3-D Secure?</summary>
    [JsonProperty("isThreeDSecureEnabled")]
    public bool? IsThreeDSecureEnabled { get; set; }

    /// <summary>Does this processor account support fraud detection?</summary>
    [JsonProperty("isFraudDetectionEnabled")]
    public bool? IsFraudDetectionEnabled { get; set; }

    /// <summary>Surcharging</summary>
    [JsonProperty("surcharging")]
    public Surcharging? Surcharging { get; set; }

    /// <summary>List of pinless debit card schemes.</summary>
    [JsonProperty("pinlessDebit")]
    public List<PinlessDebitCardScheme>? PinlessDebit { get; set; }

    /// <summary>Debit steering</summary>
    [JsonProperty("debitSteering")]
    public DebitSteering? DebitSteering { get; set; }

    /// <summary>Field policies</summary>
    [JsonProperty("fieldPolicies")]
    public ProcessorAccountFieldPolicies? FieldPolicies { get; set; }

    /// <summary>Deferred authorization</summary>
    [JsonProperty("deferredAuthorization")]
    public DeferredAuthorization? DeferredAuthorization { get; set; }
}
