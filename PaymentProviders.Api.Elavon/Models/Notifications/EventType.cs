namespace PaymentProviders.Api.Elavon.Models;

/// <summary>The type of event that triggered this notification</summary>
public static class EventType
{
    public const string SaleDeclined = "saleDeclined";

    public const string SaleAuthorized = "saleAuthorized";

    public const string SaleHeldForReview = "saleHeldForReview";

    public const string SaleCaptured = "saleCaptured";

    public const string SaleSettled = "saleSettled";

    public const string VoidDeclined = "voidDeclined";

    public const string VoidAuthorized = "voidAuthorized";

    public const string RefundDeclined = "refundDeclined";

    public const string RefundAuthorized = "refundAuthorized";

    public const string RefundCaptured = "refundCaptured";

    public const string RefundSettled = "refundSettled";

    public const string TotalAdjustmentAuthorized = "totalAdjustmentAuthorized";

    public const string TotalAdjustmentDeclined = "totalAdjustmentDeclined";

    public const string TransactionTotalAdjustment = "transactionTotalAdjustment";

    public const string Unknown = "unknown";

    public const string SalePartiallyCaptured = "salePartiallyCaptured";

    public const string SalePartiallySettled = "salePartiallySettled";

    public const string TransactionPartialCapture = "transactionPartialCapture";

    public const string PartialCaptureAuthorized = "partialCaptureAuthorized";

    public const string PartialCaptureCaptured = "partialCaptureCaptured";

    public const string PartialCaptureSettled = "partialCaptureSettled";
}
