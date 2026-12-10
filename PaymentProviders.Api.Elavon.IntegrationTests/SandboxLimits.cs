namespace PaymentProviders.Api.Elavon.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs card, wallet or bank account data that a payer enters in the browser or on a device, or a payment that such data produced; an API call cannot supply it.",
			"POST /$batch",
			"POST /apple-pay-payment-sessions",
			"POST /apple-pay-payments",
			"GET /apple-pay-payments/{id}",
			"POST /card-verifications",
			"POST /forex-advices",
			"GET /forex-advices/{id}",
			"POST /google-pay-payments",
			"GET /google-pay-payments/{id}",
			"POST /hosted-ach-payments",
			"GET /hosted-ach-payments/{id}",
			"POST /hosted-cards",
			"GET /hosted-cards/{id}",
			"POST /hosted-cards/{id}",
			"POST /hsm-cards",
			"GET /hsm-cards/{id}",
			"POST /pan-tokens",
			"POST /partial-captures",
			"GET /partial-captures/{id}",
			"POST /payment-sessions",
			"GET /payment-sessions/{id}",
			"POST /payment-sessions/{id}",
			"POST /paze-payments",
			"GET /paze-payments/{id}",
			"POST /refund-surcharge-advices",
			"GET /refund-surcharge-advices/{id}",
			"POST /stored-ach-payments",
			"DELETE /stored-ach-payments/{id}",
			"GET /stored-ach-payments/{id}",
			"POST /stored-ach-payments/{id}",
			"POST /stored-cards",
			"DELETE /stored-cards/{id}",
			"GET /stored-cards/{id}",
			"POST /stored-cards/{id}",
			"POST /surcharge-advices",
			"GET /surcharge-advices/{id}",
			"POST /total-adjustment-surcharge-advices",
			"GET /total-adjustment-surcharge-advices/{id}",
			"POST /total-adjustments",
			"GET /total-adjustments/{id}",
			"POST /transactions",
			"GET /transactions/{id}",
			"POST /transactions/{id}",
			"POST /transactions/{id}/email-receipt-requests",
			"GET /transactions/{id}/total-adjustments");

		Add(reasons, "Needs a payment link, payment method link or payment method session that a payer opened, which an API call cannot do.",
			"POST /payment-link-events",
			"GET /payment-link-events/{id}",
			"POST /payment-links",
			"GET /payment-links/{id}",
			"POST /payment-links/{id}",
			"GET /payment-links/{id}/payment-link-events",
			"POST /payment-method-links",
			"GET /payment-method-links/{id}",
			"POST /payment-method-links/{id}",
			"POST /payment-method-sessions",
			"GET /payment-method-sessions/{id}",
			"POST /payment-method-sessions/{id}");

		Add(reasons, "Needs a plan list of the processor account and a shopper with a stored card, which the sandbox account does not provide.",
			"POST /plans",
			"DELETE /plans/{id}",
			"GET /plans/{id}",
			"POST /plans/{id}",
			"POST /subscriptions",
			"GET /subscriptions/{id}",
			"POST /subscriptions/{id}");

		Add(reasons, "Needs settled transactions to put into a batch, which a sandbox account without captured payments does not have.",
			"GET /batches/{id}",
			"POST /manual-batches",
			"GET /manual-batches/{id}",
			"POST /manual-batches/{id}");

		Add(reasons, "Needs a physical or mobile terminal registered to the account, which the sandbox account does not have.",
			"GET /terminals/{id}",
			"POST /terminals/{id}/apple-tap-to-pay-token",
			"GET /terminals/{id}/emv-keys",
			"GET /terminals/{id}/provisioning-codes");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
