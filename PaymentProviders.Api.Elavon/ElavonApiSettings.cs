namespace PaymentProviders.Api.Elavon;

/// <summary>Connection settings of an <see cref="ElavonApiClient"/>.</summary>
public class ElavonApiSettings
{
	/// <summary>Merchant alias, sent as the user name of HTTP Basic authentication.</summary>
	public string MerchantAlias { get; set; } = "";

	/// <summary>Secret key of the merchant alias, sent as the password of HTTP Basic authentication.</summary>
	public string SecretKey { get; set; } = "";

	/// <summary>One of <see cref="ElavonEnvironment"/>. Chooses the address when <see cref="BaseUrl"/> is not set.</summary>
	public string Environment { get; set; } = ElavonEnvironment.Sandbox;

	/// <summary>Address of the gateway. Set it to reach another environment.</summary>
	public string? BaseUrl { get; set; }

	/// <summary>Value of the <c>Accept-Version</c> header sent with every call.</summary>
	public int ApiVersion { get; set; } = 1;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }

	internal string ResolveBaseUrl() =>
		BaseUrl ?? (Environment == ElavonEnvironment.Live ? "https://api.eu.convergepay.com" : "https://api.sandbox.elavonpayments.com");
}
