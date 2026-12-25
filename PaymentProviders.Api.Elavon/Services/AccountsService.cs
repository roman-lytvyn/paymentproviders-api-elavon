using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class AccountsService
{
    private readonly ElavonTransport _transport;

    internal AccountsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Account.</summary>
    public Task<ElavonResponse<Account>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Accounts. Retrieve a list of all accounts. Supported Filter: * processorAccounts_contains_id</summary>
    public Task<ElavonResponse<PagedListOfAccounts>> ListAsync(AccountsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
