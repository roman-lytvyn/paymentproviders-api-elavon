using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonSurchargeAdvicesApi
{
    [Post("/surcharge-advices")]
    Task<ApiResponse<SurchargeAdvice>> Create([Body] SurchargeAdviceInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/surcharge-advices/{id}")]
    Task<ApiResponse<SurchargeAdvice>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
