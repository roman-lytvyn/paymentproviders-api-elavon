using System.Net.Http.Headers;
using System.Text;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon;

/// <summary>
/// Entry point of the Elavon Payment Gateway REST API. Each resource is a property with its operations; every call
/// returns an <see cref="ElavonResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class ElavonApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public ElavonApiClient(ElavonApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.MerchantAlias))
			throw new ArgumentException("The merchant alias is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SecretKey))
			throw new ArgumentException("The secret key is required.", nameof(settings));

		var handler = innerHandler ?? new HttpClientHandler();
		if (logger != null)
			handler = new HttpLoggingHandler(logger, handler);

		var client = new HttpClient(handler, false) { BaseAddress = new Uri(settings.ResolveBaseUrl().TrimEnd('/')) };
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
			Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.MerchantAlias + ":" + settings.SecretKey)));
		client.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Version", settings.ApiVersion.ToString());
		client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("PaymentProviders.Api.Elavon", typeof(ElavonApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			client.Timeout = settings.Timeout.Value;

		CreateServices(new ElavonTransport(settings, _ => client));
	}

	/// <summary>Creates a client for the sandbox, or for the live gateway when asked.</summary>
	/// <param name="merchantAlias">Merchant alias of the processor account.</param>
	/// <param name="secretKey">Secret key of the merchant alias.</param>
	/// <param name="environment">One of <see cref="ElavonEnvironment"/>; the sandbox when omitted.</param>
	public static ElavonApiClient Create(string merchantAlias, string secretKey, string environment = ElavonEnvironment.Sandbox) =>
		new(new ElavonApiSettings { MerchantAlias = merchantAlias, SecretKey = secretKey, Environment = environment });
}
