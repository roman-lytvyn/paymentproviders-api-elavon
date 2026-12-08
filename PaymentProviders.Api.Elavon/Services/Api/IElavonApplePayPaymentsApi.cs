using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonApplePayPaymentsApi
{
    [Post("/apple-pay-payments")]
    Task<ApiResponse<ApplePayPayment>> Create([Body] ApplePayPaymentInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/apple-pay-payments/{id}")]
    Task<ApiResponse<ApplePayPayment>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
