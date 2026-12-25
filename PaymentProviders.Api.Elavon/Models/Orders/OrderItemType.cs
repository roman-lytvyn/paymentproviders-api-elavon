namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Type, optional and defaults to 'unknown.'</summary>
public static class OrderItemType
{
    public const string Goods = "goods";

    public const string Service = "service";

    public const string Tax = "tax";

    public const string Shipping = "shipping";

    public const string Discount = "discount";

    public const string Unknown = "unknown";
}
