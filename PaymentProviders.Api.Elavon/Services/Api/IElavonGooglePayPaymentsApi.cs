using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonGooglePayPaymentsApi
{
    [Post("/google-pay-payments")]
    Task<ApiResponse<GooglePayPayment>> Create([Body] GooglePayPaymentInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/google-pay-payments/{id}")]
    Task<ApiResponse<GooglePayPayment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
