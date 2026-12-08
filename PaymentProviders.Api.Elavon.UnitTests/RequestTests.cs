using System.Net;

namespace PaymentProviders.Api.Elavon.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheCredentialsWithBasicAuthentication()
	{
		var stub = new StubHandler();
		await stub.Client().Shoppers.GetAsync("shopper-1");

		TestClient.AssertSignedIn(stub.Requests.Single());
		Assert.That(stub.Requests.Single().RequestUri!.AbsolutePath, Is.EqualTo("/shoppers/shopper-1"));
	}

	[Test]
	public async Task ReplacesTheApiVersionForOneCall()
	{
		var stub = new StubHandler();
		await stub.Client().Shoppers.GetAsync("shopper-1", requestOptions: new ElavonRequestOptions { ApiVersion = 2 });

		Assert.That(stub.Requests.Single().Headers.GetValues("Accept-Version").Single(), Is.EqualTo("2"));
	}

	[Test]
	public async Task ReadsTheFailuresOfAFailedCall()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized,
			"""{"status":401,"failures":[{"code":"unauthorized","description":"A valid API key is required","field":"key"}]}"""));
		var response = await stub.Client().Shoppers.GetAsync("shopper-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo("unauthorized"));
		Assert.That(response.Error.Failures!.Single().Field, Is.EqualTo("key"));
		Assert.That(response.Error.Status, Is.EqualTo(401));
	}

	[Test]
	public async Task KeepsTheTextOfAnAnswerThatIsNotAnError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "bad gateway"));
		var response = await stub.Client().Shoppers.GetAsync("shopper-1");

		Assert.That(response.Error!.Detail, Is.EqualTo("bad gateway"));
	}

	[Test]
	public void RefusesMissingCredentials()
	{
		Assert.Throws<ArgumentException>(() => new ElavonApiClient(new ElavonApiSettings()));
		Assert.Throws<ArgumentException>(() => new ElavonApiClient(new ElavonApiSettings { MerchantAlias = "a" }));
	}

	[Test]
	public void UsesTheLiveGatewayWhenAsked()
	{
		Assert.That(new ElavonApiSettings { Environment = ElavonEnvironment.Live }.ResolveBaseUrl(), Is.EqualTo("https://api.eu.convergepay.com"));
	}
}
