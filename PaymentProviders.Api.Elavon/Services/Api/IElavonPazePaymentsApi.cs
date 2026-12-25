using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPazePaymentsApi
{
    [Post("/paze-payments")]
    Task<ApiResponse<PazePayment>> Create([Body] PazePaymentInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/paze-payments/{id}")]
    Task<ApiResponse<PazePayment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
