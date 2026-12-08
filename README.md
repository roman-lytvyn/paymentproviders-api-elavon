# Elavon Payment Gateway API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Felavon?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/elavon/-/pipelines)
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

Use the merchant alias and its secret key from the Elavon Payment Gateway portal.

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

## License

MIT. See [LICENSE](LICENSE).
