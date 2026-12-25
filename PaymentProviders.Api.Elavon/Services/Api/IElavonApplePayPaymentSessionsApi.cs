using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonApplePayPaymentSessionsApi
{
    [Post("/apple-pay-payment-sessions")]
    Task<ApiResponse<ApplePayPaymentSession>> Create([Body] ApplePayPaymentSessionInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
