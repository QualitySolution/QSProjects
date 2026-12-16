using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace QS.Project.Converters;

/// <summary>
/// Привязка для nullable-числа, у которого ноль в интерфейсе означает «не задано».
/// </summary>
/// <remarks>
/// При чтении из модели <c>null</c> отображается как <c>0</c>. При записи в модель
/// очистка поля и явно введённый ноль дают <c>null</c>. Ненулевое значение
/// преобразуется к числовому типу свойства.
/// Если модели нужно различать пустое поле и явно введённый ноль, используйте прямую
/// привязку к nullable-свойству. Если очистка должна записать ноль в <c>decimal</c>,
/// используйте <see cref="EmptyDecimalToZeroConverter"/>.
/// </remarks>
public class NullToZeroConverter : IValueConverter {
	public static readonly NullToZeroConverter Instance = new();

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
		value == null ? 0m : System.Convert.ToDecimal(value, culture);

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
		if(value == null)
			return null;

		var number = System.Convert.ToDecimal(value, culture);
		if(number == 0)
			return null;

		var type = Nullable.GetUnderlyingType(targetType) ?? targetType;
		return System.Convert.ChangeType(number, type, culture);
	}
}
