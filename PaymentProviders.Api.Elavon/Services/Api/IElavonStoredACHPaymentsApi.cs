using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonStoredACHPaymentsApi
{
    [Post("/stored-ach-payments")]
    Task<ApiResponse<StoredAchPayment>> Create([Body] StoredAchPaymentInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/stored-ach-payments/{id}")]
    Task<ApiResponse<StoredAchPayment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/stored-ach-payments/{id}")]
    Task<ApiResponse<StoredAchPayment>> Update(string id, [Body] StoredAchPayment? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/stored-ach-payments/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
