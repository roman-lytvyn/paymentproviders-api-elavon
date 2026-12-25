using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonTotalAdjustmentSurchargeAdvicesApi
{
    [Post("/total-adjustment-surcharge-advices")]
    Task<ApiResponse<TotalAdjustmentSurchargeAdvice>> Create([Body] TotalAdjustmentSurchargeAdvice request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/total-adjustment-surcharge-advices/{id}")]
    Task<ApiResponse<TotalAdjustmentSurchargeAdvice>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
