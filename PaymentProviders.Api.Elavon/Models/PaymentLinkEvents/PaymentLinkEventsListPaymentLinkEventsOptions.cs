using System.Collections.Generic;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Optional query parameters of <c>PaymentLinkEvents.ListPaymentLinkEventsAsync</c>.</summary>
public class PaymentLinkEventsListPaymentLinkEventsOptions
{
    /// <summary>An opaque continuation token for this page, null for the first page.</summary>
    public string? PageToken { get; set; }

    /// <summary>Maximum number of items to return on this page. Elavon Payment Gateway can return a maximum of 200 items per page.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        ElavonQuery.From(null)
            .Add("pageToken", PageToken)
            .Add("limit", Limit)
            .Values;
}
