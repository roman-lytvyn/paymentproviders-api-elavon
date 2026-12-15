# Elavon Payment Gateway API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Felavon?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/elavon/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Felavon?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/elavon/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Felavon%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/elavon/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Elavon)](https://www.nuget.org/packages/PaymentProviders.Api.Elavon)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/elavon/-/blob/main/LICENSE)

A typed client for the [Elavon Payment Gateway (EPG) REST API](https://developer.elavon.com): transactions, orders,
payment sessions, hosted and stored cards, shoppers, subscriptions and plans, payment links, batches, wallets
(Apple Pay, Google Pay, Paze), surcharge and forex advices, terminals and notifications.

- **Grouped by resource.** `client.Transactions`, `client.Orders`, `client.StoredCards`, `client.Shoppers`, each behind its own interface.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Elavon's failures.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Elavon
```

## Quick start

1. Sign in to the Elavon Payment Gateway portal ([demo](https://demo.convergepay.com/) or
   [production](https://www.convergepay.com/)). Elavon shows the merchant alias and its secret key on the credentials
   page of the terminal. See the [Elavon developer portal](https://developer.elavon.com/).
2. Create the client:

```csharp
var elavon = ElavonApiClient.Create(merchantAlias, secretKey);

var transaction = await elavon.Transactions.GetAsync(transactionId);

if (transaction.IsSuccess)
    Console.WriteLine(transaction.Value!.State);
else
    Console.WriteLine(transaction.Error);
```

The client uses the sandbox by default. Pass `ElavonEnvironment.Live` as the third argument for real payments. Every call
sends `Accept-Version: 1`; change it with `ElavonApiSettings.ApiVersion`, or for one call with `ElavonRequestOptions.ApiVersion`.

## Tests

The unit tests need no Elavon account:

```
dotnet test PaymentProviders.Api.Elavon.UnitTests
```

The integration tests call the Elavon sandbox. Provide the merchant alias and secret key through the
ELAVON_MERCHANT_ALIAS and ELAVON_SECRET_KEY environment variables (or a JSON file with merchantAlias and secretKey
members, named by ELAVON_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Elavon.IntegrationTests
```

Without credentials these tests are skipped. Every endpoint of the client is called, or listed with the reason in
SandboxLimits.cs; the run writes `endpoints.txt`, which feeds the endpoints badge above.

## License

MIT. See [LICENSE](LICENSE).
