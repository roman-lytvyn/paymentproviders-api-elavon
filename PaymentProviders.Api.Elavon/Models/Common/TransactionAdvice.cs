namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Transaction advice</summary>
public static class TransactionAdvice
{
    public const string NonReloadablePrepaidCard = "nonReloadablePrepaidCard";

    public const string SingleUseVirtualCard = "singleUseVirtualCard";

    public const string ConsumerMultiUseVirtualCard = "consumerMultiUseVirtualCard";
}
