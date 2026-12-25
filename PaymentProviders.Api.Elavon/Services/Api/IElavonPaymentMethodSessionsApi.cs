using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPaymentMethodSessionsApi
{
    [Get("/payment-method-sessions")]
    Task<ApiResponse<PagedListOfPaymentMethodSessions>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-method-sessions")]
    Task<ApiResponse<PaymentMethodSessionInput>> Create([Body] PaymentMethodSessionInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment-method-sessions/{id}")]
    Task<ApiResponse<PaymentMethodSession>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-method-sessions/{id}")]
    Task<ApiResponse<PaymentMethodSession>> Update(string id, [Body] PaymentMethodSession? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
