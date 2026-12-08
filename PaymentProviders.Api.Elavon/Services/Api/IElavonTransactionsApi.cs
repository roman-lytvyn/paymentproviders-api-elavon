using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonTransactionsApi
{
    [Get("/transactions")]
    Task<ApiResponse<PagedListOfTransactions>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions")]
    Task<ApiResponse<Transaction>> Create([Body] TransactionInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{id}")]
    Task<ApiResponse<Transaction>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{id}")]
    Task<ApiResponse<Transaction>> Update(string id, [Body] Transaction? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{id}/email-receipt-requests")]
    Task<ApiResponse<EmailReceiptRequest>> CreateEmailReceiptRequests(string id, [Body] EmailReceiptRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
