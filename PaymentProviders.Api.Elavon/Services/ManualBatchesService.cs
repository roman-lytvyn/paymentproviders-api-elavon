using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ManualBatchesService
{
    private readonly ElavonTransport _transport;

    internal ManualBatchesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Manual Batches. Retrieve a list of manual batches. Supported Filter: * id_in_string * account_eq_id * createdAt_ge|gt|le|lt_timestamp</summary>
    public Task<ElavonResponse<PagedListOfManualBatches>> ListAsync(ManualBatchesListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ManualBatchesApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Manual Batch. Mark transactions for manual settlement.</summary>
    public Task<ElavonResponse<ManualBatch>> CreateAsync(ManualBatchInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ManualBatchesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Manual Batch. Retrieve a Manual Batch</summary>
    public Task<ElavonResponse<ManualBatch>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ManualBatchesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Manual Batch. Update an existing Manual Batch. Only *customReference* and *customFields* can be updated.</summary>
    public Task<ElavonResponse<ManualBatch>> UpdateAsync(string id, ManualBatch? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ManualBatchesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
