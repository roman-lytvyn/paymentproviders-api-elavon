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
   [production](https://www.convergepay.com/)) and open the credentials page of the terminal.
2. Copy the merchant alias and its secret key from that page. The [Elavon developer portal](https://developer.elavon.com/)
   explains where they are shown.
3. Create the client and read a transaction:

```csharp
using PaymentProviders.Api.Elavon;

var elavon = ElavonApiClient.Create(merchantAlias, secretKey);

var transaction = await elavon.Transactions.GetAsync(transactionId);

if (transaction.IsSuccess)
    Console.WriteLine(transaction.Value!.State);
else
    Console.WriteLine(transaction.Error);
```

The client uses the sandbox by default. Pass `ElavonEnvironment.Live` as the third argument for real payments. Every call
sends `Accept-Version: 1`; change it with `ElavonApiSettings.ApiVersion`, or for one call with `ElavonRequestOptions.ApiVersion`.

## Common tasks

### Create an order

```csharp
var order = await elavon.Orders.CreateAsync(new OrderInput
{
    Total = new PositiveAmountAndCurrency { Amount = "42.00", CurrencyCode = "USD" },
    Description = "Order 1001",
    OrderReference = "1001"
});
```

### Charge a transaction

```csharp
var transaction = await elavon.Transactions.CreateAsync(new TransactionInput { Type = "sale" });
```

### Save a card and delete it again

```csharp
var card = await elavon.StoredCards.CreateAsync(storedCardInput);

await elavon.StoredCards.DeleteAsync(card.Value!.Id!);
```

### Walk through a list

```csharp
var page = await elavon.Orders.ListAsync();
```

## Handling responses

Calls return `ElavonResponse<T>`, or `ElavonResponse` when Elavon sends nothing back.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Elavon accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the result, `null` when the call failed |
| `Error` | what Elavon reported (`Status`, `Detail`, `Failures`), `null` when the call succeeded |

```csharp
var response = await elavon.Orders.GetAsync(orderId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error?.Code} {response.Error?.Detail}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var order = await elavon.Orders.GetAsync(orderId, cancellationToken: timeout.Token);
```

The request timeout and the base address are settings. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var elavon = new ElavonApiClient(new ElavonApiSettings
{
    MerchantAlias = merchantAlias,
    SecretKey = secretKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

The Elavon Payment Gateway API has no signed webhook payload to verify. When Elavon tells you about a notification, read it
with `elavon.Notifications.GetAsync(id)` and act on what the API returns, not on the incoming request.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var elavon = new ElavonApiClient(new ElavonApiSettings { MerchantAlias = merchantAlias, SecretKey = secretKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your credentials, card data and personal data. Do not write them to logs as
> they are.

## Running the tests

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

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Elavon has temporarily closed the creation of test accounts. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](https://git.lytvyn.org/payments/api/elavon/-/blob/main/LICENSE)
