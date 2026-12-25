using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class BatchRequestProcessingService
{
    private readonly ElavonTransport _transport;

    internal BatchRequestProcessingService(ElavonTransport transport) => _transport = transport;

    /// <summary>Submit multiple API requests within a single HTTP request. Batch request processing allows clients to combine multiple requests into a single JSON object and a single HTTP call, reducing network roundtrips and improving efficiency. Validation: - requests must not be null or empty - requests must contain between 1 and 20 items - id values must be unique - method must be a valid HTTP method - url must not start with http:// or https:// - url must not be /$batch or $batch - nested batch requests are not supported Header Propagation: - Most headers are copied from the parent POST /$batch request to each component request. - Component requests can define their own headers with the headers property; component-level headers are retained and not overwritten by inherited parent headers. - The following headers are excluded from propagation: - request-start-time - content-length</summary>
    public Task<ElavonResponse<BatchResponse>> CreateAsync(BatchRequest request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BatchRequestProcessingApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
