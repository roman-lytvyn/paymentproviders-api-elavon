namespace PaymentProviders.Api.Elavon.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Elavon sandbox with the merchant alias and secret key of a sandbox
/// account. They are skipped (not failed) when no credentials are configured, see <see cref="ElavonTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static ElavonApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static ElavonApiClient Api
	{
		get
		{
			if (!ElavonTestConfig.IsComplete)
				Assert.Ignore("Set ELAVON_MERCHANT_ALIAS and ELAVON_SECRET_KEY (or ELAVON_KEY_FILE) to the credentials of an Elavon sandbox account to run the integration tests.");

			return _client ??= new ElavonApiClient(new ElavonApiSettings
			{
				MerchantAlias = ElavonTestConfig.MerchantAlias!,
				SecretKey = ElavonTestConfig.SecretKey!,
				Environment = ElavonEnvironment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Elavon accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(ElavonResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Elavon refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(ElavonResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(ElavonResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>The id of an Elavon resource, which is the last segment of its address when only that is known.</summary>
	protected static string IdOf(string? id)
	{
		Assert.That(id, Is.Not.Null.And.Not.Empty);
		return id!;
	}
}
