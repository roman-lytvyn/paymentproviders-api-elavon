using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonCardVerificationsApi
{
    [Post("/card-verifications")]
    Task<ApiResponse<CardVerification>> Create([Body] CardVerification request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
