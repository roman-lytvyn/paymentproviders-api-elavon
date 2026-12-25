using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonTotalAdjustmentsApi
{
    [Get("/transactions/{id}/total-adjustments")]
    Task<ApiResponse<PagedListOfTotalAdjustments>> ListTotalAdjustments(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/total-adjustments")]
    Task<ApiResponse<TotalAdjustment>> Create([Body] TotalAdjustmentInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/total-adjustments/{id}")]
    Task<ApiResponse<TotalAdjustment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
