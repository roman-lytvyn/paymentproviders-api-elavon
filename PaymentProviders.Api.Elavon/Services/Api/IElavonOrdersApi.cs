using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonOrdersApi
{
    [Get("/orders")]
    Task<ApiResponse<PagedListOfOrders>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders")]
    Task<ApiResponse<Order>> Create([Body] OrderInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{id}")]
    Task<ApiResponse<Order>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders/{id}")]
    Task<ApiResponse<Order>> Update(string id, [Body] Order? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
