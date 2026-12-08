using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPaymentMethodLinksApi
{
    [Get("/payment-method-links")]
    Task<ApiResponse<PagedListOfPaymentMethodLinks>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-method-links")]
    Task<ApiResponse<PaymentMethodLink>> Create([Body] PaymentMethodLinkInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment-method-links/{id}")]
    Task<ApiResponse<PaymentMethodLink>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-method-links/{id}")]
    Task<ApiResponse<PaymentMethodLink>> Update(string id, [Body] PaymentMethodLink? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
