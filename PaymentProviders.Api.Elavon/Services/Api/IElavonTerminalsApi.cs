using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonTerminalsApi
{
    [Get("/terminals")]
    Task<ApiResponse<PagedListOfTerminals>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminals/{id}")]
    Task<ApiResponse<Terminal>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/terminals/{id}/apple-tap-to-pay-token")]
    Task<ApiResponse<AppleTapToPayToken>> CreateAppleTapToPayToken(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminals/{id}/emv-keys")]
    Task<ApiResponse<PagedListOfEmvKeys>> ListEmvKeys(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/terminals/{id}/provisioning-codes")]
    Task<ApiResponse<ProvisioningCode>> ListProvisioningCodes(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
