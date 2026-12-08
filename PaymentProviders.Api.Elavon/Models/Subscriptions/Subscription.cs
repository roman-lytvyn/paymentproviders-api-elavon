using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A subscription associates a shopper with a plan, and details exactly how and when the shopper will be billed</summary>
public class Subscription
{
    /// <summary>Subscription Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Subscription Resource ID assigned by server.</summary>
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

    /// <summary>Plan Resource URL Plan determines the billing details and their frequency</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Account information required for MCC 6012 merchants when collecting debt payments.</summary>
    [JsonProperty("debtorAccount")]
    public DebtorAccount? DebtorAccount { get; set; }

    /// <summary>Send receipt to shopper's email address. The default value is 'DEFAULT', which will use the merchant setting for sending receipts for recurring sales</summary>
    /// <seealso cref="SubscriptionDoSendReceipt"/>
    [JsonProperty("doSendReceipt")]
    public string? DoSendReceipt { get; set; }

    /// <summary>StoredCard Resource URL StoredCard to which all payments will be billed and which must belong to the provided Shopper</summary>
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

    /// <summary>Surcharge information if surchargeAdvice was created for the subscription</summary>
    [JsonProperty("surcharge")]
    public SubscriptionSurcharge? Surcharge { get; set; }

    /// <summary>The total number of bills. May only be provided if not defined in plan</summary>
    [JsonProperty("billCount")]
    public long? BillCount { get; set; }

    /// <summary>The time zone ID for date fields in the subscription.</summary>
    [JsonProperty("timeZoneId")]
    public string? TimeZoneId { get; set; }

    /// <summary>First bill date, which anchors the billing interval and determines all future bill dates. For monthly and yearly billing intervals, if the first bill date occurs on the last day of the month then all future bill dates will be adjusted to occur on the last day of the month.</summary>
    [JsonProperty("firstBillAt")]
    public string? FirstBillAt { get; set; }

    /// <summary>Next bill date as calculated from the first or previous bill date according to the plan's billing interval</summary>
    [JsonProperty("nextBillAt")]
    public string? NextBillAt { get; set; }

    /// <summary>The most recent bill date, regardless of whether or not the payment has been successfully made</summary>
    [JsonProperty("previousBillAt")]
    public string? PreviousBillAt { get; set; }

    /// <summary>The date of final bill if not open ended payment plan</summary>
    [JsonProperty("finalBillAt")]
    public string? FinalBillAt { get; set; }

    /// <summary>The date in which cancel was requested</summary>
    [JsonProperty("cancelRequestedAt")]
    public string? CancelRequestedAt { get; set; }

    /// <summary>The bill number after which no further billings will occur</summary>
    [JsonProperty("cancelAfterBillNumber")]
    public long? CancelAfterBillNumber { get; set; }

    /// <summary>The number of the next bill according to the plan's schedule</summary>
    [JsonProperty("nextBillNumber")]
    public long? NextBillNumber { get; set; }

    /// <summary>Current state of the subscription</summary>
    /// <seealso cref="SubscriptionState"/>
    [JsonProperty("subscriptionState")]
    public string? SubscriptionState { get; set; }

    /// <summary>The count of consecutive failures performing current payment</summary>
    [JsonProperty("failureCount")]
    public long? FailureCount { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
