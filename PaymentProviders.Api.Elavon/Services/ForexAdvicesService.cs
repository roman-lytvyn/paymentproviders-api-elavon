using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ForexAdvicesService
{
    private readonly ElavonTransport _transport;

    internal ForexAdvicesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create ForexAdvice. Creates a ForexAdvice resource. Each ForexAdvice captures a foreign exchange currency conversion operation.</summary>
    public Task<ElavonResponse<ForexAdvice>> CreateAsync(ForexAdvice? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ForexAdvicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve ForexAdvice. Retrieve a previously created ForexAdvice by id.</summary>
    public Task<ElavonResponse<ForexAdvice>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ForexAdvicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
