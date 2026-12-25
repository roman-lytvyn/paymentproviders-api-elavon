using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ProcessorAccountsService
{
    private readonly ElavonTransport _transport;

    internal ProcessorAccountsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve ProcessorAccounts. Retrieve all processor accounts. This resource is filterable.</summary>
    public Task<ElavonResponse<PagedListOfProcessorAccounts>> ListAsync(ProcessorAccountsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProcessorAccountsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve ProcessorAccount. Retrieve a Processor Account by resource ID.</summary>
    public Task<ElavonResponse<ProcessorAccount>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProcessorAccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
