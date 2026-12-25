namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Current state</summary>
public static class TransactionState
{
    public const string Declined = "declined";

    public const string Authorized = "authorized";

    public const string Captured = "captured";

    public const string Voided = "voided";

    public const string Settled = "settled";

    public const string Expired = "expired";

    public const string SettlementDelayed = "settlementDelayed";

    public const string Rejected = "rejected";

    public const string HeldForReview = "heldForReview";

    public const string Unknown = "unknown";

    public const string AuthorizationPending = "authorizationPending";
}
