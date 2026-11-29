using System.Globalization;

namespace LapShop.MVC.Extensions;

public static class MoneyExtensions
{
	// Prices are charged in USD (see Stripe "usd"), so the format must not depend on the server's culture.
	private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

	public static string ToUsd(this decimal amount) => amount.ToString("C2", UsCulture);
}
