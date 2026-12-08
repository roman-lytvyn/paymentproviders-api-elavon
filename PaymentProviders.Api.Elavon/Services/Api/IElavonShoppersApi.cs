using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonShoppersApi
{
    [Get("/shoppers")]
    Task<ApiResponse<PagedListOfShoppers>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/shoppers")]
    Task<ApiResponse<Shopper>> Create([Body] Shopper request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/shoppers/{id}")]
    Task<ApiResponse<Shopper>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/shoppers/{id}")]
    Task<ApiResponse<Shopper>> Update(string id, [Body] Shopper? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/shoppers/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/shoppers/{id}/stored-cards")]
    Task<ApiResponse<PagedListOfStoredCards>> ListStoredCards(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
