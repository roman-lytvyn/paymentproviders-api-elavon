namespace PaymentProviders.Api.Elavon.IntegrationTests;

/// <summary>Calls of the resources a sandbox account can exercise without a payer entering card data.</summary>
public class ResourceTests : TestsBase
{
	[Test]
	public async Task Order_CanBeCreatedReadUpdatedAndListed()
	{
		var created = Ok(await Api.Orders.CreateAsync(new OrderInput
		{
			Total = new PositiveAmountAndCurrency { Amount = "10.00", CurrencyCode = "USD" },
			Description = "Integration test order",
			OrderReference = Unique("order")
		}));
		var id = IdOf(created.Id);

		Assert.That(Ok(await Api.Orders.GetAsync(id)).Id, Is.EqualTo(id));
		Ok(await Api.Orders.UpdateAsync(id, new Order { Description = "Updated" }));
		Ok(await Api.Orders.ListAsync(new OrdersListOptions { Limit = 5 }));
	}

	[Test]
	public async Task UnknownOrder_IsRefused()
	{
		Refused(await Api.Orders.GetAsync("00000000-0000-0000-0000-000000000000"));
	}

	[Test]
	public async Task Shopper_CanBeCreatedReadUpdatedListedAndDeleted()
	{
		var created = Ok(await Api.Shoppers.CreateAsync(new Shopper
		{
			FullName = "Jane Doe",
			Email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com",
			CustomReference = Unique("shopper")
		}));
		var id = IdOf(created.Id);
		try
		{
			Assert.That(Ok(await Api.Shoppers.GetAsync(id)).Id, Is.EqualTo(id));
			Ok(await Api.Shoppers.UpdateAsync(id, new Shopper { FullName = "John Doe" }));
			Ok(await Api.Shoppers.ListAsync(new ShoppersListOptions { Limit = 5 }));
			Ok(await Api.Shoppers.ListStoredCardsAsync(id));
		}
		finally
		{
			var deleted = await Api.Shoppers.DeleteAsync(id);
			Assert.That(deleted.IsSuccess, Is.True, Describe(deleted));
		}
	}

	[Test]
	public async Task Accounts_MerchantsAndProcessorAccounts_CanBeListedAndRead()
	{
		var merchants = Ok(await Api.Merchants.ListAsync());
		var merchant = merchants.Items?.FirstOrDefault();
		if (merchant?.Id != null)
			Ok(await Api.Merchants.GetAsync(merchant.Id));

		var accounts = Ok(await Api.Accounts.ListAsync());
		var account = accounts.Items?.FirstOrDefault();
		if (account?.Id != null)
			Ok(await Api.Accounts.GetAsync(account.Id));

		var processorAccounts = Ok(await Api.ProcessorAccounts.ListAsync());
		var processorAccount = processorAccounts.Items?.FirstOrDefault();
		if (processorAccount?.Id != null)
			Ok(await Api.ProcessorAccounts.GetAsync(processorAccount.Id));
	}

	[Test]
	public async Task Lists_AreAnsweredForAnAccountWithoutData()
	{
		Ok(await Api.Batches.ListAsync());
		Ok(await Api.ManualBatches.ListAsync());
		var notification = Ok(await Api.Notifications.ListAsync()).Items?.FirstOrDefault();
		if (notification?.Id != null)
			Ok(await Api.Notifications.GetAsync(notification.Id));
		Ok(await Api.PaymentLinks.ListAsync());
		Ok(await Api.PaymentMethodLinks.ListAsync());
		Ok(await Api.PaymentMethodSessions.ListAsync());
		var planList = Ok(await Api.PlanLists.ListAsync()).Items?.FirstOrDefault();
		if (planList?.Id != null)
			Ok(await Api.PlanLists.GetAsync(planList.Id));
		Ok(await Api.Plans.ListAsync());
		Ok(await Api.Subscriptions.ListAsync());
		Ok(await Api.Terminals.ListAsync());
		Ok(await Api.Transactions.ListAsync());
	}
}
