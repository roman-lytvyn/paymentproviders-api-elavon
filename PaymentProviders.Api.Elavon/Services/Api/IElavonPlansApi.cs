using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPlansApi
{
    [Get("/plans")]
    Task<ApiResponse<PagedListOfPlans>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/plans")]
    Task<ApiResponse<Plan>> Create([Body] PlanInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/plans/{id}")]
    Task<ApiResponse<Plan>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/plans/{id}")]
    Task<ApiResponse<Plan>> Update(string id, [Body] Plan? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/plans/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
