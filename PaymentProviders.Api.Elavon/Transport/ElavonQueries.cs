using PaymentProviders.Api.Elavon.Models;

namespace PaymentProviders.Api.Elavon.Transport;

/// <summary>Turns the options of a call into query parameters.</summary>
internal static class ElavonQueries
{
	public static IDictionary<string, object>? From(AccountsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(BatchesListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(ManualBatchesListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(MerchantsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(NotificationsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(OrdersListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PaymentLinkEventsListPaymentLinkEventsOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PaymentLinksListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PaymentMethodLinksListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PaymentMethodSessionsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PlanListsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(PlansListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(ProcessorAccountsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(ShoppersListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(ShoppersListStoredCardsOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(SubscriptionsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(TerminalsListEmvKeysOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(TerminalsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(TotalAdjustmentsListTotalAdjustmentsOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("pageToken", options.PageToken)
            .Add("limit", options.Limit)
            .Values;

	public static IDictionary<string, object>? From(TransactionsListOptions? options) =>
		options == null ? null : ElavonQuery.From(null)
            .Add("limit", options.Limit)
            .Add("pageToken", options.PageToken)
            .AddEach("queryParams", options.QueryParams)
            .Values;
}
