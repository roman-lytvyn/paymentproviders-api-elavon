using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPaymentSessionsApi
{
    [Post("/payment-sessions")]
    Task<ApiResponse<PaymentSession>> Create([Body] PaymentSessionInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment-sessions/{id}")]
    Task<ApiResponse<PaymentSession>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-sessions/{id}")]
    Task<ApiResponse<PaymentSession>> Update(string id, [Body] PaymentSession? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
