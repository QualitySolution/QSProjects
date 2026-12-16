using System;
using System.Globalization;

namespace QS.Utilities.Numeric {
	/// <summary>Форматирует денежные суммы для отображения. По умолчанию использует русскую культуру.</summary>
	public static class MoneyFormatter {
		static readonly CultureInfo DefaultCulture = CultureInfo.GetCultureInfo("ru-RU");

		/// <summary>Показывает сумму с двумя десятичными знаками.</summary>
		/// <param name="amount">Сумма в денежных единицах. Для <see langword="null"/> возвращает <paramref name="nullText"/>.</param>
		/// <param name="unit">Подпись после числа через пробел, например <c>₽</c> или <c>USD</c>. Можно опустить.</param>
		/// <param name="hideZero">Если <see langword="true"/>, сумма, округлённая до нуля, отображается пустой строкой.</param>
		/// <param name="nullText">Текст для отсутствующей суммы. По умолчанию это прочерк.</param>
		/// <param name="provider">Определяет разделители и запись чисел. По умолчанию используется культура <c>ru-RU</c>.</param>
		/// <example>
		/// <code>
		/// MoneyFormatter.FormatWithDecimals(123.4m, "₽"); // 123,40 ₽
		/// MoneyFormatter.FormatWithDecimals(123.4m, "USD", provider: CultureInfo.GetCultureInfo("en-US")); // 123.40 USD
		/// </code>
		/// </example>
		public static string FormatWithDecimals(decimal? amount, string unit = null, bool hideZero = false,
			string nullText = "—", IFormatProvider provider = null) =>
			Format(amount, hideZero ? "#,##0.00;-#,##0.00;''" : "N2", provider, unit, nullText);

		/// <summary>Показывает сумму в целых денежных единицах. Половины округляются от нуля.</summary>
		/// <param name="amount">Сумма в денежных единицах. Для <see langword="null"/> возвращает прочерк.</param>
		/// <param name="unit">Подпись после числа через пробел. Можно опустить.</param>
		/// <param name="hideZero">Если <see langword="true"/>, сумма, округлённая до нуля, отображается пустой строкой.</param>
		/// <param name="provider">Определяет разделители и запись чисел. По умолчанию используется культура <c>ru-RU</c>.</param>
		/// <example>
		/// <code>
		/// MoneyFormatter.FormatWholeUnits(12.5m, "₽"); // 13 ₽
		/// MoneyFormatter.FormatWholeUnits(0.49m, hideZero: true); // Пустая строка
		/// </code>
		/// </example>
		public static string FormatWholeUnits(decimal? amount, string unit = null, bool hideZero = false, IFormatProvider provider = null) =>
			Format(amount.HasValue ? Math.Round(amount.Value, 0, MidpointRounding.AwayFromZero) : (decimal?)null,
				hideZero ? "#,##0;-#,##0;''" : "N0", provider, unit);

		/// <summary>Делит исходную сумму на тысячу и округляет до целых тысяч. Половины округляются от нуля.</summary>
		/// <param name="amount">Исходная сумма в денежных единицах. Для <see langword="null"/> возвращает прочерк.</param>
		/// <param name="unit">Подпись после числа, например <c>тыс. ₽</c>. Без подписи возвращается только число.</param>
		/// <param name="hideZero">Если <see langword="true"/>, сумма, округлённая до нуля тысяч, отображается пустой строкой.</param>
		/// <param name="provider">Определяет разделители и запись чисел. По умолчанию используется культура <c>ru-RU</c>.</param>
		/// <example>
		/// <code>MoneyFormatter.FormatThousands(1500m, "тыс. ₽"); // 2 тыс. ₽</code>
		/// </example>
		public static string FormatThousands(decimal? amount, string unit = null, bool hideZero = false, IFormatProvider provider = null) =>
			FormatWholeUnits(amount / 1000m, unit, hideZero, provider);

		static string Format(decimal? amount, string format, IFormatProvider provider, string unit, string nullText = "—") {
			if(!amount.HasValue)
				return nullText;

			var text = amount.Value.ToString(format, provider ?? DefaultCulture);
			return text.Length == 0 || string.IsNullOrEmpty(unit) ? text : text + " " + unit;
		}
	}
}
