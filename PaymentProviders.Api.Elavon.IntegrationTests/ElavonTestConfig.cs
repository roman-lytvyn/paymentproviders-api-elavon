using System.Text.Json;

namespace PaymentProviders.Api.Elavon.IntegrationTests;

/// <summary>
/// Settings of the Elavon sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>ELAVON_KEY_FILE</c> and holds the
/// members named in brackets:
/// <list type="bullet">
/// <item><c>ELAVON_MERCHANT_ALIAS</c> [<c>merchantAlias</c>] - the merchant alias of an Elavon sandbox processor account.</item>
/// <item><c>ELAVON_SECRET_KEY</c> [<c>secretKey</c>] - the secret key of that merchant alias.</item>
/// </list>
/// </summary>
public static class ElavonTestConfig
{
	public static string? MerchantAlias => Read("ELAVON_MERCHANT_ALIAS", "merchantAlias");

	public static string? SecretKey => Read("ELAVON_SECRET_KEY", "secretKey");

	public static bool IsComplete => MerchantAlias != null && SecretKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("ELAVON_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
