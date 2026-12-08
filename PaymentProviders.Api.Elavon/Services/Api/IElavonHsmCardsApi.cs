using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonHsmCardsApi
{
    [Post("/hsm-cards")]
    Task<ApiResponse<HsmCard>> Create([Body] HsmCard request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hsm-cards/{id}")]
    Task<ApiResponse<HsmCard>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
