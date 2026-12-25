using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class TerminalsService
{
    private readonly ElavonTransport _transport;

    internal TerminalsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Terminals. Retrieve a list of all terminals.</summary>
    public Task<ElavonResponse<PagedListOfTerminals>> ListAsync(TerminalsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Terminal details. Retrieve terminal resource by ID.</summary>
    public Task<ElavonResponse<Terminal>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Apple Tap To Pay token. Create an Apple Tap to Pay token.</summary>
    public Task<ElavonResponse<AppleTapToPayToken>> CreateAppleTapToPayTokenAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.CreateAppleTapToPayToken(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve EMV keys. Retrieve a list of all EMV keys.</summary>
    public Task<ElavonResponse<PagedListOfEmvKeys>> ListEmvKeysAsync(string id, TerminalsListEmvKeysOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.ListEmvKeys(id, ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Provisioning Code. Retrieve the provisioning code.</summary>
    public Task<ElavonResponse<ProvisioningCode>> ListProvisioningCodesAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.ListProvisioningCodes(id, _transport.Headers(requestOptions), cancellationToken));
}
