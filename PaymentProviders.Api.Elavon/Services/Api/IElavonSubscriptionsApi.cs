using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonSubscriptionsApi
{
    [Get("/subscriptions")]
    Task<ApiResponse<PagedListOfSubscriptions>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions")]
    Task<ApiResponse<Subscription>> Create([Body] SubscriptionInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/subscriptions/{id}")]
    Task<ApiResponse<Subscription>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions/{id}")]
    Task<ApiResponse<Subscription>> Update(string id, [Body] Subscription? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
