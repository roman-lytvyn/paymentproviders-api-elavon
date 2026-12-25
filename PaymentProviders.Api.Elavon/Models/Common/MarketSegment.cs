namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Market segment for this transaction, to be sent on to processor</summary>
public static class MarketSegment
{
    public const string Retail = "retail";

    public const string Restaurant = "restaurant";

    public const string Lodging = "lodging";
}
