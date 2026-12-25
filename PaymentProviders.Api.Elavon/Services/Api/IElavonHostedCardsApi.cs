using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonHostedCardsApi
{
    [Post("/hosted-cards")]
    Task<ApiResponse<HostedCard>> Create([Body] HostedCardInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hosted-cards/{id}")]
    Task<ApiResponse<HostedCard>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/hosted-cards/{id}")]
    Task<ApiResponse<HostedCard>> Update(string id, [Body] HostedCard? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
