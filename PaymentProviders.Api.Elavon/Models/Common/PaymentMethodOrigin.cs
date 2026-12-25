namespace PaymentProviders.Api.Elavon.Models;

/// <summary>The origin of the payment method, which may differ from the payment method if, for example, a third party wallet (e.g. Apple Pay) originated a card payment method.</summary>
public static class PaymentMethodOrigin
{
    public const string Card = "Card";

    public const string ApplePay = "Apple Pay";

    public const string GooglePay = "Google Pay";

    public const string Paze = "Paze";

    public const string Blik = "BLIK";

    public const string PolishBankTransfer = "Polish Bank Transfer";

    public const string Ach = "ACH";

    public const string UnknownWallet = "Unknown Wallet";
}
