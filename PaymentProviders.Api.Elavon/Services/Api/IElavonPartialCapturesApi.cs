using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPartialCapturesApi
{
    [Post("/partial-captures")]
    Task<ApiResponse<PartialCapture>> Create([Body] PartialCapture request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/partial-captures/{id}")]
    Task<ApiResponse<PartialCapture>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
