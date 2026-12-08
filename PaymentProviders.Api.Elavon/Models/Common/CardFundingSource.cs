namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Funding source</summary>
public static class CardFundingSource
{
    public const string Charge = "charge";

    public const string Credit = "credit";

    public const string Debit = "debit";

    public const string DeferredDebit = "deferredDebit";

    public const string Prepaid = "prepaid";

    public const string Unknown = "unknown";
}
