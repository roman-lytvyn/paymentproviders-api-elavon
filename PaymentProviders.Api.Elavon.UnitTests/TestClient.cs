using System.Text;

namespace PaymentProviders.Api.Elavon.UnitTests;

public static class TestClient
{
	public const string Alias = "alias-1";
	public const string Secret = "secret-1";

	public static ElavonApiClient Client(this StubHandler stub) =>
		new(new ElavonApiSettings { MerchantAlias = Alias, SecretKey = Secret }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.Scheme, Is.EqualTo("Basic"));
		Assert.That(request.Headers.Authorization.Parameter, Is.EqualTo(Convert.ToBase64String(Encoding.UTF8.GetBytes(Alias + ":" + Secret))));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api.sandbox.elavonpayments.com"));
		Assert.That(request.Headers.GetValues("Accept-Version").Single(), Is.EqualTo("1"));
	}
}
