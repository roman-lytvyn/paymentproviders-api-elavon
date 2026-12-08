namespace PaymentProviders.Api.Elavon.Models;

/// <summary>The type of interaction with the shopper that generated this payment session. - ecommerce : The shopper generated this transaction with an ecommerce interaction. - mailOrder : The shopper generated this transaction with a mail order. - telephoneOrder : The shopper generated this transaction with a telephone Order. - merchantInitiated : A merchant generated this transaction without shopper involvement. - inPerson : The shopper generated the transaction in-person with a physical payment method (e.g. POS terminal).</summary>
public static class ShopperInteraction
{
    public const string Ecommerce = "ecommerce";

    public const string MailOrder = "mailOrder";

    public const string TelephoneOrder = "telephoneOrder";

    public const string MerchantInitiated = "merchantInitiated";

    public const string InPerson = "inPerson";
}
