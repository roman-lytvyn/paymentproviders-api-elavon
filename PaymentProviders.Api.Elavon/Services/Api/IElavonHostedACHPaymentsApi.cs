using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonHostedACHPaymentsApi
{
    [Post("/hosted-ach-payments")]
    Task<ApiResponse<HostedAchPayment>> Create([Body] HostedAchPaymentInput request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hosted-ach-payments/{id}")]
    Task<ApiResponse<HostedAchPayment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
