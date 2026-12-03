using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace QS.Project.Converters;

/// <summary>
/// Привязка для свойства типа <c>decimal</c>, когда очистка числового поля означает нулевую сумму.
/// </summary>
/// <remarks>
/// <c>NumericUpDown.Value</c> передаёт <c>null</c> при очистке. Конвертер заменяет его
/// на <c>0m</c> при записи в модель. Явно введённый ноль и остальные суммы передаются
/// как есть. При чтении из модели значение также передаётся как есть.
/// Для nullable-свойства, у которого ноль означает «не задано», используйте
/// <see cref="NullToZeroConverter"/>. Если пустое поле и ноль имеют разные значения,
/// привязывайте nullable-свойство напрямую.
/// </remarks>
public class EmptyDecimalToZeroConverter : IValueConverter {
	public static readonly EmptyDecimalToZeroConverter Instance = new();

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value;

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value ?? 0m;
}
