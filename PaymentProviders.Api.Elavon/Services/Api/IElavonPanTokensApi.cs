using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPanTokensApi
{
    [Post("/pan-tokens")]
    Task<ApiResponse<ListOfPanTokens>> Create([Body] ListOfPanTokens request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
