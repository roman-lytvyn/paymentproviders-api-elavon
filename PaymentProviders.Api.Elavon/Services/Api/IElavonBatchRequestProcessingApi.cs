using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonBatchRequestProcessingApi
{
    [Post("/$batch")]
    Task<ApiResponse<BatchResponse>> Create([Body] BatchRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
