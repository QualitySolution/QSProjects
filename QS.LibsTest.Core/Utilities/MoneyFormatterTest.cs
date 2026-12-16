using System.Globalization;
using NUnit.Framework;
using QS.Utilities.Numeric;

namespace QS.Test.Utilities {
	[TestFixture(TestOf = typeof(MoneyFormatter))]
	public class MoneyFormatterTest {
		[Test(Description = "Без провайдера форматтер использует русскую культуру даже при других настройках системы.")]
		[SetCulture("en-US")]
		public void DefaultsToRussianCulture() =>
			Assert.That(MoneyFormatter.FormatWithDecimals(123.4m, "₽"), Is.EqualTo("123,40 ₽"));

		[Test(Description = "Десятичный разделитель берётся из культуры, а обозначение валюты задаёт вызывающий код.")]
		public void FormatWithDecimalsUsesCultureAndUnit() {
			Assert.That(MoneyFormatter.FormatWithDecimals(123.4m, "руб."), Is.EqualTo("123,40 руб."));
			Assert.That(MoneyFormatter.FormatWithDecimals(123.4m, "USD", provider: CultureInfo.GetCultureInfo("en-US")), Is.EqualTo("123.40 USD"));
		}

		[Test(Description = "Половина денежной единицы округляется от нуля даже для отрицательной суммы.")]
		public void FormatWholeUnitsRoundsMidpointAwayFromZero() {
			Assert.That(MoneyFormatter.FormatWholeUnits(12.5m, "₽"), Is.EqualTo("13 ₽"));
			Assert.That(MoneyFormatter.FormatWholeUnits(-12.5m), Is.EqualTo("-13"));
		}

		[Test(Description = "Формат в тысячах делит сумму на тысячу перед округлением.")]
		public void FormatThousandsScalesBeforeRounding() =>
			Assert.That(MoneyFormatter.FormatThousands(1500m, "тыс. ₽"), Is.EqualTo("2 тыс. ₽"));

		[Test(Description = "При скрытии нулей сумма, округлённая до нуля, отображается пустой строкой без валюты.")]
		public void HideZeroSuppressesRoundedAmounts() {
			Assert.That(MoneyFormatter.FormatWholeUnits(0.49m, "₽", hideZero: true), Is.Empty);
			Assert.That(MoneyFormatter.FormatWithDecimals(0.004m, hideZero: true), Is.Empty);
			Assert.That(MoneyFormatter.FormatThousands(499m, hideZero: true), Is.Empty);
			Assert.That(MoneyFormatter.FormatWholeUnits(0m, "₽"), Is.EqualTo("0 ₽"));
		}

		[Test(Description = "Для отсутствующей суммы отображается прочерк или заданный текст без обозначения валюты.")]
		public void MissingAmountSuppressesUnit() {
			Assert.That(MoneyFormatter.FormatWholeUnits(null, "₽"), Is.EqualTo("—"));
			Assert.That(MoneyFormatter.FormatWithDecimals(null, "руб.", nullText: "-"), Is.EqualTo("-"));
		}
	}
}
