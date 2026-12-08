using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PanTokensService
{
    private readonly ElavonTransport _transport;

    internal PanTokensService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create PanTokens.</summary>
    public Task<ElavonResponse<ListOfPanTokens>> CreateAsync(ListOfPanTokens request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PanTokensApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
