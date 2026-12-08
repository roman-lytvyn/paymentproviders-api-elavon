using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonBatchesApi
{
    [Get("/batches/{id}")]
    Task<ApiResponse<Batch>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/batches")]
    Task<ApiResponse<PagedListOfBatches>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
