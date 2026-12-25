namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Current state of the subscription</summary>
public static class SubscriptionState
{
    public const string Active = "active";

    public const string Completed = "completed";

    public const string Cancelled = "cancelled";

    public const string Unpaid = "unpaid";

    public const string PastDue = "pastDue";

    public const string Unknown = "unknown";
}
