using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonRefundSurchargeAdvicesApi
{
    [Post("/refund-surcharge-advices")]
    Task<ApiResponse<RefundSurchargeAdvice>> Create([Body] RefundSurchargeAdviceInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/refund-surcharge-advices/{id}")]
    Task<ApiResponse<RefundSurchargeAdvice>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
