using System;
namespace QS.Utilities
{
	[Obsolete("Используйте QS.Utilities.Numeric.MoneyFormatter. Этот класс будет удален в версии 1.11")]
	public static class CurrencyWorks
	{
		public static string CurrencyShortName = "₽";

		public static string CurrencyShortFormat => "{0:N2} " + CurrencyShortName;

		public static string GetShortCurrencyString(Decimal value)
		{
			return String.Format(CurrencyShortFormat, value);
		}

		public static string ToShortCurrencyString(this Decimal value)
		{
			return String.Format(CurrencyShortFormat, value);
		}
	}
}
