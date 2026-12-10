namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Optional query parameters of <c>Transactions.ListAsync</c>.</summary>
public class TransactionsListOptions
{
    /// <summary>Maximum number of items to return on this page. Elavon Payment Gateway can return a maximum of 200 items per page.</summary>
    public long? Limit { get; set; }

    /// <summary>An opaque continuation token for this page, null for the first page.</summary>
    public string? PageToken { get; set; }

    /// <summary>Query parameters used to filter the returned results.</summary>
    public IEnumerable<string>? QueryParams { get; set; }
}
