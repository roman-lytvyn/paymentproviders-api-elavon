using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A subscription associates a shopper with a plan, detailing exactly how and when the shopper will be billed</summary>
public class SubscriptionInput
{
    /// <summary>Plan Resource URL. Plan determines the billing details and their frequency.</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>Account Resource URL. Defaults to merchant.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Send receipt to shopper's email address. The default value is 'DEFAULT', which will use the merchant setting for sending receipts for recurring sales</summary>
    /// <seealso cref="SubscriptionInputDoSendReceipt"/>
    [JsonProperty("doSendReceipt")]
    public string? DoSendReceipt { get; set; }

    /// <summary>StoredCard Resource URL StoredCard to which all payments will be billed and which must belong to the provided Shopper.</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>An ACH payment that is stored for a shopper and may be used for recurring payments.</summary>
    [JsonProperty("storedAchPayment")]
    public string? StoredAchPayment { get; set; }

    /// <summary>SurchargeAdvice obtained through the create surchargeAdvice API call.</summary>
    [JsonProperty("surchargeAdvice")]
    public string? SurchargeAdvice { get; set; }

    /// <summary>SurchargeAdvice obtained through the create surchargeAdvice API call for initial bills.</summary>
    [JsonProperty("initialSurchargeAdvice")]
    public string? InitialSurchargeAdvice { get; set; }

    /// <summary>The total number of bills. May only be provided if not defined in plan.</summary>
    [JsonProperty("billCount")]
    public long? BillCount { get; set; }

    /// <summary>The time zone ID for date fields in the subscription. This follows the IANA Timezone Database Name convention.</summary>
    [JsonProperty("timeZoneId")]
    public string? TimeZoneId { get; set; }

    /// <summary>The first bill date. This value anchors the billing interval and determines all future bill dates. For monthly and yearly billing intervals, if the first bill date occurs on the last day of the month then all future bill dates will be adjusted to occur on the last day of the month.</summary>
    [JsonProperty("firstBillAt")]
    public string? FirstBillAt { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
