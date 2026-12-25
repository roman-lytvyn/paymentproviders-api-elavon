using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class BatchesService
{
    private readonly ElavonTransport _transport;

    internal BatchesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Batch. Retrieve a single batch of transactions by ID.</summary>
    public Task<ElavonResponse<Batch>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Batches. Retrieve a list of batches in descending chronological order. Supported Filter: * id_in_string * account_eq_id * createdAt_ge|gt|le|lt_timestamp * state_in_string</summary>
    public Task<ElavonResponse<PagedListOfBatches>> ListAsync(BatchesListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchesApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
