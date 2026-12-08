using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonManualBatchesApi
{
    [Get("/manual-batches")]
    Task<ApiResponse<PagedListOfManualBatches>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/manual-batches")]
    Task<ApiResponse<ManualBatch>> Create([Body] ManualBatchInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/manual-batches/{id}")]
    Task<ApiResponse<ManualBatch>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/manual-batches/{id}")]
    Task<ApiResponse<ManualBatch>> Update(string id, [Body] ManualBatch? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
