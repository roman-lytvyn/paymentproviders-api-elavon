using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonStoredCardsApi
{
    [Post("/stored-cards")]
    Task<ApiResponse<StoredCard>> Create([Body] StoredCardInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/stored-cards/{id}")]
    Task<ApiResponse<StoredCard>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/stored-cards/{id}")]
    Task<ApiResponse<StoredCard>> Update(string id, [Body] StoredCardUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/stored-cards/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
