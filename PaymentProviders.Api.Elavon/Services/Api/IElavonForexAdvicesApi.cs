using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonForexAdvicesApi
{
    [Post("/forex-advices")]
    Task<ApiResponse<ForexAdvice>> Create([Body] ForexAdvice? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/forex-advices/{id}")]
    Task<ApiResponse<ForexAdvice>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
